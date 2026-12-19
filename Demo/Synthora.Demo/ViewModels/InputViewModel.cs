using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;
using Avalonia.Media.Fonts;
using CommunityToolkit.Mvvm.ComponentModel;
using Material.Icons;
using Synthora.Demo.Models;

namespace Synthora.Demo.ViewModels
{
    public partial class InputViewModel : TreeMenuDemoItem
    {
        private int _customRoleIndex = 1;

        [ObservableProperty]
        public partial ObservableCollection<string> AutoCompleteSuggestions { get; set; } =
        [
            "Avalonia",
            "AutoCompleteBox",
            "ButtonSpinner",
            "ComboBox",
            "Compiled Binding",
            "Control Theme",
            "DataGrid",
            "Density Style",
            "Fluent Theme",
            "Input Control",
            "Material Icons",
            "NumericUpDown",
            "SelectableTextBlock",
            "Synthora",
            "TextBox",
            "Theme Variant"
        ];

        [ObservableProperty]
        public partial IFontCollection SystemFonts { get; set; } = FontManager.Current.SystemFonts;

        [ObservableProperty]
        public partial string AutoCompleteText { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Greeting { get; set; } = "Welcome to Avalonia!";

        [ObservableProperty]
        public partial ThemeMode SelectedEnumDescriptionMode { get; set; }

        [ObservableProperty]
        public partial double Value { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<MultiComboBoxRole> MultiComboBoxRoles { get; set; } = [];

        [ObservableProperty]
        public partial ObservableCollection<MultiComboBoxRole> SelectedMultiComboBoxRoles { get; set; } = [];

        public InputViewModel()
        {
            IconKind = MaterialIconKind.FormTextbox;
            Description = "AutoCompleteBox, TextBox, ButtonSpinner, NumericUpDown, ComboBox, MultiComboBox";
            ResetMultiComboBoxRoles();
        }

        public void AddMultiComboBoxRole()
        {
            MultiComboBoxRoles.Add(new MultiComboBoxRole($"Custom role {_customRoleIndex++}"));
        }

        public void RemoveSelectedMultiComboBoxRoles()
        {
            SelectedMultiComboBoxRoles.Clear();
        }

        public void SelectDefaultMultiComboBoxRoles()
        {
            SelectedMultiComboBoxRoles.Clear();
            foreach (var role in MultiComboBoxRoles.Where(x => x.Name is "Designer" or "Reviewer"))
            {
                SelectedMultiComboBoxRoles.Add(role);
            }
        }

        public void RemoveMultiComboBoxRolesLastItem()
        {
            if (MultiComboBoxRoles.Count > 0)
            {
                MultiComboBoxRoles.RemoveAt(MultiComboBoxRoles.Count - 1);
            }
        }

        public void ResetMultiComboBoxRoles()
        {
            MultiComboBoxRoles =
            [
                new("Designer"),
                new("Analyst"),
                new("ScrumMaster"),
                new("Developer"),
                new("Reviewer"),
                new("Architect"),
                new("DevOps"),
                new("Intern"),
                new("Tester"),
                new("Lead"),
                new("Publisher"),
                new("Support"),
                new("Manager")
            ];

            SelectedMultiComboBoxRoles = [MultiComboBoxRoles[0], MultiComboBoxRoles[2]];
        }
    }

    public class MultiComboBoxRole(string name)
    {
        public string Name { get; } = name;
    }
}