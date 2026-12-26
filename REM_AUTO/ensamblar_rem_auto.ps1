$ErrorActionPreference = 'Stop'

$remRoot = 'C:\Dev\DemonDefence\REM_AUTO'
$salDir  = Join-Path $remRoot '02_SALIDA'
$bakDir  = 'C:\Dev\DemonDefence\RESPALDO_TEXTURAS_UI\PC'
$work    = 'C:\Dev\DemonDefence\RESPALDO_TEXTURAS_UI\ui_work'
$origHd  = Join-Path $work 'orig_hd'
$outDir  = 'C:\Dev\DemonDefence\RESPALDO_TEXTURAS_UI\out_atlases'
$pcHd    = 'C:\Dev\DemonDefence\DemonDefencePC\bin\Release\net8.0\win-x64\ContentHD\GameImages\images'
$reasmPs = 'C:\Dev\DemonDefence\RESPALDO_TEXTURAS_UI\reassemble_ui_atlases.ps1'

# 1) Cargar el motor [UiReassembler] exacto desde reassemble_ui_atlases.ps1
if (-not ('UiReassembler' -as [type])) {
    $raw = Get-Content $reasmPs -Raw
    $idx = $raw.IndexOf('$bakDir')
    if ($idx -lt 0) { throw "No se encontro `$bakDir en $reasmPs" }
    Invoke-Expression $raw.Substring(0, $idx)
}

function Load-BitmapUnlocked([string]$path) {
    $bytes = [System.IO.File]::ReadAllBytes($path)
    $ms = New-Object System.IO.MemoryStream(,$bytes)
    $tmp = [System.Drawing.Bitmap]::new($ms)
    $bmp = New-Object System.Drawing.Bitmap($tmp.Width, $tmp.Height, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
    $g.DrawImage($tmp, 0, 0, $tmp.Width, $tmp.Height)
    $g.Dispose(); $tmp.Dispose(); $ms.Dispose()
    return $bmp
}

$queue  = Get-Content (Join-Path $remRoot 'progreso.json') -Raw | ConvertFrom-Json
$layout = Get-Content (Join-Path $work 'ui_layout.json') -Raw | ConvertFrom-Json

$layoutByKey = @{}
foreach ($it in $layout) {
    if ($it.OrigKey) { $layoutByKey[$it.OrigKey] = $it }
    $fallbackKey = "$($it.Atlas)__$($it.Frame)"
    if (-not $layoutByKey.ContainsKey($fallbackKey)) { $layoutByKey[$fallbackKey] = $it }
}

# 2) Abrir atlas desde out_atlases primero (preserva Back/Next/Lock ya remasterizados), si no desde PC
$openAtlases = @{}
function Get-TargetAtlas([string]$name) {
    if (-not $openAtlases.ContainsKey($name)) {
        $pOut = Join-Path $outDir "$name.png"
        $pBak = Join-Path $bakDir "$name.png"
        $src  = if (Test-Path $pOut) { $pOut } else { $pBak }
        if (-not (Test-Path $src)) { throw "No se encontro atlas base para $name" }
        Write-Host "Atlas cargado: $name <- $src" -ForegroundColor DarkCyan
        $openAtlases[$name] = Load-BitmapUnlocked $src
    }
    return $openAtlases[$name]
}

function Stamp-Sprite($remBmp, [System.Drawing.Rectangle]$cellRect, [string]$origKey) {
    if (-not $layoutByKey.ContainsKey($origKey)) {
        Write-Warning "NO esta en ui_layout.json: $origKey"
        return $false
    }
    $item = $layoutByKey[$origKey]
    $origPath = Join-Path $origHd $origKey
    if (-not (Test-Path $origPath)) {
        Write-Warning "NO existe orig_hd: $origPath"
        return $false
    }

    $origBmp = Load-BitmapUnlocked $origPath
    $aligned = [UiReassembler]::ExtractAligned($remBmp, $cellRect, $origBmp)
    $origBmp.Dispose()

    if ($item.Rotated) {
        $aligned.RotateFlip([System.Drawing.RotateFlipType]::Rotate90FlipNone)
    }

    $target = Get-TargetAtlas $item.Atlas
    $g = [System.Drawing.Graphics]::FromImage($target)
    $g.CompositingMode   = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $dx = [int][math]::Round($item.X * $item.Scale)
    $dy = [int][math]::Round($item.Y * $item.Scale)
    $dw = [int][math]::Round($item.BoxW * $item.Scale)
    $dh = [int][math]::Round($item.BoxH * $item.Scale)
    $g.DrawImage($aligned, $dx, $dy, $dw, $dh)
    $g.Dispose()
    $aligned.Dispose()
    Write-Host "  OK -> $($item.Atlas).png : $($item.Frame) ($dw x $dh)" -ForegroundColor Green
    return $true
}

$okFiles = 0
$okSprites = 0

foreach ($entry in $queue) {
    $salPath = Join-Path $salDir $entry.File
    if (-not (Test-Path $salPath)) {
        Write-Host "OMITIDO (no esta en 02_SALIDA): $($entry.File)" -ForegroundColor Yellow
        continue
    }

    Write-Host "Procesando $($entry.File) [$($entry.Type)]..." -ForegroundColor Cyan
    $remBmp = Load-BitmapUnlocked $salPath

    if ($entry.Type -eq 'single_card') {
        $rect = New-Object System.Drawing.Rectangle(0, 0, $remBmp.Width, $remBmp.Height)
        $key  = "$($entry.Atlas)__$($entry.Frame)"
        if (Stamp-Sprite $remBmp $rect $key) { $okSprites++ }
    }
    elseif ($entry.Type -eq 'grid_2x2') {
        for ($i = 0; $i -lt $entry.Items.Count; $i++) {
            $c = $i % 2
            $r = [int][math]::Floor($i / 2)
            $rcw = [int][math]::Round($remBmp.Width / 2.0)
            $rch = [int][math]::Round($remBmp.Height / 2.0)
            $rx  = [int][math]::Round($c * ($remBmp.Width / 2.0))
            $ry  = [int][math]::Round($r * ($remBmp.Height / 2.0))
            $rcw = [math]::Min($rcw, $remBmp.Width - $rx)
            $rch = [math]::Min($rch, $remBmp.Height - $ry)
            $rect = New-Object System.Drawing.Rectangle($rx, $ry, $rcw, $rch)
            if (Stamp-Sprite $remBmp $rect $entry.Items[$i]) { $okSprites++ }
        }
    }

    $remBmp.Dispose()
    $entry.Status = 'done'
    $okFiles++
}

# 3) Guardar atlas actualizados en out_atlases y copiar a ContentHD de PC
if (-not (Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir -Force | Out-Null }
if (-not (Test-Path $pcHd))   { New-Item -ItemType Directory -Path $pcHd   -Force | Out-Null }

Write-Host "`n=== GUARDANDO ATLAS ===" -ForegroundColor Cyan
foreach ($name in $openAtlases.Keys) {
    $outPath = Join-Path $outDir "$name.png"
    $openAtlases[$name].Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png)
    $openAtlases[$name].Dispose()
    Copy-Item $outPath (Join-Path $pcHd "$name.png") -Force
    $mb = [math]::Round((Get-Item $outPath).Length / 1MB, 2)
    Write-Host "GUARDADO -> $name.png ($mb MB) en out_atlases y ContentHD" -ForegroundColor Green
}

$queue | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $remRoot 'progreso.json') -Encoding UTF8
Write-Host "`nLISTO: $okFiles archivos procesados, $okSprites sprites integrados." -ForegroundColor Green
Write-Host "Rutas ContentHD encontradas en el proyecto:"
Get-ChildItem C:\Dev\DemonDefence -Directory -Recurse -Filter ContentHD -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch 'RESPALDO_' } |
    Select-Object -ExpandProperty FullName
