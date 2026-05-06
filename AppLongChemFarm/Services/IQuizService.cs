using AppLongChemFarm.Models;

namespace AppLongChemFarm.Services
{
    public interface IQuizService
    {
        Task<IReadOnlyList<Topic>> GetTopicsAsync();
        Task<Quiz?> GetQuizAsync(TopicId topic);
    }
}
