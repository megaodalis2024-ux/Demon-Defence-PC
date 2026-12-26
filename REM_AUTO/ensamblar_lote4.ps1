# Ensambla el Lote 4 (10 atlas tower_*) a partir de 02_SALIDA_LOTE4.
#  - Coloca cada pieza invirtiendo la transformacion exacta de prepare_lotes_345.ps1 (sin recortar a ojo).
#  - Escudo interior: dentro de la silueta manda el alfa ORIGINAL, asi que el metal oscuro y los
#    cristales no se perforan aunque su color se parezca al fondo #1C2026.
#  - Solo en una banda estrecha del borde se recorta el fondo que haya quedado, y nunca donde el
#    original ya era oscuro.
#  - Cada pieza escribe solo sus propios pixeles; lo que no pertenece al lote queda como en el original.
# No copia nada al juego: solo escribe en 03_ENSAMBLADO_LOTE4 (y las hojas en -Hojas).
param(
    [int]$Lote = 4,
    [string]$Salida = "C:\Dev\DemonDefence\REM_AUTO\03_ENSAMBLADO_LOTE$Lote",
    [string]$Hojas  = "C:\Dev\DemonDefence\REM_AUTO\CHECK_LOTE$Lote",
    [string[]]$Solo = @(),
    # Piezas que se dejan como en el original: este haz salio marron y los otros tres son crema;
    # y la estela del dado (sombra translucida) salio como un cristal claro;
    # y tres estrellitas salieron giradas y no encajan en su silueta.
    [string[]]$MantenerOriginal = @('tower_ufo_g2_c2', 'tower_dice_g9_c2', 'tower_star_g13_c2', 'tower_star_g19_c2', 'tower_star_g19_c3'),
    [double]$Tolerancia = 16
)
$ErrorActionPreference = 'Stop'

Add-Type -ReferencedAssemblies 'System.Drawing' -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

public class Img { public int W, H; public byte[] P; }   // BGRA sin premultiplicar

public class Res4 {
    public string Id; public int Pixeles, Escudo, Recortados, Relleno, Translucidos, Firme; public double IoU, Dx, Dy, FrT;
}

public class Atlas4 {
    const double BR = 28, BG = 32, BB = 38;
    public Img O, N;
    int[] dueno; float[] dist; byte[] maxA;
    int W, H;

    public static Img Leer(string ruta) {
        using (var ms = new MemoryStream(File.ReadAllBytes(ruta)))
        using (var b = new Bitmap(ms)) {
            var r = new Img { W = b.Width, H = b.Height };
            var bd = b.LockBits(new Rectangle(0, 0, r.W, r.H), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            r.P = new byte[r.W * r.H * 4];
            for (int y = 0; y < r.H; y++)
                Marshal.Copy(new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride), r.P, y * r.W * 4, r.W * 4);
            b.UnlockBits(bd);
            return r;
        }
    }

    public static Bitmap ABitmap(Img i) {
        var b = new Bitmap(i.W, i.H, PixelFormat.Format32bppArgb);
        var bd = b.LockBits(new Rectangle(0, 0, i.W, i.H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        for (int y = 0; y < i.H; y++)
            Marshal.Copy(i.P, y * i.W * 4, new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride), i.W * 4);
        b.UnlockBits(bd);
        return b;
    }

    public Atlas4(string rutaOriginal) {
        O = Leer(rutaOriginal); W = O.W; H = O.H;
        N = new Img { W = W, H = H, P = (byte[])O.P.Clone() };
        Islas(); Distancias(); MaximoAlfa(5);
    }

    // Mismas islas que al preparar el lote (alfa > 80, salto de 3 px) + su borde semitransparente.
    void Islas() {
        dueno = new int[W * H];
        var q = new Queue<int>();
        int id = 0;
        for (int i = 0; i < W * H; i++) {
            if (dueno[i] != 0 || O.P[i * 4 + 3] <= 80) continue;
            id++; dueno[i] = id; q.Enqueue(i);
            while (q.Count > 0) {
                int c = q.Dequeue(), cx = c % W, cy = c / W;
                for (int y = Math.Max(0, cy - 3); y <= Math.Min(H - 1, cy + 3); y++)
                    for (int x = Math.Max(0, cx - 3); x <= Math.Min(W - 1, cx + 3); x++) {
                        int n = y * W + x;
                        if (dueno[n] == 0 && O.P[n * 4 + 3] > 80) { dueno[n] = id; q.Enqueue(n); }
                    }
            }
        }
        // El borde semitransparente (alfa 1..80) es de la isla mas cercana que lo toque.
        for (int i = 0; i < W * H; i++) if (dueno[i] != 0) q.Enqueue(i);
        while (q.Count > 0) {
            int c = q.Dequeue(), cx = c % W, cy = c / W;
            for (int k = 0; k < 4; k++) {
                int x = cx + (k == 0 ? 1 : k == 1 ? -1 : 0), y = cy + (k == 2 ? 1 : k == 3 ? -1 : 0);
                if (x < 0 || y < 0 || x >= W || y >= H) continue;
                int n = y * W + x;
                if (dueno[n] == 0 && O.P[n * 4 + 3] > 8) {   // 1..8: velo invisible, se deja como esta
                    dueno[n] = dueno[c]; q.Enqueue(n); }
            }
        }
    }

    // Distancia (chaflan 3-4) de cada pixel opaco al exterior de su silueta.
    void Distancias() {
        dist = new float[W * H];
        for (int i = 0; i < W * H; i++) dist[i] = O.P[i * 4 + 3] < 128 ? 0 : 1e6f;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
            int i = y * W + x; float d = dist[i]; if (d == 0) continue;
            d = Math.Min(d, D(x - 1, y) + 1); d = Math.Min(d, D(x, y - 1) + 1);
            d = Math.Min(d, D(x - 1, y - 1) + 1.4f); d = Math.Min(d, D(x + 1, y - 1) + 1.4f); dist[i] = d;
        }
        for (int y = H - 1; y >= 0; y--) for (int x = W - 1; x >= 0; x--) {
            int i = y * W + x; float d = dist[i]; if (d == 0) continue;
            d = Math.Min(d, D(x + 1, y) + 1); d = Math.Min(d, D(x, y + 1) + 1);
            d = Math.Min(d, D(x + 1, y + 1) + 1.4f); d = Math.Min(d, D(x - 1, y + 1) + 1.4f); dist[i] = d;
        }
    }
    // Alfa maximo alrededor: si no hay nada opaco cerca, la zona es translucida (haz, laser, brillo)
    // y no el borde suavizado de una pieza solida.
    void MaximoAlfa(int r) {
        var t = new byte[W * H]; maxA = new byte[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
            byte m = 0; for (int u = Math.Max(0, x - r); u <= Math.Min(W - 1, x + r); u++) m = Math.Max(m, O.P[(y * W + u) * 4 + 3]);
            t[y * W + x] = m;
        }
        for (int x = 0; x < W; x++) for (int y = 0; y < H; y++) {
            byte m = 0; for (int v = Math.Max(0, y - r); v <= Math.Min(H - 1, y + r); v++) m = Math.Max(m, t[v * W + x]);
            maxA[y * W + x] = m;
        }
    }
    float D(int x, int y) { return x < 0 || y < 0 || x >= W || y >= H ? 0 : dist[y * W + x]; }

    static double Dif(double b, double g, double r) {
        return Math.Sqrt((r - BR) * (r - BR) + (g - BG) * (g - BG) + (b - BB) * (b - BB));
    }

    public Res4 Pieza(Img gen, string id, bool grid, int cell, int X, int Y, int w, int h, double tol, bool claros) {
        // --- transformacion de SaveSingle / SaveGrid2x2
        int tam = grid ? 512 : 1024, pad = grid ? 28 : 40, avail = tam - pad * 2;
        float sc = Math.Min((float)avail / w, (float)avail / h);
        int dw = Math.Max(1, (int)Math.Round(w * sc)), dh = Math.Max(1, (int)Math.Round(h * sc));
        int ox = grid ? cell % 2 * 512 : 0, oy = grid ? cell / 2 * 512 : 0;
        double k = gen.W / 1024.0;
        double x0 = (ox + (tam - dw) / 2) * k, y0 = (oy + (tam - dh) / 2) * k;
        double sx = dw * k / w, sy = dh * k / h;                       // px generados por px de atlas
        int cx0 = (int)(ox * k), cy0 = (int)(oy * k), T = (int)(tam * k);

        // --- isla a la que pertenece la pieza
        var votos = new Dictionary<int, int>();
        for (int y = Y; y < Y + h; y++) for (int x = X; x < X + w; x++) {
            int d = dueno[y * W + x]; if (d == 0 || O.P[(y * W + x) * 4 + 3] <= 80) continue;
            int v; votos.TryGetValue(d, out v); votos[d] = v + 1;
        }
        int isla = 0, mejor = 0;
        foreach (var kv in votos) if (kv.Value > mejor) { mejor = kv.Value; isla = kv.Key; }
        var res = new Res4 { Id = id };
        if (isla == 0) throw new Exception("Sin isla para " + id);

        // --- fondo real de la imagen generada, inundando desde donde el original es transparente
        bool[] fondo = new bool[T * T], cerca = new bool[T * T];
        var q = new Queue<int>();
        for (int v = 0; v < T; v++) for (int u = 0; u < T; u++) {
            int g = ((cy0 + v) * gen.W + cx0 + u) * 4;
            cerca[v * T + u] = Dif(gen.P[g], gen.P[g + 1], gen.P[g + 2]) <= tol;
            if (!cerca[v * T + u]) continue;
            int ax = X + (int)Math.Floor((cx0 + u + 0.5 - x0) / sx), ay = Y + (int)Math.Floor((cy0 + v + 0.5 - y0) / sy);
            bool fuera = ax < 0 || ay < 0 || ax >= W || ay >= H || dueno[ay * W + ax] != isla;
            if (fuera) { fondo[v * T + u] = true; q.Enqueue(v * T + u); }
        }
        while (q.Count > 0) {
            int c = q.Dequeue(), u = c % T, v = c / T;
            if (u > 0 && !fondo[c - 1] && cerca[c - 1]) { fondo[c - 1] = true; q.Enqueue(c - 1); }
            if (u < T - 1 && !fondo[c + 1] && cerca[c + 1]) { fondo[c + 1] = true; q.Enqueue(c + 1); }
            if (v > 0 && !fondo[c - T] && cerca[c - T]) { fondo[c - T] = true; q.Enqueue(c - T); }
            if (v < T - 1 && !fondo[c + T] && cerca[c + T]) { fondo[c + T] = true; q.Enqueue(c + T); }
        }

        // Fondo firme: casi identico a #1C2026 y conectado con el exterior. El metal oscuro tiene
        // textura y no lo cumple; un hueco dejado por la IA al encoger la pieza, si.
        bool[] firme = new bool[T * T];
        for (int c = 0; c < T * T; c++) {
            int u = c % T, v = c / T, g = ((cy0 + v) * gen.W + cx0 + u) * 4;
            bool plano = Dif(gen.P[g], gen.P[g + 1], gen.P[g + 2]) <= 8;
            cerca[c] = plano;
            if (!plano) continue;
            int ax = X + (int)Math.Floor((cx0 + u + 0.5 - x0) / sx), ay = Y + (int)Math.Floor((cy0 + v + 0.5 - y0) / sy);
            if (ax < 0 || ay < 0 || ax >= W || ay >= H || dueno[ay * W + ax] != isla) { firme[c] = true; q.Enqueue(c); }
        }
        while (q.Count > 0) {
            int c = q.Dequeue(), u = c % T, v = c / T;
            if (u > 0 && !firme[c - 1] && cerca[c - 1]) { firme[c - 1] = true; q.Enqueue(c - 1); }
            if (u < T - 1 && !firme[c + 1] && cerca[c + 1]) { firme[c + 1] = true; q.Enqueue(c + 1); }
            if (v > 0 && !firme[c - T] && cerca[c - T]) { firme[c - T] = true; q.Enqueue(c - T); }
            if (v < T - 1 && !firme[c + T] && cerca[c + T]) { firme[c + T] = true; q.Enqueue(c + T); }
        }

        // Pieza translucida (haz, laser): se trata entera igual, sin costuras a mitad.
        int nt = 0, np = 0;
        for (int y = Y; y < Y + h; y++) for (int x = X; x < X + w; x++) {
            int i = y * W + x; if (dueno[i] != isla) continue;
            np++; if (maxA[i] < 245) nt++;
        }
        res.FrT = np > 0 ? (double)nt / np : 0;
        bool translucida = res.FrT > 0.25;

        // --- cobertura y color limpio por pixel de atlas (promedio de area)
        int m = 12, X1 = Math.Max(0, X - m), Y1 = Math.Max(0, Y - m), X2 = Math.Min(W, X + w + m), Y2 = Math.Min(H, Y + h + m);
        int rw = X2 - X1, rh = Y2 - Y1;
        var cr = new float[rw * rh * 3]; var hay = new bool[rw * rh]; var cob = new float[rw * rh]; var cobF = new float[rw * rh]; var tot = new float[rw * rh * 3];
        double R = Math.Max(2.0, Math.Min(5.0, 0.02 * Math.Min(w, h))), RF = Math.Max(R, Math.Min(24.0, 0.12 * Math.Min(w, h)));
        double sax = 0, say = 0, sa = 0, sbx = 0, sby = 0, sb = 0; long inter = 0, uni = 0;
        for (int y = Y1; y < Y2; y++) for (int x = X1; x < X2; x++) {
            int j = (y - Y1) * rw + x - X1, i = y * W + x;
            double ua = x0 + (x - X) * sx - cx0, va = y0 + (y - Y) * sy - cy0;
            int u1 = Math.Max(0, (int)Math.Floor(ua)), u2 = Math.Min(T - 1, (int)Math.Ceiling(ua + sx) - 1);
            int v1 = Math.Max(0, (int)Math.Floor(va)), v2 = Math.Min(T - 1, (int)Math.Ceiling(va + sy) - 1);
            double pt = 0, pq = 0, pf = 0, pl = 0, r = 0, gg = 0, b = 0, tr = 0, tg = 0, tb = 0;
            for (int v = v1; v <= v2; v++) {
                double wy = Math.Min(v + 1, va + sy) - Math.Max(v, va);
                for (int u = u1; u <= u2; u++) {
                    double p = wy * (Math.Min(u + 1, ua + sx) - Math.Max(u, ua));
                    if (p <= 0) continue;
                    pt += p; int c = v * T + u; int g0 = ((cy0 + v) * gen.W + cx0 + u) * 4; tb += p * gen.P[g0]; tg += p * gen.P[g0 + 1]; tr += p * gen.P[g0 + 2];
                    if (firme[c]) pq += p;
                    if (fondo[c]) { pf += p; continue; }
                    // pixel limpio: sin fondo a 2 px (evita la mezcla del borde)
                    if ((u > 1 && fondo[c - 2]) || (u < T - 2 && fondo[c + 2]) || (v > 1 && fondo[c - 2 * T]) || (v < T - 2 && fondo[c + 2 * T])) continue;
                    int g = ((cy0 + v) * gen.W + cx0 + u) * 4;
                    pl += p; b += p * gen.P[g]; gg += p * gen.P[g + 1]; r += p * gen.P[g + 2];
                }
            }
            if (pt > 0) { tot[j * 3] = (float)(tb / pt); tot[j * 3 + 1] = (float)(tg / pt); tot[j * 3 + 2] = (float)(tr / pt); }
            cobF[j] = pt > 0 ? (float)(1 - pq / pt) : 1;
            cob[j] = pt > 0 ? (float)(1 - pf / pt) : 0;
            if (pt > 0 && pl / pt >= 0.15) { hay[j] = true; cr[j * 3] = (float)(b / pl); cr[j * 3 + 1] = (float)(gg / pl); cr[j * 3 + 2] = (float)(r / pl); }
            bool mo = dueno[i] == isla && O.P[i * 4 + 3] >= 128, mg = cob[j] >= 0.5;
            if (mo) { sa++; sax += x; say += y; } if (mg) { sb++; sbx += x; sby += y; }
            if (mo && mg) inter++; if (mo || mg) uni++;
        }
        res.IoU = uni > 0 ? (double)inter / uni : 0;
        if (sa > 0 && sb > 0) { res.Dx = sbx / sb - sax / sa; res.Dy = sby / sb - say / sa; }

        // --- donde el original ya era oscuro como el fondo, el color generado oscuro es legitimo
        var oscuro = new bool[rw * rh];
        for (int j = 0; j < rw * rh; j++) {
            int i = (Y1 + j / rw) * W + X1 + j % rw;
            if (dueno[i] != isla) continue;
            int o = i * 4;
            if (O.P[o + 3] >= 128 && Dif(O.P[o], O.P[o + 1], O.P[o + 2]) <= 45) {
                oscuro[j] = true;
                if (!hay[j]) {   // promedio directo, sin descartar "fondo"
                    int x = X1 + j % rw, y = Y1 + j / rw;
                    int u = Math.Max(0, Math.Min(T - 1, (int)(x0 + (x - X + 0.5) * sx - cx0))), v = Math.Max(0, Math.Min(T - 1, (int)(y0 + (y - Y + 0.5) * sy - cy0)));
                    int g = ((cy0 + v) * gen.W + cx0 + u) * 4;
                    hay[j] = true; cr[j * 3] = gen.P[g]; cr[j * 3 + 1] = gen.P[g + 1]; cr[j * 3 + 2] = gen.P[g + 2];
                }
            }
        }

        // --- extender el color limpio hacia los pixeles sin color propio (sin halo del fondo)
        var sinColor = new bool[rw * rh];
        for (int j = 0; j < rw * rh; j++) { sinColor[j] = !hay[j]; if (hay[j]) q.Enqueue(j); }
        while (q.Count > 0) {
            int c = q.Dequeue(), x = c % rw, y = c / rw;
            for (int t = 0; t < 4; t++) {
                int nx = x + (t == 0 ? 1 : t == 1 ? -1 : 0), ny = y + (t == 2 ? 1 : t == 3 ? -1 : 0);
                if (nx < 0 || ny < 0 || nx >= rw || ny >= rh) continue;
                int n = ny * rw + nx; if (hay[n]) continue;
                hay[n] = true; cr[n * 3] = cr[c * 3]; cr[n * 3 + 1] = cr[c * 3 + 1]; cr[n * 3 + 2] = cr[c * 3 + 2]; q.Enqueue(n);
            }
        }

        // --- escribir solo los pixeles de esta isla
        for (int j = 0; j < rw * rh; j++) {
            int i = (Y1 + j / rw) * W + X1 + j % rw;
            if (dueno[i] != isla || !hay[j]) continue;
            int o = i * 4; int a0 = O.P[o + 3]; if (a0 == 0) continue;
            res.Pixeles++;
            double a = a0;
            if (translucida || maxA[i] < 245) {
                // Translucido: la imagen trae color*alfa + fondo*(1-alfa). Se despeja el color y se
                // conserva el alfa original; con muy poco alfa manda el color original (evita ruido).
                res.Translucidos++;
                double q0 = a0 / 255.0, pe = Math.Max(0, Math.Min(1, (a0 - 25) / 60.0));
                // Fuera del recorte enviado a la IA (y en su mismo borde) manda el original.
                int px = X1 + j % rw, py = Y1 + j / rw;
                pe *= Math.Max(0, Math.Min(1, Math.Min(Math.Min(px - X, X + w - 1 - px), Math.Min(py - Y, Y + h - 1 - py)) / 6.0));
                double[] fon = { BB, BG, BR };
                // Si la IA dejo ahi fondo (mucho mas oscuro que el original), manda el color original.
                double lg = 0, lo = 0;
                for (int s = 0; s < 3; s++) { lg += Math.Max(0, Math.Min(255, (tot[j * 3 + s] - (1 - q0) * fon[s]) / q0)); lo += O.P[o + s]; }
                if (lo > 150) pe *= Math.Max(0, Math.Min(1, (lg / lo - 0.5) / 0.3));
                for (int s = 0; s < 3; s++) {
                    double c1 = Math.Max(0, Math.Min(255, (tot[j * 3 + s] - (1 - q0) * fon[s]) / q0));
                    N.P[o + s] = (byte)Math.Round(pe * c1 + (1 - pe) * O.P[o + s]);
                }
                continue;
            }
            bool escudo = dist[i] > R || oscuro[j];
            if (escudo) {
                if (dist[i] <= RF) {          // cerca del borde se quita solo el fondo firme
                    double f = Math.Max(0, Math.Min(1, (cobF[j] - 0.1) / 0.6));
                    a = a0 * f; if (a0 >= 128 && f < 0.5) res.Firme++;
                }
                if (a > a0 * 0.5 && cob[j] < 0.5) res.Escudo++;
            }
            else {
                double f = Math.Max(0, Math.Min(1, (cob[j] - 0.1) / 0.6));
                a = a0 * f; if (a0 >= 128 && f < 0.5) res.Recortados++;
            }
            if (sinColor[j] && dist[i] > R) res.Relleno++;
            if (claros) {   // chispas y chorros claros que la IA oscurecio: vuelve su color original
                double lo = O.P[o] + O.P[o + 1] + O.P[o + 2], lg = cr[j * 3] + cr[j * 3 + 1] + cr[j * 3 + 2];
                if (lo > 400) {
                    double z = Math.Max(0, Math.Min(1, (lg / lo - 0.5) / 0.25));
                    for (int s = 0; s < 3; s++) cr[j * 3 + s] = (float)(z * cr[j * 3 + s] + (1 - z) * O.P[o + s]);
                    a = Math.Max(a, (1 - z) * a0);
                }
            }
            N.P[o] = (byte)Math.Round(cr[j * 3]); N.P[o + 1] = (byte)Math.Round(cr[j * 3 + 1]);
            N.P[o + 2] = (byte)Math.Round(cr[j * 3 + 2]); N.P[o + 3] = (byte)Math.Round(a);
        }
        return res;
    }

    // Pixeles que eran opacos bien adentro (mas de 24 px) y han perdido alfa: debe ser 0.
    public int Perforados() {
        int n = 0;
        for (int i = 0; i < W * H; i++) if (dist[i] > 24 && N.P[i * 4 + 3] != O.P[i * 4 + 3]) n++;
        return n;
    }
    // Pixeles nuevos donde el original era transparente: debe ser 0.
    public int Fuera() {
        int n = 0;
        for (int i = 0; i < W * H; i++) if (O.P[i * 4 + 3] == 0 && N.P[i * 4 + 3] != 0) n++;
        return n;
    }

    // Cierra cualquier hueco nuevo que no comunique con el exterior original: recupera su alfa.
    public int TaparAgujeros() {
        var v = new bool[W * H]; var q = new Queue<int>(); int n = 0;
        for (int i = 0; i < W * H; i++) if (O.P[i * 4 + 3] < 128) { v[i] = true; q.Enqueue(i); }
        while (q.Count > 0) {
            int c = q.Dequeue(), x = c % W, y = c / W;
            for (int k = 0; k < 4; k++) {
                int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                if (nx < 0 || ny < 0 || nx >= W || ny >= H) continue;
                int m = ny * W + nx;
                if (!v[m] && N.P[m * 4 + 3] < 128) { v[m] = true; q.Enqueue(m); }
            }
        }
        for (int i = 0; i < W * H; i++) if (N.P[i * 4 + 3] < 128 && !v[i]) { N.P[i * 4 + 3] = O.P[i * 4 + 3]; n++; }
        return n;
    }

    public void Guardar(string ruta) { using (var b = ABitmap(N)) b.Save(ruta, ImageFormat.Png); }

    // Original y nuevo lado a lado sobre un verde de terreno, para ver halos y agujeros.
    public void Hoja(string ruta, int alto) {
        double e = (double)alto / H; int an = (int)(W * e);
        using (var d = new Bitmap(an * 2 + 10, alto)) using (var g = Graphics.FromImage(d))
        using (var a = ABitmap(O)) using (var b = ABitmap(N)) {
            g.Clear(Color.FromArgb(110, 140, 80)); g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(a, 0, 0, an, alto); g.DrawImage(b, an + 10, 0, an, alto); d.Save(ruta, ImageFormat.Png);
        }
    }
}
"@

$raiz = 'C:\Dev\DemonDefence\REM_AUTO'
$orig = 'C:\Dev\DemonDefence\RESPALDO_TEXTURAS_LOTE345'
$sal  = Join-Path $raiz "02_SALIDA_LOTE$Lote"
New-Item -ItemType Directory -Force -Path $Salida, $Hojas | Out-Null
$layout = Get-Content (Join-Path $raiz "lote${Lote}_layout.json") -Raw -Encoding UTF8 | ConvertFrom-Json

function Find-Generada($archivo) { foreach ($x in '.jpeg', '.jpg') { $r = Join-Path $sal ($archivo -replace '\.png$', $x); if (Test-Path $r) { return $r } } }
$faltan = @($layout | ? { -not (Find-Generada $_.File) })
if ($faltan.Count) { throw "Faltan $($faltan.Count) imagenes: $($faltan.File -join ', ')" }

# Cuadriculas repetidas en Flow: alguna celda era mejor en la version anterior.
$v = Join-Path $raiz 'BACKUP_PILOTO_LOTE4'
$otra = @{}
foreach ($id in 'dice_g7_c2','dice_g7_c3','lantern_g5_c2','lantern_g5_c3','mushroom_g4_c0','mushroom_g4_c2','mushroom_g4_c3','mortar_g4_c1','mortar_g6_c3','mortar_g9_c0','mortar_g9_c1') {
    $otra["tower_$id"] = Join-Path $v ("L4_tower_{0}_v1.jpeg" -f ($id -replace '_c\d$', ''))
}
# Este canon salio marron oscuro y sus compañeros de animacion son rojos: usa la celda vecina (misma pose).
$otraCelda = @{ 'tower_mortar_g6_c0' = 1 }

$claros = 'tower_mortar_g8_c1', 'tower_star_s1'

$informe = @()
foreach ($grupo in $layout | Group-Object Atlas) {
    $nombre = $grupo.Name
    if ($Solo.Count -and $Solo -notcontains ($nombre -replace '^tower_|\.png$', '')) { continue }
    $atlas = New-Object Atlas4 (Join-Path $orig $nombre)
    if ($atlas.O.W -ne $grupo.Group[0].AtlasW -or $atlas.O.H -ne $grupo.Group[0].AtlasH) { throw "Tamano inesperado en $nombre" }
    $n = 0
    foreach ($e in $grupo.Group) {
        $gen = [Atlas4]::Leer((Find-Generada $e.File))
        foreach ($it in $e.Items) {
            if ($MantenerOriginal -contains $it.Id) { "  $($it.Id): se conserva el original"; continue }
            $src = if ($otra[$it.Id]) { [Atlas4]::Leer($otra[$it.Id]) } else { $gen }
            $celda = if ($otraCelda.ContainsKey($it.Id)) { $otraCelda[$it.Id] } else { [int]$it.Cell }
            $informe += $atlas.Pieza($src, $it.Id, ($e.Type -eq 'grid_2x2'), $celda, [int]$it.X, [int]$it.Y, [int]$it.W, [int]$it.H, $Tolerancia, ($claros -contains $it.Id))
            $n++
        }
    }
    [void]$atlas.TaparAgujeros()
    $atlas.Guardar((Join-Path $Salida $nombre))
    $atlas.Hoja((Join-Path $Hojas ($nombre -replace '\.png$', '_check.png')), 1500)
    '{0,-20} {1}x{2}  piezas {3}  perforados {4}  fuera de silueta {5}' -f $nombre, $atlas.O.W, $atlas.O.H, $n, $atlas.Perforados(), $atlas.Fuera()
}
$informe | Select-Object Id, Pixeles, Escudo, Recortados, Relleno, Translucidos, Firme, @{n='FrT';e={[math]::Round($_.FrT,2)}}, @{n='IoU';e={[math]::Round($_.IoU,3)}}, @{n='Dx';e={[math]::Round($_.Dx,1)}}, @{n='Dy';e={[math]::Round($_.Dy,1)}} |
    Export-Csv (Join-Path $Hojas 'informe_piezas.csv') -NoTypeInformation -Encoding UTF8
"Piezas ensambladas: $($informe.Count)"
