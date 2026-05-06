using System.Text.Json;
using AppLongChemFarm.Models;

namespace AppLongChemFarm.Services
{
    /// <summary>
    /// Сохранение прогресса в Microsoft.Maui.Storage.Preferences
    /// (на Android — это SharedPreferences, на iOS — NSUserDefaults).
    /// </summary>
    public sealed class PreferencesProgressService : IProgressService
    {
        private const string GameBestKey = "game.best";
        private const string QuizKeyPrefix = "quiz.result.";

        public Task<QuizResult?> GetResultAsync(TopicId topic)
        {
            var raw = Preferences.Default.Get(QuizKeyPrefix + topic, string.Empty);
            if (string.IsNullOrEmpty(raw))
                return Task.FromResult<QuizResult?>(null);

            try
            {
                var result = JsonSerializer.Deserialize<QuizResult>(raw);
                return Task.FromResult(result);
            }
            catch
            {
                return Task.FromResult<QuizResult?>(null);
            }
        }

        public Task SaveResultAsync(QuizResult result)
        {
            var json = JsonSerializer.Serialize(result);
            Preferences.Default.Set(QuizKeyPrefix + result.Topic, json);
            return Task.CompletedTask;
        }

        public Task<int> GetGameBestScoreAsync()
            => Task.FromResult(Preferences.Default.Get(GameBestKey, 0));

        public Task SaveGameBestScoreAsync(int score)
        {
            var current = Preferences.Default.Get(GameBestKey, 0);
            if (score > current)
                Preferences.Default.Set(GameBestKey, score);
            return Task.CompletedTask;
        }

        public Task ResetAllAsync()
        {
            Preferences.Default.Clear();
            return Task.CompletedTask;
        }
    }
}
