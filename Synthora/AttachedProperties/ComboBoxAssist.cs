using Avalonia;
using Avalonia.Controls;

namespace Synthora.AttachedProperties
{
    public class ComboBoxAssist
    {
        public static readonly AttachedProperty<CornerRadius> PopupCornerRadiusProperty =
            AvaloniaProperty.RegisterAttached<ComboBoxAssist, Control, CornerRadius>("PopupCornerRadius");

        public static readonly AttachedProperty<Thickness> PopupBorderThicknessProperty =
            AvaloniaProperty.RegisterAttached<ComboBoxAssist, Control, Thickness>("PopupBorderThickness");

        public static readonly AttachedProperty<Thickness> PopupPaddingProperty =
            AvaloniaProperty.RegisterAttached<ComboBoxAssist, Control, Thickness>("PopupPadding");

        public static CornerRadius GetPopupCornerRadius(Control obj) => obj.GetValue(PopupCornerRadiusProperty);
        public static void SetPopupCornerRadius(Control obj, CornerRadius value) => obj.SetValue(PopupCornerRadiusProperty, value);

        public static Thickness GetPopupBorderThickness(Control obj) => obj.GetValue(PopupBorderThicknessProperty);
        public static void SetPopupBorderThickness(Control obj, Thickness value) => obj.SetValue(PopupBorderThicknessProperty, value);

        public static Thickness GetPopupPadding(Control obj) => obj.GetValue(PopupPaddingProperty);
        public static void SetPopupPadding(Control obj, Thickness value) => obj.SetValue(PopupPaddingProperty, value);
    }
}