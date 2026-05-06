using AppLongChemFarm.Models;

namespace AppLongChemFarm.Services
{
    internal static class TopicCatalog
    {
        public static IReadOnlyList<Topic> All { get; } = new List<Topic>
        {
            new(TopicId.GeneralRequirements,
                "Подозрительные предметы",
                "Действия при обнаружении посторонних предметов на территории предприятия",
                "🚨"),
        };
    }
}
