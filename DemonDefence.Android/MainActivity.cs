using System;
using System.IO;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Microsoft.Xna.Framework;

namespace DemonDefence
{
    [Activity(
        Label = "Demon Defence",
        MainLauncher = true,
        AlwaysRetainTaskState = true,
        LaunchMode = LaunchMode.SingleInstance,
        ScreenOrientation = ScreenOrientation.SensorLandscape,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.UiMode
    )]
    public class MainActivity : AndroidGameActivity
    {
        private static string s_lastCrash;

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Si el arranque anterior murio de golpe (excepcion en otro hilo, proceso matado...), el crash.txt
            // quedo escrito pero nunca se llego a ver: se muestra ahora, sin arrancar el juego, y se aparta
            // a crash_prev.txt para que el siguiente arranque sea normal.
            if (ShowPreviousCrash()) return;

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                SaveCrash(e.ExceptionObject?.ToString() ?? "UnhandledException");

            AndroidEnvironment.UnhandledExceptionRaiser += (_, e) =>
            {
                SaveCrash(e.Exception?.ToString() ?? "UnhandledExceptionRaiser");
                e.Handled = true;
                RunOnUiThread(() => ShowCrashScreen(s_lastCrash));
            };

            try
            {
                if (Build.VERSION.SdkInt >= BuildVersionCodes.P && Window != null)
                    Window.Attributes.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;

                var game = new Game1();
                var view = game.Services.GetService(typeof(View)) as View;
                if (view != null)
                    SetContentView(view);

                HideSystemUI();
                game.Run();
            }
            catch (Exception ex)
            {
                SaveCrash(ex.ToString());
                ShowCrashScreen(s_lastCrash);
            }
        }

        private string CrashDir => GetExternalFilesDir(null)?.AbsolutePath ?? FilesDir.AbsolutePath;

        private void SaveCrash(string text)
        {
            s_lastCrash = text;
            // Historial con mundo, oleada y estado grafico (crash_log.txt, junto a settings.json).
            DemonDefencePC.CrashLog.Write("EXCEPCION NO CONTROLADA (Android)", text);
            // Tambien a logcat: se ve con "adb logcat -s DemonDefence" aunque el proceso muera enseguida.
            try { Android.Util.Log.Error("DemonDefence", "CRASH: " + text); } catch { }
            try
            {
                File.WriteAllText(Path.Combine(CrashDir, "crash.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n" + text);
            }
            catch { }
        }

        private bool ShowPreviousCrash()
        {
            try
            {
                string p = Path.Combine(CrashDir, "crash.txt");
                if (!File.Exists(p)) return false;
                string text = File.ReadAllText(p);
                File.Copy(p, Path.Combine(CrashDir, "crash_prev.txt"), true);
                File.Delete(p);
                Android.Util.Log.Error("DemonDefence", "CRASH DEL ARRANQUE ANTERIOR: " + text);
                ShowCrashScreen("(arranque anterior; vuelve a abrir la app para jugar)\n\n" + text);
                return true;
            }
            catch { return false; }
        }

        private void ShowCrashScreen(string text)
        {
            try
            {
                var scroll = new ScrollView(this);
                var tv = new TextView(this)
                {
                    Text = "CRASH:\n\n" + (text ?? "(sin detalle)"),
                    TextSize = 12f
                };
                tv.SetPadding(24, 24, 24, 24);
                scroll.AddView(tv);
                SetContentView(scroll);
            }
            catch { }
        }

        public override void OnWindowFocusChanged(bool hasFocus)
        {
            base.OnWindowFocusChanged(hasFocus);
            if (hasFocus)
                HideSystemUI();
        }

        private void HideSystemUI()
        {
            if (Window == null) return;
            if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
            {
                Window.SetDecorFitsSystemWindows(false);
                var controller = Window.InsetsController;
                if (controller != null)
                {
                    controller.Hide(WindowInsets.Type.StatusBars() | WindowInsets.Type.NavigationBars());
                    controller.SystemBarsBehavior = (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
                }
            }
            else
            {
#pragma warning disable CA1422
                Window.DecorView.SystemUiVisibility = (StatusBarVisibility)(
                    SystemUiFlags.ImmersiveSticky |
                    SystemUiFlags.LayoutStable |
                    SystemUiFlags.LayoutHideNavigation |
                    SystemUiFlags.LayoutFullscreen |
                    SystemUiFlags.HideNavigation |
                    SystemUiFlags.Fullscreen);
#pragma warning restore CA1422
            }
        }
    }
}