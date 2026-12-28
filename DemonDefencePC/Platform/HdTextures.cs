// Texturas HD/4K: reemplazos PNG en "ContentHD/" junto al ejecutable, con la misma ruta relativa
// que el XNB original (Content/GameImages/images/enemy.xnb -> ContentHD/GameImages/images/enemy.png).
//
// La textura de la GPU conserva la resolucion completa del PNG, pero el CCTexture2D sigue informando
// el tamano logico del XNB original (PixelsWide/High y ContentSize). Como cocos2d calcula las UV
// dividiendo entre PixelsWide/High, todos los .plist, rectangulos de sprite y tamanos siguen siendo
// exactos y el HD se puede activar o desactivar en caliente cambiando solo la textura de la GPU.
using System;
using System.Collections.Generic;
using System.IO;
using cocos2d;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class HdTextures
    {
        public const string FolderName = "ContentHD";

        /// <summary>Tamano maximo de textura del perfil HiDef de MonoGame. Si un PNG es mayor se reduce al cargarlo.</summary>
        public const int MaxTextureSize = 4096;

        /// <summary>Hay que reducir la textura a la mitad: supera el lado maximo o, en moviles con poca RAM, el area maxima.</summary>
        private static bool TooLarge(int w, int h) => w > MaxTextureSize || h > MaxTextureSize || (long)w * h > MaxTexturePixels;

#if ANDROID
        private static long s_maxPixels;

        /// <summary>Moviles de 4 GB o menos: 8 Mpx por textura (los fondos de 4096x4096 pasan a 2048x2048, que sigue siendo el
        /// doble del original; enemigos y torres quedan intactos). Evita que el sistema cierre el juego por memoria.</summary>
        private static long MaxTexturePixels
        {
            get
            {
                if (s_maxPixels != 0) return s_maxPixels;
                long limit = 2048L * 4096L;
                try
                {
                    var am = (Android.App.ActivityManager)Android.App.Application.Context.GetSystemService(Android.Content.Context.ActivityService);
                    var mi = new Android.App.ActivityManager.MemoryInfo();
                    am.GetMemoryInfo(mi);
                    if (mi.TotalMem > 4400L * 1024 * 1024 && !am.IsLowRamDevice) limit = (long)MaxTextureSize * MaxTextureSize;
                    Log($"RAM {mi.TotalMem / (1024 * 1024)} MB: maximo {limit / (1024 * 1024)} Mpx por textura");
                }
                catch (Exception ex) { Log($"no se pudo leer la RAM: {ex.Message}"); }
                s_maxPixels = limit;
                return limit;
            }
        }
#else
        private const long MaxTexturePixels = (long)MaxTextureSize * MaxTextureSize;
#endif

        public static string Root => Path.Combine(AppContext.BaseDirectory, FolderName);

        public static bool Enabled => DisplayManager.Settings.HdTextures;

        private static readonly Dictionary<string, Point> s_logicalSizes = new Dictionary<string, Point>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, Texture2D> s_hdCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);
        private static readonly List<WeakReference<CCTexture2D>> s_tracked = new List<WeakReference<CCTexture2D>>();
        private static int s_availableCount = -1;

        /// <summary>Numero de PNG disponibles en ContentHD (se cuenta una vez; se refresca al recargar).</summary>
#if ANDROID
        private static Dictionary<string, string> s_androidAssets;

        private static Dictionary<string, string> GetAndroidAssets()
        {
            if (s_androidAssets != null) return s_androidAssets;
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var mgr = Android.App.Application.Context.Assets;
                ScanAndroidAssets(mgr, FolderName, map);
            }
            catch (Exception ex) { Log($"error escaneando Assets: {ex.Message}"); }
            s_androidAssets = map;
            return map;
        }

        private static void ScanAndroidAssets(Android.Content.Res.AssetManager mgr, string dir, Dictionary<string, string> map)
        {
            string[] items = mgr.List(dir);
            if (items == null) return;
            foreach (string name in items)
            {
                string full = string.IsNullOrEmpty(dir) ? name : dir + "/" + name;
                if (name.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    string rel = full.Substring(FolderName.Length + 1);
                    string key = rel.Substring(0, rel.Length - 4);
                    map[key] = full;
                }
                else
                {
                    ScanAndroidAssets(mgr, full, map);
                }
            }
        }

        private static byte[] ReadPngBytes(string path)
        {
            using var stream = Android.App.Application.Context.Assets.Open(path);
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }
#else
        private static byte[] ReadPngBytes(string path) => File.ReadAllBytes(path);
#endif

        public static int AvailableCount
        {
            get
            {
#if ANDROID
                return GetAndroidAssets().Count;
#else
                if (s_availableCount < 0)
                {
                    try
                    {
                        s_availableCount = Directory.Exists(Root)
                            ? Directory.GetFiles(Root, "*.png", SearchOption.AllDirectories).Length
                            : 0;
                    }
                    catch (Exception)
                    {
                        s_availableCount = 0;
                    }
                }
                return s_availableCount;
#endif
            }
        }

        /// <summary>Clave del cache de cocos ("GameImages/images/enemy") normalizada, sin extension.</summary>
        public static string NormalizeKey(string key)
        {
            string k = key.Replace('\\', '/').TrimStart('/');
            if (k.StartsWith("Content/", StringComparison.OrdinalIgnoreCase)) k = k.Substring(8);
            string ext = Path.GetExtension(k);
            if (!string.IsNullOrEmpty(ext)) k = k.Substring(0, k.Length - ext.Length);
            return k;
        }

        /// <summary>Ruta del PNG HD para una clave, o null si no hay reemplazo.</summary>
        public static string FindReplacement(string key)
        {
#if ANDROID
            return GetAndroidAssets().TryGetValue(NormalizeKey(key), out string assetPath) ? assetPath : null;
#else
            string path = Path.Combine(Root, NormalizeKey(key).Replace('/', Path.DirectorySeparatorChar) + ".png");
            return File.Exists(path) ? path : null;
#endif
        }

        /// <summary>
        /// Carga la textura para una clave del cache: el PNG HD si esta activado y existe, si no el XNB.
        /// Devuelve tambien el tamano logico (el del XNB) que debe informar el CCTexture2D.
        /// </summary>
        public static Texture2D Load(string key, out bool isHd, out int logicalWidth, out int logicalHeight)
        {
            CCApplication app = CCApplication.sharedApplication();
            if (Enabled)
            {
                string png = FindReplacement(key);
                if (png != null)
                {
                    try
                    {
                        Point logical = LogicalSize(key);
                        Texture2D hd = LoadHd(app.GraphicsDevice, key, png, logical);
                        isHd = true;
                        logicalWidth = logical.X;
                        logicalHeight = logical.Y;
                        return hd;
                    }
                    catch (Exception ex)
                    {
                        Log($"no se pudo cargar {png}: {ex.Message}. Se usa el original.");
                    }
                }
            }
            Texture2D sd = app.content.Load<Texture2D>(key);
            isHd = false;
            logicalWidth = sd.Width;
            logicalHeight = sd.Height;
            return sd;
        }

        /// <summary>Registra un CCTexture2D creado por el cache para poder recargarlo al cambiar la opcion.</summary>
        public static void Track(CCTexture2D texture)
        {
            lock (s_tracked)
            {
                s_tracked.Add(new WeakReference<CCTexture2D>(texture));
            }
        }

        /// <summary>
        /// Aplica la opcion en caliente: cada textura cargada pasa a HD o vuelve al XNB original.
        /// Los tamanos logicos no cambian, asi que sprites, atlas y .plist siguen funcionando igual.
        /// </summary>
        public static void ReloadAll()
        {
            s_availableCount = -1;
            CCApplication app = CCApplication.sharedApplication();
            var alive = new List<CCTexture2D>();
            lock (s_tracked)
            {
                s_tracked.RemoveAll(w => !w.TryGetTarget(out _));
                foreach (var w in s_tracked)
                    if (w.TryGetTarget(out CCTexture2D t)) alive.Add(t);
            }

            int toHd = 0, toSd = 0;
            foreach (CCTexture2D tex in alive)
            {
                if (tex.SourceKey == null) continue;
                string png = Enabled ? FindReplacement(tex.SourceKey) : null;
                try
                {
                    if (png != null && !tex.IsHdReplacement)
                    {
                        Texture2D hd = LoadHd(app.GraphicsDevice, tex.SourceKey, png,
                            new Point(tex.PixelsWide, tex.PixelsHigh));
                        tex.ReplaceGpuTexture(hd, true);
                        toHd++;
                    }
                    else if (png == null && tex.IsHdReplacement)
                    {
                        tex.ReplaceGpuTexture(app.content.Load<Texture2D>(tex.SourceKey), false);
                        toSd++;
                    }
                }
                catch (Exception ex)
                {
                    Log($"recarga de {tex.SourceKey} fallida: {ex.Message}");
                }
            }

            if (!Enabled)
            {
                // Ninguna textura usa ya los PNG: libera la memoria de la GPU.
                PurgeCache();
            }
            Log($"recarga: {toHd} a HD, {toSd} al original.");
        }

        /// <summary>Contexto grafico perdido (Android): vuelve a leer y subir los PNG HD que estan en uso.</summary>
        internal static void ReloadAfterDeviceLoss()
        {
            lock (s_hdCache)
            {
                foreach (Texture2D t in s_hdCache.Values) t?.Dispose();
                s_hdCache.Clear();
            }
            var alive = new List<CCTexture2D>();
            lock (s_tracked)
            {
                foreach (var w in s_tracked)
                    if (w.TryGetTarget(out CCTexture2D t) && t.IsHdReplacement && t.SourceKey != null) alive.Add(t);
            }
            CCApplication app = CCApplication.sharedApplication();
            foreach (CCTexture2D tex in alive)
            {
                try
                {
                    string png = FindReplacement(tex.SourceKey);
                    if (png != null)
                        tex.ReplaceGpuTexture(LoadHd(app.GraphicsDevice, tex.SourceKey, png, new Point(tex.PixelsWide, tex.PixelsHigh)), true);
                    else
                        tex.ReplaceGpuTexture(app.content.Load<Texture2D>(tex.SourceKey), false);
                }
                catch (Exception ex)
                {
                    Log($"recuperacion de {tex.SourceKey} fallida: {ex.Message}");
                }
            }
        }

        /// <summary>Textura decodificada en segundo plano (RGBA + mipmaps listos para subir a GPU).</summary>
        public sealed class DecodedTexture
        {
            public string Key;
            public int Width, Height;
            public List<byte[]> Mips;
        }

        /// <summary>Comprueba si una textura HD ya esta subida en VRAM.</summary>
        public static bool IsCachedOnGpu(string key)
        {
            string k = NormalizeKey(key);
            lock (s_hdCache)
            {
                return s_hdCache.TryGetValue(k, out Texture2D tex) && tex != null && !tex.IsDisposed;
            }
        }

        /// <summary>Decodifica PNG + mipmaps fuera del hilo principal (sin tocar GraphicsDevice).</summary>
        public static DecodedTexture DecodeOffThread(string key)
        {
            string k = NormalizeKey(key);
            if (IsCachedOnGpu(k)) return null;
            string path = FindReplacement(k);
            if (path == null) return null;

            byte[] raw;
            int w, h;
#if ANDROID
            raw = DecodeAndroidRgbaPremul(path, out w, out h);
#else
            StbImageSharp.ImageResult img = StbImageSharp.ImageResult.FromMemory(ReadPngBytes(path),
                StbImageSharp.ColorComponents.RedGreenBlueAlpha);
            w = img.Width;
            h = img.Height;
            raw = img.Data;
            PremultiplyAlpha(raw);
#endif
            while (TooLarge(w, h))
                raw = DownsampleBytes(raw, w, h, out w, out h);

            var mips = new List<byte[]>(12) { raw };
            int lw = w, lh = h;
            byte[] cur = raw;
            while (lw > 1 || lh > 1)
            {
                cur = DownsampleBytes(cur, lw, lh, out lw, out lh);
                mips.Add(cur);
            }
            return new DecodedTexture { Key = k, Width = w, Height = h, Mips = mips };
        }

        /// <summary>Sube a la GPU una textura ya decodificada en segundo plano (solo SetData, pocos ms).</summary>
        public static void UploadDecodedToGpu(GraphicsDevice gd, DecodedTexture d)
        {
            if (gd == null || d == null || d.Mips == null || d.Mips.Count == 0) return;
            lock (s_hdCache)
            {
                if (s_hdCache.TryGetValue(d.Key, out Texture2D existing) && existing != null && !existing.IsDisposed)
                    return;
            }
            var tex = new Texture2D(gd, d.Width, d.Height, true, SurfaceFormat.Color);
            int levels = Math.Min(d.Mips.Count, tex.LevelCount);
            for (int lv = 0; lv < levels; lv++)
                tex.SetData(lv, null, d.Mips[lv], 0, d.Mips[lv].Length);
            tex.Name = d.Key;
            lock (s_hdCache)
            {
                if (s_hdCache.TryGetValue(d.Key, out Texture2D race) && race != null && !race.IsDisposed)
                {
                    tex.Dispose();
                    return;
                }
                s_hdCache[d.Key] = tex;
            }
            Log($"{d.Key}: HD precargada {d.Width}x{d.Height}");
        }

        /// <summary>Libera las texturas HD en GPU/RAM al cambiar de escena (preservando las claves precargadas para la siguiente pantalla).</summary>
        public static void PurgeCache(HashSet<string> keepKeys = null)
        {
            lock (s_hdCache)
            {
                if (keepKeys == null || keepKeys.Count == 0)
                {
                    foreach (Texture2D t in s_hdCache.Values)
                    {
                        try { if (t != null && !t.IsDisposed) t.Dispose(); } catch { }
                    }
                    s_hdCache.Clear();
                }
                else
                {
                    var toRemove = new List<string>();
                    foreach (var kv in s_hdCache)
                    {
                        if (!keepKeys.Contains(kv.Key))
                        {
                            try { if (kv.Value != null && !kv.Value.IsDisposed) kv.Value.Dispose(); } catch { }
                            toRemove.Add(kv.Key);
                        }
                    }
                    foreach (string rk in toRemove) s_hdCache.Remove(rk);
                }
            }
            lock (s_tracked)
            {
                s_tracked.Clear();
            }
        }

        /// <summary>Tamano del XNB original (se consulta una vez con un ContentManager temporal).</summary>
        private static Point LogicalSize(string key)
        {
            string k = NormalizeKey(key);
            if (s_logicalSizes.TryGetValue(k, out Point p)) return p;
            CCApplication app = CCApplication.sharedApplication();
            using (var probe = new ContentManager(app.Game.Services, app.content.RootDirectory))
            {
                Texture2D t = probe.Load<Texture2D>(key);
                p = new Point(t.Width, t.Height);
                probe.Unload();
            }
            s_logicalSizes[k] = p;
            return p;
        }

        private static Texture2D LoadHd(GraphicsDevice gd, string key, string path, Point logical)
        {
            string k = NormalizeKey(key);
            lock (s_hdCache)
            {
                if (s_hdCache.TryGetValue(k, out Texture2D cached) && cached != null && !cached.IsDisposed) return cached;
            }

            byte[] raw;
            int w, h;
#if ANDROID
            // Android: decodificador nativo C/NEON (BitmapFactory) con premultiplicacion nativa.
            // Evita el cuello de botella de StbImageSharp en CPU movil y reduce los picos de RAM (sin copia Color[]).
            raw = DecodeAndroidRgbaPremul(path, out w, out h);
#else
            // Se decodifica en CPU (StbImageSharp): admite PNG de 8192 px (un atlas de 2048 a 4x), que
            // Texture2D.FromStream rechaza en HiDef. El PNG trae alfa normal y se premultiplica UNA sola vez aqui.
            StbImageSharp.ImageResult img = StbImageSharp.ImageResult.FromMemory(ReadPngBytes(path),
                StbImageSharp.ColorComponents.RedGreenBlueAlpha);
            w = img.Width;
            h = img.Height;
            raw = img.Data;
            PremultiplyAlpha(raw);
#endif

            // Reduce a la mitad mientras supere el maximo de la GPU (las UV son relativas, no cambia nada mas).
            while (TooLarge(w, h))
            {
                raw = DownsampleBytes(raw, w, h, out w, out h);
            }

            float rx = (float)w / logical.X, ry = (float)h / logical.Y;
            if (Math.Abs(rx - ry) > 0.01f * Math.Max(rx, ry))
                Log($"aviso: {k}.png ({w}x{h}) no mantiene la proporcion del original ({logical.X}x{logical.Y}).");

            // Mipmaps: una textura 4K vista a menor tamano no parpadea ni se ve granulada.
            // Se sube byte[] directo sin asignar un segundo array Color[w * h].
            var tex = new Texture2D(gd, w, h, true, SurfaceFormat.Color);
            int level = 0;
            tex.SetData(level, null, raw, 0, raw.Length);
            int lw = w, lh = h;
            while (lw > 1 || lh > 1)
            {
                raw = DownsampleBytes(raw, lw, lh, out lw, out lh);
                level++;
                if (level >= tex.LevelCount) break;
                tex.SetData(level, null, raw, 0, raw.Length);
            }
            tex.Name = k;
            lock (s_hdCache)
            {
                s_hdCache[k] = tex;
            }
            Log($"{k}: HD {w}x{h} (logico {logical.X}x{logical.Y}, x{rx:0.##})");
            return tex;
        }

#if ANDROID
        private static byte[] DecodeAndroidRgbaPremul(string assetPath, out int width, out int height)
        {
            var mgr = Android.App.Application.Context.Assets;
            var bounds = new Android.Graphics.BitmapFactory.Options { InJustDecodeBounds = true };
            using (var s0 = mgr.Open(assetPath))
            {
                Android.Graphics.BitmapFactory.DecodeStream(s0, null, bounds);
            }

            int sample = 1;
            int bw = bounds.OutWidth, bh = bounds.OutHeight;
            while (TooLarge(bw / sample, bh / sample))
                sample *= 2;

            var opts = new Android.Graphics.BitmapFactory.Options
            {
                InPreferredConfig = Android.Graphics.Bitmap.Config.Argb8888,
                InPremultiplied = true,
                InScaled = false,
                InSampleSize = sample
            };

            using var s1 = mgr.Open(assetPath);
            using var bmp = Android.Graphics.BitmapFactory.DecodeStream(s1, null, opts);
            if (bmp == null)
                throw new InvalidOperationException($"BitmapFactory devolvio null para {assetPath}");

            width = bmp.Width;
            height = bmp.Height;
            byte[] rgba = new byte[width * height * 4];
            using (var buf = Java.Nio.ByteBuffer.AllocateDirect(rgba.Length))
            {
                bmp.CopyPixelsToBuffer(buf);
                System.Runtime.InteropServices.Marshal.Copy(buf.GetDirectBufferAddress(), rgba, 0, rgba.Length);
            }
            bmp.Recycle();
            return rgba;
        }
#endif

        /// <summary>Reduccion 2x2 (promedio) directo en RGBA byte[] premultiplicados, sin asignar Color[].</summary>
        private static byte[] DownsampleBytes(byte[] src, int w, int h, out int nw, out int nh)
        {
            nw = Math.Max(1, w / 2);
            nh = Math.Max(1, h / 2);
            var dst = new byte[nw * nh * 4];
            int stride = w * 4;
            for (int y = 0; y < nh; y++)
            {
                int y0 = Math.Min(h - 1, y * 2) * stride;
                int y1 = Math.Min(h - 1, y * 2 + 1) * stride;
                int rowOut = y * nw * 4;
                for (int x = 0; x < nw; x++)
                {
                    int x0 = Math.Min(w - 1, x * 2) * 4;
                    int x1 = Math.Min(w - 1, x * 2 + 1) * 4;
                    int i00 = y0 + x0, i10 = y0 + x1, i01 = y1 + x0, i11 = y1 + x1;
                    int o = rowOut + x * 4;
                    dst[o]     = (byte)((src[i00]     + src[i10]     + src[i01]     + src[i11]     + 2) >> 2);
                    dst[o + 1] = (byte)((src[i00 + 1] + src[i10 + 1] + src[i01 + 1] + src[i11 + 1] + 2) >> 2);
                    dst[o + 2] = (byte)((src[i00 + 2] + src[i10 + 2] + src[i01 + 2] + src[i11 + 2] + 2) >> 2);
                    dst[o + 3] = (byte)((src[i00 + 3] + src[i10 + 3] + src[i01 + 3] + src[i11 + 3] + 2) >> 2);
                }
            }
            return dst;
        }

        /// <summary>RGBA bytes: R, G y B se multiplican por A/255 (evita halos negros con AlphaBlend).</summary>
        private static void PremultiplyAlpha(byte[] data)
        {
            for (int i = 0; i + 3 < data.Length; i += 4)
            {
                byte a = data[i + 3];
                if (a == 255) continue;
                if (a == 0)
                {
                    data[i] = data[i + 1] = data[i + 2] = 0;
                    continue;
                }
                float f = a / 255f;
                data[i] = (byte)(data[i] * f + 0.5f);
                data[i + 1] = (byte)(data[i + 1] * f + 0.5f);
                data[i + 2] = (byte)(data[i + 2] * f + 0.5f);
            }
        }

        /// <summary>Reduccion 2x2 (promedio) sobre datos premultiplicados, con tamanos impares cubiertos.</summary>
        private static Color[] Downsample(Color[] src, int w, int h, out int nw, out int nh)
        {
            nw = Math.Max(1, w / 2);
            nh = Math.Max(1, h / 2);
            var dst = new Color[nw * nh];
            for (int y = 0; y < nh; y++)
            {
                int y0 = Math.Min(h - 1, y * 2), y1 = Math.Min(h - 1, y * 2 + 1);
                for (int x = 0; x < nw; x++)
                {
                    int x0 = Math.Min(w - 1, x * 2), x1 = Math.Min(w - 1, x * 2 + 1);
                    Color a = src[y0 * w + x0], b = src[y0 * w + x1], c = src[y1 * w + x0], d = src[y1 * w + x1];
                    dst[y * nw + x] = new Color(
                        (byte)((a.R + b.R + c.R + d.R + 2) >> 2),
                        (byte)((a.G + b.G + c.G + d.G + 2) >> 2),
                        (byte)((a.B + b.B + c.B + d.B + 2) >> 2),
                        (byte)((a.A + b.A + c.A + d.A + 2) >> 2));
                }
            }
            return dst;
        }

        /// <summary>
        /// Exporta todas las texturas XNB originales a "ContentHD_originales/" como PNG con alfa normal
        /// (sin premultiplicar), con la misma ruta relativa. Reescala esos PNG (2x o 4x, misma proporcion)
        /// y copialos a "ContentHD/" para usarlos como reemplazos.
        /// </summary>
        public static int ExportOriginals(Game game)
        {
            string contentRoot = Path.Combine(AppContext.BaseDirectory, game.Content.RootDirectory);
            string outRoot = Path.Combine(AppContext.BaseDirectory, "ContentHD_originales");
            int count = 0;
            foreach (string xnb in Directory.GetFiles(contentRoot, "*.xnb", SearchOption.AllDirectories))
            {
                string rel = Path.GetRelativePath(contentRoot, xnb);
                string key = rel.Substring(0, rel.Length - 4).Replace('\\', '/');
                using (var probe = new ContentManager(game.Services, game.Content.RootDirectory))
                {
                    try
                    {
                        Texture2D t = probe.Load<Texture2D>(key);
                        Color[] data = TextureDecoder.ReadPixels(t);
                        for (int i = 0; i < data.Length; i++)
                        {
                            Color c = data[i];
                            if (c.A == 0) { data[i] = Color.Transparent; continue; }
                            if (c.A == 255) continue;
                            float inv = 255f / c.A;
                            data[i] = new Color((byte)Math.Min(255f, c.R * inv + 0.5f), (byte)Math.Min(255f, c.G * inv + 0.5f),
                                (byte)Math.Min(255f, c.B * inv + 0.5f), c.A);
                        }
                        using (var outTex = new Texture2D(game.GraphicsDevice, t.Width, t.Height))
                        {
                            outTex.SetData(data);
                            string outPath = Path.Combine(outRoot, key.Replace('/', Path.DirectorySeparatorChar) + ".png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                            using (FileStream fs = File.Create(outPath))
                                outTex.SaveAsPng(fs, t.Width, t.Height);
                        }
                        count++;
                    }
                    catch (Exception ex)
                    {
                        // No es una textura (sonido, datos de nivel, fuente...): se ignora.
                        if (key.Contains("images/")) Log($"omitida {key}: {ex.GetType().Name}: {ex.Message}");
                    }
                    finally
                    {
                        probe.Unload();
                    }
                }
            }
            Log($"exportadas {count} texturas a {outRoot}");
            return count;
        }

        private static void Log(string msg)
        {
            CCLog.Log("HD: {0}", msg);
            Console.Error.WriteLine("[HD] " + msg);
#if ANDROID
            Android.Util.Log.Info("DemonDefence", "[HD] " + msg);
#endif
        }
    }
}
