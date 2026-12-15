using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Synthora.AttachedProperties;
using Synthora.Interop;

namespace Synthora.Controls
{
    internal class TopBorderFallback : Control
    {
        public static readonly StyledProperty<Window?> WindowProperty =
            AvaloniaProperty.Register<TopBorderFallback, Window?>(nameof(Window));

        // Approximate the Windows 10 frame over the title bar. DWM uses the same inactive border in both themes.
        private static readonly IBrush LightActiveBrush = new ImmutableSolidColorBrush(0xA8262626);
        private static readonly IBrush DarkActiveBrush = new ImmutableSolidColorBrush(0xA83A3A3A);
        private static readonly IBrush InactiveBrush = new ImmutableSolidColorBrush(0x80555555);
        private bool _attached;

        public Window? Window
        {
            get => GetValue(WindowProperty);
            set => SetValue(WindowProperty, value);
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            if (Window is { } window && IsVisible)
            {
                var activeBrush = WindowAssist.UseDarkFrame(window) ? DarkActiveBrush : LightActiveBrush;
                context.FillRectangle(window.IsActive ? activeBrush : InactiveBrush, new Rect(Bounds.Size));
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            _attached = true;
            Subscribe(Window);
            UpdateBorder();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            Unsubscribe(Window);
            _attached = false;
            base.OnDetachedFromVisualTree(e);
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == WindowProperty)
            {
                if (_attached)
                {
                    Unsubscribe(change.GetOldValue<Window?>());
                    Subscribe(change.GetNewValue<Window?>());
                }
                UpdateBorder();
            }
        }

        private void Subscribe(Window? window)
        {
            if (window != null)
            {
                window.PropertyChanged += Window_PropertyChanged;
                window.ScalingChanged += Window_ScalingChanged;
            }
        }

        private void Unsubscribe(Window? window)
        {
            if (window != null)
            {
                window.PropertyChanged -= Window_PropertyChanged;
                window.ScalingChanged -= Window_ScalingChanged;
            }
        }

        private void Window_PropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == WindowBase.IsActiveProperty ||
                e.Property == TopLevel.ActualThemeVariantProperty ||
                e.Property == WindowAssist.SyncTitleBarThemeProperty)
            {
                InvalidateVisual();
            }
            else if (e.Property == WindowAssist.UseTopBorderFallbackProperty ||
                e.Property == Window.WindowStateProperty ||
                e.Property == Window.WindowDecorationsProperty ||
                e.Property == Window.ExtendClientAreaToDecorationsHintProperty ||
                e.Property == Window.IsExtendedIntoWindowDecorationsProperty)
            {
                UpdateBorder();
            }
        }

        private void Window_ScalingChanged(object? sender, EventArgs e) => UpdateBorder();

        private void UpdateBorder()
        {
            var window = Window;
            IsVisible = window != null &&
                Win32Interop.IsWindows10 &&
                WindowAssist.GetUseTopBorderFallback(window) &&
                window.ExtendClientAreaToDecorationsHint &&
                window.IsExtendedIntoWindowDecorations &&
                window.WindowDecorations == WindowDecorations.Full &&
                window.WindowState == WindowState.Normal;
            if (window != null)
            {
                var scaling = window.RenderScaling;
                Height = 1 / (double.IsFinite(scaling) && scaling > 0 ? scaling : 1);
            }
            InvalidateVisual();
        }
    }
}