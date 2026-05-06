using CommunityToolkit.Mvvm.ComponentModel;

namespace AppLongChemFarm.ViewModels
{
    [QueryProperty(nameof(File), "file")]
    [QueryProperty(nameof(DocumentTitle), "title")]
    public partial class PdfViewerViewModel : ObservableObject
    {
        [ObservableProperty] private string file = string.Empty;
        [ObservableProperty] private string documentTitle = string.Empty;
    }
}
