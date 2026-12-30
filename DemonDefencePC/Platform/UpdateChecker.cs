// Comprobacion de actualizaciones contra las Releases publicas de GitHub.
//
//  - UNA sola peticion al arrancar, en segundo plano (Task.Run): el hilo del juego nunca espera a la red.
//  - Timeout de 5 s y errores silenciosos: sin internet, sin ninguna Release publicada todavia (404), limite de
//    peticiones de GitHub, JSON raro... el juego sigue igual y el estado queda en "Sin conexion".
//  - El resultado se publica como un objeto inmutable (un solo cambio de referencia), asi que el menu lo lee
//    sin bloqueos. En partida no se ejecuta nada de esto: coste cero en gameplay.
//  - CheckNowAsync() vuelve a comprobar a mano (boton "Comprobar ahora" del panel de Actualizaciones).
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DemonDefencePC
{
    public static class UpdateChecker
    {
        /// <summary>Version instalada. Subirla aqui en cada lanzamiento (y crear en GitHub la Release "vX.Y.Z").</summary>
#if PRUEBA_VERSION
        public const string CurrentVersion = "1.0.3"; // solo compilaciones de prueba del actualizador
#else
        public const string CurrentVersion = "1.0.5";
#endif

#if PRUEBA_LOCAL
        public const string Endpoint = "http://127.0.0.1:8099/latest.json"; // solo pruebas: nunca en una Release
#else
        public const string Endpoint = "https://api.github.com/repos/megaodalis2024-ux/Demon-Defence-PC/releases/latest";
#endif
        internal const string UserAgent = "DemonDefencePC";

        // Cada plataforma usa solo su paquete. La v1.0.0 de Android buscaba ".zip" y acababa bajando la version de PC.
#if ANDROID
        public const string PackageExtension = ".apk";
#else
        public const string PackageExtension = ".zip";
#endif
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

        public enum CheckState
        {
            Checking,        // peticion en curso
            UpToDate,        // la ultima Release no es mas nueva que la instalada
            UpdateAvailable, // hay una version mas nueva
            Offline          // sin conexion, sin Releases todavia (404) o respuesta no valida
        }

        /// <summary>Resultado de una comprobacion (inmutable).</summary>
        public sealed class Result
        {
            public CheckState State;
            public string LatestVersion = "";   // sin la "v" inicial, p. ej. "1.1.0"
            public string Notes = "";           // "body" de la Release (notas del parche)
            public string ReleaseUrl = "";      // "html_url"
            public string DownloadUrl = "";     // paquete de ESTA plataforma; "" si la Release no lo trae
            public long DownloadSize;           // bytes, segun GitHub
            public string Sha256 = "";          // huella del paquete, segun GitHub
            public int Serial;                  // cambia con cada comprobacion terminada
            public bool HasPackage => State == CheckState.UpdateAvailable && DownloadUrl.Length > 0;
        }

        private static volatile Result s_result = new Result { State = CheckState.Checking };
        private static int s_running;
        private static int s_serial;

        public static Result Current => s_result;
        public static CheckState State => s_result.State;
        public static bool HasUpdate => s_result.State == CheckState.UpdateAvailable;
        public static bool IsChecking => Volatile.Read(ref s_running) != 0;

        /// <summary>La lanza Game1 al arrancar. No bloquea.</summary>
        public static void StartBackgroundCheck() => _ = CheckNowAsync();

        /// <summary>Lanza una comprobacion en segundo plano (si ya hay una en curso, no lanza otra).</summary>
        public static Task CheckNowAsync()
        {
            if (Interlocked.Exchange(ref s_running, 1) != 0) return Task.CompletedTask;
            Result prev = s_result;
            // Mientras comprueba se conservan los datos anteriores, solo cambia el estado.
            s_result = new Result
            {
                State = CheckState.Checking, LatestVersion = prev.LatestVersion, Notes = prev.Notes,
                ReleaseUrl = prev.ReleaseUrl, DownloadUrl = prev.DownloadUrl, DownloadSize = prev.DownloadSize,
                Sha256 = prev.Sha256, Serial = prev.Serial
            };
            return Task.Run(async () =>
            {
                Result r;
                try { r = await FetchAsync().ConfigureAwait(false); }
                catch { r = new Result { State = CheckState.Offline }; } // nunca sale una excepcion de aqui
                r.Serial = Interlocked.Increment(ref s_serial);
                s_result = r;
                Volatile.Write(ref s_running, 0);
            });
        }

        private static async Task<Result> FetchAsync()
        {
            using var http = new HttpClient { Timeout = Timeout };
            using var req = new HttpRequestMessage(HttpMethod.Get, Endpoint);
            req.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            req.Headers.TryAddWithoutValidation("Accept", "application/vnd.github+json");
            using HttpResponseMessage resp = await http.SendAsync(req).ConfigureAwait(false);
            // 404 = el repositorio todavia no tiene ninguna Release publicada; 403 = limite de la API. Silencioso.
            if (!resp.IsSuccessStatusCode) return new Result { State = CheckState.Offline };
            string json = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);

            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;
            string tag = Str(root, "tag_name");
            if (!TryParseVersion(tag, out Version latest)) return new Result { State = CheckState.Offline };

            string releaseUrl = Str(root, "html_url");
            string download = "", sha = "";
            long size = 0;
            if (root.TryGetProperty("assets", out JsonElement assets) && assets.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement a in assets.EnumerateArray())
                {
                    string url = Str(a, "browser_download_url");
                    if (!IsWebUrl(url) || !IsForThisPlatform(Str(a, "name"))) continue;
                    download = url;
                    size = a.TryGetProperty("size", out JsonElement sz) && sz.TryGetInt64(out long bytes) ? bytes : 0;
                    string digest = Str(a, "digest");
                    if (digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) sha = digest.Substring(7);
                    break;
                }
            }
            if (!IsWebUrl(releaseUrl)) releaseUrl = "";

            TryParseVersion(CurrentVersion, out Version current);
            return new Result
            {
                State = latest > current ? CheckState.UpdateAvailable : CheckState.UpToDate,
                LatestVersion = Normalize(tag),
                Notes = Str(root, "body"),
                ReleaseUrl = releaseUrl,
                DownloadUrl = download,
                DownloadSize = size,
                Sha256 = sha
            };
        }

        /// <summary>"DemonDefence-Android-v1.0.4.apk" solo vale en Android; "DemonDefence-PC-v1.0.4.zip", solo en PC.</summary>
        private static bool IsForThisPlatform(string asset)
        {
            if (!asset.EndsWith(PackageExtension, StringComparison.OrdinalIgnoreCase)) return false;
#if ANDROID
            return true; // un .apk no puede ser de PC
#else
            return asset.IndexOf("android", StringComparison.OrdinalIgnoreCase) < 0;
#endif
        }

        private static string Str(JsonElement e, string name) =>
            e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.String
                ? v.GetString() ?? "" : "";

        /// <summary>"v1.1.0" -> "1.1.0" (tambien quita sufijos como "-beta" o "+build").</summary>
        private static string Normalize(string tag)
        {
            string s = (tag ?? "").Trim();
            if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase)) s = s.Substring(1);
            int cut = s.IndexOfAny(new[] { '-', '+', ' ' });
            return cut >= 0 ? s.Substring(0, cut) : s;
        }

        public static bool TryParseVersion(string tag, out Version v)
        {
            string s = Normalize(tag);
            if (s.Length > 0 && s.IndexOf('.') < 0) s += ".0"; // "2" -> "2.0"
            return Version.TryParse(s, out v);
        }

        private static bool IsWebUrl(string url) =>
#if PRUEBA_LOCAL
            Uri.TryCreate(url, UriKind.Absolute, out Uri u) && (u.Scheme == Uri.UriSchemeHttps || u.Host == "127.0.0.1");
#else
            Uri.TryCreate(url, UriKind.Absolute, out Uri u) && u.Scheme == Uri.UriSchemeHttps;
#endif

        /// <summary>Abre la pagina de la Release en el navegador (si no trae paquete para esta plataforma). False si no pudo.</summary>
        public static bool OpenReleasePage()
        {
            string url = s_result.ReleaseUrl;
            if (!IsWebUrl(url)) return false;
            try
            {
#if ANDROID
                var intent = new Android.Content.Intent(Android.Content.Intent.ActionView, Android.Net.Uri.Parse(url));
                intent.AddFlags(Android.Content.ActivityFlags.NewTask);
                Android.App.Application.Context.StartActivity(intent);
#else
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
#endif
                return true;
            }
            catch { return false; }
        }
    }
}
