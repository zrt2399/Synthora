using Avalonia.Controls;
using Avalonia.Controls.Selection;
using Avalonia.Interactivity;
using Synthora.Controls;

namespace Synthora.Demo.Views
{
    public partial class InputView : UserControl
    {
        private int _directMultiComboBoxItemIndex = 1;

        public InputView()
        {
            InitializeComponent();
            SelectDefaultMultiComboBoxRoles();
        }

        private void AddDirectMultiComboBoxItem(object? sender, RoutedEventArgs e)
        {
            var item = new MultiComboBoxItem
            {
                Content = $"Custom module {_directMultiComboBoxItemIndex++}"
            };

            DirectMultiComboBox.Items.Add(item);
        }

        private void SelectDefaultMultiComboBoxRoles()
        {
            var selection = DirectMultiComboBox.Selection;
            using (selection.BatchUpdate())
            {
                selection.Clear();
                for (var i = 0; i < DirectMultiComboBox.ItemCount; i++)
                {
                    var item = DirectMultiComboBox.Items[i];
                    if (item == DirectCalendarItem || item == DirectDialogHostItem)
                    {
                        selection.Select(i);
                    }
                }
            }
        }

        private void SelectDefaultMultiComboBoxRoles(object? sender, RoutedEventArgs e)
        {
            SelectDefaultMultiComboBoxRoles();
        }

        private void RemoveDirectMultiComboBoxSelectedItems(object? sender, RoutedEventArgs e)
        {
            DirectMultiComboBox.UnselectAll();
        }

        private void RemoveDirectMultiComboBoxLastItem(object? sender, RoutedEventArgs e)
        {
            if (DirectMultiComboBox.Items.Count > 0)
            {
                DirectMultiComboBox.Items.RemoveAt(DirectMultiComboBox.Items.Count - 1);
            }
        }
    }
}