using AppLongChemFarm.Models;

namespace AppLongChemFarm.Services
{
    public interface IProgressService
    {
        Task<QuizResult?> GetResultAsync(TopicId topic);
        Task SaveResultAsync(QuizResult result);
        Task<int> GetGameBestScoreAsync();
        Task SaveGameBestScoreAsync(int score);
        Task ResetAllAsync();
    }
}
