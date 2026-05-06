using AppLongChemFarm.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppLongChemFarm.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly IProgressService _progress;

        [ObservableProperty] private string statusMessage = string.Empty;

        public SettingsViewModel(IProgressService progress)
        {
            _progress = progress;
        }

        [RelayCommand]
        private async Task ResetProgressAsync()
        {
            var confirm = await Shell.Current.DisplayAlert(
                "Сброс прогресса",
                "Удалить все результаты тестов и лучший счёт игры?",
                "Сбросить", "Отмена");

            if (!confirm) return;

            await _progress.ResetAllAsync();
            StatusMessage = "Прогресс сброшен.";
        }
    }
}
