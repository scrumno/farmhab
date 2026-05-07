namespace AppLongChemFarm.Models
{
    public enum TopicId
    {
        GeneralRequirements,
        OfficeWork,
        LaborProtectionPC,
        WorkshopVisiting,
        ElectricalSafety
    }

    public sealed record Topic(TopicId Id, string Title, string Description, string Icon);
}
