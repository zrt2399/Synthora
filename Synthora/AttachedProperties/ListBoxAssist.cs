using System;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Synthora.AttachedProperties
{
    public class ListBoxAssist
    {
        private static readonly ConditionalWeakTable<object, WeakReference<ListBox>> CollectionToListBoxMap = [];

        static ListBoxAssist()
        {
            AutoScrollToEndProperty.Changed.AddClassHandler<ListBox, bool>((s, e) => OnAutoScrollToEndChanged(e));
        }

        public static readonly AttachedProperty<bool> AutoScrollToEndProperty =
            AvaloniaProperty.RegisterAttached<ListBoxAssist, ListBox, bool>("AutoScrollToEnd");

        public static readonly AttachedProperty<bool> IgnoreAutoScrollOnPointerOverProperty =
            AvaloniaProperty.RegisterAttached<ListBoxAssist, ListBox, bool>("IgnoreAutoScrollOnPointerOver");

        public static bool GetAutoScrollToEnd(ListBox obj) => obj.GetValue(AutoScrollToEndProperty);
        public static void SetAutoScrollToEnd(ListBox obj, bool value) => obj.SetValue(AutoScrollToEndProperty, value);

        public static bool GetIgnoreAutoScrollOnPointerOver(ListBox obj) => obj.GetValue(IgnoreAutoScrollOnPointerOverProperty);
        public static void SetIgnoreAutoScrollOnPointerOver(ListBox obj, bool value) => obj.SetValue(IgnoreAutoScrollOnPointerOverProperty, value);

        private static void CleanUp(INotifyCollectionChanged? notifyCollectionChanged)
        {
            if (notifyCollectionChanged != null)
            {
                notifyCollectionChanged.CollectionChanged -= ListBoxAssist_CollectionChanged;
                CollectionToListBoxMap.Remove(notifyCollectionChanged);
            }
        }

        private static void OnAutoScrollToEndChanged(AvaloniaPropertyChangedEventArgs<bool> e)
        {
            if (e.Sender is not ListBox listBox)
            {
                return;
            }

            listBox.PropertyChanged -= ListBox_PropertyChanged;
            if (e.NewValue.Value)
            {
                listBox.PropertyChanged += ListBox_PropertyChanged;
            }

            if (listBox.ItemsSource is INotifyCollectionChanged notifyCollectionChanged)
            {
                if (e.OldValue.Value)
                {
                    CleanUp(notifyCollectionChanged);
                }

                if (e.NewValue.Value)
                {
                    CollectionToListBoxMap.AddOrUpdate(notifyCollectionChanged, new WeakReference<ListBox>(listBox));
                    notifyCollectionChanged.CollectionChanged += ListBoxAssist_CollectionChanged;
                }
            }
        }

        private static void ListBox_PropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == ItemsControl.ItemsSourceProperty && sender is ListBox listBox)
            {
                CleanUp(e.OldValue as INotifyCollectionChanged);

                var args = new AvaloniaPropertyChangedEventArgs<bool>(listBox, AutoScrollToEndProperty, new Optional<bool>(true), new BindingValue<bool>(GetAutoScrollToEnd(listBox)), BindingPriority.LocalValue);
                OnAutoScrollToEndChanged(args);

                if (GetAutoScrollToEnd(listBox))
                {
                    ScrollToEnd(listBox);
                }
            }
        }

        private static void ListBoxAssist_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (sender != null && CollectionToListBoxMap.TryGetValue(sender, out var listBox) && e.Action == NotifyCollectionChangedAction.Add)
            {
                if (listBox.TryGetTarget(out var actualListBox))
                {
                    ScrollToEnd(actualListBox);
                }
                else
                {
                    CleanUp(sender as INotifyCollectionChanged);
                }
            }
        }

        private static void ScrollToEnd(ListBox listBox)
        {
            if (GetIgnoreAutoScrollOnPointerOver(listBox) && listBox.IsPointerOver)
            {
                return;
            }
            Dispatcher.UIThread.InvokeAsync(() =>
            {
                var scrollViewer = listBox.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault();
                scrollViewer?.ScrollToEnd();
            }, DispatcherPriority.Loaded);
        }
    }
}