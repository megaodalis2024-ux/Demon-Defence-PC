// Panel de depuracion (F3): rendimiento (FPS, tiempo de frame, CPU de Update/Draw, draw calls, cambios de
// RenderTarget, GC) y metricas del escenario 2.5D. Se dibuja en pixeles de pantalla despues de la escena, abajo a
// la izquierda: nunca tapa la barra del HUD. El texto se rehace 4 veces por segundo en StringBuilders reutilizados
// (los numeros se formatean sin crear cadenas): el panel no asigna memoria por frame.
using System;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DemonDefencePC
{
    public static class DebugOverlay
    {
        public static bool Visible { get; private set; }
        private static SpriteFont s_font;
        private static Texture2D s_pixel;

        /// <summary>Contexto grafico perdido (Android): suelta la textura; se crea de nuevo al usarla.</summary>
        internal static void ReleaseGpu() => GpuResources.Drop(ref s_pixel);

        private static bool s_prevF3;
        private const int LineCount = 11;
        private static readonly StringBuilder[] s_lines = CreateLines();
        private static readonly Color[] s_colors = new Color[LineCount];
        private static readonly System.Diagnostics.Stopwatch s_refreshClock = System.Diagnostics.Stopwatch.StartNew();
        private static bool s_filled;
        private static float s_boxWidth;

        private static readonly Color Good = new Color(120, 255, 140), Warn = new Color(255, 210, 90), Bad = new Color(255, 120, 100);

        private static StringBuilder[] CreateLines()
        {
            var a = new StringBuilder[LineCount];
            for (int i = 0; i < a.Length; i++) a[i] = new StringBuilder(160);
            return a;
        }

        public static void Draw(SpriteBatch sb)
        {
            bool f3 = Keyboard.GetState().IsKeyDown(Keys.F3);
            if (f3 && !s_prevF3) Visible = !Visible;
            s_prevF3 = f3;
            if (!Visible) return;

            GraphicsDevice gd = sb.GraphicsDevice;
            s_font ??= cocos2d.CCApplication.sharedApplication().content.Load<SpriteFont>("fonts/Arial");
            if (s_pixel == null) { s_pixel = new Texture2D(gd, 1, 1); s_pixel.SetData(new[] { Color.White }); }

            float scale = Math.Max(0.32f, DisplayManager.GameRect.Height / 1700f);
            if (!s_filled || s_refreshClock.ElapsedMilliseconds >= 250)
            {
                s_refreshClock.Restart();
                s_filled = true;
                Fill();
                s_boxWidth = 0f;
                for (int i = 0; i < LineCount; i++) s_boxWidth = Math.Max(s_boxWidth, s_font.MeasureString(s_lines[i]).X * scale);
            }

            Rectangle screen = gd.Viewport.Bounds;
            float lineH = s_font.LineSpacing * scale;
            var box = new Rectangle(8, screen.Height - (int)(lineH * LineCount) - 20, (int)s_boxWidth + 16, (int)(lineH * LineCount) + 12);
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_pixel, box, new Color(0, 0, 0, 170));
            for (int i = 0; i < LineCount; i++)
                sb.DrawString(s_font, s_lines[i], new Vector2(box.X + 8, box.Y + 6 + i * lineH), s_colors[i], 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            sb.End();
        }

        private static void Fill()
        {
            foreach (StringBuilder l in s_lines) l.Clear();
            for (int i = 0; i < LineCount; i++) s_colors[i] = Color.White;

            s_lines[0].Append($"FPS: {Perf.Fps:F0}   FrameTime: {Perf.FrameMs:F2} ms  (objetivo < 3.33 ms)");
            s_colors[0] = Perf.FrameMs <= 3.34f ? Good : Perf.FrameMs <= 6.1f ? Warn : Bad;
            s_lines[1].Append($"CPU Update: {Perf.UpdateMs:F2} ms   Draw: {Perf.DrawMs:F2} ms");
            s_lines[2].Append($"DrawCalls: {Perf.DrawCalls:F0}   RT Switches: {Perf.TargetSwitches:F1}   Sprites: {Perf.SpriteCount:F0}");
            s_lines[3].Append($"GC Gen0: {Perf.Gen0Total} total, {Perf.Gen0PerSecond:F1}/s   Asignado: {Perf.AllocBytesPerFrame:F0} B/frame");
            s_colors[3] = Perf.Gen0PerSecond < 0.01f ? Good : Warn;

            Rectangle d = DisplayManager.Destination, g = DisplayManager.GameRect;
            Vector4 v = DisplayManager.OverscanLogical;
            s_lines[4].Append($"Border Props: {ThemeSceneryBorder.PropCount} visibles (de {ThemeSceneryBorder.PropTotal}, resto fuera de camara)");
            s_colors[4] = ThemeSceneryBorder.PropCount > 0 ? Good : Bad;
            s_lines[5].Append($"Entorno bordes: {BorderName()}   Camara: {CameraName()}");
            s_lines[6].Append($"Overscan 2.5D: {(DisplayManager.Overscan ? "SI" : "no")}   escena {d.Width}x{d.Height}, tablero {g.Width}x{g.Height}");
            s_lines[7].Append($"Area visible X {v.X:F0}..{v.Z:F0}  Y {v.Y:F0}..{v.W:F0}");
            s_lines[8].Append($"Particulas: {VfxParticleSystem.ActiveCount}/{VfxParticleSystem.MaxActive}  (ambiente {VfxParticleSystem.AmbientCount})   Luces: {ParticleLighting.LightCount}/{ParticleLighting.MaxLights}");
            int mb = MotionBlur.LastCount + VfxParticleSystem.StretchedCount;
            s_lines[9].Append($"MotionBlurObjs: {mb}  (sprites {MotionBlur.LastCount} + chispas {VfxParticleSystem.StretchedCount})");
            s_colors[9] = mb > 0 ? Good : Color.White;
            Point rt = DisplayManager.SceneTargetSize;
            s_lines[10].Append($"worldTarget {rt.X}x{rt.Y}  supersampling x{DisplayManager.Supersample:F2}  {(DisplayManager.Supersample > 1.001f ? "mipmaps + aniso 16x" : "1:1")}");
        }

        // Nombres fijos (sin Enum.ToString, que crea una cadena nueva cada vez).
        private static string BorderName() => DisplayManager.Settings.BorderScenery switch
        {
            BorderSceneryMode.Thematic => "Tematico",
            BorderSceneryMode.SimpleGround => "Suelo simple",
            _ => "Desactivado",
        };

        private static string CameraName() => DisplayManager.Settings.CameraMode == CameraMode.Tilted25D ? "2.5D inclinada" : "2D clasica";
    }
}
