// Telemetria de rendimiento para el panel F3: FPS, tiempo de frame, CPU de Update y de Draw, draw calls y
// cambios de RenderTarget (GraphicsDevice.Metrics, leidos justo antes de Present), recolecciones Gen0 y bytes
// asignados por frame en el hilo principal. Se promedia y publica 4 veces por segundo; medir no asigna memoria.
// Con la variable de entorno DD_PERFLOG=1 escribe ademas una linea por segundo en la salida de error.
using System;
using System.Diagnostics;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class Perf
    {
        private static readonly Stopwatch s_clock = Stopwatch.StartNew();
        private static readonly double s_tickMs = 1000.0 / Stopwatch.Frequency;

        // Acumuladores de la ventana actual.
        private static long s_updStart, s_drawStart, s_lastFrame, s_windowStart;
        private static double s_accUpd, s_accDraw;
        private static long s_accDrawCalls, s_accTargets, s_accSprites, s_accAlloc;
        private static int s_frames;
        private static int s_gen0AtWindow = GC.CollectionCount(0);
        private static long s_lastAlloc = GC.GetAllocatedBytesForCurrentThread();

        // Ventana larga (1 s) para el registro DD_PERFLOG.
        private static readonly bool s_log = Environment.GetEnvironmentVariable("DD_PERFLOG") == "1";
        private static long s_logStart;
        private static int s_logFrames, s_logGen0 = GC.CollectionCount(0);
        private static double s_logUpd, s_logDraw;
        private static long s_logDrawCalls, s_logTargets, s_logAlloc;

        /// <summary>Valores publicados (media de la ultima ventana de 0,25 s).</summary>
        public static float Fps, FrameMs, UpdateMs, DrawMs, DrawCalls, TargetSwitches, SpriteCount, AllocBytesPerFrame;
        public static float Gen0PerSecond;
        public static int Gen0Total => GC.CollectionCount(0);

        public static void BeginUpdate() => s_updStart = s_clock.ElapsedTicks;
        public static void EndUpdate() => s_accUpd += (s_clock.ElapsedTicks - s_updStart) * s_tickMs;

        public static void BeginDraw() => s_drawStart = s_clock.ElapsedTicks;

        /// <summary>Al final de Game.Draw (antes de Present, que reinicia las metricas del dispositivo).</summary>
        public static void EndDraw(GraphicsDevice gd)
        {
            long now = s_clock.ElapsedTicks;
            double drawMs = (now - s_drawStart) * s_tickMs;
            s_accDraw += drawMs;
            GraphicsMetrics m = gd.Metrics;
            s_accDrawCalls += m.DrawCount;
            s_accTargets += m.TargetCount;
            s_accSprites += m.SpriteCount;
            long alloc = GC.GetAllocatedBytesForCurrentThread();
            s_accAlloc += alloc - s_lastAlloc;
            s_lastAlloc = alloc;
            s_frames++;
            s_lastFrame = now;

            double windowMs = (now - s_windowStart) * s_tickMs;
            if (windowMs >= 250.0 && s_frames > 0)
            {
                Fps = (float)(s_frames * 1000.0 / windowMs);
                FrameMs = (float)(windowMs / s_frames);
                UpdateMs = (float)(s_accUpd / s_frames);
                DrawMs = (float)(s_accDraw / s_frames);
                DrawCalls = (float)s_accDrawCalls / s_frames;
                TargetSwitches = (float)s_accTargets / s_frames;
                SpriteCount = (float)s_accSprites / s_frames;
                AllocBytesPerFrame = (float)s_accAlloc / s_frames;
                int gen0 = GC.CollectionCount(0);
                Gen0PerSecond = (float)((gen0 - s_gen0AtWindow) * 1000.0 / windowMs);
                s_gen0AtWindow = gen0;
                s_logUpd += s_accUpd; s_logDraw += s_accDraw; s_logDrawCalls += s_accDrawCalls; s_logTargets += s_accTargets;
                s_logAlloc += s_accAlloc; s_logFrames += s_frames;
                s_accUpd = s_accDraw = 0; s_accDrawCalls = s_accTargets = s_accSprites = s_accAlloc = 0; s_frames = 0;
                s_windowStart = now;
                if (s_log) LogSecond(now);
            }
        }

        private static void LogSecond(long now)
        {
            double ms = (now - s_logStart) * s_tickMs;
            if (ms < 1000.0 || s_logFrames == 0) return;
            int gen0 = GC.CollectionCount(0);
            Console.Error.WriteLine(
                $"perf fps={s_logFrames * 1000.0 / ms:F0} frameMs={ms / s_logFrames:F2} updMs={s_logUpd / s_logFrames:F3} drawMs={s_logDraw / s_logFrames:F3} " +
                $"drawCalls={(double)s_logDrawCalls / s_logFrames:F0} rtSwitches={(double)s_logTargets / s_logFrames:F1} gen0={gen0 - s_logGen0} " +
                $"allocB/frame={(double)s_logAlloc / s_logFrames:F0} enemigos={DemonDefence.BattleScene.current?.enemyArray?.Count ?? -1} " +
                $"mb={MotionBlur.LastCount}+{VfxParticleSystem.StretchedCount} rt={DisplayManager.SceneTargetSize.X}x{DisplayManager.SceneTargetSize.Y}");
            s_logStart = now;
            s_logFrames = 0; s_logGen0 = gen0;
            s_logUpd = s_logDraw = 0; s_logDrawCalls = s_logTargets = s_logAlloc = 0;
        }
    }
}
