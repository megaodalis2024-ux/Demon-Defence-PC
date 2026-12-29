// Boton y panel de "Actualizaciones" del menu principal, con el mismo arte de grimorio que las Opciones Graficas.
//
//  - Boton circular justo debajo del engranaje (solo en el menu principal; nunca en la partida) con una insignia
//    naranja que late cuando UpdateChecker.HasUpdate. La version instalada se ve en la esquina inferior derecha.
//  - Panel: pagina izquierda = version instalada, ultima en GitHub y estado; pagina derecha = notas del parche
//    (ajustadas y recortadas a la pagina) y "Actualizar ahora". Abajo "Comprobar ahora" y "Cerrar".
//  - Al actualizar, el boton se convierte en una barra de progreso (AppUpdater) y "Comprobar ahora" en "Cancelar". Se
//    puede cerrar el panel o jugar mientras descarga: bajo el boton redondo queda una barra pequena. Con el panel
//    abierto, al terminar se instala solo.
//  - Si hay version nueva, el panel se abre una vez por sesion al llegar al menu principal.
//    Esc o clic fuera del libro cierran. Mientras esta abierto se queda con todos los clics.
//  - Los textos se recalculan solo cuando cambia el resultado o el tamano: dibujar no asigna memoria.
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DemonDefencePC
{
    public static partial class OptionsMenu
    {
        private const string UpdTitle = "Actualizaciones";
#if ANDROID
        private const string UpdHint = "Se descarga dentro del juego. Android te pedirá permiso para instalar. Tu partida se conserva.";
#else
        private const string UpdHint = "Esc: cerrar   ·   Se descarga dentro del juego y se reinicia solo. Tu partida se conserva.";
#endif
        private static readonly string VersionLabel = "v" + UpdateChecker.CurrentVersion;

        private static bool s_updOpen, s_hoverUpd;
        private static bool s_updOffered;                 // el panel ya se abrio solo en esta sesion
        private static AppUpdater.Stage s_updLastStage;
        private static float s_updReadyAt = -1f;          // cuando termino la descarga (para que se vea el 100 %)
        private static float s_updBar;                    // relleno suavizado
        private static string s_updBarText = "", s_updProgText = "", s_updProgKey = "";
        private static double s_updProgNext;
        private static int s_updHoverBtn = -1;            // 0 comprobar, 1 cerrar, 2 descargar
        private static float s_updHover, s_updLast;
        private static GdiFont s_fNotes, s_fVersion;
        private static float s_updFontK = -1f;
        private static int s_versionPx;

        // Textos ya preparados para el estado actual (se rehacen solo si cambia el resultado o la escala).
        private static string s_updKey = "";
        private static string s_updLatestText = "", s_updCheckText = "";
        private static readonly List<string> s_updStatusLines = new List<string>();
        private static readonly List<string> s_updNoteLines = new List<string>();
        private static Color s_updStatusColor;

        private static readonly Color InkOk = new Color(28, 84, 30);

        /// <summary>True mientras el panel de Actualizaciones esta abierto.</summary>
        public static bool UpdatesOpen => s_updOpen;

        public static void OpenUpdates()
        {
            s_updOpen = true;
            s_updHoverBtn = -1;
        }

        public static void CloseUpdates() => s_updOpen = false;

        // ================================================================== entrada

        /// <summary>Teclado con el panel abierto: Esc cierra, el resto se ignora (F2 incluido).</summary>
        private static bool UpdHandleKey(Keys k)
        {
            if (!s_updOpen) return false;
            if (k == Keys.Escape) { CloseUpdates(); s_escLatch = true; }
            return true;
        }

        /// <summary>Una vez por frame, este abierto o no: ofrece la version nueva y sigue la descarga.</summary>
        private static void UpdTick(OptionsContext ctx)
        {
            float now = (float)s_clock.Elapsed.TotalSeconds;
            if (!s_updOffered && ctx == OptionsContext.MainMenu && !IsOpen && UpdateChecker.HasUpdate && ArtReady())
            {
                s_updOffered = true;
                OpenUpdates();
            }
            AppUpdater.Stage st = AppUpdater.State;
            if (st != s_updLastStage)
            {
                s_updLastStage = st;
                if (st == AppUpdater.Stage.Ready)
                {
                    s_updReadyAt = now;
                    if (ctx == OptionsContext.MainMenu && !IsOpen) OpenUpdates(); // se pidio actualizar: se ve el 100 % y sigue
                    else if (!s_updOpen) PcToast.Show("La actualización está lista: instálala desde el menú principal");
                }
                else if (st == AppUpdater.Stage.Error && !s_updOpen) PcToast.Show(AppUpdater.Error);
            }
            // Solo se instala sin pulsar nada si se esta mirando el panel: nunca en mitad de una partida.
            if (st == AppUpdater.Stage.Ready && s_updReadyAt >= 0f && now - s_updReadyAt > 1.2f)
            {
                s_updReadyAt = -1f;
                if (s_updOpen && ctx == OptionsContext.MainMenu) UpdInstall();
            }
        }

        private static void UpdInstall()
        {
#if ANDROID
            AppUpdater.Install(); // el instalador del sistema se pone delante; si se cancela, queda "Instalar ahora"
#else
            if (AppUpdater.Install()) s_game.Exit();
#endif
        }

        private static void UpdMainButton()
        {
            switch (AppUpdater.State)
            {
                case AppUpdater.Stage.Ready: UpdInstall(); break;
                case AppUpdater.Stage.Idle:
                case AppUpdater.Stage.Error:
                    if (AppUpdater.Start()) break;
                    // La Release no trae paquete para esta plataforma: se ensena la pagina, nunca el de la otra.
                    PcToast.Show(UpdateChecker.OpenReleasePage() ? "Abriendo la página del juego..." : "No se pudo abrir el navegador");
                    break;
            }
        }

        private static void UpdUpdateMouse(OptionsContext ctx, Point mp, bool clicked)
        {
            if (ctx != OptionsContext.MainMenu) { CloseUpdates(); return; } // se cambio de pantalla
            Layout L = GetLayout();
            s_updHoverBtn = -1;
            if (L.ButtonRect(0).Contains(mp)) s_updHoverBtn = 0;
            else if (L.ButtonRect(1).Contains(mp)) s_updHoverBtn = 1;
            else if (ShowsMainButton && DownloadRect(L).Contains(mp)) s_updHoverBtn = 2;
            if (!clicked) return;
            switch (s_updHoverBtn)
            {
                case 0:
                    if (AppUpdater.Busy) { PlayClick?.Invoke(); AppUpdater.Cancel(); }
                    else if (!UpdateChecker.IsChecking) { PlayClick?.Invoke(); _ = UpdateChecker.CheckNowAsync(); }
                    break;
                case 1:
                    PlayClick?.Invoke();
                    CloseUpdates();
                    break;
                case 2:
                    PlayClick?.Invoke();
                    UpdMainButton();
                    break;
                default:
                    // Clic fuera del libro = cerrar, pero solo dentro del juego (no en la barra de titulo ni en otra ventana).
                    if (!L.Book.Contains(mp) && DisplayManager.Destination.Contains(mp)) CloseUpdates();
                    break;
            }
        }

        // ================================================================== geometria

        /// <summary>Boton redondo justo debajo del engranaje del menu principal (mismo tamano: 46 logicos).</summary>
        private static void UpdButtonGeometry(out Vector2 center, out Vector2 radius)
        {
            Rectangle g = DisplayManager.GameRect;
            float sx = g.Width / 800f, sy = g.Height / 480f;
            center = new Vector2(g.X + 768f * sx, g.Y + 84f * sy);
            radius = new Vector2(23f * sx, 23f * sy);
        }

        private static bool InUpdButton(Point p)
        {
            UpdButtonGeometry(out Vector2 c, out Vector2 r);
            float nx = (p.X - c.X) / r.X, ny = (p.Y - c.Y) / r.Y;
            return nx * nx + ny * ny <= 1f;
        }

        private static Rectangle DownloadRect(Layout L) => L.R(562f, 462f, 316f, 54f);

        private static bool ShowsMainButton => !AppUpdater.Busy && (UpdateChecker.HasUpdate || AppUpdater.State == AppUpdater.Stage.Ready);

        // ================================================================== recursos

        private static void EnsureUpdResources(GraphicsDevice gd, float k)
        {
            if (s_fNotes == null || Math.Abs(s_updFontK - k) > 0.01f)
            {
                s_fNotes?.Dispose();
                s_fNotes = GdiFont.Create(gd, "Georgia", (int)Math.Round(18f * k), false);
                s_updFontK = k;
                s_updKey = ""; // el ajuste de lineas depende del tamano
            }
            int px = Math.Max(10, (int)Math.Round(12f * DisplayManager.GameRect.Height / 480f));
            if (s_fVersion == null || px != s_versionPx)
            {
                s_fVersion?.Dispose();
                s_fVersion = GdiFont.Create(gd, "Georgia", px, true);
                s_versionPx = px;
            }
        }

        // ================================================================== boton del menu principal

        private static void DrawUpdButton(SpriteBatch sb, float time)
        {
            EnsureUpdResources(sb.GraphicsDevice, ComputeK(DisplayManager.Destination));
            float dt = Math.Min(0.1f, Math.Max(0f, time - s_updLast));
            s_updLast = time;
            s_updHover += ((s_hoverUpd ? 1f : 0f) - s_updHover) * (1f - (float)Math.Exp(-dt / 0.06f));
            bool has = UpdateChecker.HasUpdate;

            UpdButtonGeometry(out Vector2 c, out Vector2 r);
            float grow = 1f + 0.08f * s_updHover;
            Vector2 btnScale = new Vector2(2f * r.X * grow / s_art.GearButton.Width, 2f * r.Y * grow / s_art.GearButton.Height);
            Vector2 half = new Vector2(s_art.GearButton.Width / 2f, s_art.GearButton.Height / 2f);
            Vector2 badgeC = c + new Vector2(r.X * 0.72f, -r.Y * 0.72f) * grow;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(time * 4.2f);

            sb.Begin(SpriteSortMode.Deferred, Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            if (s_updHover > 0.01f)
            {
                Vector2 gs = btnScale * (s_art.GearButton.Width / (float)s_art.Glow.Width) * 1.9f;
                sb.Draw(s_art.Glow, c, null, new Color(1f, 0.55f, 0.15f) * (0.55f * s_updHover), 0f,
                    new Vector2(s_art.Glow.Width / 2f), gs, SpriteEffects.None, 0f);
            }
            if (has) // halo de la insignia, late suave
                sb.Draw(s_art.Glow, badgeC, null, new Color(1f, 0.35f, 0.05f) * (0.45f + 0.45f * pulse), 0f,
                    new Vector2(s_art.Glow.Width / 2f), r.X * 1.5f / s_art.Glow.Width * 2f, SpriteEffects.None, 0f);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_art.GearButton, c, null, Color.White, 0f, half, btnScale, SpriteEffects.None, 0f);
            Color iconC = Color.Lerp(new Color(235, 225, 205), Color.White, s_updHover);
            // La flecha baja un poco con el raton encima.
            Vector2 iconPos = c + new Vector2(0f, r.Y * 0.06f * s_updHover);
            sb.Draw(s_art.UpdateIcon, iconPos, null, iconC, 0f, half, btnScale * 0.62f, SpriteEffects.None, 0f);
            if (has)
            {
                float bs = r.X * (0.62f + 0.06f * pulse) / s_art.Badge.Width;
                sb.Draw(s_art.Badge, badgeC, null, Color.White, 0f, new Vector2(s_art.Badge.Width / 2f), bs, SpriteEffects.None, 0f);
            }

            // Version instalada, discreta, en la esquina inferior derecha.
            Rectangle gr = DisplayManager.GameRect;
            float vw = s_fVersion.Measure(VersionLabel);
            float m = s_fVersion.LineHeight * 0.5f;
            s_fVersion.DrawOutlined(sb, VersionLabel, new Vector2(gr.Right - vw - m * 1.4f, gr.Bottom - s_fVersion.LineHeight - m),
                new Color(235, 225, 205) * 0.75f, new Color(10, 6, 20) * 0.75f, Math.Max(1f, s_fVersion.LineHeight / 12f));

            if (AppUpdater.Busy) // descarga en marcha con el panel cerrado: barra pequena bajo el boton
            {
                RefreshUpdProgress(time);
                int bh = Math.Max(4, (int)(r.Y * 0.22f));
                var mini = new Rectangle((int)(c.X - r.X), (int)(c.Y + r.Y * 1.12f), (int)(2f * r.X), bh);
                DrawBarFill(sb, mini, Math.Max(1, bh / 5), time);
            }

            if (s_updHover > 0.05f)
            {
                string tip = AppUpdater.Busy ? s_updBarText : AppUpdater.State == AppUpdater.Stage.Ready ? "Actualización lista para instalar"
                    : has ? "¡Actualización disponible!" : "Actualizaciones";
                float w = s_fTip.Measure(tip), h = s_fTip.LineHeight;
                float pad = h * 0.45f;
                Rectangle dest = DisplayManager.Destination;
                float x = Math.Min(c.X - w / 2f, dest.Right - w - pad * 2f);
                float y = c.Y + r.Y * grow + pad * 0.8f;
                var box = new Rectangle((int)(x - pad), (int)(y - pad * 0.5f), (int)(w + pad * 2f), (int)(h + pad));
                float a = Clamp01((s_updHover - 0.05f) / 0.6f);
                sb.Draw(s_art.Glow, box, new Rectangle(64, 64, 1, 1), new Color(8, 12, 26) * (0.85f * a));
                int line = Math.Max(1, box.Height / 14);
                sb.Draw(s_art.Glow, new Rectangle(box.X, box.Bottom - line, box.Width, line), new Rectangle(64, 64, 1, 1), new Color(255, 170, 60) * (0.9f * a));
                s_fTip.Draw(sb, tip, new Vector2(x + pad, y), new Color(255, 236, 200) * a);
            }
            sb.End();
        }

        // ================================================================== progreso

        private static string Mb(long bytes) => (bytes / 1048576.0).ToString("0", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>Textos de la barra (4 veces por segundo como mucho) y relleno suavizado.</summary>
        private static void RefreshUpdProgress(float time)
        {
            AppUpdater.Stage st = AppUpdater.State;
            float target = AppUpdater.Fraction;
            s_updBar = target < s_updBar - 0.02f ? target : s_updBar + (target - s_updBar) * 0.2f; // al cambiar de fase vuelve a empezar
            string key = st + "|" + AppUpdater.Version;
            if (key == s_updProgKey && time < s_updProgNext) return;
            s_updProgKey = key;
            s_updProgNext = time + 0.25f;
            int pct = (int)(target * 100f);
            long done = AppUpdater.Done, total = AppUpdater.Total, bps = AppUpdater.BytesPerSecond;
            switch (st)
            {
                case AppUpdater.Stage.Downloading:
                    s_updBarText = total > 0 ? pct + " %  ·  " + Mb(done) + " / " + Mb(total) + " MB" : Mb(done) + " MB";
                    s_updProgText = "Descargando la v" + AppUpdater.Version + "...";
                    if (bps > 0)
                    {
                        s_updProgText += "\n" + (bps / 1048576.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " MB/s";
                        long left = total > done ? (total - done) / bps : 0;
                        if (left >= 90) s_updProgText += "  ·  quedan " + (left + 30) / 60 + " min";
                        else if (left > 0) s_updProgText += "  ·  quedan " + left + " s";
                    }
                    else s_updProgText += "\nConectando...";
                    break;
                case AppUpdater.Stage.Verifying:
                    s_updBarText = "Comprobando  ·  " + pct + " %";
                    s_updProgText = "Comprobando que la descarga está completa...";
                    break;
                case AppUpdater.Stage.Preparing:
                    s_updBarText = "Preparando  ·  " + pct + " %";
                    s_updProgText = "Preparando los archivos nuevos...";
                    break;
                default:
                    s_updBarText = "100 %";
                    s_updProgText = "";
                    break;
            }
        }

        /// <summary>Barra maciza: marco oscuro, fondo y relleno naranja con un brillo que la recorre. Dentro de un Begin AlphaBlend.</summary>
        private static void DrawBarFill(SpriteBatch sb, Rectangle r, int border, float time)
        {
            var solid = new Rectangle(64, 64, 1, 1);
            sb.Draw(s_art.Glow, r, solid, new Color(34, 16, 6));
            var inner = new Rectangle(r.X + border, r.Y + border, Math.Max(1, r.Width - 2 * border), Math.Max(1, r.Height - 2 * border));
            sb.Draw(s_art.Glow, inner, solid, new Color(92, 58, 34));
            int w = (int)(inner.Width * Clamp01(s_updBar));
            if (w <= 0) return;
            int half = Math.Max(1, inner.Height / 2);
            sb.Draw(s_art.Glow, new Rectangle(inner.X, inner.Y, w, inner.Height), solid, new Color(226, 104, 18));
            sb.Draw(s_art.Glow, new Rectangle(inner.X, inner.Y, w, half), solid, new Color(255, 160, 48));
            // Brillo suave: franjas finas, mas intensas en el centro.
            const int Strips = 12;
            int stripW = Math.Max(1, inner.Height / 5);
            float sx = inner.X + (time * 0.4f % 1f) * (w + Strips * stripW) - Strips * stripW;
            for (int i = 0; i < Strips; i++)
            {
                int x0 = Math.Max(inner.X, (int)sx + i * stripW), x1 = Math.Min(inner.X + w, (int)sx + (i + 1) * stripW);
                if (x1 <= x0) continue;
                float a = (float)Math.Sin((i + 0.5f) / Strips * Math.PI);
                sb.Draw(s_art.Glow, new Rectangle(x0, inner.Y, x1 - x0, inner.Height), solid, new Color(255, 236, 170) * (0.32f * a * a));
            }
        }

        // ================================================================== panel

        private static void RefreshUpdTexts(UpdateChecker.Result r, bool checking)
        {
            AppUpdater.Stage up = AppUpdater.State;
            string key = r.Serial + "|" + r.State + "|" + checking + "|" + s_updFontK + "|" + up + "|" + (AppUpdater.Busy ? s_updProgText : "");
            if (key == s_updKey) return;
            s_updKey = key;
            float k = s_updFontK;

            s_updCheckText = AppUpdater.Busy ? "Cancelar" : checking ? "Comprobando..." : "Comprobar ahora";
            bool known = r.LatestVersion.Length > 0 && r.State != UpdateChecker.CheckState.Offline;
            s_updLatestText = known ? "v" + r.LatestVersion : checking ? "Comprobando..." : "Desconocida";

            string status;
            switch (r.State)
            {
                case UpdateChecker.CheckState.Checking:
                    status = "Comprobando actualizaciones..."; s_updStatusColor = InkC; break;
                case UpdateChecker.CheckState.UpdateAvailable:
                    status = "¡Nueva versión v" + r.LatestVersion + " disponible!"; s_updStatusColor = InkSel; break;
                case UpdateChecker.CheckState.UpToDate:
                    status = "Tienes la última versión instalada."; s_updStatusColor = InkOk; break;
                default:
                    status = "No se pudieron comprobar actualizaciones."; s_updStatusColor = InkC; break;
            }
            if (AppUpdater.Busy) { status = s_updProgText; s_updStatusColor = InkC; }
#if ANDROID
            else if (up == AppUpdater.Stage.Ready) { status = "¡Descarga completa! Confirma la instalación en Android."; s_updStatusColor = InkOk; }
#else
            else if (up == AppUpdater.Stage.Ready) { status = "¡Descarga completa! El juego se reiniciará."; s_updStatusColor = InkOk; }
#endif
            else if (up == AppUpdater.Stage.Error) { status = AppUpdater.Error; s_updStatusColor = InkSel; }
            WrapText(s_fValue, status, 380f * k, s_updStatusLines, 3);

            string notes;
            if (r.State == UpdateChecker.CheckState.Offline)
                notes = "Revisa tu conexión a internet y pulsa \"Comprobar ahora\". También puede que aún no se haya publicado ningún lanzamiento.";
            else if (r.State == UpdateChecker.CheckState.Checking && r.LatestVersion.Length == 0)
                notes = "Consultando el repositorio del juego en GitHub...";
            else
            {
                notes = CleanNotes(r.Notes);
                if (notes.Length == 0) notes = "(Este lanzamiento no incluye notas.)";
            }
            float notesBottom = r.State == UpdateChecker.CheckState.UpdateAvailable ? 448f : 512f;
            int maxLines = Math.Max(1, (int)((notesBottom - 206f) * k / s_fNotes.LineHeight));
            WrapText(s_fNotes, notes, 372f * k, s_updNoteLines, maxLines);
        }

        private static void DrawUpdatesPanel(SpriteBatch sb, float time)
        {
            Layout L = GetLayout();
            float k = L.K;
            EnsureUpdResources(sb.GraphicsDevice, k);
            UpdateChecker.Result res = UpdateChecker.Current;
            bool checking = UpdateChecker.IsChecking;
            RefreshUpdProgress(time);
            RefreshUpdTexts(res, checking);
            bool has = res.State == UpdateChecker.CheckState.UpdateAvailable;

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_art.Glow, DisplayManager.Destination, new Rectangle(64, 64, 1, 1), new Color(6, 8, 22) * 0.75f);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            DrawGlow(sb, L, 52f, 72f, 330f, 0.40f, time, 0f);
            DrawGlow(sb, L, 950f, 600f, 280f, 0.32f, time, 2.1f);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_art.Book, L.R(0, 0, GrimoireArt.BookW, GrimoireArt.BookH), Color.White);

            // ---- Pagina izquierda: versiones y estado.
            DrawSlotRow(sb, L, 90f, 166f, "Versión instalada", VersionLabel);
            DrawSlotRow(sb, L, 90f, 280f, "Última en GitHub", s_updLatestText);
            float y = 398f * k;
            for (int i = 0; i < s_updStatusLines.Count; i++)
            {
                string ln = s_updStatusLines[i];
                Vector2 pos = L.P(96f, 0f);
                pos.Y = L.O.Y + y;
                s_fValue.Draw(sb, ln, pos, s_updStatusColor);
                y += s_fValue.LineHeight * 1.08f;
            }

            // ---- Pagina derecha: notas del parche.
            s_fLabel.Draw(sb, has ? "Notas del parche" : "Notas del lanzamiento", L.P(536f, 166f), InkC);
            float ny = 206f * k;
            for (int i = 0; i < s_updNoteLines.Count; i++)
            {
                Vector2 pos = L.P(536f, 0f);
                pos.Y = L.O.Y + ny;
                s_fNotes.Draw(sb, s_updNoteLines[i], pos, ValueC);
                ny += s_fNotes.LineHeight;
            }
            sb.End();

            // ---- Barra de progreso mientras se descarga, se comprueba o se prepara.
            if (AppUpdater.Busy)
            {
                Rectangle bar = L.R(536f, 466f, 368f, 44f);
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                DrawBarFill(sb, bar, Math.Max(2, (int)(3f * k)), time);
                float bts = Math.Min(1f, bar.Width * 0.9f / Math.Max(1f, s_fValue.Measure(s_updBarText)));
                DrawCenteredOutlined(sb, s_fValue, s_updBarText, bar, Color.White, OutlineC, Math.Max(1f, 1.8f * k), bts);
                sb.End();
            }

            // ---- Boton destacado "Actualizar ahora" (solo si hay version nueva).
            if (ShowsMainButton)
            {
                Rectangle d = DownloadRect(L);
                float pulse = 0.5f + 0.5f * (float)Math.Sin(time * 3.4f);
                sb.Begin(SpriteSortMode.Deferred, Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                float gsz = d.Width * 1.25f / s_art.Glow.Width;
                sb.Draw(s_art.Glow, d.Center.ToVector2(), null, new Color(1f, 0.5f, 0.1f) * (0.30f + 0.25f * pulse + (s_updHoverBtn == 2 ? 0.2f : 0f)), 0f,
                    new Vector2(s_art.Glow.Width / 2f), new Vector2(gsz, gsz * 0.45f), SpriteEffects.None, 0f);
                sb.End();
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                sb.Draw(s_art.Plaque, d, s_updHoverBtn == 2 ? Color.White : new Color(255, 226, 190));
                string dl = MainButtonText(res);
                float ds = Math.Min(1f, d.Width * 0.86f / Math.Max(1f, s_fButton.Measure(dl)));
                DrawCenteredOutlined(sb, s_fButton, dl, d, s_updHoverBtn == 2 ? new Color(255, 236, 190) : new Color(255, 214, 140), OutlineC, Math.Max(1f, 1.6f * k), ds);
                sb.End();
            }

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            // ---- Comprobar ahora / Cerrar.
            for (int b = 0; b < 2; b++)
            {
                Rectangle rb = L.ButtonRect(b);
                bool dim = b == 0 && checking;
                bool hov = s_updHoverBtn == b && !dim;
                sb.Draw(s_art.Plaque, rb, hov ? Color.White : dim ? new Color(170, 170, 170) : new Color(222, 222, 222));
                string txt = b == 0 ? s_updCheckText : "Cerrar";
                float bs = Math.Min(1f, rb.Width * 0.88f / Math.Max(1f, s_fButton.Measure(txt)));
                DrawCenteredOutlined(sb, s_fButton, txt, rb, hov ? new Color(255, 236, 190) : dim ? new Color(200, 200, 200) : Color.White, OutlineC, Math.Max(1f, 1.6f * k), bs);
            }

            // ---- Cartel del titulo.
            Rectangle title = L.R(270f, 4f, GrimoireArt.TitleSize.Width, GrimoireArt.TitleSize.Height);
            sb.Draw(s_art.Title, title, Color.White);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            DrawGlow(sb, L, 500f, 46f, 300f, 0.16f, time, 4.2f);
            DrawGlow(sb, L, 250f, 48f, 120f, 0.35f, time, 1.3f);
            DrawGlow(sb, L, 750f, 48f, 120f, 0.35f, time, 3.7f);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            float ts = Math.Min(1f, title.Width * 0.78f / Math.Max(1f, s_fTitle.Measure(UpdTitle)));
            DrawCenteredOutlined(sb, s_fTitle, UpdTitle, new Rectangle(title.X, title.Y - (int)(2 * k), title.Width, title.Height),
                Color.White, OutlineC, Math.Max(1.5f, 3.2f * k), ts);
            DrawPumpkin(sb, L, 52f, 72f, 150f, -0.12f);
            DrawPumpkin(sb, L, 950f, 598f, 128f, 0.10f);
            DrawPumpkin(sb, L, 250f, 50f, 64f, -0.08f);
            DrawPumpkin(sb, L, 750f, 50f, 64f, 0.08f);
            DrawBat(sb, L, 150f, 8f, 100f, time, 0.0f, true);
            DrawBat(sb, L, 842f, 0f, 92f, time, 0.9f, true);

            Rectangle hint = L.R(0f, 660f, GrimoireArt.BookW, 30f);
            float hs = Math.Min(1f, hint.Width * 0.92f / Math.Max(1f, s_fHint.Measure(UpdHint)));
            float hw = s_fHint.Measure(UpdHint, hs) + 34f * k;
            sb.Draw(s_art.Glow, new Rectangle((int)(hint.Center.X - hw / 2f), hint.Y + (int)(1 * k), (int)hw, hint.Height - (int)(2 * k)),
                new Rectangle(64, 64, 1, 1), new Color(6, 4, 14) * 0.62f);
            DrawCenteredOutlined(sb, s_fHint, UpdHint, hint, new Color(215, 205, 230), new Color(10, 6, 20), Math.Max(1f, 1.2f * k), hs);
            sb.End();
        }

        private static string s_updBtnText = "", s_updBtnKey = "";

        private static string MainButtonText(UpdateChecker.Result r)
        {
            AppUpdater.Stage st = AppUpdater.State;
            string key = st + "|" + r.Serial;
            if (key == s_updBtnKey) return s_updBtnText;
            s_updBtnKey = key;
            s_updBtnText = st == AppUpdater.Stage.Ready ? "Instalar ahora"
                : !r.HasPackage ? "Ver en GitHub"
                : (st == AppUpdater.Stage.Error ? "Reintentar" : "Actualizar") + (r.DownloadSize > 0 ? " (" + Mb(r.DownloadSize) + " MB)" : "");
            return s_updBtnText;
        }

        /// <summary>Etiqueta + ranura de pergamino con el valor centrado (como las filas de opciones, sin flechas).</summary>
        private static void DrawSlotRow(SpriteBatch sb, Layout L, float x, float y, string label, string value)
        {
            s_fLabel.Draw(sb, label, L.P(x + 6f, y), InkC);
            Rectangle slot = L.R(x, y + 40f, GrimoireArt.SlotSize.Width, GrimoireArt.SlotSize.Height);
            sb.Draw(s_art.Slot, slot, new Color(236, 236, 236));
            float avail = slot.Width * 0.85f;
            float w = s_fValue.Measure(value);
            float vs = w > avail ? avail / w : 1f;
            s_fValue.Draw(sb, value, new Vector2(slot.Center.X - w * vs / 2f, slot.Center.Y - s_fValue.LineHeight * vs / 2f), ValueC, vs);
        }

        // ================================================================== texto

        private static readonly Regex MdLink = new Regex(@"\[([^\]]*)\]\([^)]*\)", RegexOptions.Compiled);

        /// <summary>Notas en Markdown -> texto plano que la fuente puede dibujar.</summary>
        private static string CleanNotes(string md)
        {
            if (string.IsNullOrWhiteSpace(md)) return "";
            md = MdLink.Replace(md.Replace("\r", ""), "$1");
            var sb = new StringBuilder(md.Length);
            foreach (string raw in md.Split('\n'))
            {
                string line = raw.Trim();
                while (line.StartsWith("#")) line = line.Substring(1);
                line = line.Trim();
                if (line.StartsWith("- ") || line.StartsWith("* ") || line.StartsWith("+ ")) line = "· " + line.Substring(2).Trim();
                line = line.Replace("**", "").Replace("__", "").Replace("`", "");
                sb.Append(line).Append('\n');
            }
            // Solo caracteres que existen en el atlas de la fuente.
            var outp = new StringBuilder(sb.Length);
            foreach (char ch in sb.ToString())
            {
                switch (ch)
                {
                    case '\n': outp.Append('\n'); continue;
                    case '\t': outp.Append(' '); continue;
                    case '“': case '”': case '«': case '»': outp.Append('"'); continue;
                    case '‘': case '’': outp.Append('\''); continue;
                    case '…': outp.Append("..."); continue;
                    case '•': case '●': case '▪': outp.Append('·'); continue;
                }
                if (GdiFont.DefaultChars.IndexOf(ch) >= 0) outp.Append(ch);
            }
            string s = outp.ToString().Trim('\n', ' ');
            while (s.Contains("\n\n\n")) s = s.Replace("\n\n\n", "\n\n");
            return s;
        }

        /// <summary>Ajusta el texto al ancho (respeta saltos de linea) y recorta a maxLines con "..." al final.</summary>
        private static void WrapText(GdiFont f, string text, float maxW, List<string> lines, int maxLines)
        {
            lines.Clear();
            bool truncated = false;
            foreach (string para in text.Split('\n'))
            {
                if (lines.Count >= maxLines) { truncated = true; break; }
                if (para.Length == 0) { lines.Add(""); continue; }
                var cur = new StringBuilder();
                foreach (string word in para.Split(' '))
                {
                    if (word.Length == 0) continue;
                    string tryLine = cur.Length == 0 ? word : cur + " " + word;
                    if (f.Measure(tryLine) <= maxW) { cur.Clear().Append(tryLine); continue; }
                    if (cur.Length > 0) { lines.Add(cur.ToString()); cur.Clear(); }
                    if (lines.Count >= maxLines) { truncated = true; break; }
                    // Palabra mas ancha que la linea (p. ej. un enlace): se corta por caracteres.
                    string w = word;
                    while (f.Measure(w) > maxW && w.Length > 1)
                    {
                        int n = w.Length;
                        while (n > 1 && f.Measure(w.Substring(0, n)) > maxW) n--;
                        lines.Add(w.Substring(0, n));
                        w = w.Substring(n);
                        if (lines.Count >= maxLines) { truncated = true; break; }
                    }
                    if (truncated) break;
                    cur.Append(w);
                }
                if (truncated) break;
                if (cur.Length > 0) lines.Add(cur.ToString());
            }
            if (lines.Count > maxLines) { lines.RemoveRange(maxLines, lines.Count - maxLines); truncated = true; }
            while (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
            if (truncated && lines.Count > 0)
            {
                string last = lines[lines.Count - 1];
                while (last.Length > 0 && f.Measure(last + "...") > maxW) last = last.Substring(0, last.Length - 1);
                lines[lines.Count - 1] = last.TrimEnd() + "...";
            }
        }
    }
}
