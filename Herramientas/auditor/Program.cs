// Auditoría de atlas PNG. No modifica nada.
//   auditor alfa  <carpetaOriginal> <carpetaNueva> [nombre...]   silueta, huecos y restos frente al original
//   auditor calidad <carpetaAntes> <carpetaDespues> [nombre...]  pérdida causada por la compresión
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StbImageSharp;

static class P
{
    static ImageResult Leer(string f) => ImageResult.FromMemory(File.ReadAllBytes(f), ColorComponents.RedGreenBlueAlpha);

    static int Main(string[] a)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string modo = a[0], ra = a[1], rb = a[2];
        var filtro = new HashSet<string>(a.Skip(3), StringComparer.OrdinalIgnoreCase);
        var pares = Directory.GetFiles(rb, "*.png", SearchOption.AllDirectories)
            .Select(f => (n: Path.GetRelativePath(rb, f), b: f, a: Path.Combine(ra, Path.GetRelativePath(rb, f))))
            .Where(x => File.Exists(x.a) && (filtro.Count == 0 || filtro.Contains(Path.GetFileNameWithoutExtension(x.n)))).ToArray();
        var res = new string[pares.Length];
        Parallel.For(0, pares.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            try { res[i] = modo == "alfa" ? Alfa(pares[i].a, pares[i].b) : Calidad(pares[i].a, pares[i].b); }
            catch (Exception e) { res[i] = "ERROR " + e.Message; }
        });
        for (int i = 0; i < pares.Length; i++) Console.WriteLine($"{Path.GetFileNameWithoutExtension(pares[i].n),-22} {res[i]}");
        return 0;
    }

    static string Alfa(string fo, string fn)
    {
        var o = Leer(fo); var n = Leer(fn);
        int w = n.Width, h = n.Height;
        byte Ao(int x, int y) => o.Data[((y * o.Height / h) * o.Width + x * o.Width / w) * 4 + 3];
        // Interior sólido del original: opaco en un radio de 6 px.
        var solido = new bool[w * h]; var vacio = new bool[w * h];
        var ao = new byte[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) ao[y * w + x] = Ao(x, y);
        const int R = 6;
        var filaMin = new byte[w * h]; var filaMax = new byte[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            byte mi = 255, ma = 0;
            for (int k = Math.Max(0, x - R); k <= Math.Min(w - 1, x + R); k++) { byte v = ao[y * w + k]; if (v < mi) mi = v; if (v > ma) ma = v; }
            filaMin[y * w + x] = mi; filaMax[y * w + x] = ma;
        }
        long nSol = 0, hueco = 0, flojo = 0, resto = 0, restoOscuro = 0;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            byte mi = 255, ma = 0;
            for (int k = Math.Max(0, y - R); k <= Math.Min(h - 1, y + R); k++) { byte v = filaMin[k * w + x]; if (v < mi) mi = v; v = filaMax[k * w + x]; if (v > ma) ma = v; }
            int p = (y * w + x) * 4; byte an = n.Data[p + 3];
            if (mi >= 250) { nSol++; if (an < 128) hueco++; else if (an < 245) flojo++; }
            else if (ma <= 2 && an > 24) { resto++; if (n.Data[p] + n.Data[p + 1] + n.Data[p + 2] < 150) restoOscuro++; }
        }
        return $"{w}x{h} orig {o.Width}x{o.Height} | interior {nSol,9} huecos {hueco,6} ({100.0 * hueco / Math.Max(1, nSol):0.000}%) semitransp {flojo,7} | fuera de silueta {resto,6} (oscuros {restoOscuro})"
            + (Math.Abs((double)w / o.Width - (double)h / o.Height) > 0.001 ? " PROPORCION DISTINTA" : "");
    }

    static string Calidad(string fa, string fb)
    {
        var x = Leer(fa); var y = Leer(fb);
        if (x.Width != y.Width || x.Height != y.Height) return $"TAMAÑO DISTINTO {x.Width}x{x.Height} -> {y.Width}x{y.Height}";
        double se = 0; long n = 0, opacoPerdido = 0, agujeros = 0, aparecidos = 0; int maxA = 0; double seA = 0;
        var d = x.Data; var e = y.Data;
        // Peor bloque de 64x64: la media de un atlas entero puede esconder un sprite estropeado.
        int bw = (x.Width + 63) / 64, bh = (x.Height + 63) / 64; var bse = new double[bw * bh]; var bn = new long[bw * bh];
        for (int p = 0, i = 0; p < d.Length; p += 4, i++)
        {
            int aa = d[p + 3], ab = e[p + 3];
            if (aa == 0 && ab == 0) continue;
            double s = 0;
            for (int c = 0; c < 3; c++) { double q = (d[p + c] * aa - e[p + c] * ab) / 255.0; s += q * q; }
            se += s; n += 3; int b = (i / x.Width / 64) * bw + (i % x.Width) / 64; bse[b] += s; bn[b] += 3;
            int da = Math.Abs(aa - ab); if (da > maxA) maxA = da; seA += da * da;
            if (aa == 255 && ab < 250) opacoPerdido++;
            if (aa >= 200 && ab < 128) agujeros++;
            if (aa == 0 && ab > 24) aparecidos++;
        }
        double Db(double s, long k) => k == 0 || s == 0 ? 99 : 10 * Math.Log10(255.0 * 255.0 / (s / k));
        double peor = 99; for (int b = 0; b < bse.Length; b++) if (bn[b] > 3000) peor = Math.Min(peor, Db(bse[b], bn[b]));
        long ta = new FileInfo(fa).Length, tb = new FileInfo(fb).Length;
        return $"{ta / 1024,6} -> {tb / 1024,6} KB ({100.0 * (tb - ta) / ta,6:0.0}%) | PSNR {Db(se, n):0.0} dB, peor bloque {peor:0.0} | alfa max {maxA,3} opacos perdidos {opacoPerdido} agujeros {agujeros} aparecidos {aparecidos}";
    }
}
