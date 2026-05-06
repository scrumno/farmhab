using System.Collections.ObjectModel;
using AppLongChemFarm.Models;
using AppLongChemFarm.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppLongChemFarm.ViewModels
{
    public partial class DocumentListViewModel : ObservableObject
    {
        private readonly IDocumentService _documents;

        public ObservableCollection<DocumentCategory> Categories { get; } = new();

        public DocumentListViewModel(IDocumentService documents)
        {
            _documents = documents;
        }

        [RelayCommand]
        private async Task AppearingAsync()
        {
            if (Categories.Count > 0) return;
            var list = await _documents.GetCategoriesAsync();
            foreach (var c in list)
                Categories.Add(c);
        }

        [RelayCommand]
        private static async Task OpenDocumentAsync(DocumentItem? doc)
        {
            if (doc is null) return;
            await Shell.Current.GoToAsync($"pdfviewer?file={Uri.EscapeDataString(doc.FileName)}&title={Uri.EscapeDataString(doc.Title)}");
        }
    }
}
