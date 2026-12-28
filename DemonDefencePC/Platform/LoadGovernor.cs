// Proteccion de la grafica en oleadas freneticas.
//
// Si la CPU prepara fotogramas mas deprisa de lo que la GPU los dibuja, el controlador los va encolando. Con la GPU al
// 100 % esa cola puede acabar en un bloqueo del motor de video (Windows lo reinicia: LiveKernelEvent 141) y el juego se
// congela o se cierra sin ninguna excepcion. Dos medidas:
//
//  1) Ritmo (PC): cada fotograma deja una marca (fence) y nunca hay mas de dos pendientes; uno solo si va justa.
//  2) Carga: si los FPS caen de verdad durante mas de medio segundo se baja un nivel (menos particulas, resolucion interna
//     algo menor y, desde el 2, sin desenfoques). Cuando sobra margen se vuelve a subir, poco a poco.
//
// Solo dibujo: no cambia nada de la partida. Se puede apagar con "AutoPerformance": false en settings.json.
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using DemonDefence;

namespace DemonDefencePC
{
    internal static class LoadGovernor
    {
        // ---- ajustes ----
        private const float SlowMs = 25f;          // por debajo de 40 FPS se considera desbordada
        private const float FineMs = 17.6f;        // a 57 FPS o mas sobra margen
        private const float RaiseAfter = 0.6f;     // segundos lentos antes de aligerar
        private const float LowerAfter = 6f;       // segundos fluidos antes de recuperar calidad
        private const float StallSeconds = 1f;     // una espera asi es un bloqueo: se anota en crash_log.txt
        private static readonly float[] ParticleByLevel = { 1f, 0.7f, 0.5f, 0.35f };
        private static readonly float[] ResolutionByLevel = { 1f, 0.87f, 0.76f, 0.66f };

        /// <summary>0 = calidad completa; 3 = la mas ligera.</summary>
        public static int Level { get; private set; }
        public static bool Enabled = true;

        private static bool Active => Enabled && DisplayManager.Settings.AutoPerformance;
        public static float Particles => ParticleByLevel[Level];
        /// <summary>Factor de la resolucion interna. En Android no se toca (ya va a la nativa).</summary>
#if ANDROID
        public static float Resolution => 1f;
#else
        public static float Resolution => ResolutionByLevel[Level];
#endif
        public static bool SkipBlur => Level >= 2;

        private static readonly Stopwatch s_clock = Stopwatch.StartNew();
        private static double s_last;
        private static float s_avg = 16f, s_slow, s_fine, s_lowerAfter = LowerAfter, s_sinceLower = 1000f;

        /// <summary>Al empezar cada fotograma, antes de dibujar.</summary>
        public static void BeginFrame()
        {
            WaitForGpu();
            double now = s_clock.Elapsed.TotalSeconds;
            float dt = (float)(now - s_last);
            s_last = now;
            if (!Active || SceneControl.inSceneId != SceneControl.ID_SCENE_GAME) { Level = 0; s_slow = s_fine = 0f; s_avg = 16f; return; }
            if (dt <= 0f || dt > 0.4f) return; // carga de nivel, ventana movida...: no cuenta
            Measure(dt);
        }

        private static void Measure(float dt)
        {
            float limit = DisplayManager.Settings.FpsLimit > 0 ? 1000f / DisplayManager.Settings.FpsLimit : 0f; // 30 FPS elegidos no es ir lento
            s_avg += (dt * 1000f - s_avg) * Math.Min(1f, dt * 4f);
            s_sinceLower += dt;
            if (s_avg > Math.Max(SlowMs, limit * 1.35f)) { s_slow += dt; s_fine = 0f; }
            else if (s_avg < Math.Max(FineMs, limit * 1.08f)) { s_fine += dt; s_slow = 0f; }
            else { s_slow = 0f; s_fine = Math.Max(0f, s_fine - dt); }

            if (s_slow > RaiseAfter && Level < ParticleByLevel.Length - 1)
            {
                // Si acababa de recuperar calidad, la proxima vez espera el doble: evita subir y bajar sin parar.
                s_lowerAfter = s_sinceLower < 10f ? Math.Min(60f, s_lowerAfter * 2f) : s_lowerAfter;
                SetLevel(Level + 1);
            }
            else if (s_fine > s_lowerAfter && Level > 0)
            {
                s_sinceLower = 0f;
                SetLevel(Level - 1);
            }
        }

        private static void SetLevel(int level)
        {
            Level = level;
            s_slow = s_fine = 0f;
            Console.Error.WriteLine($"[Carga] nivel {level}: {s_avg:F1} ms por fotograma, {VfxParticleSystem.ActiveCount} particulas");
        }

        // ------------------------------------------------------------------ ritmo CPU / GPU
#if ANDROID
        private static void WaitForGpu() { }
        public static void EndFrame() { }
        public static void Split() { }
#else
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate IntPtr FenceSyncFn(uint condition, uint flags);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate uint ClientWaitFn(IntPtr sync, uint flags, ulong nanoseconds);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate void DeleteSyncFn(IntPtr sync);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate void FlushFn();
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern IntPtr SDL_GL_GetProcAddress([MarshalAs(UnmanagedType.LPStr)] string name);

        private const uint GpuCommandsComplete = 0x9117, FlushCommands = 1, TimeoutExpired = 0x911B;
        private static FenceSyncFn s_fence;
        private static ClientWaitFn s_wait;
        private static DeleteSyncFn s_delete;
        private static FlushFn s_flush;
        private static bool s_loaded;
        private static IntPtr s_older, s_newer; // marcas de los dos ultimos fotogramas

        private static T Load<T>(string name) where T : Delegate
        {
            IntPtr p = SDL_GL_GetProcAddress(name);
            return p == IntPtr.Zero ? null : Marshal.GetDelegateForFunctionPointer<T>(p);
        }

        private static bool Ready()
        {
            if (!s_loaded)
            {
                s_loaded = true;
                try
                {
                    s_wait = Load<ClientWaitFn>("glClientWaitSync");
                    s_delete = Load<DeleteSyncFn>("glDeleteSync");
                    s_flush = Load<FlushFn>("glFlush");
                    s_fence = Load<FenceSyncFn>("glFenceSync");
                }
                catch (Exception ex) { s_fence = null; Console.Error.WriteLine("[Carga] sin control de ritmo: " + ex.Message); }
            }
            return s_fence != null && s_wait != null && s_delete != null;
        }

        private static void WaitForGpu()
        {
            if (!Ready()) return;
            Wait(ref s_older);
            if (Level > 0 || s_avg > SlowMs) Wait(ref s_newer); // desbordada: ni un fotograma en cola
        }

        private static void Wait(ref IntPtr sync)
        {
            if (sync == IntPtr.Zero) return;
            long t0 = Stopwatch.GetTimestamp();
            // En tramos: si el controlador se ha reiniciado la marca puede no llegar nunca, y el juego no debe quedarse aqui.
            for (int i = 0; i < 30 && s_wait(sync, FlushCommands, 100_000_000UL) == TimeoutExpired; i++) { }
            s_delete(sync);
            sync = IntPtr.Zero;
            double seconds = Stopwatch.GetElapsedTime(t0).TotalSeconds;
            if (seconds < StallSeconds) return;
            if (Active && SceneControl.inSceneId == SceneControl.ID_SCENE_GAME) SetLevel(ParticleByLevel.Length - 1);
            CrashLog.Write($"La grafica se quedo bloqueada {seconds:F1} s (el juego sigue)",
                "No es un error del codigo del juego: el controlador grafico tardo demasiado en terminar un fotograma.\n" +
                "Se ha bajado la carga al minimo. Si se repite, conviene actualizar el controlador y la BIOS del equipo.");
        }

        /// <summary>Al terminar cada fotograma, antes de presentarlo.</summary>
        public static void EndFrame()
        {
            if (!Ready()) return;
            if (s_older != IntPtr.Zero) s_delete(s_older);
            s_older = s_newer;
            s_newer = s_fence(GpuCommandsComplete, 0);
        }

        /// <summary>Entrega a la GPU lo dibujado hasta aqui: varios lotes cortos en vez de uno enorme.</summary>
        public static void Split()
        {
            if (Ready()) s_flush?.Invoke();
        }
#endif
    }
}
