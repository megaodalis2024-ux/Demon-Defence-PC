using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public sealed class GdiFont : IDisposable
    {
        public const string DefaultChars =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
            "áéíóúÁÉÍÓÚñÑüÜ¿¡·–—°";

        private struct Glyph { public Rectangle Src; public float Advance; }

        private readonly Dictionary<char, Glyph> m_glyphs = new Dictionary<char, Glyph>();
        private Glyph m_fallback;
        private int m_pad;

        public Texture2D Atlas { get; private set; }
        public int PixelHeight { get; private set; }
        public float LineHeight { get; private set; }

        private GdiFont() { }

        public static GdiFont Create(GraphicsDevice gd, string face, int pixelHeight, bool bold, string chars = DefaultChars)
        {
            var f = new GdiFont { PixelHeight = Math.Max(6, pixelHeight), m_pad = Math.Max(3, pixelHeight / 8) };
            f.Build(gd, face, bold, chars);
            return f;
        }

#if ANDROID
        private void Build(GraphicsDevice gd, string face, bool bold, string chars)
        {
            using var paint = new Android.Graphics.Paint(Android.Graphics.PaintFlags.AntiAlias | Android.Graphics.PaintFlags.SubpixelText);
            paint.TextSize = PixelHeight;
            paint.Color = Android.Graphics.Color.White;
            var style = bold ? Android.Graphics.TypefaceStyle.Bold : Android.Graphics.TypefaceStyle.Normal;
            bool wantsSerif = face != null && (
                face.IndexOf("Georgia", StringComparison.OrdinalIgnoreCase) >= 0 ||
                face.IndexOf("Palatino", StringComparison.OrdinalIgnoreCase) >= 0 ||
                face.IndexOf("Times", StringComparison.OrdinalIgnoreCase) >= 0 ||
                face.IndexOf("Serif", StringComparison.OrdinalIgnoreCase) >= 0);
            using var tf = Android.Graphics.Typeface.Create(
                wantsSerif ? Android.Graphics.Typeface.Serif : Android.Graphics.Typeface.SansSerif, style);
            paint.SetTypeface(tf);

            using var fm = paint.GetFontMetrics();
            int lineH = Math.Max(1, (int)Math.Ceiling(fm.Bottom - fm.Top));
            float baselineOffset = -fm.Top;
            LineHeight = lineH;

            const int atlasW = 1024;
            int cellH = lineH + m_pad * 2;
            int x = 0, y = 0;
            var placed = new List<(char c, Rectangle r, float adv)>();
            foreach (char c in chars)
            {
                string s = c.ToString();
                float adv = paint.MeasureText(s);
                int w = Math.Max(1, (int)Math.Ceiling(adv));
                int cellW = w + m_pad * 2;
                if (x + cellW > atlasW) { x = 0; y += cellH; }
                placed.Add((c, new Rectangle(x, y, cellW, cellH), adv));
                x += cellW;
            }
            int atlasH = Math.Max(1, y + cellH);

            using var bmp = Android.Graphics.Bitmap.CreateBitmap(atlasW, atlasH, Android.Graphics.Bitmap.Config.Argb8888);
            bmp.EraseColor(0);
            using (var canvas = new Android.Graphics.Canvas(bmp))
            {
                foreach (var (c, r, _) in placed)
                    canvas.DrawText(c.ToString(), r.X + m_pad, r.Y + m_pad + baselineOffset, paint);
            }

            var raw = new int[atlasW * atlasH];
            bmp.GetPixels(raw, 0, atlasW, 0, 0, atlasW, atlasH);
            var px = new Color[raw.Length];
            for (int i = 0; i < raw.Length; i++)
            {
                int cov = (raw[i] >> 24) & 0xFF;
                px[i] = new Color(cov, cov, cov, cov);
            }

            Atlas = new Texture2D(gd, atlasW, atlasH, false, SurfaceFormat.Color);
            Atlas.SetData(px);
            foreach (var (c, r, adv) in placed) m_glyphs[c] = new Glyph { Src = r, Advance = adv };
            m_fallback = m_glyphs.TryGetValue('?', out Glyph q) ? q : default;
        }
#else
        private void Build(GraphicsDevice gd, string face, bool bold, string chars)
        {
            IntPtr dc = CreateCompatibleDC(IntPtr.Zero);
            IntPtr font = CreateFontW(-PixelHeight, 0, 0, 0, bold ? 700 : 400, 0, 0, 0, 1 /*DEFAULT_CHARSET*/, 0, 0,
                4 /*ANTIALIASED_QUALITY*/, 0, face);
            IntPtr oldFont = SelectObject(dc, font);
            try
            {
                const int atlasW = 1024;
                var sizes = new List<(char c, int w, int h)>();
                int lineH = 0;
                foreach (char c in chars)
                {
                    GetTextExtentPoint32W(dc, c.ToString(), 1, out SIZE sz);
                    sizes.Add((c, sz.cx, sz.cy));
                    lineH = Math.Max(lineH, sz.cy);
                }
                LineHeight = lineH;
                int cellH = lineH + m_pad * 2;
                int x = 0, y = 0;
                var placed = new List<(char c, Rectangle r, int adv)>();
                foreach (var (c, w, _) in sizes)
                {
                    int cellW = w + m_pad * 2;
                    if (x + cellW > atlasW) { x = 0; y += cellH; }
                    placed.Add((c, new Rectangle(x, y, cellW, cellH), w));
                    x += cellW;
                }
                int atlasH = y + cellH;

                var bmi = new BITMAPINFO
                {
                    biSize = 40, biWidth = atlasW, biHeight = -atlasH, biPlanes = 1, biBitCount = 32, biCompression = 0
                };
                IntPtr dib = CreateDIBSection(dc, ref bmi, 0, out IntPtr bits, IntPtr.Zero, 0);
                IntPtr oldBmp = SelectObject(dc, dib);
                SetBkMode(dc, 1 /*TRANSPARENT*/);
                SetTextColor(dc, 0x00FFFFFF);
                foreach (var (c, r, _) in placed)
                    TextOutW(dc, r.X + m_pad, r.Y + m_pad, c.ToString(), 1);
                GdiFlush();
                var raw = new int[atlasW * atlasH];
                Marshal.Copy(bits, raw, 0, raw.Length);
                SelectObject(dc, oldBmp);
                DeleteObject(dib);

                var px = new Color[raw.Length];
                for (int i = 0; i < raw.Length; i++)
                {
                    int v = raw[i];
                    int cov = Math.Max((v >> 16) & 0xFF, Math.Max((v >> 8) & 0xFF, v & 0xFF));
                    px[i] = new Color(cov, cov, cov, cov);
                }
                Atlas = new Texture2D(gd, atlasW, atlasH, false, SurfaceFormat.Color);
                Atlas.SetData(px);
                foreach (var (c, r, adv) in placed) m_glyphs[c] = new Glyph { Src = r, Advance = adv };
                m_fallback = m_glyphs.TryGetValue('?', out Glyph q) ? q : default;
            }
            finally
            {
                SelectObject(dc, oldFont);
                DeleteObject(font);
                DeleteDC(dc);
            }
        }
#endif

        private Glyph Get(char c) => m_glyphs.TryGetValue(c, out Glyph g) ? g : m_fallback;

        public float Measure(string s, float scale = 1f)
        {
            if (string.IsNullOrEmpty(s)) return 0f;
            float w = 0f;
            for (int i = 0; i < s.Length; i++) w += Get(s[i]).Advance;
            return w * scale;
        }

        public void Draw(SpriteBatch sb, string s, Vector2 pos, Color color, float scale = 1f)
        {
            if (string.IsNullOrEmpty(s) || Atlas == null) return;
            float x = (float)Math.Round(pos.X), y = (float)Math.Round(pos.Y);
            for (int i = 0; i < s.Length; i++)
            {
                Glyph g = Get(s[i]);
                sb.Draw(Atlas, new Vector2(x - m_pad * scale, y - m_pad * scale), g.Src, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
                x += g.Advance * scale;
            }
        }

        public void DrawOutlined(SpriteBatch sb, string s, Vector2 pos, Color fill, Color outline, float radius, float scale = 1f)
        {
            int steps = radius > 2.5f ? 16 : 8;
            for (int i = 0; i < steps; i++)
            {
                float a = MathHelper.TwoPi * i / steps;
                Draw(sb, s, pos + new Vector2((float)Math.Cos(a), (float)Math.Sin(a)) * radius, outline, scale);
            }
            Draw(sb, s, pos, fill, scale);
        }

        public void Dispose() => Atlas?.Dispose();

#if !ANDROID
        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE { public int cx, cy; }

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFO
        {
            public int biSize, biWidth, biHeight;
            public short biPlanes, biBitCount;
            public int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
            public int bmiColors;
        }

        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")] private static extern int SetBkMode(IntPtr hdc, int mode);
        [DllImport("gdi32.dll")] private static extern uint SetTextColor(IntPtr hdc, int color);
        [DllImport("gdi32.dll")] private static extern bool GdiFlush();
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO bmi, uint usage, out IntPtr bits, IntPtr section, uint offset);
        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateFontW(int h, int w, int esc, int orient, int weight, uint italic, uint underline,
            uint strike, uint charset, uint outPrecision, uint clipPrecision, uint quality, uint pitchAndFamily, string face);
        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern bool TextOutW(IntPtr hdc, int x, int y, string s, int len);
        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern bool GetTextExtentPoint32W(IntPtr hdc, string s, int len, out SIZE size);
#endif
    }
}