using AppLongChemFarm.Services;
using AppLongChemFarm.ViewModels;
using AppLongChemFarm.Views;
using Microsoft.Extensions.Logging;

namespace AppLongChemFarm
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

#if ANDROID
            // Разрешаем WebView читать локальные file:// файлы (нужно для PDF-просмотрщика)
            builder.ConfigureMauiHandlers(h =>
                h.AddHandler<Microsoft.Maui.Controls.WebView,
                             AppLongChemFarm.LocalFileWebViewHandler>());
#endif

            builder.Services.AddSingleton<IDocumentService, DocumentService>();
            builder.Services.AddSingleton<IQuizService, MockQuizService>();
            builder.Services.AddSingleton<IProgressService, PreferencesProgressService>();

            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddTransient<DocumentListViewModel>();
            builder.Services.AddTransient<PdfViewerViewModel>();
            builder.Services.AddTransient<QuizListViewModel>();
            builder.Services.AddTransient<QuizPageViewModel>();
            builder.Services.AddTransient<QuizResultViewModel>();
            builder.Services.AddTransient<GameViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<DocumentListPage>();
            builder.Services.AddTransient<PdfViewerPage>();
            builder.Services.AddTransient<QuizListPage>();
            builder.Services.AddTransient<QuizPage>();
            builder.Services.AddTransient<QuizResultPage>();
            builder.Services.AddTransient<GamePage>();
            builder.Services.AddTransient<SettingsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
