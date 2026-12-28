// Registro de cierres inesperados: crash_log.txt, junto a settings.json.
//
//  - Excepcion no controlada (en cualquier hilo): fecha, version, pantalla, mundo, nivel, oleada, estado grafico y
//    StackTrace completo.
//  - Cierre SIN excepcion (el sistema u otro programa mata el proceso, apagon, bloqueo del controlador grafico, fallo
//    nativo): no hay codigo que pueda capturarlo en el momento. En PC se deja un archivo de sesion mientras el juego
//    esta abierto; si el siguiente arranque lo encuentra, es que la sesion anterior no termino bien y se anota donde
//    estaba y a que hora se la vio viva por ultima vez.
//
// Coste: Tick compara unos enteros por frame. El archivo de sesion solo se escribe al cambiar de pantalla u oleada, o
// cada 30 s, y en un hilo aparte.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DemonDefence;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class CrashLog
    {
        private const long MaxBytes = 512 * 1024;
        private static readonly object s_lock = new object();
        private static readonly DateTime s_start = DateTime.Now;

        private static string Folder => Path.GetDirectoryName(GraphicsSettings.FilePath);
        public static string FilePath => Path.Combine(Folder, "crash_log.txt");

        /// <summary>Engancha los avisos de excepcion. Se llama lo primero, antes de crear el juego.</summary>
        public static void Install()
        {
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                Write("EXCEPCION NO CONTROLADA", e.ExceptionObject?.ToString() ?? "(sin detalle)");
#if !ANDROID
                EndSession(); // ya queda anotado: el siguiente arranque no debe contarlo como cierre sin excepcion
#endif
            };
            // Tarea en segundo plano que fallo sin que nadie mirase su resultado: no cierra el juego, pero se anota.
            TaskScheduler.UnobservedTaskException += (_, e) =>
                Write("Error en una tarea en segundo plano (el juego sigue)", e.Exception.ToString());
#if !ANDROID
            BeginSession();
            AppDomain.CurrentDomain.ProcessExit += (_, _) => EndSession();
#endif
        }

        /// <summary>Anade una entrada. Nunca lanza: un fallo al registrar no puede tapar el fallo original.</summary>
        public static void Write(string title, string detail, bool context = true)
        {
            try
            {
                var sb = new StringBuilder(2048);
                sb.AppendLine("================================================================");
                sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)).Append("  ").AppendLine(title);
                sb.Append("Version: ").AppendLine(UpdateChecker.CurrentVersion);
                if (context) AppendContext(sb);
                sb.AppendLine().AppendLine(detail).AppendLine();
                Append(sb.ToString());
            }
            catch { }
            try { Console.Error.WriteLine("[CrashLog] " + title + "\n" + detail); } catch { }
        }

        private static void Append(string text)
        {
            lock (s_lock)
            {
                Directory.CreateDirectory(Folder);
                var info = new FileInfo(FilePath);
                if (info.Exists && info.Length > MaxBytes)
                    File.Move(FilePath, Path.Combine(Folder, "crash_log_anterior.txt"), true);
                File.AppendAllText(FilePath, text);
            }
        }

        // Cada bloque por separado: si el estado esta a medias, se anota lo que se pueda leer.
        private static void AppendContext(StringBuilder sb)
        {
            try { sb.AppendLine(Where()); } catch (Exception ex) { sb.AppendLine("Partida: no disponible (" + ex.Message + ")"); }
            try
            {
                GraphicsSettings g = DisplayManager.Settings;
                sb.AppendLine($"Graficos: {GraphicsAdapter.DefaultAdapter.Description}; escena {DisplayManager.SceneTargetSize.X}x{DisplayManager.SceneTargetSize.Y}; " +
                    $"{g.WindowMode}, FPS max {g.FpsLimit}, VSync {g.VSync}, MSAA {g.Msaa}, {g.CameraMode}, {g.RenderProfile}, VFX {g.VfxParticles}, " +
                    $"luz {g.LightingLevel}, particulas {g.ParticleLevel}");
            }
            catch (Exception ex) { sb.AppendLine("Graficos: no disponible (" + ex.Message + ")"); }
            try
            {
                sb.AppendLine($"Efectos: {VfxParticleSystem.ActiveCount} particulas, {ParticleLighting.LightCount} luces en el mapa, proteccion de carga {LoadGovernor.Level}/3. " +
                    $"Memoria: {Environment.WorkingSet >> 20} MB (gestionada {GC.GetTotalMemory(false) >> 20} MB). Abierto desde {s_start:HH:mm:ss}");
            }
            catch (Exception ex) { sb.AppendLine("Efectos: no disponible (" + ex.Message + ")"); }
        }

        private static readonly string[] ScreenNames =
            { "menu principal", "eleccion de mundo", "eleccion de nivel", "tienda", "eleccion de torres", "dificultad", "batalla", "tienda", "ayuda" };

        private static string Where()
        {
            int id = SceneControl.inSceneId;
            string screen = id >= 0 && id < ScreenNames.Length ? ScreenNames[id] : "arranque";
            BattleScene b = BattleScene.current;
            if (id != SceneControl.ID_SCENE_GAME || b == null) return "Pantalla: " + screen;
            int theme = BattleScene.currentThemeID;
            return $"Pantalla: {screen}; mundo {theme} ({ThemeSceneryBorder.For(theme).Name}), nivel {BattleScene.currentLevelID + 1}, " +
                $"oleada {b.topBarShowCurrentWaveID}/{b.totalWaveCount}, enemigos {b.enemyArray?.Count ?? 0}, " +
                $"vidas {10 - BattleScene.fishBeAttack}{(b.isMenu ? ", en pausa" : "")}{(b.isEnd ? ", partida terminada" : "")}";
        }

        // ------------------------------------------------------------------ sesion (solo PC)
#if ANDROID
        /// <summary>En Android que el sistema cierre la app en segundo plano es lo normal: no se vigila la sesion.</summary>
        public static void Tick() { }
#else
        private const long HeartbeatMs = 30000;
        private static string SessionPath => Path.Combine(Folder, "sesion_abierta.tmp");
        private static bool s_session;
        private static int s_scene = int.MinValue, s_wave;
        private static long s_nextBeat;

        private static void BeginSession()
        {
            try
            {
                if (File.Exists(SessionPath))
                {
                    string[] l = File.ReadAllLines(SessionPath);
                    if (l.Length > 0 && OwnerAlive(l[0])) return; // otra copia abierta: su archivo no se toca
                    Write("LA SESION ANTERIOR TERMINO SIN CERRARSE BIEN Y SIN EXCEPCION",
                        "Causas posibles: el proceso se cerro desde fuera (administrador de tareas, apagado o el programa que lo abrio),\n" +
                        "un bloqueo del controlador grafico o un fallo nativo. Lo ultimo que se supo de aquella sesion:\n" +
                        (l.Length > 1 ? string.Join("\n", l, 1, l.Length - 1) : "(archivo vacio)"), context: false);
                }
                s_session = true;
                SaveSession("Pantalla: arranque");
            }
            catch { s_session = false; }
        }

        // Primera linea del archivo: "pid;hora de inicio del proceso" (Windows reutiliza los numeros de proceso).
        private static bool OwnerAlive(string line)
        {
            try
            {
                string[] p = line.Split(';');
                using Process other = Process.GetProcessById(int.Parse(p[0], CultureInfo.InvariantCulture));
                return other.StartTime.Ticks.ToString(CultureInfo.InvariantCulture) == p[1];
            }
            catch { return false; }
        }

        private static readonly string s_owner = Owner();

        private static string Owner()
        {
            using Process me = Process.GetCurrentProcess();
            return me.Id.ToString(CultureInfo.InvariantCulture) + ";" + me.StartTime.Ticks.ToString(CultureInfo.InvariantCulture);
        }

        private static void SaveSession(string where)
        {
            lock (s_lock)
            {
                if (!s_session) return;
                File.WriteAllText(SessionPath, $"{s_owner}\nVersion {UpdateChecker.CurrentVersion}, abierta a las {s_start:yyyy-MM-dd HH:mm:ss}\n" +
                    $"Vista viva por ultima vez: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n{where}\n");
            }
        }

        private static void EndSession()
        {
            lock (s_lock)
            {
                if (!s_session) return;
                s_session = false;
                try { File.Delete(SessionPath); } catch { }
            }
        }

        /// <summary>Una vez por frame: actualiza el archivo de sesion si cambia la pantalla o la oleada, o cada 30 s.</summary>
        public static void Tick()
        {
            if (!s_session) return;
            int scene = SceneControl.inSceneId;
            int wave = BattleScene.current?.topBarShowCurrentWaveID ?? -1;
            long now = Environment.TickCount64;
            if (scene == s_scene && wave == s_wave && now < s_nextBeat) return;
            s_scene = scene; s_wave = wave; s_nextBeat = now + HeartbeatMs;
            string where;
            try { where = Where(); } catch (Exception ex) { where = "Partida: no disponible (" + ex.Message + ")"; }
            ThreadPool.QueueUserWorkItem(_ => { try { SaveSession(where); } catch { } });
        }
#endif
    }
}
