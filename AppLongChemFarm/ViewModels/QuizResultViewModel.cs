using AppLongChemFarm.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppLongChemFarm.ViewModels
{
    [QueryProperty(nameof(TopicValue), "topic")]
    [QueryProperty(nameof(Correct), "correct")]
    [QueryProperty(nameof(Total), "total")]
    public partial class QuizResultViewModel : ObservableObject
    {
        [ObservableProperty] private int topicValue;
        [ObservableProperty] private int correct;
        [ObservableProperty] private int total;

        public string ScoreText => $"{Correct} / {Total}";

        public string Verdict
        {
            get
            {
                if (Total == 0) return string.Empty;
                var p = (double)Correct / Total;
                if (p >= 0.9) return "Отлично! Вы готовы к работе.";
                if (p >= 0.6) return "Неплохо, но есть что повторить.";
                return "Стоит ещё раз перечитать материал.";
            }
        }

        partial void OnCorrectChanged(int value)
        {
            OnPropertyChanged(nameof(ScoreText));
            OnPropertyChanged(nameof(Verdict));
        }

        partial void OnTotalChanged(int value)
        {
            OnPropertyChanged(nameof(ScoreText));
            OnPropertyChanged(nameof(Verdict));
        }

        [RelayCommand]
        private async Task RetryAsync()
        {
            await Shell.Current.GoToAsync($"../quiz?topic={TopicValue}");
        }

        [RelayCommand]
        private static async Task BackToListAsync()
        {
            await Shell.Current.GoToAsync("//quizzes");
        }
    }
}
