using System.Collections.ObjectModel;
using AppLongChemFarm.Models;
using AppLongChemFarm.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppLongChemFarm.ViewModels
{
    public partial class AnswerOption : ObservableObject
    {
        public int Index { get; }
        public string Text { get; }

        [ObservableProperty] private bool isSelected;

        public AnswerOption(int index, string text)
        {
            Index = index;
            Text = text;
        }
    }

    [QueryProperty(nameof(TopicValue), "topic")]
    public partial class QuizPageViewModel : ObservableObject
    {
        private readonly IQuizService _quizzes;
        private readonly IProgressService _progress;

        private Quiz? _quiz;
        private int _currentIndex;
        private int _correctCount;

        public ObservableCollection<AnswerOption> Options { get; } = new();

        // -1 = не задан; Shell присвоит реальное значение (≥ 0) и тем самым
        // гарантированно вызовет OnTopicValueChanged, даже если topic=0.
        [ObservableProperty] private int topicValue = -1;
        [ObservableProperty] private string title = string.Empty;
        [ObservableProperty] private string questionText = string.Empty;
        [ObservableProperty] private string progressText = string.Empty;
        [ObservableProperty] private double progressValue;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(NextCommand))]
        private AnswerOption? selectedOption;

        public QuizPageViewModel(IQuizService quizzes, IProgressService progress)
        {
            _quizzes = quizzes;
            _progress = progress;
        }

        partial void OnTopicValueChanged(int value)
        {
            _ = LoadAsync((TopicId)value);
        }

        private async Task LoadAsync(TopicId topic)
        {
            _quiz = await _quizzes.GetQuizAsync(topic);
            _currentIndex = 0;
            _correctCount = 0;
            if (_quiz is null) return;

            Title = _quiz.Title;
            ShowCurrentQuestion();
        }

        private void ShowCurrentQuestion()
        {
            if (_quiz is null) return;

            var q = _quiz.Questions[_currentIndex];
            QuestionText = q.Text;
            ProgressText = $"Вопрос {_currentIndex + 1} из {_quiz.Questions.Count}";
            ProgressValue = (double)(_currentIndex + 1) / _quiz.Questions.Count;

            Options.Clear();
            for (int i = 0; i < q.Options.Count; i++)
                Options.Add(new AnswerOption(i, q.Options[i]));

            SelectedOption = null;
        }

        [RelayCommand]
        private void Select(AnswerOption? option)
        {
            if (option is null) return;
            foreach (var o in Options)
                o.IsSelected = false;
            option.IsSelected = true;
            SelectedOption = option;
        }

        private bool CanGoNext() => SelectedOption is not null;

        [RelayCommand(CanExecute = nameof(CanGoNext))]
        private async Task NextAsync()
        {
            if (_quiz is null || SelectedOption is null) return;

            var current = _quiz.Questions[_currentIndex];
            if (SelectedOption.Index == current.CorrectIndex)
                _correctCount++;

            _currentIndex++;

            if (_currentIndex >= _quiz.Questions.Count)
            {
                var result = new QuizResult
                {
                    Topic = _quiz.Topic,
                    CorrectCount = _correctCount,
                    TotalCount = _quiz.Questions.Count,
                    CompletedAt = DateTime.UtcNow,
                };
                await _progress.SaveResultAsync(result);

                await Shell.Current.GoToAsync(
                    $"../result?topic={(int)_quiz.Topic}&correct={_correctCount}&total={_quiz.Questions.Count}");
                return;
            }

            ShowCurrentQuestion();
        }
    }
}
