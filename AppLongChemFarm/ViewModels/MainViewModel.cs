using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppLongChemFarm.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private const string SiteUrl = "https://dalkhimpharm.ru";

        [ObservableProperty]
        private string companyName = "АО «Дальхимфарм»";

        [ObservableProperty]
        private string tagline = "Базовая подготовка и онбординг сотрудника";

        [RelayCommand]
        private async Task OpenSiteAsync()
        {
            try
            {
                await Launcher.Default.OpenAsync(new Uri(SiteUrl));
            }
            catch
            {
                // TODO: показать всплывающее уведомление, если браузер недоступен.
            }
        }

        [RelayCommand]
        private static async Task OpenGameAsync()
        {
            await Shell.Current.GoToAsync("//gamemenu");
        }
    }
}
