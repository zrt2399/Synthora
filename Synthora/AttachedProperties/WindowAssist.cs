using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Styling;
using Synthora.Interop;

namespace Synthora.AttachedProperties
{
    public class WindowAssist
    {
        /// <summary>
        /// Updates the window's layout rounding based on its render scaling and responds to scaling changes.
        /// </summary>
        public static readonly AttachedProperty<bool> UseDpiLayoutRoundingProperty =
            AvaloniaProperty.RegisterAttached<WindowAssist, Window, bool>("UseDpiLayoutRounding");

        /// <summary>
        /// Synchronizes the Windows 10 native title bar and frame with the window theme.
        /// </summary>
        public static readonly AttachedProperty<bool> SyncTitleBarThemeProperty =
            AvaloniaProperty.RegisterAttached<WindowAssist, Window, bool>("SyncTitleBarTheme");

        /// <summary>
        /// Draws the missing top border for a normal Windows 10 window with extended client area and full decorations.
        /// </summary>
        public static readonly AttachedProperty<bool> UseTopBorderFallbackProperty =
            AvaloniaProperty.RegisterAttached<WindowAssist, Window, bool>("UseTopBorderFallback", defaultValue: true);

        static WindowAssist()
        {
            UseDpiLayoutRoundingProperty.Changed.AddClassHandler<Window, bool>((s, e) => OnUseDpiLayoutRoundingChanged(e));
            SyncTitleBarThemeProperty.Changed.AddClassHandler<Window, bool>((s, e) => OnSyncTitleBarThemeChanged(e));
        }

        public static bool GetUseDpiLayoutRounding(Window obj) => obj.GetValue(UseDpiLayoutRoundingProperty);
        public static void SetUseDpiLayoutRounding(Window obj, bool value) => obj.SetValue(UseDpiLayoutRoundingProperty, value);

        public static bool GetSyncTitleBarTheme(Window obj) => obj.GetValue(SyncTitleBarThemeProperty);
        public static void SetSyncTitleBarTheme(Window obj, bool value) => obj.SetValue(SyncTitleBarThemeProperty, value);

        public static bool GetUseTopBorderFallback(Window obj) => obj.GetValue(UseTopBorderFallbackProperty);
        public static void SetUseTopBorderFallback(Window obj, bool value) => obj.SetValue(UseTopBorderFallbackProperty, value);

        internal static bool UseDarkFrame(Window window) => GetSyncTitleBarTheme(window) && window.ActualThemeVariant == ThemeVariant.Dark;

        private static void OnUseDpiLayoutRoundingChanged(AvaloniaPropertyChangedEventArgs<bool> e)
        {
            if (e.Sender is not Window window)
            {
                return;
            }

            if (e.NewValue.Value)
            {
                window.ScalingChanged -= Window_ScalingChanged;
                window.ScalingChanged += Window_ScalingChanged;
                UpdateUseLayoutRounding(window);
            }
            else
            {
                window.ScalingChanged -= Window_ScalingChanged;
                window.ClearValue(Layoutable.UseLayoutRoundingProperty);
            }
        }

        private static void Window_ScalingChanged(object? sender, EventArgs e)
        {
            if (sender is Window window)
            {
                UpdateUseLayoutRounding(window);
            }
        }

        private static void UpdateUseLayoutRounding(Window window) => window.SetCurrentValue(Layoutable.UseLayoutRoundingProperty, ((int)(window.RenderScaling * 100)) % 2 != 0);

        private static void OnSyncTitleBarThemeChanged(AvaloniaPropertyChangedEventArgs<bool> e)
        {
            if (e.Sender is not Window window || !Win32Interop.IsWindows10)
            {
                return;
            }

            window.ActualThemeVariantChanged -= Window_ActualThemeVariantChanged;
            if (e.NewValue.Value)
            {
                window.ActualThemeVariantChanged += Window_ActualThemeVariantChanged;
            }
            SyncTitleBarTheme(window);
        }

        private static void Window_ActualThemeVariantChanged(object? sender, EventArgs e)
        {
            if (sender is Window window)
            {
                SyncTitleBarTheme(window);
            }
        }

        private static void SyncTitleBarTheme(Window window)
        {
            if (window.TryGetPlatformHandle() is { Handle: var handle })
            {
                Win32Interop.SetWindowTitleBarDarkMode(handle, UseDarkFrame(window));
            }
        }
    }
}