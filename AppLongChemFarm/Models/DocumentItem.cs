namespace AppLongChemFarm.Models
{
    public sealed class DocumentCategory
    {
        public string Id { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Icon { get; init; } = string.Empty;
        public List<DocumentItem> Documents { get; init; } = new();
    }

    public sealed class DocumentItem
    {
        public string Title { get; init; } = string.Empty;
        public string FileName { get; init; } = string.Empty;
    }
}
