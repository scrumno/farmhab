using Microsoft.Maui.Handlers;
using AWebView = global::Android.Webkit.WebView;

namespace AppLongChemFarm
{
    /// <summary>
    /// Расширенный обработчик WebView для Android:
    /// разрешает локальному HTML-файлу загружать другие file:// ресурсы
    /// (в частности, PDF из папки кэша приложения).
    /// </summary>
    public class LocalFileWebViewHandler : WebViewHandler
    {
        protected override AWebView CreatePlatformView()
        {
            var webView = base.CreatePlatformView();
            webView.Settings.AllowFileAccess = true;
            webView.Settings.AllowFileAccessFromFileURLs = true;
            webView.Settings.JavaScriptEnabled = true;

            // Включаем нативный pinch-to-zoom
            webView.Settings.BuiltInZoomControls = true;   // жест двумя пальцами
            webView.Settings.DisplayZoomControls = false;  // скрыть системные +/- кнопки overlay
            webView.Settings.UseWideViewPort = true;
            webView.Settings.LoadWithOverviewMode = true;

            return webView;
        }
    }
}
