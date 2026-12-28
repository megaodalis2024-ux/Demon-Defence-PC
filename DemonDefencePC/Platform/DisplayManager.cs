// Gestiona la ventana, el RenderTarget de alta resolucion y el paso de
// coordenadas de pantalla a las coordenadas logicas 800x480 de cocos2d.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class DisplayManager
    {
        /// <summary>Tamano logico del juego original (Windows Phone, horizontal). Cocos2d siempre trabaja en este espacio.</summary>
        public const int LogicalWidth = 800;
        public const int LogicalHeight = 480;

        public static GraphicsSettings Settings { get; private set; } = new GraphicsSettings();

        private static Game s_game;
        private static GraphicsDeviceManager s_graphics;
        private static RenderTarget2D s_sceneTarget;
        private static bool s_insideScene;
        private static bool s_applying;

        /// <summary>Rectangulo (en pixeles del backbuffer) donde se dibuja el juego; el resto son bandas negras.</summary>
        public static Rectangle Destination { get; private set; } = new Rectangle(0, 0, LogicalWidth, LogicalHeight);

        /// <summary>RenderTarget activo mientras cocos2d dibuja la escena (o null fuera de ese momento).
        /// El codigo de cocos que cambia de RenderTarget debe volver a este en lugar de a null.</summary>
        public static RenderTarget2D CurrentSceneTarget => s_insideScene ? (s_finishTarget ?? s_sceneTarget) : null;

        // Con MSAA, cuando el mundo ya esta resuelto (profundidad de campo) el resto del frame (desenfoque compuesto,
        // selector, HUD) se termina en este RenderTarget sin MSAA: asi la escena MSAA se resuelve UNA vez por frame
        // en lugar de dos (cada resolucion 8x a 1440p lee ~120 MB).
        private static RenderTarget2D s_finishTarget, s_finishStorage;

        /// <summary>Lo llama la profundidad de campo justo despues de resolver la escena MSAA: copia la escena resuelta
        /// a un RenderTarget sin MSAA, lo deja activo y lo usa como escena hasta el final del frame. Devuelve el nuevo
        /// destino (o la misma escena si no hace falta).</summary>
        public static RenderTarget2D FinishWithoutMsaa(GraphicsDevice gd, SpriteBatch sb)
        {
            if (!s_insideScene || s_finishTarget != null || s_sceneTarget == null || s_sceneTarget.MultiSampleCount == 0
                || s_sceneTarget.LevelCount > 1) return CurrentSceneTarget;
            if (s_finishStorage == null || s_finishStorage.IsDisposed || s_finishStorage.Width != s_sceneTarget.Width
                || s_finishStorage.Height != s_sceneTarget.Height)
            {
                s_finishStorage?.Dispose();
                s_finishStorage = new RenderTarget2D(gd, s_sceneTarget.Width, s_sceneTarget.Height, false, SurfaceFormat.Color,
                    DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
            }
            gd.SetRenderTarget(s_finishStorage);
            sb.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_sceneTarget, new Rectangle(0, 0, s_finishStorage.Width, s_finishStorage.Height), Color.White);
            sb.End();
            s_finishTarget = s_finishStorage;
            return s_finishTarget;
        }

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            s_finishTarget = null;
            GpuResources.Drop(ref s_finishStorage);
            GpuResources.Drop(ref s_sceneTarget);
        }

        /// <summary>Rectangulo (pixeles del backbuffer) donde caen los 800x480 logicos jugables. Sin overscan coincide
        /// con Destination; con overscan es el centro de la pantalla y Destination es la pantalla entera.</summary>
        public static Rectangle GameRect { get; private set; } = new Rectangle(0, 0, LogicalWidth, LogicalHeight);

        /// <summary>Overscan 2.5D: en batalla con la camara inclinada el RenderTarget cubre la ventana entera
        /// (16:9, 21:9, 4:3...) y el escenario se ve tambien fuera de 0..800 x 0..480, sin bandas negras.</summary>
        public static bool Overscan { get; private set; }

        /// <summary>Se multiplica a la derecha de toda proyeccion de cocos2d/Camera25D: encoge el espacio de recorte
        /// para que 0..800 x 0..480 caiga en GameRect dentro de un RenderTarget del tamano de la pantalla.</summary>
        public static Matrix OverscanProjection { get; private set; } = Matrix.Identity;

        /// <summary>Area logica que se veria en batalla 2.5D (izq, arriba, der, abajo; origen arriba a la izquierda).
        /// Con overscan va mas alla de 0..800 x 0..480; la usa el escenario de los bordes para colocar props.</summary>
        public static Vector4 OverscanLogical { get; private set; } = new Vector4(0, 0, LogicalWidth, LogicalHeight);

        /// <summary>Supersampling del RenderTarget de la escena en batalla 2.5D (1 = tamano de la ventana).
        /// El tablero 800x480 recibe al menos MinPxPerLogical pixeles reales por pixel logico (2080 px de ancho),
        /// con un tope de 4096 px por lado; despues se reduce a la ventana con mipmaps + anisotropico 16x.</summary>
        public static float Supersample { get; private set; } = 1f;
        public const float MinPxPerLogical = 2.6f;
        private const int MaxTargetSide = 4096;

        /// <summary>Tamano real (pixeles) del RenderTarget de la escena.</summary>
        public static Point SceneTargetSize => new Point(Math.Max(1, (int)Math.Round(Destination.Width * Supersample)),
            Math.Max(1, (int)Math.Round(Destination.Height * Supersample)));

        /// <summary>Area de juego dentro del RenderTarget (pixeles del RenderTarget, ya supersampleados).</summary>
        private static Rectangle GameRectInTarget => new Rectangle(
            (int)Math.Round((GameRect.X - Destination.X) * Supersample), (int)Math.Round((GameRect.Y - Destination.Y) * Supersample),
            (int)Math.Round(GameRect.Width * Supersample), (int)Math.Round(GameRect.Height * Supersample));

        /// <summary>Escala de 800x480 logicos a pixeles del RenderTarget (para SpriteBatch dentro de la escena).</summary>
        public static Matrix LogicalToTarget
        {
            get
            {
                if (s_sceneTarget == null) return Matrix.Identity;
                Rectangle g = GameRectInTarget;
                return Matrix.CreateScale(g.Width / (float)LogicalWidth, g.Height / (float)LogicalHeight, 1f)
                    * Matrix.CreateTranslation(g.X, g.Y, 0f);
            }
        }

        /// <summary>Altura logica (0..480) a fraccion (0..1) de la altura del RenderTarget, con o sin overscan.</summary>
        public static float LogicalYToTargetFraction(float y)
        {
            Rectangle g = GameRectInTarget;
            return (g.Y + y * g.Height / (float)LogicalHeight) / Math.Max(1f, SceneTargetSize.Y);
        }

        /// <summary>Inversa de LogicalYToTargetFraction.</summary>
        public static float TargetFractionToLogicalY(float f)
        {
            Rectangle g = GameRectInTarget;
            return (f * SceneTargetSize.Y - g.Y) * LogicalHeight / Math.Max(1f, g.Height);
        }

        /// <summary>Filtro "Suave": anisotropico 16x con mipmaps (sin parpadeo ni dientes de sierra al inclinar la
        /// camara 2.5D o al reducir texturas 4K a 1080p). Las texturas sin mipmaps se ven como con filtro lineal.</summary>
        public static readonly SamplerState AnisotropicClamp = new SamplerState
        {
            Filter = TextureFilter.Anisotropic,
            MaxAnisotropy = 16,
            AddressU = TextureAddressMode.Clamp,
            AddressV = TextureAddressMode.Clamp,
            AddressW = TextureAddressMode.Clamp,
        };

        public static SamplerState SceneSampler =>
            Settings.TextureFilter == TextureFilterMode.Sharp ? SamplerState.PointClamp : AnisotropicClamp;

        /// <summary>Se llama en el constructor de Game1, antes de crear el dispositivo grafico.</summary>
        public static void Configure(Game game, GraphicsDeviceManager graphics)
        {
            s_game = game;
            s_graphics = graphics;
            Settings = GraphicsSettings.Load();
            GpuResources.Attach(graphics);
#if ANDROID
            // Android: siempre pantalla completa en horizontal. La ventana la gestiona la Activity, asi que aqui no se
            // toca nada de escritorio (IsBorderless, Position, HardwareModeSwitch y AllowUserResizing no existen).
            graphics.GraphicsProfile = GraphicsProfile.HiDef;
            graphics.PreferMultiSampling = false;
            graphics.IsFullScreen = true;
            graphics.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
            ApplyTiming();
            graphics.SynchronizeWithVerticalRetrace = Settings.VSync;
            (int aw, int ah) = NativeSize();
            graphics.PreferredBackBufferWidth = aw;
            graphics.PreferredBackBufferHeight = ah;
            game.Window.ClientSizeChanged += (s, e) => { if (!s_applying) UpdateLayout(); };
            return;
#endif
            // HiDef: texturas de hasta 4096x4096 (Reach se queda en 2048, insuficiente para los atlas 4K).
            graphics.GraphicsProfile = GraphicsProfile.HiDef;
            graphics.PreferMultiSampling = false; // el MSAA se aplica al RenderTarget de la escena
            graphics.HardwareModeSwitch = Settings.WindowMode == WindowMode.Fullscreen;
            game.Window.AllowUserResizing = false;
            ApplyTiming();
            graphics.SynchronizeWithVerticalRetrace = Settings.VSync;
            (int w, int h) = BackBufferSizeFor(Settings);
            graphics.PreferredBackBufferWidth = w;
            graphics.PreferredBackBufferHeight = h;
            graphics.IsFullScreen = Settings.WindowMode == WindowMode.Fullscreen;
            game.Window.ClientSizeChanged += (s, e) => { if (!s_applying) UpdateLayout(); };
        }

        /// <summary>F11 / Alt+Enter: alterna entre ventana y el ultimo modo de pantalla completa usado.</summary>
        public static void ToggleFullscreen()
        {
            if (Settings.WindowMode == WindowMode.Windowed)
            {
                Settings.WindowMode = Settings.LastFullscreenMode;
            }
            else
            {
                Settings.LastFullscreenMode = Settings.WindowMode;
                Settings.WindowMode = WindowMode.Windowed;
            }
            Apply();
        }

        /// <summary>Aplica todas las opciones en caliente y las guarda en settings.json.</summary>
        public static void Apply(bool save = true)
        {
            if (s_game == null) return;
            s_applying = true;
            try
            {
                Settings.Validate();
                ApplyTiming();
                s_graphics.SynchronizeWithVerticalRetrace = Settings.VSync;
#if ANDROID
                // Pantalla completa fija: el backbuffer lo pone la Activity; solo se recoloca el area de juego.
                s_graphics.IsFullScreen = true;
            }
            finally
            {
                s_applying = false;
            }
            UpdateLayout();
            if (save) Settings.Save();
            return;
#else

                (int w, int h) = BackBufferSizeFor(Settings);
                var native = NativeSize();
                switch (Settings.WindowMode)
                {
                    case WindowMode.Windowed:
                        s_graphics.IsFullScreen = false;
                        s_game.Window.IsBorderless = false;
                        break;
                    case WindowMode.Borderless:
                        s_graphics.IsFullScreen = false;
                        s_game.Window.IsBorderless = true;
                        break;
                    case WindowMode.Fullscreen:
                        s_game.Window.IsBorderless = false;
                        s_graphics.HardwareModeSwitch = true;
                        s_graphics.IsFullScreen = true;
                        break;
                }
                s_graphics.PreferredBackBufferWidth = w;
                s_graphics.PreferredBackBufferHeight = h;
                s_graphics.ApplyChanges();

                if (Settings.WindowMode == WindowMode.Borderless)
                {
                    s_game.Window.Position = Point.Zero;
                }
                else if (Settings.WindowMode == WindowMode.Windowed)
                {
                    s_game.Window.Position = new Point(Math.Max(0, (native.W - w) / 2), Math.Max(0, (native.H - h) / 2));
                }
            }
            finally
            {
                s_applying = false;
            }
            UpdateLayout();
            if (save) Settings.Save();
#endif
        }

        private static void ApplyTiming()
        {
            if (Settings.FpsLimit > 0)
            {
                s_game.IsFixedTimeStep = true;
                s_game.TargetElapsedTime = TimeSpan.FromSeconds(1.0 / Settings.FpsLimit);
            }
            else
            {
                s_game.IsFixedTimeStep = false;
            }
        }

        public static (int W, int H) NativeSize()
        {
            var mode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
#if ANDROID
            // El juego es horizontal aunque el sistema informe el modo en vertical.
            return (Math.Max(mode.Width, mode.Height), Math.Min(mode.Width, mode.Height));
#else
            return (mode.Width, mode.Height);
#endif
        }

        private static (int W, int H) BackBufferSizeFor(GraphicsSettings s)
        {
            var native = NativeSize();
            if (s.WindowMode == WindowMode.Borderless || s.UsesNativeResolution)
            {
                return native; // sin bordes siempre ocupa el monitor entero
            }
            return (s.ResolutionWidth, s.ResolutionHeight);
        }

        /// <summary>Recalcula el area de juego (con bandas 5:3 o estirada) segun el backbuffer actual.</summary>
        public static void UpdateLayout()
        {
            if (s_graphics?.GraphicsDevice == null) return;
            var pp = s_graphics.GraphicsDevice.PresentationParameters;
            int bw = Math.Max(1, pp.BackBufferWidth);
            int bh = Math.Max(1, pp.BackBufferHeight);
            var full = new Rectangle(0, 0, bw, bh);
            float scale = Math.Min(bw / (float)LogicalWidth, bh / (float)LogicalHeight);
            int fw = (int)Math.Round(LogicalWidth * scale);
            int fh = (int)Math.Round(LogicalHeight * scale);
            var fit = new Rectangle((bw - fw) / 2, (bh - fh) / 2, fw, fh);
            bool sameAspect = fit.Width >= bw - 1 && fit.Height >= bh - 1;

            // Lo que se veria con overscan (se publica siempre: el escenario lo usa al crear el mapa).
            OverscanLogical = sameAspect
                ? new Vector4(0, 0, LogicalWidth, LogicalHeight)
                : new Vector4(-fit.X * LogicalWidth / (float)fit.Width, -fit.Y * LogicalHeight / (float)fit.Height,
                    LogicalWidth + (bw - fit.Right) * LogicalWidth / (float)fit.Width,
                    LogicalHeight + (bh - fit.Bottom) * LogicalHeight / (float)fit.Height);

            // En batalla 2.5D (con el entorno de bordes activo) la escena ocupa la ventana entera con la proporcion
            // correcta, tanto en modo "Ajustar" como en "Estirar": el tablero no se deforma y no hay bandas negras.
            Overscan = !sameAspect && Settings.BorderScenery != BorderSceneryMode.Off && Camera25D.TiltedThisFrame;
            if (Overscan)
            {
                Destination = full;
                GameRect = fit;
                float dx = (fit.X + fit.Width / 2f - bw / 2f) / (bw / 2f);
                float dy = -(fit.Y + fit.Height / 2f - bh / 2f) / (bh / 2f);
                OverscanProjection = Matrix.CreateScale(fit.Width / (float)bw, fit.Height / (float)bh, 1f)
                    * Matrix.CreateTranslation(dx, dy, 0f);
            }
            else
            {
                Destination = Settings.AspectMode == AspectMode.Stretch ? full : fit;
                GameRect = Destination;
                OverscanProjection = Matrix.Identity;
            }

            // Supersampling en batalla 2.5D: en pantallas de baja resolucion (720p) evita dientes de sierra.
            // En Android con pantalla nativa >= 1080p se mantiene 1:1 nativo exacto (nitidez maxima sin reescalado y 60 FPS).
            Supersample = 1f;
#if !ANDROID
            if (Camera25D.TiltedThisFrame && Settings.TextureFilter != TextureFilterMode.Sharp)
            {
                float pxPerLogical = GameRect.Width / (float)LogicalWidth;
                float ss = Math.Max(1f, MinPxPerLogical / Math.Max(0.01f, pxPerLogical));
                ss = Math.Min(ss, MaxTargetSide / (float)Math.Max(Destination.Width, Destination.Height));
                Supersample = Math.Max(1f, ss);
            }
            Supersample *= LoadGovernor.Resolution; // 1 salvo que la grafica no de abasto
#endif
        }

        private static void EnsureSceneTarget(GraphicsDevice gd)
        {
            Point size = SceneTargetSize;
            int w = size.X, h = size.Y;
            bool mips = Supersample > 1.001f;
            // Con supersampling el MSAA sobra (cada pixel final ya promedia varias muestras) y costaria el doble.
            int msaa = mips ? 0 : Settings.Msaa;
            if (s_sceneTarget != null && !s_sceneTarget.IsDisposed && s_sceneTarget.Width == w && s_sceneTarget.Height == h
                && s_sceneTarget.MultiSampleCount == msaa && (s_sceneTarget.LevelCount > 1) == mips)
            {
                return;
            }
            s_sceneTarget?.Dispose();
            // PreserveContents: cocos cambia de RenderTarget en mitad del frame (texto, CCRenderTexture).
            // mipMap: al soltar el RenderTarget MonoGame genera los mipmaps de la escena compuesta.
            s_sceneTarget = new RenderTarget2D(gd, w, h, mips, SurfaceFormat.Color, DepthFormat.None, // sin profundidad: nada la usa (2D) y con MSAA costaba ancho de banda
                msaa, RenderTargetUsage.PreserveContents);
            Console.Error.WriteLine($"[Escena] RenderTarget {w}x{h} (ventana {Destination.Width}x{Destination.Height}, " +
                $"supersampling x{Supersample:F2}, mipmaps {(mips ? "SI" : "no")}, MSAA {msaa})");
        }

        /// <summary>Reduccion final del RenderTarget supersampleado a la ventana: trilineal/anisotropico 16x sobre
        /// los mipmaps de la escena, con un sesgo de LOD de -0,5 para que no se ablande.</summary>
        public static readonly SamplerState DownsampleSampler = new SamplerState
        {
            Filter = TextureFilter.Anisotropic,
            MaxAnisotropy = 16,
            AddressU = TextureAddressMode.Clamp,
            AddressV = TextureAddressMode.Clamp,
            AddressW = TextureAddressMode.Clamp,
            MipMapLevelOfDetailBias = -0.5f,
        };

        /// <summary>Empieza el frame de cocos2d: todo se dibuja en el RenderTarget de alta resolucion.</summary>
        public static void BeginScene(GraphicsDevice gd)
        {
            UpdateLayout();
            EnsureSceneTarget(gd);
            s_finishTarget = null;
            PostProcess.WorldBloomDone = false;
            gd.SetRenderTarget(s_sceneTarget);
            gd.Clear(Color.Black);
            // cocos2d no fija estos estados: usa los que deja el ultimo SpriteBatch.
            // Hay que restaurarlos cada frame o los sprites salen con fondo negro (BlendState.Opaque).
            gd.BlendState = BlendState.AlphaBlend;
            gd.DepthStencilState = DepthStencilState.None;
            gd.RasterizerState = RasterizerState.CullNone;
            gd.SamplerStates[0] = SceneSampler;
            s_insideScene = true;
        }

        /// <summary>Termina el frame: copia el RenderTarget al centro de la pantalla con bandas negras limpias.</summary>
        public static void EndScene(GraphicsDevice gd, SpriteBatch spriteBatch)
        {
            RenderTarget2D scene = s_finishTarget ?? s_sceneTarget;
            s_insideScene = false;
            s_finishTarget = null;
            bool post = Settings.Bloom;
            // El bloom se calcula en sus propios RenderTargets antes de volver al backbuffer.
            // En batalla ya se aplico al mundo, por debajo del HUD (PostProcess.ApplyWorldBloom).
            if (post && !PostProcess.WorldBloomDone) PostProcess.PrepareBloom(gd, spriteBatch, scene);
            gd.SetRenderTarget(null);
            gd.Clear(Color.Black);
            // Sin supersampling el RenderTarget tiene el tamano exacto del destino: copia 1:1 sin reescalar.
            // Con supersampling se reduce con mipmaps + anisotropico 16x (cero dientes de sierra).
            SamplerState blit = scene.LevelCount > 1 ? DownsampleSampler : Supersample < 0.999f ? SamplerState.LinearClamp : SamplerState.PointClamp;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, blit, DepthStencilState.None, RasterizerState.CullNone);
            spriteBatch.Draw(scene, Destination, Color.White);
            spriteBatch.End();
            if (ImpactDistortion.HasActiveWaves) ImpactDistortion.Composite(gd, scene, Destination);
            if (post) PostProcess.Composite(gd, spriteBatch, Destination);
            gd.SamplerStates[0] = SceneSampler;
            LogFps();
        }

        // Diagnostico opcional: con la variable de entorno DD_FPSLOG=1 escribe los FPS reales cada segundo.
        private static readonly bool s_fpsLog = Environment.GetEnvironmentVariable("DD_FPSLOG") == "1";
        private static int s_frames;
        private static readonly System.Diagnostics.Stopwatch s_fpsWatch = System.Diagnostics.Stopwatch.StartNew();

        /// <summary>FPS medidos en el ultimo medio segundo (para el panel de depuracion F3).</summary>
        public static float CurrentFps { get; private set; }
        private static int s_fpsFrames;
        private static readonly System.Diagnostics.Stopwatch s_fpsShort = System.Diagnostics.Stopwatch.StartNew();

        private static void LogFps()
        {
            s_fpsFrames++;
            if (s_fpsShort.ElapsedMilliseconds >= 500)
            {
                CurrentFps = s_fpsFrames * 1000f / s_fpsShort.ElapsedMilliseconds;
                s_fpsFrames = 0;
                s_fpsShort.Restart();
            }
            if (!s_fpsLog) return;
            s_frames++;
            if (s_fpsWatch.ElapsedMilliseconds >= 1000)
            {
                Console.Error.WriteLine($"fps={s_frames * 1000.0 / s_fpsWatch.ElapsedMilliseconds:F0} limite={Settings.FpsLimit} vsync={Settings.VSync} destino={Destination.Width}x{Destination.Height} juego={GameRect.Width}x{GameRect.Height} overscan={Overscan} props={ThemeSceneryBorder.PropCount} worldTarget={SceneTargetSize.X}x{SceneTargetSize.Y} mbObjs={MotionBlur.LastCount}+{VfxParticleSystem.StretchedCount}");
                s_frames = 0;
                s_fpsWatch.Restart();
            }
        }

        /// <summary>Pasa de pixeles de la ventana a pixeles del backbuffer (por si la ventana esta escalada por el sistema).</summary>
        public static Vector2 WindowToBackBuffer(Vector2 window)
        {
            if (s_game == null || s_graphics?.GraphicsDevice == null) return window;
            var client = s_game.Window.ClientBounds;
            var pp = s_graphics.GraphicsDevice.PresentationParameters;
            float sx = client.Width > 0 ? pp.BackBufferWidth / (float)client.Width : 1f;
            float sy = client.Height > 0 ? pp.BackBufferHeight / (float)client.Height : 1f;
            return new Vector2(window.X * sx, window.Y * sy);
        }

        /// <summary>
        /// Convierte una posicion del raton (pixeles de ventana) a coordenadas logicas 800x480
        /// (origen arriba a la izquierda, como los toques de XNA). Devuelve false si cae en las bandas.
        /// </summary>
        public static bool WindowToLogical(Vector2 window, out Vector2 logical)
        {
            Vector2 bb = WindowToBackBuffer(window);
            var d = GameRect; // con overscan el area jugable es solo el centro: los clics no cambian de escala
            logical = new Vector2(
                (bb.X - d.X) * LogicalWidth / Math.Max(1f, d.Width),
                (bb.Y - d.Y) * LogicalHeight / Math.Max(1f, d.Height));
            return logical.X >= 0 && logical.Y >= 0 && logical.X < LogicalWidth && logical.Y < LogicalHeight;
        }
    }
}
