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
            new(TopicId.OfficeWork,
                "Делопроизводство",
                "Инструкция по делопроизводству в ОАО «Дальхимфарм»",
                "📋"),
            new(TopicId.LaborProtectionPC,
                "Охрана труда при работе на ПК",
                "Инструкция по охране труда при работе на персональном компьютере",
                "💻"),
            new(TopicId.WorkshopVisiting,
                "Посещение цехов",
                "Порядок посещения цехов основного производства",
                "🏭"),
            new(TopicId.ElectricalSafety,
                "Электробезопасность",
                "Инструкция по электробезопасности для неэлектротехнического персонала I группы",
                "⚡"),
        };
    }
}
