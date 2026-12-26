// Arte del menu de Opciones (F2) con aspecto de grimorio de Halloween, generado por codigo una sola vez al tamano
// exacto en pixeles de la pantalla (sin texturas externas): cuero viejo con costuras y esquinas de hierro, doble
// pagina de pergamino con bordes quemados, filigranas y runas, raices moradas retorcidas con espinas, cartel de
// madera con borde de bronce, cintas de tela para las pestanas, calabazas talladas y murcielagos.
//
// Rasterizador por software minimo: formas por distancia con signo (antialiasing exacto por pixel), ruido fractal
// y trazos con grosor variable y sombreado cilindrico. Se calcula en un hilo de fondo (CPU) y luego se sube a GPU.
// Coordenadas de diseno: el libro mide 1000 x 640 unidades; k = pixeles por unidad.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    internal static class GrimoireArt
    {
        public const float BookW = 1000f, BookH = 640f;
        public static readonly Rectangle TitleSize = new Rectangle(0, 0, 460, 84);
        public static readonly Rectangle TabSize = new Rectangle(0, 0, 220, 52);
        public static readonly Rectangle SlotSize = new Rectangle(0, 0, 380, 50);
        public const int ArrowSize = 46;
        public static readonly Rectangle PlaqueSize = new Rectangle(0, 0, 220, 48);

        /// <summary>Texturas listas en la GPU.</summary>
        public sealed class Set : IDisposable
        {
            public float K;
            public Texture2D Book, Title, TabOn, TabOff, Slot, Arrow, Plaque, Pumpkin, Glow, Bat0, Bat1, GearButton, GearIcon, UpdateIcon, Badge;
            public void Dispose()
            {
                foreach (Texture2D t in new[] { Book, Title, TabOn, TabOff, Slot, Arrow, Plaque, Pumpkin, Glow, Bat0, Bat1, GearButton, GearIcon, UpdateIcon, Badge }) t?.Dispose();
            }
        }

        /// <summary>Resultado en CPU (se puede calcular en otro hilo).</summary>
        public sealed class Cpu
        {
            public float K;
            public Canvas Book, Title, TabOn, TabOff, Slot, Arrow, Plaque, Pumpkin, Glow, Bat0, Bat1, GearButton, GearIcon, UpdateIcon, Badge;
        }

        public static Cpu Generate(float k)
        {
            var c = new Cpu { K = k };
            c.Book = MakeBook(k);
            c.Title = MakeSign(k, TitleSize.Width, TitleSize.Height, 7f, true);
            c.Plaque = MakeSign(k, PlaqueSize.Width, PlaqueSize.Height, 5f, false);
            c.TabOn = MakeTab(k, true);
            c.TabOff = MakeTab(k, false);
            c.Slot = MakeSlot(k);
            c.Arrow = MakeArrow(k);
            c.Pumpkin = MakePumpkin();
            c.Glow = MakeGlow();
            c.Bat0 = MakeBat(false);
            c.Bat1 = MakeBat(true);
            c.GearButton = MakeGearButton();
            c.GearIcon = MakeGearIcon();
            c.UpdateIcon = MakeUpdateIcon();
            c.Badge = MakeBadge();
            return c;
        }

        public static Set Upload(GraphicsDevice gd, Cpu c) => new Set
        {
            K = c.K,
            Book = c.Book.ToTexture(gd), Title = c.Title.ToTexture(gd), TabOn = c.TabOn.ToTexture(gd), TabOff = c.TabOff.ToTexture(gd),
            Slot = c.Slot.ToTexture(gd), Arrow = c.Arrow.ToTexture(gd), Plaque = c.Plaque.ToTexture(gd),
            Pumpkin = c.Pumpkin.ToTexture(gd, true), Glow = c.Glow.ToTexture(gd, true), Bat0 = c.Bat0.ToTexture(gd, true), Bat1 = c.Bat1.ToTexture(gd, true),
            GearButton = c.GearButton.ToTexture(gd, true), GearIcon = c.GearIcon.ToTexture(gd, true),
            UpdateIcon = c.UpdateIcon.ToTexture(gd, true), Badge = c.Badge.ToTexture(gd, true),
        };

        // ================================================================== lienzo

        internal sealed class Canvas
        {
            public readonly int W, H;
            public readonly float S;                 // pixeles por unidad de diseno
            public readonly float[] R, G, B, A;      // premultiplicado
            private float[] m_cov, m_across, m_along;
            private int[] m_stamp;
            private int m_stampId;
            private readonly List<int> m_touched = new List<int>();

            public Canvas(int w, int h, float s)
            {
                W = Math.Max(1, w); H = Math.Max(1, h); S = s;
                R = new float[W * H]; G = new float[W * H]; B = new float[W * H]; A = new float[W * H];
            }

            public static Canvas Design(float k, float w, float h) => new Canvas((int)Math.Ceiling(w * k), (int)Math.Ceiling(h * k), k);

            /// <summary>Cobertura antialiasing de una distancia con signo en unidades de diseno.</summary>
            public float Cov(float d) => Clamp01(0.5f - d * S);

            public void Over(int i, Vector3 c, float a)
            {
                if (a <= 0f) return;
                if (a > 1f) a = 1f;
                float ia = 1f - a;
                R[i] = c.X * a + R[i] * ia; G[i] = c.Y * a + G[i] * ia; B[i] = c.Z * a + B[i] * ia; A[i] = a + A[i] * ia;
            }

            /// <summary>Pinta la zona (unidades de diseno) con una funcion que devuelve color (rgb) y alfa (w).
            /// Las filas se reparten entre hilos: cada pixel lo escribe uno solo.</summary>
            public void Paint(float x0, float y0, float x1, float y1, Func<float, float, Vector4> f)
            {
                int px0 = Math.Max(0, (int)Math.Floor(x0 * S) - 1), px1 = Math.Min(W - 1, (int)Math.Ceiling(x1 * S) + 1);
                int py0 = Math.Max(0, (int)Math.Floor(y0 * S) - 1), py1 = Math.Min(H - 1, (int)Math.Ceiling(y1 * S) + 1);
                if (px1 < px0 || py1 < py0) return;
                Parallel.For(py0, py1 + 1, py =>
                {
                    float y = (py + 0.5f) / S;
                    for (int px = px0; px <= px1; px++)
                    {
                        Vector4 c = f((px + 0.5f) / S, y);
                        if (c.W > 0f) Over(py * W + px, new Vector3(c.X, c.Y, c.Z), c.W);
                    }
                });
            }

            /// <summary>Trazo con grosor variable (radio por punto). shade(x, y, across, along): across de -1 a 1
            /// (borde a borde, con signo para iluminar un lado), along de 0 a 1.</summary>
            public void Stroke(IList<Vector2> pts, IList<float> radius, Func<float, float, float, float, Vector4> shade)
            {
                int n = pts.Count;
                if (n < 2) return;
                if (m_cov == null)
                {
                    m_cov = new float[W * H]; m_across = new float[W * H]; m_along = new float[W * H]; m_stamp = new int[W * H];
                }
                m_stampId++;
                m_touched.Clear();
                for (int i = 0; i < n - 1; i++)
                {
                    Vector2 a = pts[i], b = pts[i + 1];
                    float ra = radius[i], rb = radius[i + 1], rmax = Math.Max(ra, rb) + 1f / S;
                    int px0 = Math.Max(0, (int)((Math.Min(a.X, b.X) - rmax) * S) - 1), px1 = Math.Min(W - 1, (int)((Math.Max(a.X, b.X) + rmax) * S) + 1);
                    int py0 = Math.Max(0, (int)((Math.Min(a.Y, b.Y) - rmax) * S) - 1), py1 = Math.Min(H - 1, (int)((Math.Max(a.Y, b.Y) + rmax) * S) + 1);
                    Vector2 ab = b - a;
                    float len2 = Math.Max(1e-6f, ab.LengthSquared());
                    for (int py = py0; py <= py1; py++)
                        for (int px = px0; px <= px1; px++)
                        {
                            var p = new Vector2((px + 0.5f) / S, (py + 0.5f) / S);
                            float t = Clamp01(Vector2.Dot(p - a, ab) / len2);
                            Vector2 c = a + ab * t;
                            float r = ra + (rb - ra) * t;
                            float dist = Vector2.Distance(p, c);
                            float cov = Clamp01((r - dist) * S + 0.5f);
                            if (cov <= 0f) continue;
                            int idx = py * W + px;
                            if (m_stamp[idx] != m_stampId) { m_stamp[idx] = m_stampId; m_cov[idx] = 0f; m_touched.Add(idx); }
                            if (cov > m_cov[idx] || (cov >= 1f && Math.Abs(dist / r) < Math.Abs(m_across[idx])))
                            {
                                float side = ab.X * (p.Y - a.Y) - ab.Y * (p.X - a.X);
                                m_cov[idx] = Math.Max(cov, m_cov[idx]);
                                m_across[idx] = Math.Min(1f, dist / Math.Max(1e-4f, r)) * (side >= 0f ? 1f : -1f);
                                m_along[idx] = (i + t) / (n - 1);
                            }
                        }
                }
                foreach (int idx in m_touched)
                {
                    float x = (idx % W + 0.5f) / S, y = (idx / W + 0.5f) / S;
                    Vector4 c = shade(x, y, m_across[idx], m_along[idx]);
                    Over(idx, new Vector3(c.X, c.Y, c.Z), c.W * m_cov[idx]);
                }
            }

            public Texture2D ToTexture(GraphicsDevice gd, bool mips = false)
            {
                var px = new Color[W * H];
                for (int i = 0; i < px.Length; i++)
                    px[i] = new Color(Clamp01(R[i]), Clamp01(G[i]), Clamp01(B[i]), Clamp01(A[i]));
                if (!mips)
                {
                    var t = new Texture2D(gd, W, H, false, SurfaceFormat.Color);
                    t.SetData(px);
                    return t;
                }
                // Con mipmaps (texturas que se dibujan reducidas: calabazas, murcielagos, halo).
                var tex = new Texture2D(gd, W, H, true, SurfaceFormat.Color);
                int w = W, h = H, level = 0;
                Color[] cur = px;
                while (true)
                {
                    tex.SetData(level, null, cur, 0, cur.Length);
                    if (w == 1 && h == 1 || level == tex.LevelCount - 1) break;
                    int nw = Math.Max(1, w / 2), nh = Math.Max(1, h / 2);
                    var next = new Color[nw * nh];
                    for (int y = 0; y < nh; y++)
                        for (int x = 0; x < nw; x++)
                        {
                            int x0 = Math.Min(w - 1, x * 2), x1 = Math.Min(w - 1, x * 2 + 1), y0 = Math.Min(h - 1, y * 2), y1 = Math.Min(h - 1, y * 2 + 1);
                            Vector4 s = cur[y0 * w + x0].ToVector4() + cur[y0 * w + x1].ToVector4() + cur[y1 * w + x0].ToVector4() + cur[y1 * w + x1].ToVector4();
                            next[y * nw + x] = new Color(s * 0.25f);
                        }
                    cur = next; w = nw; h = nh; level++;
                }
                return tex;
            }
        }

        // ================================================================== utilidades

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
        private static float Smooth(float e0, float e1, float x) { float t = Clamp01((x - e0) / (e1 - e0)); return t * t * (3f - 2f * t); }
        private static Vector4 V(Vector3 c, float a) => new Vector4(c, a);
        private static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * t;

        private static float Hash(int x, int y, int s)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + s * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        private static float Noise(float x, float y, int s)
        {
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = Hash(x0, y0, s), b = Hash(x0 + 1, y0, s), c = Hash(x0, y0 + 1, s), d = Hash(x0 + 1, y0 + 1, s);
            return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
        }

        private static float Fbm(float x, float y, int oct, int s)
        {
            float v = 0f, amp = 0.5f, sum = 0f;
            for (int i = 0; i < oct; i++) { v += Noise(x, y, s + i * 31) * amp; sum += amp; x *= 2.03f; y *= 2.03f; amp *= 0.5f; }
            return v / sum;
        }

        private static float SdRoundRect(float x, float y, float cx, float cy, float hw, float hh, float r)
        {
            float qx = Math.Abs(x - cx) - hw + r, qy = Math.Abs(y - cy) - hh + r;
            float ox = Math.Max(qx, 0f), oy = Math.Max(qy, 0f);
            return (float)Math.Sqrt(ox * ox + oy * oy) + Math.Min(Math.Max(qx, qy), 0f) - r;
        }

        private static float SdEllipse(float x, float y, float cx, float cy, float rx, float ry)
        {
            float nx = (x - cx) / rx, ny = (y - cy) / ry;
            return ((float)Math.Sqrt(nx * nx + ny * ny) - 1f) * Math.Min(rx, ry);
        }

        private static float SdPoly(Vector2[] v, float x, float y)
        {
            var p = new Vector2(x, y);
            float d = Vector2.DistanceSquared(p, v[0]);
            float s = 1f;
            for (int i = 0, j = v.Length - 1; i < v.Length; j = i, i++)
            {
                Vector2 e = v[j] - v[i], w = p - v[i];
                Vector2 b = w - e * Clamp01(Vector2.Dot(w, e) / Math.Max(1e-6f, Vector2.Dot(e, e)));
                d = Math.Min(d, b.LengthSquared());
                bool c1 = p.Y >= v[i].Y, c2 = p.Y < v[j].Y, c3 = e.X * w.Y > e.Y * w.X;
                if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
            }
            return s * (float)Math.Sqrt(d);
        }

        private static void Bounds(Vector2[] v, out float x0, out float y0, out float x1, out float y1)
        {
            x0 = y0 = float.MaxValue; x1 = y1 = float.MinValue;
            foreach (Vector2 p in v) { x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y); }
        }

        private static void FillPoly(Canvas cv, Vector2[] v, Func<float, float, float, Vector4> shade, float grow = 0f)
        {
            Bounds(v, out float x0, out float y0, out float x1, out float y1);
            cv.Paint(x0 - grow - 1, y0 - grow - 1, x1 + grow + 1, y1 + grow + 1, (x, y) =>
            {
                float d = SdPoly(v, x, y) - grow;
                float a = cv.Cov(d);
                if (a <= 0f) return Vector4.Zero;
                Vector4 c = shade(x, y, d);
                c.W *= a;
                return c;
            });
        }

        private static Vector2[] P(params float[] xy)
        {
            var v = new Vector2[xy.Length / 2];
            for (int i = 0; i < v.Length; i++) v[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
            return v;
        }

        // ================================================================== libro

        private static readonly Vector3 Leather = new Vector3(0.25f, 0.14f, 0.11f);
        private static readonly Vector3 Parchment = new Vector3(0.95f, 0.87f, 0.70f);
        private static readonly Vector3 Burnt = new Vector3(0.52f, 0.33f, 0.16f);
        private static readonly Vector3 Ink = new Vector3(0.42f, 0.27f, 0.14f);
        private static readonly Vector3 Bronze = new Vector3(0.80f, 0.55f, 0.24f);

        private static Canvas MakeBook(float k)
        {
            Canvas cv = Canvas.Design(k, BookW, BookH);
            const float cx = 500f, cy = 335f, hw = 480f, hh = 285f;

            // Sombra suave del libro sobre la escena.
            cv.Paint(0, 30, BookW, BookH, (x, y) =>
            {
                float d = SdRoundRect(x, y - 12f, cx, cy, hw, hh, 30f);
                return new Vector4(0f, 0f, 0f, 0.6f * (1f - Smooth(-8f, 30f, d)));
            });

            // Tapa de cuero viejo con costura.
            cv.Paint(cx - hw, cy - hh, cx + hw, cy + hh, (x, y) =>
            {
                float d = SdRoundRect(x, y, cx, cy, hw, hh, 28f);
                float a = cv.Cov(d);
                if (a <= 0f) return Vector4.Zero;
                float n = Fbm(x / 55f, y / 55f, 4, 11), grain = Fbm(x / 5f, y / 5f, 2, 23);
                Vector3 c = Leather * (0.70f + 0.6f * n) * (0.86f + 0.28f * grain);
                c *= 0.55f + 0.45f * Smooth(0f, 42f, -d);                    // bordes gastados mas oscuros
                c *= 1.12f - 0.22f * (x / BookW + y / BookH) * 0.5f;          // luz desde arriba a la izquierda
                if (-d < 3.5f) c *= 1.35f;                                    // canto con brillo
                float s = SdRoundRect(x, y, cx, cy, hw - 16f, hh - 16f, 18f);  // costura
                if (Math.Abs(s) < 1.3f && ((int)Math.Floor((x + y) / 8f) & 1) == 0) c = Lerp(c, new Vector3(0.74f, 0.60f, 0.42f), 0.85f);
                return V(c, a);
            });

            // Paginas: grosor (capas) + pergamino.
            for (int page = 0; page < 2; page++)
            {
                float pcx = page == 0 ? 279f : 721f, phw = 218f, pcy = 341f, phh = 249f;
                float outward = page == 0 ? -1f : 1f;
                for (int layer = 2; layer >= 0; layer--)
                {
                    float ox = outward * layer * 2.5f, oy = layer * 3.5f;
                    Vector3 lc = layer == 0 ? Parchment : layer == 1 ? new Vector3(0.82f, 0.72f, 0.55f) : new Vector3(0.68f, 0.58f, 0.43f);
                    int seed = 100 + page * 10 + layer;
                    cv.Paint(pcx - phw - 12, pcy - phh - 12, pcx + phw + 12, pcy + phh + 14, (x, y) =>
                    {
                        float d = SdRoundRect(x - ox, y - oy, pcx, pcy, phw, phh, 10f) + (Fbm(x / 13f, y / 13f, 3, seed) - 0.5f) * 7f;
                        float a = cv.Cov(d);
                        if (a <= 0f) return Vector4.Zero;
                        if (layer > 0) return V(lc * (0.9f + 0.1f * Fbm(x / 4f, y / 30f, 2, seed)), a);
                        float stain = Fbm(x / 90f, y / 90f, 4, 31 + page);
                        Vector3 c = Parchment * (0.84f + 0.22f * stain);
                        float spot = Fbm(x / 16f, y / 16f, 3, 41 + page);
                        if (spot > 0.66f) c *= 1f - (spot - 0.66f) * 1.1f;
                        c = Lerp(c, Burnt, (1f - Smooth(0f, 28f, -d)) * 0.78f);                         // bordes quemados
                        float g = 1f - Smooth(0f, 50f, Math.Abs(x - 500f));                              // canal central
                        c *= 1f - 0.5f * g * g;
                        float outer = 1f - Smooth(0f, 60f, Math.Abs(x - (page == 0 ? 61f : 939f)));       // curva exterior
                        c *= 1f + 0.06f * outer;
                        return V(c, a);
                    });
                }
            }
            // Linea del lomo.
            cv.Paint(494, 92, 506, 592, (x, y) => new Vector4(0.25f, 0.15f, 0.08f, 0.55f * Clamp01(1f - Math.Abs(x - 500f) / 2.2f)));

            var rng = new Random(1337);
            Filigree(cv, rng);
            Runes(cv, rng);
            IronCorners(cv);
            Roots(cv, rng);
            return cv;
        }

        private static void Filigree(Canvas cv, Random rng)
        {
            // Espirales tenues en las esquinas de cada pagina y una cenefa bajo las pestanas.
            float[][] corners =
            {
                new[] { 84f, 116f, 1f, 1f }, new[] { 474f, 116f, -1f, 1f }, new[] { 84f, 566f, 1f, -1f }, new[] { 474f, 566f, -1f, -1f },
                new[] { 526f, 116f, 1f, 1f }, new[] { 916f, 116f, -1f, 1f }, new[] { 526f, 566f, 1f, -1f }, new[] { 916f, 566f, -1f, -1f },
            };
            foreach (float[] c in corners)
            {
                var pts = new List<Vector2>(); var rad = new List<float>();
                for (int i = 0; i <= 60; i++)
                {
                    float t = i / 60f, ang = t * 9.5f, r = 30f * (1f - t) + 2f;
                    pts.Add(new Vector2(c[0] + c[2] * (34f * t + (float)Math.Cos(ang) * r * 0.45f), c[1] + c[3] * (34f * t * 0.6f + (float)Math.Sin(ang) * r * 0.45f)));
                    rad.Add(1.3f * (1f - 0.5f * t));
                }
                cv.Stroke(pts, rad, (x, y, a, t) => V(Ink, 0.30f));
                // rama larga a lo largo del borde
                pts.Clear(); rad.Clear();
                for (int i = 0; i <= 40; i++)
                {
                    float t = i / 40f;
                    pts.Add(new Vector2(c[0] + c[2] * (40f + 110f * t), c[1] + c[3] * (4f * (float)Math.Sin(t * 12f))));
                    rad.Add(1.1f * (1f - t) + 0.3f);
                }
                cv.Stroke(pts, rad, (x, y, a, t) => V(Ink, 0.24f));
            }
        }

        private static void Runes(Canvas cv, Random rng)
        {
            // Runas sutiles en los margenes exteriores.
            foreach (float mx in new[] { 74f, 926f })
                for (float y = 170f; y < 530f; y += 38f)
                {
                    int strokes = 2 + rng.Next(2);
                    for (int s = 0; s < strokes; s++)
                    {
                        float x0 = mx + (float)(rng.NextDouble() * 8 - 4), y0 = y + (float)(rng.NextDouble() * 10);
                        float ang = (float)(rng.NextDouble() * Math.PI);
                        float len = 7f + (float)rng.NextDouble() * 6f;
                        var pts = new[] { new Vector2(x0, y0), new Vector2(x0 + (float)Math.Cos(ang) * len, y0 + (float)Math.Sin(ang) * len) };
                        cv.Stroke(pts, new[] { 1.1f, 1.1f }, (x, yy, a, t) => V(Ink, 0.26f));
                    }
                }
        }

        private static void IronCorners(Canvas cv)
        {
            Vector2[] corners = { new Vector2(20, 50), new Vector2(980, 50), new Vector2(20, 620), new Vector2(980, 620) };
            Vector2[] sign = { new Vector2(1, 1), new Vector2(-1, 1), new Vector2(1, -1), new Vector2(-1, -1) };
            for (int c = 0; c < 4; c++)
            {
                Vector2 o = corners[c], s = sign[c];
                Vector2 W(float lx, float ly) => o + new Vector2(lx * s.X, ly * s.Y);
                var poly = new[] { W(-5, -5), W(84, -5), W(84, 12), W(12, 84), W(-5, 84) };
                FillPoly(cv, poly, (x, y, d) =>
                {
                    float n = Fbm(x / 7f, y / 7f, 3, 71);
                    Vector3 iron = new Vector3(0.33f, 0.34f, 0.37f) * (0.75f + 0.45f * n);
                    float lx = (x - o.X) * s.X, ly = (y - o.Y) * s.Y;
                    iron *= 1.15f - 0.35f * Clamp01((lx + ly) / 110f);             // bisel hacia dentro
                    if (d > -2.2f) iron *= 0.45f;                                   // contorno oscuro
                    else if (d > -4.5f) iron *= 1.35f;                              // filo brillante
                    return V(iron, 1f);
                });
                foreach (Vector2 r in new[] { W(15, 15), W(62, 4), W(4, 62) })
                {
                    Vector2 rc = r;
                    cv.Paint(rc.X - 7, rc.Y - 7, rc.X + 7, rc.Y + 7, (x, y) =>
                    {
                        float d = SdEllipse(x, y, rc.X, rc.Y, 5f, 5f);
                        float a = cv.Cov(d);
                        if (a <= 0f) return Vector4.Zero;
                        float nx = (x - rc.X) / 5f, ny = (y - rc.Y) / 5f;
                        float l = Clamp01(0.55f - 0.45f * nx - 0.55f * ny);
                        return V(new Vector3(0.25f, 0.24f, 0.26f) + new Vector3(0.75f) * l * l, a);
                    });
                }
            }
        }

        private static Vector2 Perimeter(float t, out Vector2 normal)
        {
            const float top = 960f, side = 570f, P = 2f * (top + side);
            t %= P; if (t < 0) t += P;
            if (t < top) { normal = new Vector2(0, -1); return new Vector2(20 + t, 50); }
            t -= top;
            if (t < side) { normal = new Vector2(1, 0); return new Vector2(980, 50 + t); }
            t -= side;
            if (t < top) { normal = new Vector2(0, 1); return new Vector2(980 - t, 620); }
            t -= top;
            normal = new Vector2(-1, 0); return new Vector2(20, 620 - t);
        }

        private static void Roots(Canvas cv, Random rng)
        {
            Vector3 rootA = new Vector3(0.30f, 0.14f, 0.29f), rootB = new Vector3(0.36f, 0.21f, 0.13f);
            // Mas raices cerca de las esquinas de las calabazas (arriba-izq. y abajo-der.).
            float[] starts = { -60, 40, 140, 820, 880, 1000, 1100, 1300, 1480, 1560, 1700, 2040, 2200, 2480, 2640, 2860, 2990, 3010 };
            var thorns = new List<Vector2[]>();
            for (int r = 0; r < starts.Length; r++)
            {
                float t0 = starts[r] + (float)(rng.NextDouble() * 60 - 30);
                float L = 220f + (float)rng.NextDouble() * 380f;
                float dir = rng.Next(2) == 0 ? -1f : 1f;
                float amp = 6f + (float)rng.NextDouble() * 10f, lam = 30f + (float)rng.NextDouble() * 40f, ph = (float)(rng.NextDouble() * 6.28);
                float bias = (float)(rng.NextDouble() * 18 - 6);
                float r0 = 5.5f + (float)rng.NextDouble() * 4.5f;
                int steps = (int)(L / 5f);
                for (int strand = 0; strand < 2; strand++)
                {
                    var pts = new List<Vector2>(steps + 1); var rad = new List<float>(steps + 1);
                    float sgn = strand == 0 ? 1f : -1f;
                    for (int i = 0; i <= steps; i++)
                    {
                        float s = i * 5f, u = s / L;
                        Vector2 b = Perimeter(t0 + s * dir, out Vector2 nrm);
                        float o = bias + amp * (float)Math.Sin(s / lam + ph) + (Fbm(s / 25f, r * 3.1f, 2, 91) - 0.5f) * 14f;
                        o += sgn * 3.2f * (float)Math.Sin(s / 7f + r);                    // dos hebras retorcidas
                        pts.Add(b + nrm * o);
                        float w = r0 * (1f - 0.85f * u) * 0.62f + 0.6f;
                        rad.Add(w);
                        if (strand == 0 && i > 3 && i % 7 == 3 && u < 0.85f)
                        {
                            // espina hacia fuera o hacia dentro
                            float side = rng.Next(2) == 0 ? 1f : -1f;
                            Vector2 tang = new Vector2(-nrm.Y, nrm.X) * dir;
                            Vector2 basePt = b + nrm * (o + side * w * 0.8f);
                            float len = 7f + (float)rng.NextDouble() * 6f;
                            thorns.Add(new[] { basePt - tang * 2.4f, basePt + tang * 2.4f, basePt + nrm * side * len + tang * 3.5f });
                        }
                    }
                    int seed = r;
                    cv.Stroke(pts, rad, (x, y, a, t) =>
                    {
                        Vector3 baseC = Lerp(rootA, rootB, Fbm(x / 30f, y / 30f, 2, 97 + seed));
                        float light = 0.45f + 0.55f * (1f - a * a) + 0.3f * Math.Max(0f, -a);
                        Vector3 c = baseC * light;
                        if (Math.Abs(a) > 0.82f) c *= 0.4f;                       // contorno
                        return V(c, 1f);
                    });
                }
                // zarcillo enroscado al final de algunas raices
                if (r % 3 == 0)
                {
                    Vector2 e = Perimeter(t0 + L * dir, out Vector2 n2);
                    Vector2 c0 = e + n2 * (bias + 4f);
                    var pts = new List<Vector2>(); var rad = new List<float>();
                    for (int i = 0; i <= 40; i++)
                    {
                        float u = i / 40f, ang = u * 10f + r, rr = 14f * (1f - u) + 1.5f;
                        pts.Add(c0 + new Vector2((float)Math.Cos(ang), (float)Math.Sin(ang)) * rr);
                        rad.Add(2.2f * (1f - u) + 0.5f);
                    }
                    cv.Stroke(pts, rad, (x, y, a, t) => V(rootA * (0.5f + 0.5f * (1f - a * a)), 1f));
                }
            }
            foreach (Vector2[] th in thorns)
                FillPoly(cv, th, (x, y, d) => V(new Vector3(0.17f, 0.08f, 0.15f) * (d > -0.8f ? 0.6f : 1.2f), 1f));
        }

        // ================================================================== cartel de madera / placas

        private static Canvas MakeSign(float k, float w, float h, float border, bool rivets)
        {
            Canvas cv = Canvas.Design(k, w, h);
            float m = 2f, cut = h * 0.16f;
            Vector2[] shape = P(cut + m, m, w - cut - m, m, w - m, h / 2f, w - cut - m, h - m, cut + m, h - m, m, h / 2f);
            FillPoly(cv, shape, (x, y, d) =>
            {
                float grain = Fbm(x / 110f, y / 5f, 4, 201), knot = Fbm(x / 14f, y / 14f, 3, 203);
                Vector3 wood = new Vector3(0.43f, 0.25f, 0.12f) * (0.62f + 0.6f * grain) * (0.9f + 0.2f * knot);
                wood *= 1.1f - 0.35f * (y / h);
                if (d > -border)
                {
                    Vector3 br = Bronze * (1.15f - 0.55f * (y / h)) * (0.85f + 0.3f * Fbm(x / 6f, y / 6f, 2, 205));
                    if (d > -1.6f) br *= 0.35f;                         // contorno
                    else if (d < -border + 1.6f) br *= 0.55f;           // ranura interior
                    else if (y < h * 0.3f) br *= 1.2f;
                    return V(br, 1f);
                }
                if (d > -border - 2.5f) wood *= 0.6f;                   // sombra del marco
                return V(wood, 1f);
            });
            if (rivets)
                foreach (float rx in new[] { cut + 12f, w - cut - 12f })
                    foreach (float ry in new[] { h * 0.5f })
                    {
                        cv.Paint(rx - 8, ry - 8, rx + 8, ry + 8, (x, y) =>
                        {
                            float d = SdEllipse(x, y, rx, ry, 6f, 6f);
                            float a = cv.Cov(d);
                            if (a <= 0f) return Vector4.Zero;
                            float nx = (x - rx) / 6f, ny = (y - ry) / 6f;
                            float l = Clamp01(0.6f - 0.5f * nx - 0.6f * ny);
                            return V(Bronze * (0.45f + 0.9f * l) + new Vector3(0.4f) * l * l * l, a);
                        });
                    }
            return cv;
        }

        // ================================================================== pestana de tela

        private static Canvas MakeTab(float k, bool active)
        {
            float w = TabSize.Width, h = TabSize.Height;
            Canvas cv = Canvas.Design(k, w, h);
            Vector2[] shape = P(2, 0, w - 2, 0, w - 2, h - 2, w - 16, h - 11, 16, h - 11, 2, h - 2);
            Vector3 top = active ? new Vector3(1.0f, 0.68f, 0.22f) : new Vector3(0.17f, 0.23f, 0.44f);
            Vector3 bot = active ? new Vector3(0.80f, 0.36f, 0.05f) : new Vector3(0.07f, 0.09f, 0.23f);
            Vector3 trim = active ? new Vector3(1.0f, 0.86f, 0.45f) : new Vector3(0.55f, 0.60f, 0.78f);
            FillPoly(cv, shape, (x, y, d) =>
            {
                Vector3 c = Lerp(top, bot, Clamp01(y / h));
                float weave = 0.93f + 0.07f * (float)(Math.Sin(x * k * 1.4) * Math.Sin(y * k * 1.4));
                c *= weave * (0.9f + 0.2f * Fbm(x / 20f, y / 6f, 2, active ? 301 : 303));
                float spec = (float)Math.Exp(-Math.Pow((y - 13f) / 5f, 2));
                c += new Vector3(1f, 0.95f, 0.8f) * spec * (active ? 0.34f : 0.07f);    // brillo especular
                if (y > 3f && y < 6f) c = Lerp(c, trim, 0.85f);                         // hilo dorado
                if (Math.Abs(y - (h - 17f)) < 0.9f && ((int)(x / 6f) & 1) == 0) c = Lerp(c, trim, 0.6f); // pespunte
                if (d > -1.4f) c *= 0.5f;
                return V(c, 1f);
            });
            return cv;
        }

        // ================================================================== hueco del valor y flecha

        private static Canvas MakeSlot(float k)
        {
            float w = SlotSize.Width, h = SlotSize.Height;
            Canvas cv = Canvas.Design(k, w, h);
            cv.Paint(0, 0, w, h, (x, y) =>
            {
                float d = SdRoundRect(x, y, w / 2f, h / 2f, w / 2f - 1f, h / 2f - 1f, 12f);
                float a = cv.Cov(d);
                if (a <= 0f) return Vector4.Zero;
                Vector3 c = new Vector3(0.84f, 0.72f, 0.51f) * (0.88f + 0.16f * Fbm(x / 25f, y / 25f, 3, 401));
                c *= 1f - 0.35f * (1f - Smooth(0f, 9f, -d)) * (y < h * 0.5f ? 1f : 0.45f);   // sombra interior
                if (d > -1.6f) c = new Vector3(0.40f, 0.25f, 0.12f);
                return V(c, a);
            });
            return cv;
        }

        private static Canvas MakeArrow(float k)
        {
            float s = ArrowSize, r = s / 2f - 2f, c0 = s / 2f;
            Canvas cv = Canvas.Design(k, s, s);
            cv.Paint(0, 0, s, s, (x, y) =>
            {
                float d = SdEllipse(x, y, c0, c0, r, r);
                float a = cv.Cov(d);
                if (a <= 0f) return Vector4.Zero;
                float nx = (x - c0) / r, ny = (y - c0) / r, nz = (float)Math.Sqrt(Math.Max(0f, 1f - nx * nx - ny * ny));
                float diff = Clamp01(-0.5f * nx - 0.6f * ny + 0.62f * nz);
                float spec = (float)Math.Pow(Clamp01(-0.35f * nx - 0.45f * ny + 0.82f * nz), 24);
                Vector3 c = Bronze * (0.3f + 0.85f * diff) + new Vector3(0.6f) * spec;
                if (d > -2.6f) c *= 0.4f;
                return V(c, a);
            });
            FillPoly(cv, P(18, 13, 34, 23, 18, 33), (x, y, d) => V(d > -1.2f ? new Vector3(0.12f, 0.06f, 0.02f) : new Vector3(0.26f, 0.14f, 0.05f), 1f));
            return cv;
        }

        // ================================================================== calabaza, halo, murcielago

        private static Canvas MakePumpkin()
        {
            var cv = new Canvas(256, 256, 1f);
            Vector3 orange = new Vector3(0.98f, 0.50f, 0.07f);
            float[][] lobes = { new[] { -64f, 56f, 76f, 0.70f }, new[] { 64f, 56f, 76f, 0.70f }, new[] { -32f, 60f, 86f, 0.86f }, new[] { 32f, 60f, 86f, 0.86f }, new[] { 0f, 56f, 90f, 1f } };
            foreach (float[] l in lobes)
            {
                float lx = 128f + l[0], lrx = l[1], lry = l[2], sh = l[3];
                cv.Paint(lx - lrx - 2, 150 - lry * 0.8f - 2, lx + lrx + 2, 150 + lry * 0.8f + 2, (x, y) =>
                {
                    float d = SdEllipse(x, y, lx, 150f, lrx, lry * 0.8f);
                    float a = cv.Cov(d);
                    if (a <= 0f) return Vector4.Zero;
                    float nx = (x - lx) / lrx, ny = (y - 150f) / (lry * 0.8f);
                    float light = (1f - 0.55f * nx * nx) * (1f - 0.35f * Math.Max(0f, ny)) * (1.05f - 0.15f * ny);
                    Vector3 c = orange * sh * light;
                    float hl = (nx + 0.35f) * (nx + 0.35f) + (ny + 0.5f) * (ny + 0.5f);
                    if (hl < 0.05f) c += new Vector3(0.25f, 0.18f, 0.08f) * (1f - hl / 0.05f);
                    if (d > -2.5f) c *= 0.5f;
                    return V(c, a);
                });
            }
            FillPoly(cv, P(116, 84, 136, 84, 142, 52, 156, 34, 148, 28, 126, 48), (x, y, d) =>
                V(new Vector3(0.34f, 0.37f, 0.14f) * (d > -1.8f ? 0.5f : 1f + 0.2f * (float)Math.Sin(x * 0.6)), 1f));
            Vector2[][] holes =
            {
                P(70, 132, 108, 132, 91, 102), P(148, 132, 186, 132, 165, 102), P(118, 158, 138, 158, 128, 142),
                P(64, 172, 88, 182, 98, 170, 110, 188, 128, 176, 146, 188, 158, 170, 168, 182, 192, 172, 178, 204, 150, 218, 128, 222, 106, 218, 78, 204),
            };
            foreach (Vector2[] hole in holes)
            {
                FillPoly(cv, hole, (x, y, d) => V(new Vector3(0.30f, 0.09f, 0.02f), 1f), 3.5f);     // grosor tallado
                FillPoly(cv, hole, (x, y, d) => V(Lerp(new Vector3(1f, 0.95f, 0.55f), new Vector3(1f, 0.55f, 0.06f), Smooth(-12f, 0f, d)), 1f));
            }
            return cv;
        }

        private static Canvas MakeGlow()
        {
            var cv = new Canvas(128, 128, 1f);
            cv.Paint(0, 0, 128, 128, (x, y) =>
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(64f)) / 64f;
                float a = Clamp01(1f - r); a *= a;
                return new Vector4(1f, 1f, 1f, a);
            });
            return cv;
        }

        // ================================================================== boton de engranaje (abre el grimorio)

        /// <summary>Boton circular azul acero oscuro, como los del HUD: aro metalico, cara abombada y brillo especular arriba.</summary>
        private static Canvas MakeGearButton()
        {
            const float S = 256f, c = 128f, R = 124f;
            var cv = new Canvas(256, 256, 1f);
            cv.Paint(0, 0, S, S, (x, y) =>
            {
                float d = SdEllipse(x, y, c, c, R, R);
                float a = cv.Cov(d);
                if (a <= 0f) return Vector4.Zero;
                float nx = (x - c) / R, ny = (y - c) / R, r = (float)Math.Sqrt(nx * nx + ny * ny);
                Vector3 col;
                if (r > 0.80f)
                {
                    // Aro metalico con bisel: claro arriba-izquierda, oscuro abajo-derecha.
                    float bev = Clamp01(0.5f - 0.5f * (nx + ny) * 0.75f);
                    col = Lerp(new Vector3(0.10f, 0.13f, 0.20f), new Vector3(0.62f, 0.70f, 0.82f), bev * bev);
                    if (r > 0.965f) col *= 0.35f;                     // contorno oscuro exterior
                    else if (r < 0.825f) col *= 0.45f;                // ranura entre aro y cara
                }
                else
                {
                    float nz = (float)Math.Sqrt(Math.Max(0f, 1f - (r / 0.8f) * (r / 0.8f)));
                    float diff = Clamp01(0.35f - 0.35f * nx / 0.8f - 0.45f * ny / 0.8f + 0.55f * nz);
                    col = Lerp(new Vector3(0.05f, 0.08f, 0.15f), new Vector3(0.17f, 0.27f, 0.42f), diff);
                    col *= 0.94f + 0.06f * Fbm(x / 9f, y / 9f, 2, 611);
                    // Brillo especular en la parte superior (elipse suave).
                    float hx = nx / 0.55f, hy = (ny + 0.42f) / 0.25f;
                    float spec = Clamp01(1f - (hx * hx + hy * hy));
                    col += new Vector3(0.55f, 0.65f, 0.80f) * spec * spec * 0.55f;
                    // Halo celeste en el borde inferior de la cara (luz rebotada, como los botones del HUD).
                    col += new Vector3(0.10f, 0.35f, 0.55f) * Smooth(0.55f, 0.79f, r) * Clamp01(ny + 0.2f) * 0.5f;
                }
                return V(col, a);
            });
            return cv;
        }

        /// <summary>Engranaje dorado de 9 dientes con agujero central (textura aparte para poder girarlo).</summary>
        private static Canvas MakeGearIcon()
        {
            const float c = 128f;
            var cv = new Canvas(256, 256, 1f);
            const int teeth = 9;
            const float rBody = 74f, rTooth = 100f, rHole = 30f;
            cv.Paint(0, 0, 256, 256, (x, y) =>
            {
                float dx = x - c, dy = y - c, r = (float)Math.Sqrt(dx * dx + dy * dy);
                float ang = (float)Math.Atan2(dy, dx);
                // Dientes trapezoidales: distancia angular al diente mas cercano.
                float seg = MathHelper.TwoPi / teeth;
                float local = ang - seg * (float)Math.Round(ang / seg);
                float halfW = (r > rBody ? MathHelper.Lerp(0.30f, 0.21f, Clamp01((r - rBody) / (rTooth - rBody))) : 0.30f) * seg;
                float toothEdge = (Math.Abs(local) - halfW) * r;      // >0 fuera del diente (en px aprox.)
                float dOuter = Math.Min(r - rBody, Math.Max(r - rTooth, toothEdge));
                float d = Math.Max(dOuter, rHole - r);
                float a = Clamp01(0.5f - d);
                if (a <= 0f) return Vector4.Zero;
                // Oro con bisel: el borde mas claro arriba-izquierda, sombra abajo-derecha.
                float edge = Clamp01(-d / 9f);
                float lx = dx / Math.Max(1f, r), ly = dy / Math.Max(1f, r);
                float light = 0.62f + 0.38f * (-0.6f * lx - 0.8f * ly) * (r < rHole + 10f ? -1f : 1f) * (1f - edge);
                Vector3 gold = new Vector3(1.00f, 0.78f, 0.30f) * (0.55f + 0.6f * light);
                gold += new Vector3(0.30f, 0.25f, 0.12f) * Clamp01(1f - Math.Abs(r - 52f) / 6f) * 0.5f;   // anillo grabado
                if (d > -2.2f) gold *= 0.45f;                                                          // contorno
                return V(gold, a);
            });
            return cv;
        }

        /// <summary>Icono de "descargar" en el mismo oro biselado que el engranaje: flecha hacia abajo sobre una bandeja.</summary>
        private static Canvas MakeUpdateIcon()
        {
            var cv = new Canvas(256, 256, 1f);
            Func<float, float, float, Vector4> gold = (x, y, d) =>
            {
                float edge = Clamp01(-d / 9f);
                float light = 0.62f + 0.38f * (-0.6f * (x - 128f) / 128f - 0.8f * (y - 128f) / 128f) * (1f - edge * 0.5f);
                Vector3 g = new Vector3(1.00f, 0.78f, 0.30f) * (0.55f + 0.6f * light);
                if (d > -2.2f) g *= 0.45f; // contorno
                return V(g, 1f);
            };
            FillPoly(cv, P(106, 30, 150, 30, 150, 106, 190, 106, 128, 170, 66, 106, 106, 106), gold);     // flecha
            FillPoly(cv, P(44, 146, 70, 146, 70, 192, 186, 192, 186, 146, 212, 146, 212, 218, 44, 218), gold); // bandeja
            return cv;
        }

        /// <summary>Insignia "hay novedades": gota naranja-roja brillante con aro oscuro y reflejo.</summary>
        private static Canvas MakeBadge()
        {
            const float c = 32f, R = 29f;
            var cv = new Canvas(64, 64, 1f);
            cv.Paint(0, 0, 64, 64, (x, y) =>
            {
                float d = SdEllipse(x, y, c, c, R, R);
                float a = cv.Cov(d);
                if (a <= 0f) return Vector4.Zero;
                float nx = (x - c) / R, ny = (y - c) / R;
                Vector3 col = Lerp(new Vector3(0.80f, 0.10f, 0.02f), new Vector3(1.00f, 0.58f, 0.10f), Clamp01(0.55f - 0.6f * ny));
                float hx = nx / 0.55f, hy = (ny + 0.45f) / 0.28f;
                float spec = Clamp01(1f - (hx * hx + hy * hy));
                col += new Vector3(1f, 0.95f, 0.8f) * spec * spec * 0.7f;
                if (d > -3f) col *= 0.40f; // aro oscuro para que destaque sobre cualquier fondo
                return V(col, a);
            });
            return cv;
        }

        private static Canvas MakeBat(bool wingsUp)
        {
            var cv = new Canvas(128, 72, 1f);
            Vector3 body = new Vector3(0.10f, 0.06f, 0.13f);
            Vector2[] left = wingsUp
                ? P(58, 34, 44, 12, 26, 2, 16, 8, 22, 16, 26, 14, 30, 24, 36, 22, 42, 32, 50, 30, 58, 44)
                : P(58, 32, 38, 20, 14, 16, 2, 26, 10, 31, 18, 29, 24, 39, 32, 35, 40, 45, 48, 39, 58, 46);
            var right = new Vector2[left.Length];
            for (int i = 0; i < left.Length; i++) right[i] = new Vector2(128f - left[i].X, left[i].Y);
            Func<float, float, float, Vector4> sh = (x, y, d) => V(body * (d > -1.2f ? 2.2f : 1f), 1f);
            FillPoly(cv, left, sh); FillPoly(cv, right, sh);
            FillPoly(cv, P(57, 20, 60, 6, 63, 18), sh); FillPoly(cv, P(65, 18, 68, 6, 71, 20), sh);
            cv.Paint(48, 10, 80, 60, (x, y) =>
            {
                float d = Math.Min(SdEllipse(x, y, 64, 40, 11, 15), SdEllipse(x, y, 64, 24, 9, 8));
                float a = cv.Cov(d);
                return a <= 0f ? Vector4.Zero : V(body * (d > -1.2f ? 2.2f : 1f), a);
            });
            foreach (float ex in new[] { 60f, 68f })
                cv.Paint(ex - 3, 20, ex + 3, 26, (x, y) => { float a = cv.Cov(SdEllipse(x, y, ex, 23, 1.8f, 1.8f)); return V(new Vector3(1f, 0.85f, 0.3f), a); });
            return cv;
        }
    }
}
