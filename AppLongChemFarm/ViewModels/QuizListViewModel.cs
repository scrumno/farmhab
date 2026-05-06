using System.Collections.ObjectModel;
using AppLongChemFarm.Models;
using AppLongChemFarm.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppLongChemFarm.ViewModels
{
    public partial class QuizTopicItem : ObservableObject
    {
        public Topic Topic { get; }

        [ObservableProperty] private string progressText = "Не пройдено";
        [ObservableProperty] private bool isCompleted;

        public QuizTopicItem(Topic topic) => Topic = topic;
    }

    public partial class QuizListViewModel : ObservableObject
    {
        private readonly IQuizService _quizzes;
        private readonly IProgressService _progress;

        public ObservableCollection<QuizTopicItem> Items { get; } = new();

        public QuizListViewModel(IQuizService quizzes, IProgressService progress)
        {
            _quizzes = quizzes;
            _progress = progress;
        }

        [RelayCommand]
        private async Task AppearingAsync()
        {
            Items.Clear();
            var topics = await _quizzes.GetTopicsAsync();

            foreach (var t in topics)
            {
                var item = new QuizTopicItem(t);
                var quiz = await _quizzes.GetQuizAsync(t.Id);
                var result = await _progress.GetResultAsync(t.Id);

                if (quiz is not null && result is not null)
                {
                    item.ProgressText = $"Пройдено {result.CorrectCount}/{result.TotalCount}";
                    item.IsCompleted = result.CorrectCount == result.TotalCount;
                }
                else if (quiz is not null)
                {
                    item.ProgressText = $"0/{quiz.Questions.Count}";
                }

                Items.Add(item);
            }
        }

        [RelayCommand]
        private static async Task OpenAsync(QuizTopicItem? item)
        {
            if (item is null) return;
            await Shell.Current.GoToAsync($"quiz?topic={(int)item.Topic.Id}");
        }
    }
}
