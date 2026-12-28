using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DemonDefencePC
{
    public static class PcInput
    {
        public static Action TogglePause = () => { };
        public static Action<int> SetSpeed = _ => { };
        public static Action RightClick = () => { };
        public static Action<int> Wheel = _ => { };

        private static Game s_game;
#if !ANDROID
        private static readonly Queue<Keys> s_keys = new Queue<Keys>();
        private static bool s_rightWasDown;
        private static int s_lastWheel;
        private static int s_wheelAccum;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void WindowsMessageHook(IntPtr userdata, IntPtr hWnd, uint message, ulong wParam, long lParam);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
        private static extern void SDL_SetWindowsMessageHook(WindowsMessageHook callback, IntPtr userdata);

        private const uint WM_RBUTTONDOWN = 0x0204;
        private static WindowsMessageHook s_hook;
        private static bool s_hookActive;
        private static int s_rightClicks;
#endif

        public static void Init(Game game)
        {
            s_game = game;
#if !ANDROID
            s_lastWheel = Mouse.GetState().ScrollWheelValue;
            game.Window.KeyDown += (s, e) =>
            {
                lock (s_keys) s_keys.Enqueue(e.Key);
            };
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    s_hook = OnWindowsMessage;
                    SDL_SetWindowsMessageHook(s_hook, IntPtr.Zero);
                    s_hookActive = true;
                }
                catch (Exception)
                {
                    s_hookActive = false;
                }
            }
#endif
        }

#if !ANDROID
        private static void OnWindowsMessage(IntPtr userdata, IntPtr hWnd, uint message, ulong wParam, long lParam)
        {
            if (message == WM_RBUTTONDOWN) Interlocked.Increment(ref s_rightClicks);
        }
#endif

        public static void Update()
        {
            if (s_game == null) return;
#if !ANDROID
            KeyboardState kb = Keyboard.GetState();
            bool alt = kb.IsKeyDown(Keys.LeftAlt) || kb.IsKeyDown(Keys.RightAlt);

            var pending = new List<Keys>();
            lock (s_keys)
            {
                while (s_keys.Count > 0) pending.Add(s_keys.Dequeue());
            }

            bool gameInput = s_game.IsActive && !OptionsMenu.IsOpen;
            foreach (Keys key in pending)
            {
                if (key == Keys.F11 || (key == Keys.Enter && alt))
                {
                    DisplayManager.ToggleFullscreen();
                    continue;
                }
                if (!gameInput) continue;
                switch (key)
                {
                    case Keys.Space:
                        TogglePause();
                        break;
                    case Keys.D1:
                    case Keys.NumPad1:
                        SetSpeed(1);
                        break;
                    case Keys.D2:
                    case Keys.NumPad2:
                        SetSpeed(2);
                        break;
                }
            }

            MouseState mouse = Mouse.GetState();
            bool insideWindow = s_game.Window.ClientBounds.Width > 0
                && mouse.X >= 0 && mouse.Y >= 0
                && mouse.X < s_game.Window.ClientBounds.Width && mouse.Y < s_game.Window.ClientBounds.Height;

            bool rightDown = mouse.RightButton == ButtonState.Pressed;
            bool rightClicked;
            if (s_hookActive)
                rightClicked = Interlocked.Exchange(ref s_rightClicks, 0) > 0;
            else
                rightClicked = rightDown && !s_rightWasDown && insideWindow;
            if (rightClicked && gameInput) RightClick();
            s_rightWasDown = rightDown;

            int wheel = mouse.ScrollWheelValue;
            int delta = wheel - s_lastWheel;
            s_lastWheel = wheel;
            if (gameInput && insideWindow && delta != 0)
            {
                s_wheelAccum += delta;
                int notches = s_wheelAccum / 120;
                if (notches != 0)
                {
                    s_wheelAccum -= notches * 120;
                    Wheel(notches);
                }
            }
            else if (!gameInput)
            {
                s_wheelAccum = 0;
            }
#endif
            PcToast.Update(s_game);
        }
    }

    public static class PcToast
    {
        private static SpriteFont s_font;
        private static Texture2D s_pixel;

        /// <summary>Contexto grafico perdido (Android): suelta la textura; se crea de nuevo al usarla.</summary>
        internal static void ReleaseGpu() => GpuResources.Drop(ref s_pixel);

        private static string[] s_lines;
        private static double s_remaining;
        private const double FadeTime = 0.4;

        public static void Init(Game game)
        {
            s_font = game.Content.Load<SpriteFont>("fonts/Arial");
        }

        public static void Show(string text, double seconds = 4.0)
        {
            s_lines = text.Replace("\r", "").Split('\n').Select(OptionsMenu.Safe).ToArray();
            s_remaining = seconds;
        }

        private static DateTime s_last = DateTime.UtcNow;

        internal static void Update(Game game)
        {
            DateTime now = DateTime.UtcNow;
            double dt = Math.Min(0.25, (now - s_last).TotalSeconds);
            s_last = now;
            if (s_remaining > 0) s_remaining -= dt;
        }

        public static void Draw(SpriteBatch sb)
        {
            if (s_font == null || s_remaining <= 0 || s_lines == null || s_lines.Length == 0) return;
            Rectangle dest = DisplayManager.GameRect;
            float ui = dest.Height / 480f;
            float pad = 12f * ui;
            float scale = ui * 15f / Math.Max(1f, s_font.LineSpacing);
            float widest = s_lines.Max(l => s_font.MeasureString(l).X);
            float maxW = dest.Width * 0.9f - pad * 2f;
            if (widest * scale > maxW) scale = maxW / Math.Max(1f, widest);
            float lineH = s_font.LineSpacing * scale;
            Vector2 size = new Vector2(widest * scale, lineH * s_lines.Length);
            var box = new Rectangle(
                (int)(dest.Center.X - size.X / 2f - pad),
                (int)(dest.Y + dest.Height * 0.80f - size.Y / 2f - pad),
                (int)(size.X + pad * 2f),
                (int)(size.Y + pad * 2f));
            float alpha = (float)Math.Min(1.0, s_remaining / FadeTime);

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            if (s_pixel == null) { s_pixel = new Texture2D(sb.GraphicsDevice, 1, 1); s_pixel.SetData(new[] { Color.White }); }
            sb.Draw(s_pixel, box, new Color(20, 12, 30) * (0.88f * alpha));
            int b = Math.Max(1, (int)(2 * ui));
            Color border = new Color(230, 180, 60) * alpha;
            sb.Draw(s_pixel, new Rectangle(box.X, box.Y, box.Width, b), border);
            sb.Draw(s_pixel, new Rectangle(box.X, box.Bottom - b, box.Width, b), border);
            sb.Draw(s_pixel, new Rectangle(box.X, box.Y, b, box.Height), border);
            sb.Draw(s_pixel, new Rectangle(box.Right - b, box.Y, b, box.Height), border);
            for (int i = 0; i < s_lines.Length; i++)
            {
                float w = s_font.MeasureString(s_lines[i]).X * scale;
                Color c = (i == 0 ? new Color(255, 215, 90) : Color.White) * alpha;
                sb.DrawString(s_font, s_lines[i], new Vector2(dest.Center.X - w / 2f, box.Y + pad + i * lineH), c, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            }
            sb.End();
        }
    }
}