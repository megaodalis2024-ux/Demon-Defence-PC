// Reescalado HD sin sangrado de bordes, en dos pasos:
//
//   DemonDefence.exe --export-sprites
//       Lee cada hoja de sprites (la lista de frames va dentro de GameImages/<hoja>.xnb y la imagen en
//       GameImages/images/<hoja>.xnb), recorta cada sprite, deshace la rotacion del atlas, le pone un margen
//       transparente de 8 px y lo guarda en  Sprites_originales/<hoja>/<sprite>.png
//       (tambien deja el .plist en texto, por si se quiere usar con otras herramientas).
//
//   (el usuario reescala Sprites_originales/ con Upscayl / Real-ESRGAN y guarda el resultado en Sprites_HD/
//    con la misma estructura de carpetas y nombres; vale cualquier factor, 2x, 3x, 4x...)
//
//   DemonDefence.exe --pack-sprites
//       Reconstruye cada atlas a la escala del reescalado, colocando cada sprite en su sitio exacto (quita el
//       margen y vuelve a rotar los que iban rotados), y lo guarda en ContentHD/GameImages/images/<hoja>.png,
//       que es donde el juego busca los reemplazos HD. Si falta algun sprite reescalado se usa el original
//       ampliado, y si el reescalador perdio la transparencia se recupera la del original.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using cocos2d;
using cocos2d.Framework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static partial class SpriteTools
    {
        public const int Padding = 8;
        public const string OriginalsFolder = "Sprites_originales";
        public const string UpscaledFolder = "Sprites_HD";
        private const string SheetsFolder = "GameImages";

        private sealed class Frame
        {
            public string Name;
            public int X, Y, W, H;   // W/H = tamano del sprite sin rotar
            public bool Rotated;     // en el atlas ocupa H x W, girado 90 grados en sentido horario
            public int BoxW => Rotated ? H : W;
            public int BoxH => Rotated ? W : H;
        }

        private sealed class Img
        {
            public int W, H;
            public Color[] Px;
            public Img(int w, int h) { W = w; H = h; Px = new Color[w * h]; }
            public Color this[int x, int y] { get => Px[y * W + x]; set => Px[y * W + x] = value; }
        }

        // ------------------------------------------------------------------ exportar

        public static void ExportSprites(Game game)
        {
            string outRoot = Path.Combine(AppContext.BaseDirectory, OriginalsFolder);
            int sheets = 0, sprites = 0;
            foreach (string sheet in FindSheets(game))
            {
                List<Frame> frames = ReadFrames(sheet, out string plistXml);
                if (frames == null) continue;
                Img atlas = LoadAtlas(game, sheet);
                if (atlas == null) continue;

                string dir = Path.Combine(outRoot, sheet);
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(outRoot, sheet + ".plist"), plistXml, new UTF8Encoding(false));
                foreach (Frame f in frames)
                {
                    Img sprite = Extract(atlas, f);
                    var padded = new Img(f.W + Padding * 2, f.H + Padding * 2);
                    for (int y = 0; y < f.H; y++)
                        for (int x = 0; x < f.W; x++)
                            padded[x + Padding, y + Padding] = sprite[x, y];
                    SavePng(padded, Path.Combine(dir, SafeName(f.Name)));
                    sprites++;
                }
                sheets++;
                Log($"{sheet}: {frames.Count} sprites ({atlas.W}x{atlas.H})");
            }
            Log($"exportados {sprites} sprites de {sheets} hojas a {outRoot}");
        }

        // ------------------------------------------------------------------ reconstruir

        public static void PackSprites(Game game)
        {
            string hdRoot = Path.Combine(AppContext.BaseDirectory, UpscaledFolder);
            if (!Directory.Exists(hdRoot))
            {
                Log($"no existe la carpeta {hdRoot}: reescala {OriginalsFolder}/ y guarda el resultado ahi");
                return;
            }
            int built = 0;
            foreach (string sheet in FindSheets(game))
            {
                string sheetDir = Path.Combine(hdRoot, sheet);
                if (!Directory.Exists(sheetDir)) continue;
                List<Frame> frames = ReadFrames(sheet, out _);
                Img atlas = frames == null ? null : LoadAtlas(game, sheet);
                if (atlas == null) continue;

                // Escala de la hoja: la mediana de las escalas de sus sprites reescalados.
                var loaded = new Dictionary<Frame, Img>();
                var scales = new List<float>();
                foreach (Frame f in frames)
                {
                    string p = Path.Combine(sheetDir, SafeName(f.Name));
                    if (!File.Exists(p)) continue;
                    Img up = LoadPng(game.GraphicsDevice, p);
                    if (up == null) continue;
                    loaded[f] = up;
                    scales.Add(up.W / (float)(f.W + Padding * 2));
                }
                if (scales.Count == 0) continue;
                scales.Sort();
                float scale = scales[scales.Count / 2];
                if (scale <= 1.01f)
                {
                    Log($"{sheet}: los sprites de {UpscaledFolder} no estan ampliados (x{scale:0.##}); se omite");
                    continue;
                }

                int outW = (int)Math.Round(atlas.W * scale), outH = (int)Math.Round(atlas.H * scale);
                var result = new Img(outW, outH);
                int missing = 0, alphaFixed = 0;
                foreach (Frame f in frames)
                {
                    Img original = Extract(atlas, f);
                    // Destino exacto del sprite en el atlas ampliado.
                    int dx0 = (int)Math.Round(f.X * scale), dy0 = (int)Math.Round(f.Y * scale);
                    int dx1 = (int)Math.Round((f.X + f.BoxW) * scale), dy1 = (int)Math.Round((f.Y + f.BoxH) * scale);
                    int tw = f.Rotated ? dy1 - dy0 : dx1 - dx0;   // tamano sin rotar
                    int th = f.Rotated ? dx1 - dx0 : dy1 - dy0;
                    if (tw <= 0 || th <= 0) continue;

                    Img sprite;
                    if (loaded.TryGetValue(f, out Img up))
                    {
                        // Quita el margen usando la escala propia de esta imagen.
                        float sx = up.W / (float)(f.W + Padding * 2), sy = up.H / (float)(f.H + Padding * 2);
                        sprite = Resample(up, Padding * sx, Padding * sy, f.W * sx, f.H * sy, tw, th);
                        if (IsOpaque(sprite) && !IsOpaque(original))
                        {
                            Img alpha = Resample(original, 0, 0, f.W, f.H, tw, th);
                            for (int i = 0; i < sprite.Px.Length; i++) sprite.Px[i].A = alpha.Px[i].A;
                            alphaFixed++;
                        }
                    }
                    else
                    {
                        sprite = Resample(original, 0, 0, f.W, f.H, tw, th);
                        missing++;
                    }

                    for (int y = 0; y < th; y++)
                        for (int x = 0; x < tw; x++)
                        {
                            // Rotado: el atlas guarda el sprite girado 90 grados en sentido horario.
                            int ax = f.Rotated ? dx0 + (th - 1 - y) : dx0 + x;
                            int ay = f.Rotated ? dy0 + x : dy0 + y;
                            if (ax < outW && ay < outH) result[ax, ay] = sprite[x, y];
                        }
                }

                string outPath = Path.Combine(HdTextures.Root, SheetsFolder, "images", sheet + ".png");
                SavePng(result, outPath);
                built++;
                Log($"{sheet}: atlas HD {outW}x{outH} (x{scale:0.##}), {loaded.Count} sprites reescalados" +
                    (missing > 0 ? $", {missing} sin reescalar (original ampliado)" : "") +
                    (alphaFixed > 0 ? $", transparencia recuperada en {alphaFixed}" : ""));
            }
            Log($"reconstruidos {built} atlas en {Path.Combine(HdTextures.Root, SheetsFolder, "images")}");
        }

        // ------------------------------------------------------------------ hojas y frames

        private static IEnumerable<string> FindSheets(Game game)
        {
            string dir = Path.Combine(AppContext.BaseDirectory, game.Content.RootDirectory, SheetsFolder);
            foreach (string xnb in Directory.GetFiles(dir, "*.xnb").OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
            {
                string name = Path.GetFileNameWithoutExtension(xnb);
                if (File.Exists(Path.Combine(dir, "images", name + ".xnb"))) yield return name;
            }
        }

        private static List<Frame> ReadFrames(string sheet, out string xml)
        {
            xml = null;
            try
            {
                xml = CCApplication.sharedApplication().content.Load<CCContent>(SheetsFolder + "/" + sheet).Content;
            }
            catch (Exception)
            {
                return null; // no es una lista de frames
            }
            XElement root = XDocument.Parse(xml, LoadOptions.None).Root?.Element("dict");
            if (root == null) return null;
            Dictionary<string, XElement> top = ReadDict(root);
            if (!top.TryGetValue("frames", out XElement framesNode)) return null;
            int format = 0;
            if (top.TryGetValue("metadata", out XElement meta) && ReadDict(meta).TryGetValue("format", out XElement fmt))
                int.TryParse(fmt.Value, out format);

            var list = new List<Frame>();
            foreach (KeyValuePair<string, XElement> kv in ReadDict(framesNode))
            {
                Dictionary<string, XElement> d = ReadDict(kv.Value);
                var f = new Frame { Name = kv.Key };
                if (format == 0)
                {
                    f.X = Num(d, "x"); f.Y = Num(d, "y"); f.W = Num(d, "width"); f.H = Num(d, "height");
                }
                else
                {
                    string rectKey = format == 3 ? "textureRect" : "frame";
                    int[] r = Ints(d.TryGetValue(rectKey, out XElement re) ? re.Value : "");
                    if (r.Length < 4) continue;
                    f.X = r[0]; f.Y = r[1]; f.W = r[2]; f.H = r[3];
                    string rotKey = format == 3 ? "textureRotated" : "rotated";
                    f.Rotated = format >= 2 && d.TryGetValue(rotKey, out XElement rot) && rot.Name.LocalName == "true";
                }
                if (f.W > 0 && f.H > 0) list.Add(f);
            }
            return list;
        }

        private static Dictionary<string, XElement> ReadDict(XElement dict)
        {
            var map = new Dictionary<string, XElement>();
            string key = null;
            foreach (XElement e in dict.Elements())
            {
                if (e.Name.LocalName == "key") key = e.Value;
                else if (key != null) { map[key] = e; key = null; }
            }
            return map;
        }

        private static int[] Ints(string s) =>
            Regex.Matches(s, @"-?\d+(\.\d+)?").Select(m => (int)Math.Round(double.Parse(m.Value, CultureInfo.InvariantCulture))).ToArray();

        private static int Num(Dictionary<string, XElement> d, string key) =>
            d.TryGetValue(key, out XElement e) ? (int)Math.Round(double.Parse(e.Value, CultureInfo.InvariantCulture)) : 0;

        private static string SafeName(string frameName)
        {
            string n = frameName.Replace('/', '_').Replace('\\', '_');
            return n.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? n : n + ".png";
        }

        // ------------------------------------------------------------------ imagenes

        /// <summary>Atlas original en RGBA con alfa normal (sin premultiplicar).</summary>
        private static Img LoadAtlas(Game game, string sheet)
        {
            using var probe = new ContentManager(game.Services, game.Content.RootDirectory);
            try
            {
                Texture2D t = probe.Load<Texture2D>(SheetsFolder + "/images/" + sheet);
                var img = new Img(t.Width, t.Height) { Px = TextureDecoder.ReadPixels(t) };
                for (int i = 0; i < img.Px.Length; i++)
                {
                    Color c = img.Px[i];
                    if (c.A == 0) { img.Px[i] = Color.Transparent; continue; }
                    if (c.A == 255) continue;
                    float inv = 255f / c.A;
                    img.Px[i] = new Color((byte)Math.Min(255f, c.R * inv + 0.5f), (byte)Math.Min(255f, c.G * inv + 0.5f),
                        (byte)Math.Min(255f, c.B * inv + 0.5f), c.A);
                }
                return img;
            }
            catch (Exception ex)
            {
                Log($"{sheet}: no se pudo leer el atlas: {ex.Message}");
                return null;
            }
            finally
            {
                probe.Unload();
            }
        }

        /// <summary>Recorta un frame del atlas y lo devuelve sin rotar (W x H).</summary>
        private static Img Extract(Img atlas, Frame f)
        {
            var s = new Img(f.W, f.H);
            for (int y = 0; y < f.H; y++)
                for (int x = 0; x < f.W; x++)
                {
                    int ax = f.Rotated ? f.X + (f.H - 1 - y) : f.X + x;
                    int ay = f.Rotated ? f.Y + x : f.Y + y;
                    if (ax >= 0 && ay >= 0 && ax < atlas.W && ay < atlas.H) s[x, y] = atlas[ax, ay];
                }
            return s;
        }

        /// <summary>Remuestreo bilineal de la region (sx, sy, sw, sh) a dw x dh, con alfa premultiplicado
        /// durante la mezcla para no oscurecer los bordes.</summary>
        private static Img Resample(Img src, float sx, float sy, float sw, float sh, int dw, int dh)
        {
            var d = new Img(dw, dh);
            for (int y = 0; y < dh; y++)
            {
                float fy = sy + (y + 0.5f) * sh / dh - 0.5f;
                for (int x = 0; x < dw; x++)
                {
                    float fx = sx + (x + 0.5f) * sw / dw - 0.5f;
                    int x0 = (int)Math.Floor(fx), y0 = (int)Math.Floor(fy);
                    float tx = fx - x0, ty = fy - y0;
                    float r = 0, g = 0, b = 0, a = 0;
                    for (int k = 0; k < 4; k++)
                    {
                        int px = Math.Clamp(x0 + (k & 1), 0, src.W - 1);
                        int py = Math.Clamp(y0 + (k >> 1), 0, src.H - 1);
                        float w = ((k & 1) == 1 ? tx : 1 - tx) * ((k >> 1) == 1 ? ty : 1 - ty);
                        Color c = src[px, py];
                        float wa = w * c.A;
                        r += c.R * wa; g += c.G * wa; b += c.B * wa; a += wa;
                    }
                    d[x, y] = a <= 0.001f ? Color.Transparent
                        : new Color((byte)Math.Clamp(r / a + 0.5f, 0, 255), (byte)Math.Clamp(g / a + 0.5f, 0, 255),
                            (byte)Math.Clamp(b / a + 0.5f, 0, 255), (byte)Math.Clamp(a + 0.5f, 0, 255));
                }
            }
            return d;
        }

        private static bool IsOpaque(Img img) => img.Px.All(c => c.A == 255);

        private static Img LoadPng(GraphicsDevice gd, string path)
        {
            try
            {
                using FileStream fs = File.OpenRead(path);
                using Texture2D t = Texture2D.FromStream(gd, fs);
                var img = new Img(t.Width, t.Height);
                t.GetData(img.Px);
                return img;
            }
            catch (Exception ex)
            {
                Log($"no se pudo leer {path}: {ex.Message}");
                return null;
            }
        }

        /// <summary>Codificador PNG propio (RGBA 8 bits): sin limite de tamano de textura de la GPU.</summary>
        private static void SavePng(Img img, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using var raw = new MemoryStream();
            using (var z = new ZLibStream(raw, CompressionLevel.Optimal, leaveOpen: true))
            {
                byte[] row = new byte[img.W * 4 + 1];
                for (int y = 0; y < img.H; y++)
                {
                    row[0] = 0;
                    for (int x = 0; x < img.W; x++)
                    {
                        Color c = img[x, y];
                        int o = 1 + x * 4;
                        row[o] = c.R; row[o + 1] = c.G; row[o + 2] = c.B; row[o + 3] = c.A;
                    }
                    z.Write(row, 0, row.Length);
                }
            }
            using FileStream fs = File.Create(path);
            fs.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            byte[] ihdr = new byte[13];
            WriteBE(ihdr, 0, img.W); WriteBE(ihdr, 4, img.H);
            ihdr[8] = 8; ihdr[9] = 6; // 8 bits, RGBA
            Chunk(fs, "IHDR", ihdr);
            Chunk(fs, "IDAT", raw.ToArray());
            Chunk(fs, "IEND", Array.Empty<byte>());
        }

        private static void Chunk(Stream s, string type, byte[] data)
        {
            byte[] len = new byte[4]; WriteBE(len, 0, data.Length);
            s.Write(len);
            byte[] t = Encoding.ASCII.GetBytes(type);
            s.Write(t);
            s.Write(data);
            uint crc = Crc(Crc(0xFFFFFFFFu, t), data) ^ 0xFFFFFFFFu;
            byte[] c = new byte[4]; WriteBE(c, 0, (int)crc);
            s.Write(c);
        }

        private static uint[] s_crcTable;

        private static uint Crc(uint crc, byte[] data)
        {
            if (s_crcTable == null)
            {
                s_crcTable = new uint[256];
                for (uint n = 0; n < 256; n++)
                {
                    uint c = n;
                    for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                    s_crcTable[n] = c;
                }
            }
            foreach (byte b in data) crc = s_crcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
            return crc;
        }

        private static void WriteBE(byte[] b, int o, int v)
        {
            b[o] = (byte)(v >> 24); b[o + 1] = (byte)(v >> 16); b[o + 2] = (byte)(v >> 8); b[o + 3] = (byte)v;
        }

        private static void Log(string msg)
        {
            CCLog.Log("Sprites: {0}", msg);
            Console.Error.WriteLine("[Sprites] " + msg);
        }
    }
}
