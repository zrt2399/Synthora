using System;
using Avalonia;
using Avalonia.Controls;

namespace Synthora.AttachedProperties;

public class ItemsControlAssist
{
    public static readonly AttachedProperty<bool> UseBringIntoViewPaddingProperty =
        AvaloniaProperty.RegisterAttached<ItemsControlAssist, Control, bool>("UseBringIntoViewPadding");

    static ItemsControlAssist()
    {
        UseBringIntoViewPaddingProperty.Changed.AddClassHandler<Control, bool>(OnUseBringIntoViewPaddingChanged);
    }

    public static bool GetUseBringIntoViewPadding(Control obj) => obj.GetValue(UseBringIntoViewPaddingProperty);

    public static void SetUseBringIntoViewPadding(Control obj, bool value) => obj.SetValue(UseBringIntoViewPaddingProperty, value);

    private static void OnUseBringIntoViewPaddingChanged(Control control, AvaloniaPropertyChangedEventArgs<bool> e)
    {
        control.RemoveHandler(Control.RequestBringIntoViewEvent, HandleRequestBringIntoView);
        if (e.NewValue.Value)
        {
            control.AddHandler(Control.RequestBringIntoViewEvent, HandleRequestBringIntoView, handledEventsToo: true);
        }
    }

    private static void HandleRequestBringIntoView(object? sender, RequestBringIntoViewEventArgs e)
    {
        if (sender is Control control && control.Parent is ItemsControl itemsControl)
        {
            Thickness margin = itemsControl.Presenter?.Margin ?? default;
            //if (margin == default)
            //{
            //    margin = itemsControl.Padding;
            //}

            if (margin != default)
            {
                double left = Math.Max(0, margin.Left);
                double top = Math.Max(0, margin.Top);
                double right = Math.Max(0, margin.Right);
                double bottom = Math.Max(0, margin.Bottom);

                e.TargetRect = new Rect(
                    -left,
                    -top,
                    control.Bounds.Width + left + right,
                    control.Bounds.Height + top + bottom);
            }
        }
    }
}
