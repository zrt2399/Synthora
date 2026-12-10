using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Synthora.AttachedProperties;
using Synthora.Interop;
using System;

namespace Synthora.Controls
{
    internal class TopBorderFallback : Control
    {
        public static readonly StyledProperty<Window?> WindowProperty =
            AvaloniaProperty.Register<TopBorderFallback, Window?>(nameof(Window));

        private static readonly IBrush ActiveBrush = new SolidColorBrush(Color.FromUInt32(0xA8262626));
        private static readonly IBrush InactiveBrush = new SolidColorBrush(Color.FromUInt32(0x64262626));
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
                context.FillRectangle(window.IsActive ? ActiveBrush : InactiveBrush, new Rect(Bounds.Size));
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
            if (e.Property == WindowAssist.UseTopBorderFallbackProperty ||
                e.Property == WindowBase.IsActiveProperty ||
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