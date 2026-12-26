// Lee los pixeles de una Texture2D en cualquier formato de los XNB del juego.
// Los atlas principales vienen comprimidos en DXT (Windows Phone), y GetData<Color> no sirve para
// ellos: aqui se descomprimen DXT1/DXT3/DXT5 y los formatos de 16 bits por software.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class TextureDecoder
    {
        /// <summary>Pixeles del nivel 0 tal como estan guardados (normalmente con alfa premultiplicado).</summary>
        public static Color[] ReadPixels(Texture2D t)
        {
            int w = t.Width, h = t.Height;
            switch (t.Format)
            {
                case SurfaceFormat.Color:
                {
                    var c = new Color[w * h];
                    t.GetData(c);
                    return c;
                }
                case SurfaceFormat.Dxt1:
                case SurfaceFormat.Dxt1a:
                    return DecodeDxt(Raw(t, BlockBytes(w, h, 8)), w, h, 1);
                case SurfaceFormat.Dxt3:
                    return DecodeDxt(Raw(t, BlockBytes(w, h, 16)), w, h, 3);
                case SurfaceFormat.Dxt5:
                    return DecodeDxt(Raw(t, BlockBytes(w, h, 16)), w, h, 5);
                case SurfaceFormat.Bgr565:
                case SurfaceFormat.Bgra5551:
                case SurfaceFormat.Bgra4444:
                {
                    var v = new ushort[w * h];
                    t.GetData(v);
                    var c = new Color[w * h];
                    for (int i = 0; i < v.Length; i++) c[i] = Unpack16(v[i], t.Format);
                    return c;
                }
                default:
                    throw new NotSupportedException("formato de textura no soportado: " + t.Format);
            }
        }

        private static int BlockBytes(int w, int h, int blockSize) =>
            Math.Max(1, (w + 3) / 4) * Math.Max(1, (h + 3) / 4) * blockSize;

        private static byte[] Raw(Texture2D t, int size)
        {
            var b = new byte[size];
            t.GetData(b);
            return b;
        }

        private static Color Unpack16(ushort v, SurfaceFormat f)
        {
            switch (f)
            {
                case SurfaceFormat.Bgr565:
                    return Rgb565(v, 255);
                case SurfaceFormat.Bgra5551:
                {
                    int r = (v >> 10) & 31, g = (v >> 5) & 31, b = v & 31;
                    return new Color((r << 3) | (r >> 2), (g << 3) | (g >> 2), (b << 3) | (b >> 2), (v >> 15) != 0 ? 255 : 0);
                }
                default: // Bgra4444
                {
                    int a = (v >> 12) & 15, r = (v >> 8) & 15, g = (v >> 4) & 15, b = v & 15;
                    return new Color(r * 17, g * 17, b * 17, a * 17);
                }
            }
        }

        private static Color Rgb565(int c, int a)
        {
            int r = (c >> 11) & 31, g = (c >> 5) & 63, b = c & 31;
            return new Color((r << 3) | (r >> 2), (g << 2) | (g >> 4), (b << 3) | (b >> 2), a);
        }

        private static Color[] DecodeDxt(byte[] data, int w, int h, int kind)
        {
            var output = new Color[w * h];
            int bw = Math.Max(1, (w + 3) / 4), bh = Math.Max(1, (h + 3) / 4);
            int blockSize = kind == 1 ? 8 : 16;
            var alpha = new byte[16];
            var colors = new Color[4];

            for (int by = 0; by < bh; by++)
            {
                for (int bx = 0; bx < bw; bx++)
                {
                    int o = (by * bw + bx) * blockSize;

                    // --- Alfa ---
                    if (kind == 3)
                    {
                        for (int i = 0; i < 16; i++)
                        {
                            int nibble = (data[o + i / 2] >> ((i & 1) * 4)) & 15;
                            alpha[i] = (byte)(nibble * 17);
                        }
                    }
                    else if (kind == 5)
                    {
                        int a0 = data[o], a1 = data[o + 1];
                        var pal = new int[8];
                        pal[0] = a0;
                        pal[1] = a1;
                        if (a0 > a1)
                        {
                            for (int i = 1; i < 7; i++) pal[i + 1] = ((7 - i) * a0 + i * a1) / 7;
                        }
                        else
                        {
                            for (int i = 1; i < 5; i++) pal[i + 1] = ((5 - i) * a0 + i * a1) / 5;
                            pal[6] = 0;
                            pal[7] = 255;
                        }
                        ulong bits = 0;
                        for (int i = 0; i < 6; i++) bits |= (ulong)data[o + 2 + i] << (8 * i);
                        for (int i = 0; i < 16; i++) alpha[i] = (byte)pal[(int)((bits >> (3 * i)) & 7)];
                    }

                    // --- Color ---
                    int co = kind == 1 ? o : o + 8;
                    int c0 = data[co] | (data[co + 1] << 8);
                    int c1 = data[co + 2] | (data[co + 3] << 8);
                    colors[0] = Rgb565(c0, 255);
                    colors[1] = Rgb565(c1, 255);
                    if (kind != 1 || c0 > c1)
                    {
                        colors[2] = Lerp(colors[0], colors[1], 1, 3);
                        colors[3] = Lerp(colors[0], colors[1], 2, 3);
                    }
                    else
                    {
                        colors[2] = Lerp(colors[0], colors[1], 1, 2);
                        colors[3] = Color.Transparent;
                    }
                    uint idx = (uint)(data[co + 4] | (data[co + 5] << 8) | (data[co + 6] << 16) | (data[co + 7] << 24));

                    for (int py = 0; py < 4; py++)
                    {
                        int y = by * 4 + py;
                        if (y >= h) break;
                        for (int px = 0; px < 4; px++)
                        {
                            int x = bx * 4 + px;
                            if (x >= w) continue;
                            int i = py * 4 + px;
                            Color c = colors[(idx >> (2 * i)) & 3];
                            if (kind != 1) c.A = alpha[i];
                            output[y * w + x] = c;
                        }
                    }
                }
            }
            return output;
        }

        private static Color Lerp(Color a, Color b, int num, int den) => new Color(
            (a.R * (den - num) + b.R * num) / den,
            (a.G * (den - num) + b.G * num) / den,
            (a.B * (den - num) + b.B * num) / den,
            255);
    }
}
