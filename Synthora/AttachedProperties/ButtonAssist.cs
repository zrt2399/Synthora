using Avalonia;
using Avalonia.Controls;

namespace Synthora.AttachedProperties
{
    public class ButtonAssist
    { 
        public static readonly AttachedProperty<bool> ShowShadowOnInteractionProperty =
            AvaloniaProperty.RegisterAttached<ButtonAssist, Control, bool>("ShowShadowOnInteraction", defaultValue: true);

        public static bool GetShowShadowOnInteraction(Control obj) => obj.GetValue(ShowShadowOnInteractionProperty);
        public static void SetShowShadowOnInteraction(Control obj, bool value) => obj.SetValue(ShowShadowOnInteractionProperty, value);
    }
}