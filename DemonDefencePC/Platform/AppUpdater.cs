// Actualizador integrado: descarga dentro del juego (con progreso para la barra), comprueba el archivo e instala.
//
//  - Cada plataforma usa SOLO su paquete (lo elige UpdateChecker): .apk en Android, .zip de PC en Windows.
//  - Descarga en segundo plano, con reintentos y reanudacion (el archivo .part se conserva entre intentos).
//  - Antes de instalar se comprueban el tamano y la huella SHA-256 que publica GitHub.
//  - PC: solo se sustituyen los archivos que cambian. Windows deja renombrar un .exe/.dll en uso, asi que los viejos se
//    apartan a "_actualizacion/anterior", entran los nuevos y el juego se reinicia. Si algo falla, se deshace todo.
//    SaveData, settings.json y los registros nunca se tocan.
//  - Android: se abre el instalador del sistema con el APK descargado. El sistema pide confirmacion y, al tener la misma
//    firma, conserva la partida.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DemonDefencePC
{
    public static class AppUpdater
    {
        public enum Stage
        {
            Idle,
            Downloading,
            Verifying,   // tamano y SHA-256
            Preparing,   // PC: extrae lo que cambia
            Ready,       // todo listo: falta instalar
            Error
        }

        private const int ReadTimeoutMs = 20000;
        private const int MaxFailures = 6;      // seguidos, sin recibir ni un byte entre medias

        private static volatile Stage s_stage = Stage.Idle;
        private static volatile string s_error = "";
        private static volatile string s_version = "";
        private static long s_done, s_total, s_speed;
        private static int s_running;
        private static CancellationTokenSource s_cancel;
        private static string s_package = "";

        public static Stage State => s_stage;
        public static string Error => s_error;
        /// <summary>Version que se esta descargando o ya esta lista.</summary>
        public static string Version => s_version;
        public static long Done => Interlocked.Read(ref s_done);
        public static long Total => Interlocked.Read(ref s_total);
        public static long BytesPerSecond => Interlocked.Read(ref s_speed);
        public static bool Busy => s_stage == Stage.Downloading || s_stage == Stage.Verifying || s_stage == Stage.Preparing;

        /// <summary>0..1 de la fase en curso.</summary>
        public static float Fraction
        {
            get
            {
                if (s_stage == Stage.Ready) return 1f;
                long t = Total;
                return t <= 0 ? 0f : Math.Min(1f, Math.Max(0f, (float)(Done / (double)t)));
            }
        }

        private static string WorkFolder
        {
            get
            {
#if ANDROID
                // Android 6 no admite content:// en el instalador: necesita un archivo legible desde fuera.
                Android.Content.Context ctx = Android.App.Application.Context;
                string root = OperatingSystem.IsAndroidVersionAtLeast(24)
                    ? ctx.FilesDir.AbsolutePath
                    : (ctx.GetExternalFilesDir(null) ?? ctx.FilesDir).AbsolutePath;
                return Path.Combine(root, "actualizacion");
#else
                // Dentro de la carpeta del juego: mover archivos en uso solo funciona en el mismo disco.
                return Path.Combine(AppContext.BaseDirectory, "_actualizacion");
#endif
            }
        }

        private static string PackagePath(string version) => Path.Combine(WorkFolder, "DemonDefence-" + version + UpdateChecker.PackageExtension);

        // ================================================================== descarga

        /// <summary>Empieza (o reanuda) la descarga. Devuelve false si no hay paquete para esta plataforma.</summary>
        public static bool Start()
        {
            UpdateChecker.Result r = UpdateChecker.Current;
            if (!r.HasPackage) return false;
            if (Interlocked.Exchange(ref s_running, 1) != 0) return true;
            var cts = new CancellationTokenSource();
            s_cancel = cts;
            s_error = "";
            s_version = r.LatestVersion;
            Interlocked.Exchange(ref s_done, 0);
            Interlocked.Exchange(ref s_total, r.DownloadSize);
            Interlocked.Exchange(ref s_speed, 0);
            s_stage = Stage.Downloading;
            Task.Run(async () =>
            {
                try
                {
                    await RunAsync(r, cts.Token).ConfigureAwait(false);
                    s_stage = Stage.Ready;
                }
                catch (Exception) when (cts.IsCancellationRequested) { s_stage = Stage.Idle; }
                catch (Exception ex)
                {
                    s_error = Explain(ex);
                    s_stage = Stage.Error;
                    CrashLog.Write("No se pudo descargar la actualizacion (el juego sigue)", ex.ToString(), context: false);
                }
                finally
                {
                    s_cancel = null;
                    cts.Dispose();
                    Volatile.Write(ref s_running, 0);
                }
            });
            return true;
        }

        /// <summary>Detiene la descarga. Lo ya descargado se guarda para continuar despues.</summary>
        public static void Cancel()
        {
            try { s_cancel?.Cancel(); } catch (ObjectDisposedException) { }
        }

        private static async Task RunAsync(UpdateChecker.Result r, CancellationToken ct)
        {
            Directory.CreateDirectory(WorkFolder);
            string package = PackagePath(r.LatestVersion), part = package + ".part";
            CleanUp(keepVersion: r.LatestVersion);

            if (!File.Exists(package))
            {
                CheckSpace(r.DownloadSize - (File.Exists(part) ? new FileInfo(part).Length : 0));
                await DownloadAsync(r, part, ct).ConfigureAwait(false);
                Verify(r, part, ct);
                File.Move(part, package, true);
            }
            else Verify(r, package, ct);

            s_package = package;
#if !ANDROID
            ExtractChanges(package, ct);
#endif
        }

        private static async Task DownloadAsync(UpdateChecker.Result r, string part, CancellationToken ct)
        {
            using var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan }; // el limite va por lectura
            int failures = 0;
            while (true)
            {
                long before = File.Exists(part) ? new FileInfo(part).Length : 0;
                if (r.DownloadSize > 0 && before > r.DownloadSize) { File.Delete(part); before = 0; }
                if (r.DownloadSize > 0 && before == r.DownloadSize) return;
                try
                {
                    if (await DownloadPieceAsync(http, r, part, before, ct).ConfigureAwait(false)) return;
                }
                catch (Exception) when (ct.IsCancellationRequested) { throw; }
                catch (Exception ex) when (IsDiskError(ex)) { throw; }
                catch (Exception)
                {
                    long now = File.Exists(part) ? new FileInfo(part).Length : 0;
                    failures = now > before ? 1 : failures + 1;
                    if (failures >= MaxFailures) throw;
                }
                Interlocked.Exchange(ref s_speed, 0);
                await Task.Delay(1000 * Math.Max(1, failures), ct).ConfigureAwait(false);
            }
        }

        /// <summary>Una conexion. True = archivo completo; false = se corto y hay que seguir desde donde quedo.</summary>
        private static async Task<bool> DownloadPieceAsync(HttpClient http, UpdateChecker.Result r, string part, long from, CancellationToken ct)
        {
            using var idle = CancellationTokenSource.CreateLinkedTokenSource(ct);
            idle.CancelAfter(ReadTimeoutMs);
            using var req = new HttpRequestMessage(HttpMethod.Get, r.DownloadUrl);
            req.Headers.TryAddWithoutValidation("User-Agent", UpdateChecker.UserAgent);
            // Sin compresion: el progreso y la reanudacion cuentan los bytes reales del archivo.
            req.Headers.TryAddWithoutValidation("Accept-Encoding", "identity");
            if (from > 0) req.Headers.Range = new RangeHeaderValue(from, null);
            using HttpResponseMessage resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, idle.Token).ConfigureAwait(false);
            if (resp.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable) { File.Delete(part); return false; }
            resp.EnsureSuccessStatusCode();
            bool append = from > 0 && resp.StatusCode == HttpStatusCode.PartialContent;
            long done = append ? from : 0;
            long? length = resp.Content.Headers.ContentLength;
            long total = r.DownloadSize > 0 ? r.DownloadSize : length.HasValue ? done + length.Value : 0;
            Interlocked.Exchange(ref s_total, total);
            Interlocked.Exchange(ref s_done, done);

            using Stream net = await resp.Content.ReadAsStreamAsync(idle.Token).ConfigureAwait(false);
            using var file = new FileStream(part, append ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.Read, 1 << 16);
            byte[] buffer = new byte[128 * 1024];
            var clock = Stopwatch.StartNew();
            long markMs = 0, markBytes = done;
            double speed = 0;
            while (true)
            {
                idle.CancelAfter(ReadTimeoutMs);
                int n = await net.ReadAsync(buffer.AsMemory(), idle.Token).ConfigureAwait(false);
                if (n <= 0) break;
                await file.WriteAsync(buffer.AsMemory(0, n), ct).ConfigureAwait(false);
                done += n;
                Interlocked.Exchange(ref s_done, done);
                long ms = clock.ElapsedMilliseconds;
                if (ms - markMs >= 500)
                {
                    double now = (done - markBytes) * 1000.0 / (ms - markMs);
                    speed = speed <= 0 ? now : speed * 0.7 + now * 0.3;
                    Interlocked.Exchange(ref s_speed, (long)speed);
                    markMs = ms; markBytes = done;
                }
            }
            return total <= 0 || done >= total;
        }

        private static void Verify(UpdateChecker.Result r, string file, CancellationToken ct)
        {
            s_stage = Stage.Verifying;
            long size = new FileInfo(file).Length;
            Interlocked.Exchange(ref s_total, size);
            Interlocked.Exchange(ref s_done, 0);
            bool ok = r.DownloadSize <= 0 || size == r.DownloadSize;
            if (ok && r.Sha256.Length == 64)
            {
                using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16))
                {
                    byte[] buffer = new byte[1 << 20];
                    int n;
                    while ((n = fs.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        hash.AppendData(buffer, 0, n);
                        Interlocked.Add(ref s_done, n);
                    }
                }
                ok = Convert.ToHexString(hash.GetHashAndReset()).Equals(r.Sha256, StringComparison.OrdinalIgnoreCase);
            }
            if (ok) return;
            File.Delete(file); // incompleto o alterado: nunca se instala
            throw new InvalidDataException("El archivo descargado no coincide con el publicado.");
        }

        private static void CheckSpace(long needed)
        {
            long free;
            try { free = new DriveInfo(WorkFolder).AvailableFreeSpace; }
            catch { return; } // no se puede saber: si falta sitio, fallara la escritura
            if (free > 0 && free < needed + 64L * 1024 * 1024) throw new NoSpaceException();
        }

        private sealed class NoSpaceException : IOException { }

        private static bool IsDiskError(Exception ex) =>
            ex is NoSpaceException || ex is UnauthorizedAccessException ||
            (ex is IOException && ((ex.HResult & 0xFFFF) == 112 || (ex.HResult & 0xFFFF) == 39 || ex.HResult == 28)); // disco lleno

        private static string Explain(Exception ex)
        {
            if (ex is UnauthorizedAccessException) return "No hay permiso para escribir en la carpeta del juego.";
            if (IsDiskError(ex)) return "No queda espacio suficiente para la actualización.";
            if (ex is InvalidDataException) return "La descarga llegó dañada. Vuelve a intentarlo.";
            return "Se cortó la conexión. Al reintentar sigue donde se quedó.";
        }

        /// <summary>Borra restos de otras versiones. Se conserva la descarga a medias de <paramref name="keepVersion"/>.</summary>
        private static void CleanUp(string keepVersion)
        {
            try
            {
                if (!Directory.Exists(WorkFolder)) return;
                string keep = keepVersion.Length == 0 ? null : Path.GetFileName(PackagePath(keepVersion));
                foreach (string f in Directory.GetFiles(WorkFolder))
                {
                    string name = Path.GetFileName(f);
                    if (keep != null && (name == keep || name == keep + ".part")) continue;
                    try { File.Delete(f); } catch { }
                }
                foreach (string d in Directory.GetDirectories(WorkFolder))
                    try { Directory.Delete(d, true); } catch { }
            }
            catch { }
        }

        /// <summary>Al arrancar: quita lo que dejo una actualizacion ya instalada. Una descarga a medias se conserva.</summary>
        internal static void CleanUpInstalled()
        {
            try
            {
                if (!Directory.Exists(WorkFolder)) return;
                UpdateChecker.TryParseVersion(UpdateChecker.CurrentVersion, out Version current);
                string keep = "";
                foreach (string f in Directory.GetFiles(WorkFolder, "DemonDefence-*"))
                {
                    string v = Path.GetFileName(f).Substring("DemonDefence-".Length);
                    int cut = v.IndexOf(UpdateChecker.PackageExtension, StringComparison.OrdinalIgnoreCase);
                    if (cut > 0 && UpdateChecker.TryParseVersion(v.Substring(0, cut), out Version found) && found > current)
                        keep = v.Substring(0, cut);
                }
                CleanUp(keep);
                if (keep.Length == 0) Directory.Delete(WorkFolder, true);
            }
            catch { }
        }

        // ================================================================== instalacion

#if ANDROID
        /// <summary>Autoridad de UpdateProvider (DemonDefence.Android), que entrega el APK al instalador del sistema.</summary>
        public const string ProviderAuthority = "com.demondefence.android.actualizacion";

        /// <summary>APK ya comprobado que UpdateProvider puede entregar, o null.</summary>
        public static string VerifiedPackage => s_stage == Stage.Ready && File.Exists(s_package) ? s_package : null;

        /// <summary>Abre el instalador de Android. Si el usuario lo cancela, se puede volver a llamar.</summary>
        public static bool Install()
        {
            string apk = VerifiedPackage;
            if (apk == null) { s_stage = Stage.Idle; return false; }
            try
            {
                Android.Net.Uri uri = OperatingSystem.IsAndroidVersionAtLeast(24)
                    ? Android.Net.Uri.Parse("content://" + ProviderAuthority + "/" + Path.GetFileName(apk))
                    : Android.Net.Uri.FromFile(new Java.IO.File(apk));
                var intent = new Android.Content.Intent(Android.Content.Intent.ActionView);
                intent.SetDataAndType(uri, "application/vnd.android.package-archive");
                intent.AddFlags(Android.Content.ActivityFlags.NewTask | Android.Content.ActivityFlags.GrantReadUriPermission);
                Android.App.Application.Context.StartActivity(intent);
                return true;
            }
            catch (Exception ex)
            {
                s_error = "No se pudo abrir el instalador de Android.";
                s_stage = Stage.Error;
                CrashLog.Write("No se pudo abrir el instalador (el juego sigue)", ex.ToString(), context: false);
                return false;
            }
        }
#else
        private static readonly List<string> s_changed = new List<string>(); // rutas relativas que hay que sustituir
        private static string NewFolder => Path.Combine(WorkFolder, "nuevo");
        private static string OldFolder => Path.Combine(WorkFolder, "anterior");
        private const string AfterUpdateArg = "--tras-actualizar";

        /// <summary>Extrae solo los archivos distintos de los instalados.</summary>
        private static void ExtractChanges(string package, CancellationToken ct)
        {
            s_stage = Stage.Preparing;
            Interlocked.Exchange(ref s_done, 0);
            s_changed.Clear();
            if (Directory.Exists(NewFolder)) Directory.Delete(NewFolder, true);
            string root = Path.GetFullPath(AppContext.BaseDirectory);
            string stage = Path.GetFullPath(NewFolder) + Path.DirectorySeparatorChar;
            using ZipArchive zip = ZipFile.OpenRead(package);
            string prefix = CommonFolder(zip);
            if (zip.GetEntry(prefix + "DemonDefence.exe") == null || zip.GetEntry(prefix + "DemonDefence.dll") == null)
                throw new InvalidDataException("El paquete no contiene el juego de PC.");
            long total = 0;
            foreach (ZipArchiveEntry e in zip.Entries) total += e.Length;
            Interlocked.Exchange(ref s_total, total);
            foreach (ZipArchiveEntry e in zip.Entries)
            {
                ct.ThrowIfCancellationRequested();
                string rel = e.FullName.Replace('\\', '/').Substring(prefix.Length);
                if (rel.Length == 0 || rel.EndsWith('/') || IsUserFile(rel)) continue;
                rel = rel.Replace('/', Path.DirectorySeparatorChar);
                string target = Path.GetFullPath(Path.Combine(NewFolder, rel));
                if (!target.StartsWith(stage, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Ruta no válida en el paquete.");
                if (!SameFile(Path.Combine(root, rel), e))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    e.ExtractToFile(target, true);
                    s_changed.Add(rel);
                }
                Interlocked.Add(ref s_done, e.Length);
            }
        }

        // Los datos del jugador nunca se sustituyen, aunque un paquete los trajese por error.
        private static bool IsUserFile(string rel) =>
            rel.StartsWith("SaveData/", StringComparison.OrdinalIgnoreCase) || rel.StartsWith("_actualizacion/", StringComparison.OrdinalIgnoreCase) ||
            rel.Equals("settings.json", StringComparison.OrdinalIgnoreCase);

        /// <summary>Carpeta que envuelve todo el contenido del zip ("DemonDefence-PC-v1.0.4/") o "".</summary>
        private static string CommonFolder(ZipArchive zip)
        {
            string prefix = null;
            foreach (ZipArchiveEntry e in zip.Entries)
            {
                string n = e.FullName.Replace('\\', '/');
                int cut = n.IndexOf('/');
                if (cut < 0) return "";
                string first = n.Substring(0, cut + 1);
                if (prefix == null) prefix = first;
                else if (prefix != first) return "";
            }
            return prefix ?? "";
        }

        private static bool SameFile(string installed, ZipArchiveEntry e)
        {
            var info = new FileInfo(installed);
            if (!info.Exists || info.Length != e.Length) return false;
            try
            {
                uint crc = 0xFFFFFFFFu;
                byte[] buffer = new byte[1 << 17];
                using var fs = new FileStream(installed, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                int n;
                while ((n = fs.Read(buffer, 0, buffer.Length)) > 0)
                    for (int i = 0; i < n; i++) crc = s_crc[(crc ^ buffer[i]) & 0xFF] ^ (crc >> 8);
                return (crc ^ 0xFFFFFFFFu) == e.Crc32;
            }
            catch (IOException) { return false; }
        }

        private static readonly uint[] s_crc = CrcTable();

        private static uint[] CrcTable()
        {
            var t = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint c = i;
                for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                t[i] = c;
            }
            return t;
        }

        /// <summary>Cambia los archivos y abre la version nueva. True = hay que cerrar el juego ya.</summary>
        public static bool Install()
        {
            if (s_stage != Stage.Ready) return false;
            string root = AppContext.BaseDirectory;
            var moved = new List<string>();   // apartados a "anterior"
            var placed = new List<string>();  // ya sustituidos
            try
            {
                if (Directory.Exists(OldFolder)) Directory.Delete(OldFolder, true);
                foreach (string rel in s_changed)
                {
                    string target = Path.Combine(root, rel), old = Path.Combine(OldFolder, rel);
                    if (File.Exists(target))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(old));
                        File.Move(target, old);
                        moved.Add(rel);
                    }
                    else Directory.CreateDirectory(Path.GetDirectoryName(target));
                    File.Move(Path.Combine(NewFolder, rel), target);
                    placed.Add(rel);
                }
                var start = new ProcessStartInfo(Path.Combine(root, "DemonDefence.exe")) { WorkingDirectory = root, UseShellExecute = false };
                start.ArgumentList.Add(AfterUpdateArg);
                start.ArgumentList.Add(Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture));
                using Process p = Process.Start(start);
                return p != null;
            }
            catch (Exception ex)
            {
                foreach (string rel in placed)
                    try { File.Delete(Path.Combine(root, rel)); } catch { }
                foreach (string rel in moved)
                    try { File.Move(Path.Combine(OldFolder, rel), Path.Combine(root, rel), true); } catch { }
                s_error = "No se pudieron cambiar los archivos. El juego sigue como estaba.";
                s_stage = Stage.Error;
                CrashLog.Write("No se pudo instalar la actualizacion (se deshizo)", ex.ToString(), context: false);
                return false;
            }
        }

        /// <summary>Lo primero de todo al arrancar: si venimos de actualizar, espera a que termine de cerrarse la version anterior.</summary>
        public static void WaitForPreviousVersion(string[] args)
        {
            int i = Array.IndexOf(args, AfterUpdateArg);
            if (i < 0 || i + 1 >= args.Length || !int.TryParse(args[i + 1], out int pid)) return;
            try
            {
                using Process old = Process.GetProcessById(pid);
                if (old.ProcessName.Equals("DemonDefence", StringComparison.OrdinalIgnoreCase)) old.WaitForExit(15000);
            }
            catch { } // ya estaba cerrada
        }
#endif
    }
}
