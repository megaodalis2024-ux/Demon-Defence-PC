// Recuperacion de la grafica en Android.
//
// Al volver de segundo plano el sistema puede haber destruido el contexto de OpenGL. MonoGame recarga entonces lo que
// vino de ContentManager, pero no los RenderTarget2D ni las texturas creadas con SetData (atlas HD, luces, particulas,
// menu de opciones...): se quedan sin memoria en la GPU y usarlas da pantalla en negro o una excepcion.
// Aqui se sueltan todas y cada sistema vuelve a crear las suyas la siguiente vez que las necesita.
//
// En PC (OpenGL de escritorio) el contexto no se pierde al redimensionar ni al cambiar de modo de pantalla: no se hace nada.
using System;
using Microsoft.Xna.Framework;

namespace DemonDefencePC
{
    internal static class GpuResources
    {
        private static bool s_lost;

        /// <summary>Veces que se han rehecho los recursos en esta sesion.</summary>
        public static int Rebuilds { get; private set; }

        public static void Attach(GraphicsDeviceManager graphics)
        {
#if ANDROID
            graphics.DeviceReset += (_, _) => RequestRebuild();
#endif
        }

        /// <summary>Marca los recursos como perdidos; se rehacen al empezar el siguiente frame, fuera del aviso de MonoGame.</summary>
        public static void RequestRebuild() => s_lost = true;

        /// <summary>Al empezar cada frame, antes de dibujar nada.</summary>
        public static void BeforeFrame()
        {
            if (!s_lost) return;
            s_lost = false;
            Rebuilds++;
            ReleaseAll();
            HdTextures.ReloadAfterDeviceLoss();
            ThemeSceneryBorder.ReleaseGpu(); // despues de las texturas HD: el suelo usa la del fondo del nivel
            Console.Error.WriteLine("[GPU] contexto grafico recuperado: recursos rehechos");
        }

        /// <summary>Suelta las texturas y RenderTargets propios (contexto perdido o fin del juego).</summary>
        public static void ReleaseAll()
        {
            DisplayManager.ReleaseGpu();
            StaticMapBake.ReleaseGpu();
            ParticleLighting.ReleaseGpu();
            DynamicLighting.ReleaseGpu();
            WorldAtmosphere.ReleaseGpu();
            VfxParticleSystem.ReleaseGpu();
            AmbientVfxSystem.ReleaseGpu();
            ContactAoAndReflections.ReleaseGpu();
            DepthOfField.ReleaseGpu();
            PostProcess.ReleaseGpu();
            OptionsMenu.ReleaseGpu();
            PcToast.ReleaseGpu();
            FpsCounter.ReleaseGpu();
            DebugOverlay.ReleaseGpu();
        }

        /// <summary>Libera un recurso y deja la variable a null para que su dueno lo vuelva a crear.</summary>
        public static void Drop<T>(ref T resource) where T : class, IDisposable
        {
            resource?.Dispose();
            resource = null;
        }
    }
}
