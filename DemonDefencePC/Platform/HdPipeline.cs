// Paquete HD 4x profesional con un reescalador neuronal (realesrgan-x4plus-anime), sprite por sprite:
//
//   DemonDefence.exe --hd-prepare
//       Para cada sprite de las 73 hojas (y cada textura suelta de GameImages):
//         - lo recorta del atlas y deshace la rotacion,
//         - des-premultiplica el alfa (R/A, G/A, B/A),
//         - dilata el color del borde opaco hacia las zonas transparentes (16 px) para que la IA nunca
//           mezcle negro en los contornos,
//         - le pone 16 px de margen,
//         - guarda por separado la capa RGB (opaca) y el canal alfa (en gris) en HD_trabajo/in_rgb e in_alpha.
//
//   realesrgan-ncnn-vulkan -n realesrgan-x4plus-anime -s 4   (in_rgb -> out_rgb, in_alpha -> out_alpha)
//
//   DemonDefence.exe --hd-assemble
//       Recombina RGB 4x + alfa 4x (con un suavizado antialias muy fino del alfa, nunca binarizado), quita
//       el margen (64 px), vuelve a rotar y pega cada sprite en (x*4, y*4) de un lienzo de (ancho*4, alto*4).
//       Resultado en ContentHD/<misma ruta>.png, con alfa normal (el juego lo premultiplica al cargar).
//
//   DemonDefence.exe --hd-verify
//       Comprueba que existen todos los PNG, que miden exactamente 4x el original y que se decodifican bien.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using StbImageSharp;

namespace DemonDefencePC
{
    public static partial class SpriteTools
    {
        public const int AiScale = 4;
        public const int AiPad = 16;
        public const int BleedRadius = 16;

        private static string WorkDir => Path.Combine(AppContext.BaseDirectory, "HD_trabajo");
        private const string LoosePrefix = "suelta@";

        // ------------------------------------------------------------------ lista de texturas

        /// <summary>Texturas de GameImages que no son atlas con .plist (fondos, barras, numeros...).</summary>
        private static List<string> FindLooseTextures(Game game, HashSet<string> sheets)
        {
            string root = Path.Combine(AppContext.BaseDirectory, game.Content.RootDirectory);
            var keys = new List<string>();
            foreach (string sub in new[] { SheetsFolder, SheetsFolder + "/images" })
            {
                string dir = Path.Combine(root, sub.Replace('/', Path.DirectorySeparatorChar));
                foreach (string xnb in Directory.GetFiles(dir, "*.xnb").OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                {
                    string name = Path.GetFileNameWithoutExtension(xnb);
                    if (sub.EndsWith("images") && sheets.Contains(name)) continue; // atlas de una hoja
                    string key = sub + "/" + name;
                    using var probe = new ContentManager(game.Services, game.Content.RootDirectory);
                    try
                    {
                        probe.Load<Texture2D>(key);
                        keys.Add(key);
                    }
                    catch (Exception)
                    {
                        // .plist compilado u otro recurso que no es textura
                    }
                    finally
                    {
                        probe.Unload();
                    }
                }
            }
            return keys;
        }

        private static Img LoadTextureUnpremultiplied(Game game, string key)
        {
            using var probe = new ContentManager(game.Services, game.Content.RootDirectory);
            try
            {
                Texture2D t = probe.Load<Texture2D>(key);
                var img = new Img(t.Width, t.Height) { Px = TextureDecoder.ReadPixels(t) };
                Unpremultiply(img);
                return img;
            }
            finally
            {
                probe.Unload();
            }
        }

        private static void Unpremultiply(Img img)
        {
            for (int i = 0; i < img.Px.Length; i++)
            {
                Color c = img.Px[i];
                if (c.A == 0) { img.Px[i] = Color.Transparent; continue; }
                if (c.A == 255) continue;
                float inv = 255f / c.A;
                img.Px[i] = new Color((byte)Math.Min(255f, c.R * inv + 0.5f), (byte)Math.Min(255f, c.G * inv + 0.5f),
                    (byte)Math.Min(255f, c.B * inv + 0.5f), c.A);
            }
        }

        private static string JobName(string sheet, string frame) => sheet + "@" + SafeName(frame);
        private static string LooseJobName(string key) => LoosePrefix + key.Replace('/', '~') + ".png";

        // ------------------------------------------------------------------ preparar

        public static void HdPrepare(Game game)
        {
            string inRgb = Path.Combine(WorkDir, "in_rgb"), inAlpha = Path.Combine(WorkDir, "in_alpha");
            foreach (string d in new[] { inRgb, inAlpha })
            {
                if (Directory.Exists(d)) Directory.Delete(d, true);
                Directory.CreateDirectory(d);
            }
            var sheets = FindSheets(game).ToList();
            long rgbPixels = 0, alphaPixels = 0;
            int sprites = 0;
            foreach (string sheet in sheets)
            {
                List<Frame> frames = ReadFrames(sheet, out _);
                Img atlas = frames == null ? null : LoadAtlas(game, sheet);
                if (atlas == null) { Log($"PROBLEMA: no se pudo leer la hoja {sheet}"); continue; }
                foreach (Frame f in frames)
                {
                    WriteJob(JobName(sheet, f.Name), Extract(atlas, f), inRgb, inAlpha, ref rgbPixels, ref alphaPixels);
                    sprites++;
                }
            }
            List<string> loose = FindLooseTextures(game, new HashSet<string>(sheets, StringComparer.OrdinalIgnoreCase));
            foreach (string key in loose)
            {
                Img img = LoadTextureUnpremultiplied(game, key);
                WriteJob(LooseJobName(key), img, inRgb, inAlpha, ref rgbPixels, ref alphaPixels);
            }
            File.WriteAllLines(Path.Combine(WorkDir, "texturas.txt"),
                sheets.Select(s => "hoja " + SheetsFolder + "/images/" + s).Concat(loose.Select(k => "suelta " + k)));
            Log($"preparados {sprites} sprites de {sheets.Count} hojas + {loose.Count} texturas sueltas " +
                $"({sheets.Count + loose.Count} texturas). Pixeles a reescalar: RGB {rgbPixels / 1e6:0.0} MP, alfa {alphaPixels / 1e6:0.0} MP");
        }

        private static void WriteJob(string name, Img src, string inRgb, string inAlpha, ref long rgbPixels, ref long alphaPixels)
        {
            bool opaque = src.Px.All(c => c.A == 255);
            int W = src.W + AiPad * 2, H = src.H + AiPad * 2;
            var rgb = new Img(W, H);
            if (opaque)
            {
                // Fondos opacos: el margen repite el borde (sin transparencias que dilatar).
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                        rgb[x, y] = src[Math.Clamp(x - AiPad, 0, src.W - 1), Math.Clamp(y - AiPad, 0, src.H - 1)];
            }
            else
            {
                rgb = BleedColor(src, AiPad);
            }
            SavePng(rgb, Path.Combine(inRgb, name));
            rgbPixels += (long)W * H;

            if (!opaque)
            {
                var alpha = new Img(W, H);
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int sx = x - AiPad, sy = y - AiPad;
                        byte a = sx >= 0 && sy >= 0 && sx < src.W && sy < src.H ? src[sx, sy].A : (byte)0;
                        alpha[x, y] = new Color(a, a, a, (byte)255);
                    }
                SavePng(alpha, Path.Combine(inAlpha, name));
                alphaPixels += (long)W * H;
            }
        }

        /// <summary>
        /// Dilatacion de color (edge bleed): el RGB del contorno opaco se extiende hacia fuera hasta BleedRadius
        /// px; mas alla se usa el color medio del sprite. Resultado totalmente opaco (A = 255) con margen.
        /// Los pixeles casi transparentes (alfa bajo) no se usan como origen: su color des-premultiplicado
        /// es poco fiable y es justo lo que produce halos.
        /// </summary>
        private static Img BleedColor(Img src, int pad)
        {
            int W = src.W + pad * 2, H = src.H + pad * 2;
            var col = new Vector3[W * H];
            var filled = new bool[W * H];
            byte maxA = src.Px.Length == 0 ? (byte)0 : src.Px.Max(c => c.A);
            int seedA = Math.Max(1, Math.Min(32, maxA / 2));
            Vector3 sum = Vector3.Zero; float wsum = 0f;
            for (int y = 0; y < src.H; y++)
                for (int x = 0; x < src.W; x++)
                {
                    Color c = src[x, y];
                    if (c.A > 0) { sum += c.ToVector3() * c.A; wsum += c.A; }
                    if (c.A < seedA) continue;
                    int i = (y + pad) * W + x + pad;
                    col[i] = c.ToVector3();
                    filled[i] = true;
                }
            Vector3 mean = wsum > 0 ? sum / wsum : new Vector3(0.5f);

            var newly = new List<int>();
            for (int pass = 0; pass < BleedRadius; pass++)
            {
                newly.Clear();
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        if (filled[i]) continue;
                        Vector3 acc = Vector3.Zero; int n = 0;
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            int yy = y + dy;
                            if (yy < 0 || yy >= H) continue;
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int xx = x + dx;
                                if ((dx | dy) == 0 || xx < 0 || xx >= W) continue;
                                int j = yy * W + xx;
                                if (filled[j]) { acc += col[j]; n++; }
                            }
                        }
                        if (n > 0) { col[i] = acc / n; newly.Add(i); }
                    }
                if (newly.Count == 0) break;
                foreach (int i in newly) filled[i] = true;
            }

            var dst = new Img(W, H);
            for (int i = 0; i < dst.Px.Length; i++)
            {
                Vector3 c = filled[i] ? col[i] : mean;
                dst.Px[i] = new Color(c.X, c.Y, c.Z, 1f);
            }
            return dst;
        }

        // ------------------------------------------------------------------ montar

        public static void HdAssemble(Game game)
        {
            string outRgb = Path.Combine(WorkDir, "out_rgb"), outAlpha = Path.Combine(WorkDir, "out_alpha");
            var problems = new List<string>();
            int built = 0, spritesOk = 0;
            var sheets = FindSheets(game).ToList();
            foreach (string sheet in sheets)
            {
                List<Frame> frames = ReadFrames(sheet, out _);
                Img atlas = frames == null ? null : LoadAtlas(game, sheet);
                if (atlas == null) { problems.Add($"{sheet}: no se pudo leer la hoja original"); continue; }
                var canvas = new Img(atlas.W * AiScale, atlas.H * AiScale);
                foreach (Frame f in frames)
                {
                    string job = JobName(sheet, f.Name);
                    Img sprite = LoadAiResult(outRgb, outAlpha, job, f.W, f.H, out string error);
                    if (sprite == null)
                    {
                        problems.Add($"{sheet}/{f.Name}: {error}; se usa el original ampliado");
                        sprite = Resample(Extract(atlas, f), 0, 0, f.W, f.H, f.W * AiScale, f.H * AiScale);
                    }
                    else spritesOk++;
                    int tw = f.W * AiScale, th = f.H * AiScale, dx0 = f.X * AiScale, dy0 = f.Y * AiScale;
                    for (int y = 0; y < th; y++)
                        for (int x = 0; x < tw; x++)
                        {
                            // Rotado: el atlas guarda el sprite girado 90 grados en sentido horario.
                            int ax = f.Rotated ? dx0 + (th - 1 - y) : dx0 + x;
                            int ay = f.Rotated ? dy0 + x : dy0 + y;
                            if (ax < canvas.W && ay < canvas.H) canvas[ax, ay] = sprite[x, y];
                        }
                }
                SavePng(canvas, Path.Combine(HdTextures.Root, SheetsFolder, "images", sheet + ".png"));
                built++;
                Log($"{sheet}: {canvas.W}x{canvas.H} ({frames.Count} sprites)");
            }

            var loose = FindLooseTextures(game, new HashSet<string>(sheets, StringComparer.OrdinalIgnoreCase));
            foreach (string key in loose)
            {
                Img orig = LoadTextureUnpremultiplied(game, key);
                Img result = LoadAiResult(outRgb, outAlpha, LooseJobName(key), orig.W, orig.H, out string error);
                if (result == null)
                {
                    problems.Add($"{key}: {error}; se usa el original ampliado");
                    result = Resample(orig, 0, 0, orig.W, orig.H, orig.W * AiScale, orig.H * AiScale);
                }
                SavePng(result, Path.Combine(HdTextures.Root, key.Replace('/', Path.DirectorySeparatorChar) + ".png"));
                built++;
                Log($"{key}: {result.W}x{result.H}");
            }

            var report = new StringBuilder();
            report.AppendLine("PAQUETE HD 4x (realesrgan-x4plus-anime, sprite por sprite)");
            report.AppendLine($"Texturas generadas: {built} ({sheets.Count} hojas de sprites + {loose.Count} sueltas)");
            report.AppendLine($"Sprites reescalados con IA: {spritesOk}");
            report.AppendLine(problems.Count == 0 ? "Problemas: ninguno" : $"Problemas ({problems.Count}):");
            foreach (string p in problems) report.AppendLine("  - " + p);
            File.WriteAllText(Path.Combine(HdTextures.Root, "INFORME_HD.txt"), report.ToString(), new UTF8Encoding(false));
            Log(report.ToString());
        }

        /// <summary>Recombina RGB 4x + alfa 4x de la IA, quita el margen y devuelve el sprite (w*4 x h*4).</summary>
        private static Img LoadAiResult(string outRgb, string outAlpha, string job, int w, int h, out string error)
        {
            error = null;
            int W = (w + AiPad * 2) * AiScale, H = (h + AiPad * 2) * AiScale;
            Img rgb = DecodePng(Path.Combine(outRgb, job));
            if (rgb == null) { error = "falta la salida RGB de la IA"; return null; }
            if (rgb.W != W || rgb.H != H) { error = $"la salida RGB mide {rgb.W}x{rgb.H} en vez de {W}x{H}"; return null; }
            Img alpha = null;
            string alphaPath = Path.Combine(outAlpha, job);
            bool needsAlpha = File.Exists(Path.Combine(WorkDir, "in_alpha", job));
            if (needsAlpha)
            {
                alpha = DecodePng(alphaPath);
                if (alpha == null) { error = "falta la salida de alfa de la IA"; return null; }
                if (alpha.W != W || alpha.H != H) { error = $"la salida de alfa mide {alpha.W}x{alpha.H}"; return null; }
                SmoothAlpha(alpha);
            }
            int off = AiPad * AiScale, tw = w * AiScale, th = h * AiScale;
            var dst = new Img(tw, th);
            for (int y = 0; y < th; y++)
                for (int x = 0; x < tw; x++)
                {
                    Color c = rgb[x + off, y + off];
                    byte a = alpha == null ? (byte)255 : alpha[x + off, y + off].R;
                    dst[x, y] = new Color(c.R, c.G, c.B, a);
                }
            return dst;
        }

        /// <summary>
        /// Suavizado antialias muy fino del alfa (desenfoque binomial 3x3 a resolucion 4x, ~0,18 px del original):
        /// quita los escalones que deja la IA en las siluetas sin volverlas borrosas. Limpia ruido en los extremos.
        /// </summary>
        private static void SmoothAlpha(Img a)
        {
            int W = a.W, H = a.H;
            var src = new byte[W * H];
            for (int i = 0; i < src.Length; i++) src[i] = a.Px[i].R;
            var tmp = new float[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int l = Math.Max(0, x - 1), r = Math.Min(W - 1, x + 1);
                    tmp[y * W + x] = (src[y * W + l] + 2f * src[y * W + x] + src[y * W + r]) * 0.25f;
                }
            for (int y = 0; y < H; y++)
            {
                int u = Math.Max(0, y - 1), d = Math.Min(H - 1, y + 1);
                for (int x = 0; x < W; x++)
                {
                    float v = (tmp[u * W + x] + 2f * tmp[y * W + x] + tmp[d * W + x]) * 0.25f;
                    byte b = v < 2f ? (byte)0 : v > 253f ? (byte)255 : (byte)(v + 0.5f);
                    a.Px[y * W + x] = new Color(b, b, b, (byte)255);
                }
            }
        }

        /// <summary>Decodifica un PNG sin pasar por la GPU (sin limite de 4096 px).</summary>
        private static Img DecodePng(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                ImageResult r = ImageResult.FromMemory(File.ReadAllBytes(path), ColorComponents.RedGreenBlueAlpha);
                var img = new Img(r.Width, r.Height);
                byte[] d = r.Data;
                for (int i = 0; i < img.Px.Length; i++)
                    img.Px[i] = new Color(d[i * 4], d[i * 4 + 1], d[i * 4 + 2], d[i * 4 + 3]);
                return img;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // ------------------------------------------------------------------ verificar

        public static void HdVerify(Game game)
        {
            var sheets = FindSheets(game).ToList();
            var keys = sheets.Select(s => SheetsFolder + "/images/" + s)
                .Concat(FindLooseTextures(game, new HashSet<string>(sheets, StringComparer.OrdinalIgnoreCase))).ToList();
            int ok = 0;
            var problems = new List<string>();
            foreach (string key in keys)
            {
                string png = Path.Combine(HdTextures.Root, key.Replace('/', Path.DirectorySeparatorChar) + ".png");
                using var probe = new ContentManager(game.Services, game.Content.RootDirectory);
                Texture2D t = probe.Load<Texture2D>(key);
                int ew = t.Width * AiScale, eh = t.Height * AiScale;
                probe.Unload();
                if (!File.Exists(png)) { problems.Add($"{key}: no existe"); continue; }
                Img img = DecodePng(png);
                if (img == null) { problems.Add($"{key}: PNG corrupto o ilegible"); continue; }
                if (img.W != ew || img.H != eh) { problems.Add($"{key}: mide {img.W}x{img.H}, se esperaba {ew}x{eh}"); continue; }
                if (img.Px.All(c => c.A == 0)) { problems.Add($"{key}: totalmente transparente"); continue; }
                ok++;
            }
            Log($"verificacion: {ok}/{keys.Count} PNG correctos (4x exacto, legibles)");
            foreach (string p in problems) Log("  PROBLEMA " + p);
        }
    }
}
