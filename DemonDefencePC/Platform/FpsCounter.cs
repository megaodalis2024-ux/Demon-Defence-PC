// Contador de FPS en tiempo real (opcion "Mostrar FPS"). Abajo a la izquierda del area de juego, para no tapar la
// barra superior del HUD. Cuenta los frames dibujados y publica la media cada 0,3 s; el texto vive en un
// StringBuilder reutilizado, asi que no asigna memoria por frame. Si el panel F3 esta abierto (ya muestra FPS) no se dibuja.
using System;
using System.Diagnostics;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class FpsCounter
    {
        private const double RefreshSeconds = 0.3;

        private static readonly Stopwatch s_clock = Stopwatch.StartNew();
        private static readonly StringBuilder s_text = new StringBuilder(16);
        private static double s_windowStart;
        private static int s_frames;
        private static int s_fps = -1;
        private static SpriteFont s_font;
        private static Texture2D s_pixel;

        /// <summary>Contexto grafico perdido (Android): suelta la textura; se crea de nuevo al usarla.</summary>
        internal static void ReleaseGpu() => GpuResources.Drop(ref s_pixel);


        public static void Draw(SpriteBatch sb)
        {
            // Se cuenta siempre, para que al activarlo el primer valor ya sea real.
            s_frames++;
            double now = s_clock.Elapsed.TotalSeconds;
            double window = now - s_windowStart;
            if (window >= RefreshSeconds)
            {
                int fps = (int)Math.Round(s_frames / window);
                s_frames = 0;
                s_windowStart = now;
                if (fps != s_fps)
                {
                    s_fps = fps;
                    s_text.Clear();
                    s_text.Append("FPS ").Append(fps);
                }
            }
            if (!DisplayManager.Settings.ShowFps || DebugOverlay.Visible || s_fps < 0) return;

            GraphicsDevice gd = sb.GraphicsDevice;
            s_font ??= cocos2d.CCApplication.sharedApplication().content.Load<SpriteFont>("fonts/Arial");
            if (s_pixel == null) { s_pixel = new Texture2D(gd, 1, 1); s_pixel.SetData(new[] { Color.White }); }

            Rectangle game = DisplayManager.GameRect;
            float scale = Math.Max(0.45f, game.Height / 1100f);
            Vector2 size = s_font.MeasureString(s_text) * scale;
            int pad = (int)Math.Max(4f, 8f * scale);
            var box = new Rectangle(game.Left + pad, game.Bottom - (int)size.Y - pad * 3, (int)size.X + pad * 2, (int)size.Y + pad * 2);
            var pos = new Vector2(box.X + pad, box.Y + pad);
            Color color = s_fps >= 55 ? new Color(120, 255, 140) : s_fps >= 30 ? new Color(255, 210, 90) : new Color(255, 120, 100);

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_pixel, box, new Color(0, 0, 0, 150));
            sb.DrawString(s_font, s_text, pos + new Vector2(Math.Max(1f, 2f * scale)), new Color(0, 0, 0, 200), 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            sb.DrawString(s_font, s_text, pos, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            sb.End();
        }
    }
}
