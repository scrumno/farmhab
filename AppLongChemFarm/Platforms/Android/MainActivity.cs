using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;

namespace AppLongChemFarm
{
    [Activity(
        Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                               ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Светлый статус-бар: фон = #F7F7F7, тёмные иконки/текст.
            if (Window is not null)
            {
                Window.SetStatusBarColor(Android.Graphics.Color.ParseColor("#F7F7F7"));
                Window.SetNavigationBarColor(Android.Graphics.Color.ParseColor("#FFFFFF"));

                var controller = WindowCompat.GetInsetsController(Window, Window.DecorView);
                if (controller is not null)
                {
                    controller.AppearanceLightStatusBars = true;     // тёмные иконки
                    controller.AppearanceLightNavigationBars = true; // тёмные иконки в нав-баре
                }
            }
        }
    }
}
