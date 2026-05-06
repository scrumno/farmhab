namespace AppLongChemFarm.Models
{
    public sealed class Quiz
    {
        public TopicId Topic { get; init; }
        public string Title { get; init; } = string.Empty;
        public List<QuizQuestion> Questions { get; init; } = new();
    }

    public sealed class QuizQuestion
    {
        public string Text { get; init; } = string.Empty;
        public List<string> Options { get; init; } = new();
        public int CorrectIndex { get; init; }
    }

    /// <summary>
    /// Сохранённый результат прохождения теста по теме.
    /// </summary>
    public sealed class QuizResult
    {
        public TopicId Topic { get; init; }
        public int CorrectCount { get; init; }
        public int TotalCount { get; init; }
        public DateTime CompletedAt { get; init; }

        public double Percent => TotalCount == 0 ? 0 : (double)CorrectCount / TotalCount;
    }
}
