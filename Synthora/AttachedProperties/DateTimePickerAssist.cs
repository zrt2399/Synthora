using Avalonia;
using Avalonia.Controls;

namespace Synthora.AttachedProperties
{
    public class DateTimePickerAssist
    {
        public static readonly AttachedProperty<bool> IsDropDownOpenProperty =
            AvaloniaProperty.RegisterAttached<DateTimePickerAssist, Control, bool>("IsDropDownOpen");

        public static bool GetIsDropDownOpen(Control obj) => obj.GetValue(IsDropDownOpenProperty);
        public static void SetIsDropDownOpen(Control obj, bool value) => obj.SetValue(IsDropDownOpenProperty, value);
    }
}