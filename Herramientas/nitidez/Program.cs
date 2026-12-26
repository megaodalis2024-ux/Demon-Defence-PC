// Prepara las láminas de un lote antes de ensamblar:  nitidez <layout.json> <entrada> <salida>
//  - Si la lámina tiene menos píxeles que su hueco del atlas, la amplía con Lanczos-3 (sigue siendo cuadrada).
//  - Enfoca a la escala del atlas. El resultado se limita al mínimo/máximo del vecindario: no puede crear halos,
//    ni tonos nuevos, ni detalle que no estuviera. Los planos y el fondo (variación < 2) quedan intactos.
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Imaging; using System.IO; using System.Linq; using System.Runtime.InteropServices; using System.Text.Json; using System.Threading.Tasks;
static class P {
    static float[][] Leer(string f, out int w, out int h) { using var b0 = new Bitmap(f); w = b0.Width; h = b0.Height; var d = b0.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb); var r = new[] { new float[w * h], new float[w * h], new float[w * h] }; var l = new byte[d.Stride]; for (int y = 0; y < h; y++) { Marshal.Copy(d.Scan0 + y * d.Stride, l, 0, d.Stride); for (int x = 0; x < w; x++) for (int c = 0; c < 3; c++) r[c][y * w + x] = l[x * 3 + c]; } b0.UnlockBits(d); return r; }
    static void Guardar(float[][] r, int w, int h, string f) { using var b = new Bitmap(w, h, PixelFormat.Format24bppRgb); var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb); var l = new byte[d.Stride]; for (int y = 0; y < h; y++) { for (int x = 0; x < w; x++) for (int c = 0; c < 3; c++) l[x * 3 + c] = (byte)Math.Clamp(r[c][y * w + x] + 0.5f, 0, 255); Marshal.Copy(l, 0, d.Scan0 + y * d.Stride, d.Stride); } b.UnlockBits(d); b.Save(f, ImageFormat.Png); }
    static float[] Lanczos(float[] s, int w, int h, int nw, int nh) {
        static (int[] i, float[] k) Pesos(int n, int m) { var idx = new int[m * 6]; var k = new float[m * 6]; double e = (double)n / m; for (int x = 0; x < m; x++) { double c = (x + 0.5) * e - 0.5; int a = (int)Math.Floor(c) - 2; double t = 0; var q = new double[6]; for (int j = 0; j < 6; j++) { double z = (c - a - j) * Math.PI; q[j] = Math.Abs(z) < 1e-9 ? 1 : Math.Abs(z) >= 3 * Math.PI ? 0 : 3 * Math.Sin(z) * Math.Sin(z / 3) / (z * z); t += q[j]; } for (int j = 0; j < 6; j++) { idx[x * 6 + j] = Math.Clamp(a + j, 0, n - 1); k[x * 6 + j] = (float)(q[j] / t); } } return (idx, k); }
        var (ix, kx) = Pesos(w, nw); var (iy, ky) = Pesos(h, nh); var t1 = new float[nw * h]; var r = new float[nw * nh];
        Parallel.For(0, h, y => { for (int x = 0; x < nw; x++) { float v = 0; for (int j = 0; j < 6; j++) v += kx[x * 6 + j] * s[y * w + ix[x * 6 + j]]; t1[y * nw + x] = v; } });
        Parallel.For(0, nh, y => { for (int x = 0; x < nw; x++) { float v = 0; for (int j = 0; j < 6; j++) v += ky[y * 6 + j] * t1[iy[y * 6 + j] * nw + x]; r[y * nw + x] = v; } }); return r; }
    static float[] Gauss(float[] s, int w, int h, double sg) { int R = (int)Math.Ceiling(sg * 3); var k = Enumerable.Range(-R, 2 * R + 1).Select(i => Math.Exp(-i * i / (2 * sg * sg))).ToArray(); double t = k.Sum(); var q = k.Select(v => (float)(v / t)).ToArray(); var a = new float[w * h]; var b = new float[w * h];
        Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float v = 0; for (int j = -R; j <= R; j++) v += q[j + R] * s[y * w + Math.Clamp(x + j, 0, w - 1)]; a[y * w + x] = v; } });
        Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float v = 0; for (int j = -R; j <= R; j++) v += q[j + R] * a[Math.Clamp(y + j, 0, h - 1) * w + x]; b[y * w + x] = v; } }); return b; }
    static float[] Extremo(float[] s, int w, int h, int R, bool max) { var a = new float[w * h]; var b = new float[w * h]; Func<float, float, float> f = max ? MathF.Max : MathF.Min;
        Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float v = s[y * w + x]; for (int j = -R; j <= R; j++) v = f(v, s[y * w + Math.Clamp(x + j, 0, w - 1)]); a[y * w + x] = v; } });
        Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float v = a[y * w + x]; for (int j = -R; j <= R; j++) v = f(v, a[Math.Clamp(y + j, 0, h - 1) * w + x]); b[y * w + x] = v; } }); return b; }
    static float[] Luz(float[][] c) { var l = new float[c[0].Length]; for (int i = 0; i < l.Length; i++) l[i] = .114f * c[0][i] + .587f * c[1][i] + .299f * c[2][i]; return l; }
    // Nitidez a la escala del atlas: energía de detalle fino entre energía de bordes.
    static double Medir(float[] l, int w, int h, double s) { var a = Gauss(l, w, h, 0.5 * s); var b = Gauss(l, w, h, 1.0 * s); double e1 = 0, e2 = 0; var c = Gauss(l, w, h, 3 * s); for (int i = 0; i < l.Length; i++) { e1 += Math.Abs(a[i] - b[i]); e2 += Math.Abs(a[i] - c[i]); } return e1 / Math.Max(1, e2); }
    static void Main(string[] a) {
        Directory.CreateDirectory(a[2]); var js = JsonDocument.Parse(File.ReadAllText(a[0])).RootElement;
        foreach (var e in js.EnumerateArray()) {
            var n = Path.GetFileNameWithoutExtension(e.GetProperty("File").GetString()); var f = Directory.GetFiles(a[1], n + ".jp*g").FirstOrDefault(); if (f == null) continue;
            bool gr = e.GetProperty("Type").GetString() == "grid_2x2"; double hueco = gr ? 456 : 944, s = double.MaxValue; foreach (var it in e.GetProperty("Items").EnumerateArray()) { double W = it.GetProperty("W").GetDouble(), H = it.GetProperty("H").GetDouble(); if (W * H < 8000 && e.GetProperty("Items").GetArrayLength() > 1) continue; s = Math.Min(s, hueco / Math.Max(W, H)); }
            var c = Leer(f, out int w, out int h); s *= w / 1024.0; string amp = ""; if (s < 1) { int nw = (int)Math.Ceiling(w / s); for (int k = 0; k < 3; k++) c[k] = Lanczos(c[k], w, h, nw, nw); amp = $" ampliada {w}->{nw}"; w = h = nw; s = 1; }
            var l = Luz(c); double antes = Medir(l, w, h, s); var g = Gauss(l, w, h, 0.75 * s); int R = Math.Max(1, (int)Math.Round(0.6 * s)); var mn = Extremo(l, w, h, R, false); var mx = Extremo(l, w, h, R, true); float k0 = amp != "" ? 1.1f : 0.8f;
            for (int i = 0; i < l.Length; i++) { float d = l[i] - g[i], m = MathF.Abs(d); d = m < 2 ? 0 : MathF.Sign(d) * (m - 2); float v = Math.Clamp(l[i] + k0 * d, mn[i], mx[i]) - l[i]; if (v != 0) for (int q = 0; q < 3; q++) c[q][i] = Math.Clamp(c[q][i] + v, 0, 255); }
            double des = Medir(Luz(c), w, h, s); Guardar(c, w, h, Path.Combine(a[2], n + ".png")); Console.WriteLine($"{n,-24} x{s:0.00} nitidez {antes:0.000} -> {des:0.000} (+{(des / antes - 1) * 100:0} %){amp}"); }
    }
}
