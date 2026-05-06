using AppLongChemFarm.ViewModels;

namespace AppLongChemFarm.Views
{
    public partial class PdfViewerPage : ContentPage
    {
        private readonly PdfViewerViewModel _vm;

        // JS-файлы копируются один раз за запуск приложения
        private static bool _assetsReady;
        private static readonly SemaphoreSlim _lock = new(1, 1);

        public PdfViewerPage(PdfViewerViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
            _vm.PropertyChanged += OnVmPropertyChanged;
        }

        private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PdfViewerViewModel.File) && !string.IsNullOrEmpty(_vm.File))
                _ = LoadPdfAsync();
        }

        private async Task LoadPdfAsync()
        {
            try
            {
                var cacheDir = FileSystem.CacheDirectory;

                // 1. Копируем JS-файлы в кэш один раз (они не меняются)
                await EnsureAssetsAsync(cacheDir);

                // 2. Копируем текущий PDF в кэш
                var assetName    = Uri.UnescapeDataString(_vm.File);
                var pdfCachePath = Path.Combine(cacheDir, "pdf_current.pdf");
                using (var src = await FileSystem.OpenAppPackageFileAsync(assetName))
                using (var dst = File.Create(pdfCachePath))
                    await src.CopyToAsync(dst);

                // 3. Загружаем HTML (он уже в кэше) с параметром ?pdf=...
                var pdfUrl  = "file://" + pdfCachePath.Replace('\\', '/');
                var htmlUrl = "file://" + Path.Combine(cacheDir, "pdfviewer.html").Replace('\\', '/')
                              + "?pdf=" + Uri.EscapeDataString(pdfUrl);

                PdfWebView.Source = new UrlWebViewSource { Url = htmlUrl };
                PdfWebView.Navigated += OnNavigated;
            }
            catch (Exception ex)
            {
                Loader.IsRunning = false;
                Loader.IsVisible = false;
                await DisplayAlert("Ошибка", $"Не удалось открыть документ:\n{ex.Message}", "OK");
            }
        }

        private static async Task EnsureAssetsAsync(string cacheDir)
        {
            if (_assetsReady) return;
            await _lock.WaitAsync();
            try
            {
                if (_assetsReady) return;
                await CopyAssetAsync("pdfviewer.html",      cacheDir);
                await CopyAssetAsync("pdf.min.js",          cacheDir);
                await CopyAssetAsync("pdf.worker.min.js",   cacheDir);
                _assetsReady = true;
            }
            finally { _lock.Release(); }
        }

        private static async Task CopyAssetAsync(string name, string dir)
        {
            using var src = await FileSystem.OpenAppPackageFileAsync(name);
            using var dst = File.Create(Path.Combine(dir, name));
            await src.CopyToAsync(dst);
        }

        private void OnNavigated(object? sender, WebNavigatedEventArgs e)
        {
            Loader.IsRunning = false;
            Loader.IsVisible = false;
            PdfWebView.Navigated -= OnNavigated;
        }
    }
}
