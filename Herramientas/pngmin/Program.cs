// Recomprime PNG de color real SIN pérdida (filtros por fila + deflate máximo). Los de paleta no se tocan.
// Los píxeles se comprueban uno a uno antes de sustituir el archivo.  pngmin <carpeta>
using System; using System.Buffers.Binary; using System.IO; using System.IO.Compression; using System.Linq; using System.Threading.Tasks; using StbImageSharp;
static class P {
    static uint[] T = Enumerable.Range(0, 256).Select(n => { uint c = (uint)n; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1; return c; }).ToArray();
    static void Trozo(Stream s, string t, byte[] d) { var b = new byte[4]; BinaryPrimitives.WriteInt32BigEndian(b, d.Length); s.Write(b); var n = System.Text.Encoding.ASCII.GetBytes(t); s.Write(n); s.Write(d); uint c = 0xFFFFFFFF; foreach (byte x in n) c = T[(c ^ x) & 255] ^ (c >> 8); foreach (byte x in d) c = T[(c ^ x) & 255] ^ (c >> 8); BinaryPrimitives.WriteUInt32BigEndian(b, ~c); s.Write(b); }
    static byte[] Codificar(byte[] px, int w, int h, bool alfa, int modo) {
        int bpp = alfa ? 4 : 3, st = w * bpp; var cur = new byte[st]; var ant = new byte[st]; var f = new byte[st]; var best = new byte[st]; using var ms = new MemoryStream();
        using (var z = new ZLibStream(ms, CompressionLevel.SmallestSize, true)) for (int y = 0; y < h; y++) {
            for (int x = 0; x < w; x++) { int o = (y * w + x) * 4; bool v = px[o + 3] == 0; for (int k = 0; k < bpp; k++) cur[x * bpp + k] = v ? (byte)0 : px[o + k]; }
            long mj = long.MaxValue; int tipo = 0;
            foreach (int m in modo < 0 ? new[] { 0, 1, 2, 3, 4 } : new[] { modo }) {
                long s = 0; for (int i = 0; i < st; i++) { int a = i >= bpp ? cur[i - bpp] : 0, b = ant[i], c = i >= bpp ? ant[i - bpp] : 0, p;
                    if (m == 0) p = 0; else if (m == 1) p = a; else if (m == 2) p = b; else if (m == 3) p = (a + b) >> 1; else { int e = a + b - c, pa = Math.Abs(e - a), pb = Math.Abs(e - b), pc = Math.Abs(e - c); p = pa <= pb && pa <= pc ? a : pb <= pc ? b : c; }
                    byte r = (byte)(cur[i] - p); f[i] = r; s += r < 128 ? r : 256 - r; }
                if (s < mj) { mj = s; tipo = m; Buffer.BlockCopy(f, 0, best, 0, st); } }
            z.WriteByte((byte)tipo); z.Write(best); (cur, ant) = (ant, cur); }
        using var o2 = new MemoryStream(); o2.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }); var ih = new byte[13]; BinaryPrimitives.WriteInt32BigEndian(ih, w); BinaryPrimitives.WriteInt32BigEndian(ih.AsSpan(4), h); ih[8] = 8; ih[9] = (byte)(alfa ? 6 : 2);
        Trozo(o2, "IHDR", ih); Trozo(o2, "IDAT", ms.ToArray()); Trozo(o2, "IEND", Array.Empty<byte>()); return o2.ToArray(); }
    // Igual que HdTextures.DownsampleBytes: promedio 2x2 sobre alfa premultiplicado.  pngmin mitad <entrada> <salida>
    static void Mitad(string e, string s) {
        var i = ImageResult.FromMemory(File.ReadAllBytes(e), ColorComponents.RedGreenBlueAlpha); int w = i.Width, h = i.Height, nw = w / 2, nh = h / 2; var d = i.Data; var r = new byte[nw * nh * 4];
        for (int k = 0; k < d.Length; k += 4) { float f = d[k + 3] / 255f; for (int c = 0; c < 3; c++) d[k + c] = (byte)(d[k + c] * f + 0.5f); }
        for (int y = 0; y < nh; y++) for (int x = 0; x < nw; x++) { int p = (y * 2 * w + x * 2) * 4, q = p + w * 4, z = (y * nw + x) * 4; for (int c = 0; c < 4; c++) r[z + c] = (byte)((d[p + c] + d[p + 4 + c] + d[q + c] + d[q + 4 + c] + 2) >> 2);
            int al = r[z + 3]; if (al == 0) r[z] = r[z + 1] = r[z + 2] = 0; else for (int c = 0; c < 3; c++) r[z + c] = (byte)Math.Min(255, (r[z + c] * 255 + al / 2) / al); }
        File.WriteAllBytes(s, Codificar(r, nw, nh, true, 4)); Console.WriteLine($"{Path.GetFileName(s)} {nw}x{nh}"); }
    static void Main(string[] a) {
        if (a[0] == "mitad") { Mitad(a[1], a[2]); return; }
        var fs = Directory.GetFiles(a[0], "*.png", SearchOption.AllDirectories).OrderByDescending(f => new FileInfo(f).Length).ToArray(); object l = new();
        Parallel.ForEach(fs, new ParallelOptions { MaxDegreeOfParallelism = 6 }, f => {
            var b = File.ReadAllBytes(f); if (b[0] != 137 || b[25] == 3) return; var i = ImageResult.FromMemory(b, ColorComponents.RedGreenBlueAlpha); bool al = false; for (int k = 3; k < i.Data.Length; k += 4) if (i.Data[k] != 255) { al = true; break; }
            byte[] r = null; foreach (int m in new[] { -1, 4 }) { var c = Codificar(i.Data, i.Width, i.Height, al, m); if (r == null || c.Length < r.Length) r = c; }
            if (r.Length >= b.Length) return; var v = ImageResult.FromMemory(r, ColorComponents.RedGreenBlueAlpha);
            for (int k = 0; k < i.Data.Length; k += 4) if (i.Data[k + 3] != v.Data[k + 3] || (i.Data[k + 3] != 0 && (i.Data[k] != v.Data[k] || i.Data[k + 1] != v.Data[k + 1] || i.Data[k + 2] != v.Data[k + 2]))) throw new Exception("difiere " + f);
            File.WriteAllBytes(f, r); lock (l) Console.WriteLine($"{Path.GetFileName(f),-24} {b.Length / 1024} -> {r.Length / 1024} KB"); }); }
}
