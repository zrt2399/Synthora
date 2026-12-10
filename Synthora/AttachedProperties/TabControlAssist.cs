using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Synthora.AttachedProperties
{
    public class TabControlAssist
    {
        public static readonly AttachedProperty<HorizontalAlignment> HorizontalHeaderAlignmentProperty =
            AvaloniaProperty.RegisterAttached<TabControlAssist, Control, HorizontalAlignment>("HorizontalHeaderAlignment", defaultValue: HorizontalAlignment.Left);

        public static readonly AttachedProperty<VerticalAlignment> VerticalHeaderAlignmentProperty =
            AvaloniaProperty.RegisterAttached<TabControlAssist, Control, VerticalAlignment>("VerticalHeaderAlignment", defaultValue: VerticalAlignment.Top);

        public static readonly AttachedProperty<bool> ShowHeaderSeparatorProperty =
            AvaloniaProperty.RegisterAttached<TabControlAssist, Control, bool>("ShowHeaderSeparator", defaultValue: true);

        public static readonly AttachedProperty<bool> ShowHeaderShadowProperty =
            AvaloniaProperty.RegisterAttached<TabControlAssist, Control, bool>("ShowHeaderShadow");

        public static readonly AttachedProperty<CornerRadius> HeaderCornerRadiusProperty =
            AvaloniaProperty.RegisterAttached<TabControlAssist, Control, CornerRadius>("HeaderCornerRadius");

        public static readonly AttachedProperty<Thickness> HeaderBorderThicknessProperty =
            AvaloniaProperty.RegisterAttached<TabControlAssist, Control, Thickness>("HeaderBorderThickness");

        public static readonly AttachedProperty<Thickness> HeaderPaddingProperty =
            AvaloniaProperty.RegisterAttached<TabControlAssist, Control, Thickness>("HeaderPadding");

        public static HorizontalAlignment GetHorizontalHeaderAlignment(Control obj) => obj.GetValue(HorizontalHeaderAlignmentProperty);
        public static void SetHorizontalHeaderAlignment(Control obj, HorizontalAlignment value) => obj.SetValue(HorizontalHeaderAlignmentProperty, value);

        public static VerticalAlignment GetVerticalHeaderAlignment(Control obj) => obj.GetValue(VerticalHeaderAlignmentProperty);
        public static void SetVerticalHeaderAlignment(Control obj, VerticalAlignment value) => obj.SetValue(VerticalHeaderAlignmentProperty, value);

        public static bool GetShowHeaderSeparator(Control obj) => obj.GetValue(ShowHeaderSeparatorProperty);
        public static void SetShowHeaderSeparator(Control obj, bool value) => obj.SetValue(ShowHeaderSeparatorProperty, value);

        public static bool GetShowHeaderShadow(Control obj) => obj.GetValue(ShowHeaderShadowProperty);
        public static void SetShowHeaderShadow(Control obj, bool value) => obj.SetValue(ShowHeaderShadowProperty, value);

        public static CornerRadius GetHeaderCornerRadius(Control obj) => obj.GetValue(HeaderCornerRadiusProperty);
        public static void SetHeaderCornerRadius(Control obj, CornerRadius value) => obj.SetValue(HeaderCornerRadiusProperty, value);

        public static Thickness GetHeaderBorderThickness(Control obj) => obj.GetValue(HeaderBorderThicknessProperty);
        public static void SetHeaderBorderThickness(Control obj, Thickness value) => obj.SetValue(HeaderBorderThicknessProperty, value);

        public static Thickness GetHeaderPadding(Control obj) => obj.GetValue(HeaderPaddingProperty);
        public static void SetHeaderPadding(Control obj, Thickness value) => obj.SetValue(HeaderPaddingProperty, value);
    }
}