namespace AppLongChemFarm.Models
{
    public enum TopicId
    {
        GeneralRequirements
    }

    public sealed record Topic(TopicId Id, string Title, string Description, string Icon);
}
