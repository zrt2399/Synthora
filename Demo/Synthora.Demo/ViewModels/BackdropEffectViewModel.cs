using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using Material.Icons;
using Synthora.Demo.Models;

namespace Synthora.Demo.ViewModels
{
    public partial class BackdropEffectViewModel : TreeMenuDemoItem
    {
        public BackdropEffectViewModel()
        {
            Title = "BackdropEffect";
            IconKind = MaterialIconKind.Blur;
            Description = "Visual effects";
        }

        public string[] CacheModes { get; } = ["Default", "Retained", "Volatile"];

        [ObservableProperty]
        public partial string SelectedCacheModeName { get; set; } = "Default";

        public BackdropEffectCache? SelectedCacheMode => BackdropEffectCache.Parse(SelectedCacheModeName);

        partial void OnSelectedCacheModeNameChanged(string value) => OnPropertyChanged(nameof(SelectedCacheMode));
    }
}