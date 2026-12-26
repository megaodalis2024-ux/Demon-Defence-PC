# Ensambla los 40 archivos de C:\Dev\DemonDefence\REM_AUTO\02_SALIDA\ en ContentHD:
#  - 10 fondos: 01_bg_theme_0..9.png -> res_theme_0..9_bg.png (en rect exacto de lote2_layout.json)
#  - 30 grillas: 02_obj_theme0..9_grid1..3.jpg -> res_theme_0..9_object.png (100 obstaculos)
#    * Maneja el formato 3:2 (2496x1664) de Flow detectando cada objeto limpio por cuadrante (TL/TR/BL/BR o L/R)
#    * Limpia el fondo plano #1C2026 con flood-fill desde los bordes + feather suave (cero halos negros)
#    * Escala manteniendo proporcion dentro del bounding box exacto original (X,Y,W,H)
#  - Guarda copias en RESPALDO_TEXTURAS_LOTE2\out_atlases\ y copia a ContentHD de PC.
$ErrorActionPreference = 'Stop'

Add-Type -ReferencedAssemblies 'System.Drawing' -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class Lote2Assembler {
    // Flood-fill desde los bordes para quitar el fondo plano (usando color real de esquinas).
    // Devuelve Bitmap con fondo transparente y bordes suavizados sin halos oscuros.
    public static Bitmap RemoveFlatBgFloodFill(Bitmap src, double hardTol, double softTol) {
        int w = src.Width, h = src.Height;
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp)) {
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(src, 0, 0, w, h);
        }

        var bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        int stride = bd.Stride;
        byte[] px = new byte[stride * h];
        Marshal.Copy(bd.Scan0, px, 0, px.Length);

        // Muestrear mediana/promedio de 4 esquinas (parches 12x12)
        double bgR = 0, bgG = 0, bgB = 0;
        int cnt = 0;
        int[] xs = { 4, w - 16, 4, w - 16 };
        int[] ys = { 4, 4, h - 16, h - 16 };
        for (int i = 0; i < 4; i++) {
            for (int dy = 0; dy < 12; dy += 2) {
                for (int dx = 0; dx < 12; dx += 2) {
                    int o = (ys[i] + dy) * stride + (xs[i] + dx) * 4;
                    bgB += px[o]; bgG += px[o + 1]; bgR += px[o + 2];
                    cnt++;
                }
            }
        }
        bgR /= cnt; bgG /= cnt; bgB /= cnt;

        bool[] bg = new bool[w * h];
        var q = new Queue<int>(w * 4);

        // Encolar todo el perimetro
        for (int x = 0; x < w; x++) {
            EnqueueIfBg(px, stride, w, h, bg, q, x, 0, bgR, bgG, bgB, hardTol);
            EnqueueIfBg(px, stride, w, h, bg, q, x, h - 1, bgR, bgG, bgB, hardTol);
        }
        for (int y = 1; y < h - 1; y++) {
            EnqueueIfBg(px, stride, w, h, bg, q, 0, y, bgR, bgG, bgB, hardTol);
            EnqueueIfBg(px, stride, w, h, bg, q, w - 1, y, bgR, bgG, bgB, hardTol);
        }

        // BFS 4-conectado
        while (q.Count > 0) {
            int cur = q.Dequeue();
            int cx = cur % w, cy = cur / w;
            if (cx > 0)     EnqueueIfBg(px, stride, w, h, bg, q, cx - 1, cy, bgR, bgG, bgB, hardTol);
            if (cx < w - 1) EnqueueIfBg(px, stride, w, h, bg, q, cx + 1, cy, bgR, bgG, bgB, hardTol);
            if (cy > 0)     EnqueueIfBg(px, stride, w, h, bg, q, cx, cy - 1, bgR, bgG, bgB, hardTol);
            if (cy < h - 1) EnqueueIfBg(px, stride, w, h, bg, q, cx, cy + 1, bgR, bgG, bgB, hardTol);
        }

        // Poner alfa=0 a todo el fondo flood-filled
        for (int i = 0; i < w * h; i++) {
            if (bg[i]) {
                int x = i % w, y = i / w;
                px[y * stride + x * 4 + 3] = 0;
            }
        }

        // Suavizar 1-2 px de borde exterior cercano al color de fondo (deshalo)
        for (int y = 1; y < h - 1; y++) {
            for (int x = 1; x < w - 1; x++) {
                int idx = y * w + x;
                if (bg[idx]) continue;
                bool touchesBg = bg[idx - 1] || bg[idx + 1] || bg[idx - w] || bg[idx + w];
                if (!touchesBg) continue;
                int o = y * stride + x * 4;
                double d = ColorDist(px[o + 2], px[o + 1], px[o], bgR, bgG, bgB);
                if (d < softTol) {
                    double t = Math.Max(0.0, (d - hardTol * 0.5) / Math.Max(1.0, softTol - hardTol * 0.5));
                    byte na = (byte)Math.Min(255, Math.Max(0, (int)Math.Round(t * 255.0)));
                    if (na < px[o + 3]) px[o + 3] = na;
                }
            }
        }

        Marshal.Copy(px, 0, bd.Scan0, px.Length);
        bmp.UnlockBits(bd);
        return bmp;
    }

    private static double ColorDist(double r, double g, double b, double bgR, double bgG, double bgB) {
        double dr = r - bgR, dg = g - bgG, db = b - bgB;
        return Math.Sqrt(dr * dr + dg * dg + db * db);
    }

    private static void EnqueueIfBg(byte[] px, int stride, int w, int h, bool[] bg, Queue<int> q, int x, int y, double bgR, double bgG, double bgB, double tol) {
        int idx = y * w + x;
        if (bg[idx]) return;
        int o = y * stride + x * 4;
        if (ColorDist(px[o + 2], px[o + 1], px[o], bgR, bgG, bgB) <= tol) {
            bg[idx] = true;
            q.Enqueue(idx);
        }
    }

    // Recorta al bounding box opaco real dentro de un cuadrante (bloqueando siempre el bitmap completo)
    public static Bitmap ExtractTightCell(Bitmap gridBmp, Rectangle region) {
        int gw = gridBmp.Width, gh = gridBmp.Height;
        int x0 = Math.Max(0, region.X);
        int y0 = Math.Max(0, region.Y);
        int x1 = Math.Min(gw, region.X + region.Width);
        int y1 = Math.Min(gh, region.Y + region.Height);
        if (x1 <= x0 || y1 <= y0) return null;

        var bd = gridBmp.LockBits(new Rectangle(0, 0, gw, gh), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        int stride = bd.Stride;
        byte[] px = new byte[stride * gh];
        Marshal.Copy(bd.Scan0, px, 0, px.Length);
        gridBmp.UnlockBits(bd);

        int minX = x1, minY = y1, maxX = -1, maxY = -1;
        for (int y = y0; y < y1; y++) {
            int row = y * stride;
            for (int x = x0; x < x1; x++) {
                if (px[row + x * 4 + 3] > 28) {
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }
        }
        if (maxX < minX) return null;

        int cw = maxX - minX + 1;
        int ch = maxY - minY + 1;
        var outBmp = new Bitmap(cw, ch, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(outBmp)) {
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(gridBmp, new Rectangle(0, 0, cw, ch), new Rectangle(minX, minY, cw, ch), GraphicsUnit.Pixel);
        }
        return outBmp;
    }

    // Estampa el sprite ajustado proporcionalmente y centrado dentro del box original (X,Y,W,H)
    public static void StampFit(Bitmap atlas, Bitmap sprite, int dx, int dy, int dw, int dh) {
        if (sprite == null) return;
        using (var g = Graphics.FromImage(atlas)) {
            g.CompositingMode = CompositingMode.SourceCopy;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;

            // Limpiar primero el rectangulo original (ya que cada atlas se crea limpio o por capa)
            float scale = Math.Min((float)dw / sprite.Width, (float)dh / sprite.Height);
            int fw = Math.Max(1, (int)Math.Round(sprite.Width * scale));
            int fh = Math.Max(1, (int)Math.Round(sprite.Height * scale));
            int fx = dx + (dw - fw) / 2;
            int fy = dy + (dh - fh) / 2;
            g.DrawImage(sprite, new Rectangle(fx, fy, fw, fh), new Rectangle(0, 0, sprite.Width, sprite.Height), GraphicsUnit.Pixel);
        }
    }
}
"@

$remRoot = 'C:\Dev\DemonDefence\REM_AUTO'
$salDir  = Join-Path $remRoot '02_SALIDA'
$bakL2   = 'C:\Dev\DemonDefence\RESPALDO_TEXTURAS_LOTE2'
$outDir  = Join-Path $bakL2 'out_atlases'
$pcHd    = 'C:\Dev\DemonDefence\DemonDefencePC\bin\Release\net8.0\win-x64\ContentHD\GameImages\images'
New-Item -ItemType Directory -Force -Path $outDir, $pcHd | Out-Null

$layout = Get-Content (Join-Path $remRoot 'lote2_layout.json') -Raw | ConvertFrom-Json
$queue  = Get-Content (Join-Path $remRoot 'progreso_lote2.json') -Raw | ConvertFrom-Json

# 1) Ensamblar los 10 fondos (res_theme_0..9_bg.png) — saltar si ya se generaron en out_atlases
$bgOk = 0
foreach ($entry in $layout | Where-Object { $_.Type -eq 'single_bg' }) {
    $outPath = Join-Path $outDir $entry.Atlas
    if (Test-Path $outPath) {
        $bgOk++
        Write-Output "YA OK BG -> $($entry.Atlas)"
        continue
    }
    $salPath = Join-Path $salDir $entry.File
    if (-not (Test-Path $salPath)) { Write-Warning "Falta fondo: $salPath"; continue }

    $atlas = New-Object System.Drawing.Bitmap($entry.AtlasW, $entry.AtlasH, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $srcBytes = [System.IO.File]::ReadAllBytes($salPath)
    $ms = New-Object System.IO.MemoryStream(,$srcBytes)
    $src = [System.Drawing.Bitmap]::new($ms)

    $g = [System.Drawing.Graphics]::FromImage($atlas)
    $g.Clear([System.Drawing.Color]::Transparent)
    $g.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.DrawImage($src, (New-Object System.Drawing.Rectangle($entry.X, $entry.Y, $entry.W, $entry.H)), (New-Object System.Drawing.Rectangle(0, 0, $src.Width, $src.Height)), [System.Drawing.GraphicsUnit]::Pixel)
    $g.Dispose(); $src.Dispose(); $ms.Dispose()

    $outPath = Join-Path $outDir $entry.Atlas
    $atlas.Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png)
    $atlas.Dispose()
    Copy-Item $outPath (Join-Path $pcHd $entry.Atlas) -Force
    $mb = [math]::Round((Get-Item $outPath).Length / 1MB, 2)
    Write-Output "OK BG  -> $($entry.Atlas) ($mb MB)"
    $bgOk++
}

# 2) Ensamblar los 10 atlas de obstaculos (res_theme_0..9_object.png)
$openObj = @{}
$propsOk = 0
$gridsOk = 0

foreach ($entry in $layout | Where-Object { $_.Type -eq 'grid_2x2' }) {
    $jpgName = [System.IO.Path]::ChangeExtension($entry.File, '.jpg')
    $salPath = Join-Path $salDir $jpgName
    if (-not (Test-Path $salPath)) {
        $salPath = Join-Path $salDir $entry.File
        if (-not (Test-Path $salPath)) { Write-Warning "Falta grilla: $jpgName"; continue }
    }

    if (-not $openObj.ContainsKey($entry.Atlas)) {
        $openObj[$entry.Atlas] = New-Object System.Drawing.Bitmap($entry.AtlasW, $entry.AtlasH, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    }
    $target = $openObj[$entry.Atlas]

    $srcBytes = [System.IO.File]::ReadAllBytes($salPath)
    $ms = New-Object System.IO.MemoryStream(,$srcBytes)
    $raw = [System.Drawing.Bitmap]::new($ms)

    # Limpieza de fondo #1C2026 (tolerancia equilibrada para JPG de Flow)
    $clean = [Lote2Assembler]::RemoveFlatBgFloodFill($raw, 11.0, 24.0)
    $raw.Dispose(); $ms.Dispose()

    # Detectar zona horizontal real si viene en 3:2 (2496x1664) -> usar la mitad exacta
    $cw = [int]$clean.Width
    $ch = [int]$clean.Height
    $midX = [int]($cw / 2)
    $midY = [int]($ch / 2)
    $rightW = $cw - $midX
    $botH   = $ch - $midY
    $itemCount = $entry.Items.Count

    foreach ($it in $entry.Items) {
        $c = [int]$it.Cell
        if ($itemCount -le 2) {
            # grid3 de 2 piezas (izquierda / derecha en todo el alto)
            if ($c -eq 0) {
                $region = New-Object System.Drawing.Rectangle(0, 0, $midX, $ch)
            } else {
                $region = New-Object System.Drawing.Rectangle($midX, 0, $rightW, $ch)
            }
        } else {
            # grid1/2 de 4 piezas (TL=0, TR=1, BL=2, BR=3)
            $rx = if (($c % 2) -eq 0) { 0 } else { $midX }
            $ry = if ($c -lt 2) { 0 } else { $midY }
            $rw = if (($c % 2) -eq 0) { $midX } else { $rightW }
            $rh = if ($c -lt 2) { $midY } else { $botH }
            $region = New-Object System.Drawing.Rectangle($rx, $ry, $rw, $rh)
        }

        $tight = [Lote2Assembler]::ExtractTightCell($clean, $region)
        if ($null -eq $tight) {
            Write-Warning "Celda vacia en $jpgName ($($it.Id), cell=$c)"
            continue
        }
        [Lote2Assembler]::StampFit($target, $tight, [int]$it.X, [int]$it.Y, [int]$it.W, [int]$it.H)
        $tight.Dispose()
        $propsOk++
    }
    $clean.Dispose()
    $gridsOk++
    Write-Output "OK OBJ -> $jpgName ($itemCount props)"
}

foreach ($name in ($openObj.Keys | Sort-Object)) {
    $outPath = Join-Path $outDir $name
    $openObj[$name].Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png)
    $openObj[$name].Dispose()
    Copy-Item $outPath (Join-Path $pcHd $name) -Force
    $mb = [math]::Round((Get-Item $outPath).Length / 1MB, 2)
    Write-Output "GUARDADO -> $name ($mb MB)"
}

# Marcar progreso_lote2.json como done
foreach ($q in $queue) { $q.Status = 'done' }
$queue | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $remRoot 'progreso_lote2.json') -Encoding UTF8

Write-Output "`n=== LOTE 2 COMPLETADO ==="
Write-Output "Fondos ensamblados: $bgOk / 10 | Grillas procesadas: $gridsOk / 30 | Obstaculos estampados: $propsOk / 100"
