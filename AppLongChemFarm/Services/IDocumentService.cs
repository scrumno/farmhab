using AppLongChemFarm.Models;

namespace AppLongChemFarm.Services
{
    public interface IDocumentService
    {
        Task<IReadOnlyList<DocumentCategory>> GetCategoriesAsync();
    }
}
