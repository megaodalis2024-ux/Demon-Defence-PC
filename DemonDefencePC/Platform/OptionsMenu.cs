// Menu de "Opciones graficas" (F2) con forma de grimorio de Halloween, dibujado encima del juego (independiente
// de cocos2d). Se abre con F2, con el boton del menu principal o con el del menu de pausa.
//
//  - 3 pestanas de tela: "Pantalla", "Graficos" y "2.5D y VFX" con las 16 opciones de settings.json.
//    La logica de cada opcion es la misma de siempre: cada cambio se aplica al momento y se guarda.
//  - Teclado: arriba/abajo elige, izquierda/derecha cambia, Q/E o Tab cambian de pestana, Enter/Espacio avanza,
//    Esc o F2 cierran. Raton: pestanas, flechas de bronce, "Restaurar" (valores recomendados de la pestana)
//    y "Cerrar"; clic fuera del libro = cerrar.
//  - Arte generado por codigo al tamano de la pantalla (GrimoireArt) y texto con una fuente TrueType nitida
//    (GdiFont). Dibujar no asigna memoria: los textos de los valores se recalculan solo cuando cambian.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DemonDefencePC
{
    /// <summary>Donde se muestra el boton de engranaje: menu principal o barra superior de la partida.</summary>
    public enum OptionsContext { None, MainMenu, BattleHud }

    public static partial class OptionsMenu
    {
        private enum Tab { Pantalla = 0, Graficos = 1, Vfx25D = 2, Medidores = 3 }
        private const int TabCount = 4;

        private sealed class Row
        {
            public Tab Tab;
            public string Label;
            public Func<string> Value;
            public Action<int> Change; // +1 / -1
            public Func<float> MeterFraction; // 0..1 si es medidor visual, null si es opcion normal
        }

        private static readonly string[] TabNames = { "Pantalla", "Gráficos", "2.5D y VFX", "Medidores" };
        private const string TitleText = "Opciones Gráficas";
        private const string HintText = "Flechas: elegir y cambiar   ·   Q / E o Tab: pestaña   ·   Esc o F2: cerrar   ·   Los cambios se guardan solos";

        private static Game s_game;
        private static SpriteFont s_font;            // fuente original (solo para Safe y el toast)
        private static HashSet<char> s_fontChars;
        private static readonly List<Row> s_rows = new List<Row>();
        private static readonly List<int>[] s_tabRows = { new List<int>(), new List<int>(), new List<int>(), new List<int>() };
        private static string[] s_values = Array.Empty<string>();

        private static Tab s_tab = Tab.Vfx25D;
        private static readonly int[] s_selected = new int[TabCount];
        private static readonly Queue<Keys> s_keyQueue = new Queue<Keys>();
        private static bool s_escLatch;
        private static bool s_prevMouseDown;
        private static Point s_prevMouse;
        private static bool s_hoverButton;
        private static int s_hoverTab = -1, s_hoverArrow = -1, s_hoverBtn = -1; // flecha: fila*2 + (0 izq, 1 der)
        private static readonly System.Diagnostics.Stopwatch s_clock = System.Diagnostics.Stopwatch.StartNew();

        // Arte y fuentes al tamano actual.
        private static GrimoireArt.Set s_art;
        private static Task<GrimoireArt.Cpu> s_artTask;
        private static float s_fontK;
        private static GdiFont s_fTitle, s_fTab, s_fLabel, s_fValue, s_fButton, s_fHint;
        private static Rectangle s_lastArea;

        public static bool IsOpen { get; private set; }

        /// <summary>Dice donde mostrar el boton de engranaje (menu principal o HUD de la partida). Lo rellena Game1.</summary>
        public static Func<OptionsContext> ContextProvider = () => OptionsContext.None;

        /// <summary>Sonido de clic del juego (lo rellena Game1 con el de los botones).</summary>
        public static Action PlayClick;

        private const string GearTip = "Opciones Gráficas (F2)";
        private static float s_gearHover;      // 0..1 suavizado
        private static float s_gearAngle;      // giro del engranaje en hover
        private static float s_gearLast;
        private static GdiFont s_fTip;
        private static int s_tipPx;

        /// <summary>True si el raton esta sobre el menu o su boton: ese clic no debe llegar a cocos2d.</summary>
        public static bool CapturesMouse => IsOpen || s_hoverButton || s_updOpen || s_hoverUpd;

        private static GraphicsSettings S => DisplayManager.Settings;

        public static void Init(Game game)
        {
            s_game = game;
            s_font = game.Content.Load<SpriteFont>("fonts/Arial");
            s_fontChars = new HashSet<char>(s_font.Characters);
            #if !ANDROID
            game.Window.KeyDown += (sender, e) => s_keyQueue.Enqueue(e.Key);
#endif
            BuildRows();
            RefreshValues();
            // El arte se calcula en segundo plano desde el arranque: al pulsar F2 ya esta listo.
            float k = ComputeK(DisplayManager.Destination);
            s_artTask = Task.Run(() => GrimoireArt.Generate(k));
        }

        // ================================================================== opciones (misma logica de siempre)

        private static void Add(Tab tab, string label, Func<string> value, Action<int> change, Func<float> meterFraction = null)
        {
            s_tabRows[(int)tab].Add(s_rows.Count);
            s_rows.Add(new Row { Tab = tab, Label = label, Value = value, Change = change, MeterFraction = meterFraction });
        }

        private static void BuildRows()
        {
            s_rows.Clear();
            foreach (var l in s_tabRows) l.Clear();

            // ---- Pantalla
            Add(Tab.Pantalla, "Resolución", () =>
            {
                if (S.WindowMode == WindowMode.Borderless) return "Nativa (sin bordes)";
                if (S.UsesNativeResolution) { var n = DisplayManager.NativeSize(); return $"Nativa ({n.W} x {n.H})"; }
                return $"{S.ResolutionWidth} x {S.ResolutionHeight}";
            }, d =>
            {
                var list = GraphicsSettings.Resolutions;
                int i = Array.FindIndex(list, r => r.W == S.ResolutionWidth && r.H == S.ResolutionHeight);
                i = Wrap(i + d, list.Length);
                S.ResolutionWidth = list[i].W;
                S.ResolutionHeight = list[i].H;
                DisplayManager.Apply();
            });
            Add(Tab.Pantalla, "Modo de pantalla", () => S.WindowMode switch
            {
                WindowMode.Windowed => "Ventana",
                WindowMode.Borderless => "Sin bordes",
                _ => "Pantalla completa"
            }, d => { S.WindowMode = (WindowMode)Wrap((int)S.WindowMode + d, 3); DisplayManager.Apply(); });
            Add(Tab.Pantalla, "Relación de aspecto", () => S.AspectMode == AspectMode.Original ? "Original 5:3" : "Ajustar a pantalla",
                d => { S.AspectMode = (AspectMode)Wrap((int)S.AspectMode + d, 2); DisplayManager.Apply(); });
            Add(Tab.Pantalla, "Límite de FPS", () => S.FpsLimit == 0 ? "Ilimitado" : S.FpsLimit + " FPS", d =>
            {
                var list = GraphicsSettings.FpsLimits;
                S.FpsLimit = list[Wrap(Array.IndexOf(list, S.FpsLimit) + d, list.Length)];
                DisplayManager.Apply();
            });
            Add(Tab.Pantalla, "VSync", () => OnOff(S.VSync), d => { S.VSync = !S.VSync; DisplayManager.Apply(); });
            Add(Tab.Pantalla, "Mostrar FPS", () => OnOff(S.ShowFps), d => { S.ShowFps = !S.ShowFps; S.Save(); });

            // ---- Graficos
            Add(Tab.Graficos, "Texturas HD", () =>
            {
                int n = HdTextures.AvailableCount;
                if (n == 0) return OnOff(S.HdTextures) + " (sin ContentHD)";
                return OnOff(S.HdTextures) + $" ({n} archivos)";
            }, d => { S.HdTextures = !S.HdTextures; S.Save(); HdTextures.ReloadAll(); });
            Add(Tab.Graficos, "Filtro de texturas", () => S.TextureFilter == TextureFilterMode.Smooth ? "Suave (anisotrópico 16x)" : "Nítido (píxel exacto)",
                d => { S.TextureFilter = (TextureFilterMode)Wrap((int)S.TextureFilter + d, 2); S.Save(); });
            Add(Tab.Graficos, "Antialiasing (MSAA)", () => S.Msaa == 0 ? "Desactivado" : S.Msaa + "x", d =>
            {
                var list = GraphicsSettings.MsaaLevels;
                S.Msaa = list[Wrap(Array.IndexOf(list, S.Msaa) + d, list.Length)];
                S.Save();
            });
            Add(Tab.Graficos, "Sombras", () => S.Shadows ? "Activado (2.5D)" : "Desactivado", d => { S.Shadows = !S.Shadows; S.Save(); });
            Add(Tab.Graficos, "Bloom y viñeta", () => OnOff(S.Bloom), d => { S.Bloom = !S.Bloom; S.Save(); });
            Add(Tab.Graficos, "Perfil 2.5D / RT", () => S.RenderProfile switch
            {
                RenderQualityProfile.Clean60 => "Limpio 60 FPS",
                RenderQualityProfile.Balanced => "Equilibrado",
                _ => "Ultra (PC / RT)"
            }, d => { S.RenderProfile = (RenderQualityProfile)Wrap((int)S.RenderProfile + d, 3); S.Save(); });

            // ---- 2.5D y VFX
            Add(Tab.Vfx25D, "Cámara", () => S.CameraMode == CameraMode.Classic2D ? "2D clásica" : "2.5D inclinada",
                d => { S.CameraMode = (CameraMode)Wrap((int)S.CameraMode + d, 2); S.Save(); });
            Add(Tab.Vfx25D, "Partículas VFX", () => S.VfxParticles switch
            {
                VfxQuality.Classic => "Clásico",
                VfxQuality.High => "Alto",
                _ => "Ultra (física)"
            }, d =>
            {
                S.VfxParticles = (VfxQuality)Wrap((int)S.VfxParticles + d, 3);
                if (S.VfxParticles == VfxQuality.Classic) VfxParticleSystem.Clear();
                S.Save();
            });
            Add(Tab.Vfx25D, "Profundidad de campo", () =>
            {
                string v = S.DepthOfField switch { DofMode.Off => "Desactivado", DofMode.Subtle => "Suave", _ => "Cinemático" };
                return S.DepthOfField == DofMode.Off || S.CameraMode == CameraMode.Tilted25D ? v : v + " (requiere 2.5D)";
            }, d => { S.DepthOfField = (DofMode)Wrap((int)S.DepthOfField + d, 3); S.Save(); });
            Add(Tab.Vfx25D, "Motion blur", () => S.MotionBlur switch
            {
                MotionBlurMode.Off => "Desactivado",
                MotionBlurMode.Light => "Ligero",
                _ => "Alto"
            }, d => { S.MotionBlur = (MotionBlurMode)Wrap((int)S.MotionBlur + d, 3); S.Save(); });
            Add(Tab.Vfx25D, "Entorno 2.5D", () =>
            {
                string v = S.BorderScenery switch
                {
                    BorderSceneryMode.Thematic => "Temático",
                    BorderSceneryMode.SimpleGround => "Suelo simple",
                    _ => "Desactivado"
                };
                return S.CameraMode == CameraMode.Tilted25D || S.BorderScenery == BorderSceneryMode.Off ? v : v + " (requiere 2.5D)";
            }, d => { S.BorderScenery = (BorderSceneryMode)Wrap((int)S.BorderScenery + d, 3); S.Save(); });
            Add(Tab.Vfx25D, "Iluminación dinámica", () => OnOff(S.DynamicLighting), d => { S.DynamicLighting = !S.DynamicLighting; S.Save(); });

            // ---- Medidores (PC y Android)
            Add(Tab.Medidores, "Medidor de iluminación", () => S.LightingLevel == 0 ? "0 % (Apagada)" : S.LightingLevel + " %",
                d => { S.LightingLevel = Math.Clamp(S.LightingLevel + d * 10, 0, 150); S.Save(); },
                () => S.LightingLevel / 150f);
            Add(Tab.Medidores, "Medidor de profundidad", () => S.DofLevel == 0 ? "0 % (Sin DoF)" : S.DofLevel + " %",
                d => { S.DofLevel = Math.Clamp(S.DofLevel + d * 10, 0, 150); S.Save(); },
                () => S.DofLevel / 150f);
            Add(Tab.Medidores, "Medidor de partículas", () => S.ParticleLevel == 0 ? "0 % (Mínimo)" : S.ParticleLevel + " %",
                d => { S.ParticleLevel = Math.Clamp(S.ParticleLevel + d * 10, 0, 150); S.Save(); },
                () => S.ParticleLevel / 150f);

            s_values = new string[s_rows.Count];
        }

        /// <summary>Valores recomendados de la pestana activa (boton "Restaurar").</summary>
        private static void RestoreTab()
        {
            switch (s_tab)
            {
                case Tab.Pantalla:
                    S.WindowMode = WindowMode.Borderless;
                    S.AspectMode = AspectMode.Stretch;
                    S.FpsLimit = 0;
                    S.VSync = true;
                    DisplayManager.Apply();
                    break;
                case Tab.Graficos:
                    bool reloadHd = !S.HdTextures;
                    S.HdTextures = true;
                    S.TextureFilter = TextureFilterMode.Smooth;
                    S.Msaa = 2; // recomendado: 8x cuesta ~4 ms mas en graficas integradas y solo cambia ~0,5 % de pixeles
                    S.Shadows = true;
                    S.Bloom = true;
                    S.Save();
                    if (reloadHd) HdTextures.ReloadAll();
                    break;
                case Tab.Vfx25D:
                    S.CameraMode = CameraMode.Tilted25D;
                    S.VfxParticles = VfxQuality.Ultra;
                    S.DepthOfField = DofMode.Subtle;
                    S.MotionBlur = MotionBlurMode.Light;
                    S.BorderScenery = BorderSceneryMode.Thematic;
                    S.DynamicLighting = true;
                    S.Save();
                    break;
                default:
                    S.LightingLevel = 100;
                    S.DofLevel = 100;
                    S.ParticleLevel = 100;
                    S.Save();
                    break;
            }
            RefreshValues();
        }

        private static void RefreshValues()
        {
            for (int i = 0; i < s_rows.Count; i++) s_values[i] = s_rows[i].Value();
        }

        private static void ChangeRow(int globalRow, int dir)
        {
            s_rows[globalRow].Change(dir);
            RefreshValues(); // otras filas dependen de esta (p. ej. "requiere 2.5D")
        }

        private static string OnOff(bool v) => v ? "Activado" : "Desactivado";
        private static int Wrap(int i, int n) => ((i % n) + n) % n;

        public static void Open()
        {
            IsOpen = true;
            RefreshValues();
        }

        public static void Close()
        {
            IsOpen = false;
            DisplayManager.Settings.Save();
        }

        private static List<int> Rows => s_tabRows[(int)s_tab];
        private static int Sel { get => s_selected[(int)s_tab]; set => s_selected[(int)s_tab] = value; }

        private static void SwitchTab(int dir) { s_tab = (Tab)Wrap((int)s_tab + dir, TabCount); }

        // ================================================================== entrada

        /// <summary>Procesa teclado y raton. Devuelve true si consumio la tecla Esc (para que Game1 no la use como "Atras").</summary>
        public static bool Update()
        {
            if (s_font == null) return false;
            // Teclado por eventos de la ventana: no se pierde ninguna pulsacion y las flechas repiten al mantenerlas.
            while (s_keyQueue.Count > 0)
            {
                Keys k = s_keyQueue.Dequeue();
                if (UpdHandleKey(k)) continue; // panel de Actualizaciones abierto: se queda con el teclado
                if (k == Keys.F2)
                {
                    if (IsOpen) Close(); else Open();
                    continue;
                }
                if (!IsOpen) continue;
                List<int> rows = Rows;
                switch (k)
                {
                    case Keys.Escape: Close(); s_escLatch = true; break;
                    case Keys.Up: Sel = Wrap(Sel - 1, rows.Count); break;
                    case Keys.Down: Sel = Wrap(Sel + 1, rows.Count); break;
                    case Keys.Left: ChangeRow(rows[Sel], -1); break;
                    case Keys.Right: case Keys.Enter: case Keys.Space: ChangeRow(rows[Sel], +1); break;
                    case Keys.Tab: case Keys.E: case Keys.PageDown: SwitchTab(+1); break;
                    case Keys.Q: case Keys.PageUp: SwitchTab(-1); break;
                }
            }
            KeyboardState keys = Keyboard.GetState();
            // El Esc que cerro el menu no debe llegar al juego como "Atras" mientras siga pulsado.
            if (s_escLatch && keys.IsKeyUp(Keys.Escape)) s_escLatch = false;
            bool consumedEsc = s_escLatch || ((IsOpen || s_updOpen) && keys.IsKeyDown(Keys.Escape));

            // Raton (en pixeles del backbuffer)
#if ANDROID
            var touches = TouchFrame.Get(); // compartido con cocos2d: leer el panel dos veces se comeria los toques
            bool down = false;
            bool clicked = false;
            Vector2 m = new Vector2(s_prevMouse.X, s_prevMouse.Y);
            if (touches.Count > 0)
            {
                var t = touches[0];
                m = DisplayManager.WindowToBackBuffer(t.Position);
                down = t.State == Microsoft.Xna.Framework.Input.Touch.TouchLocationState.Pressed ||
                       t.State == Microsoft.Xna.Framework.Input.Touch.TouchLocationState.Moved;
                clicked = t.State == Microsoft.Xna.Framework.Input.Touch.TouchLocationState.Released;
            }
            Point mp = new Point((int)m.X, (int)m.Y);
            bool moved = mp != s_prevMouse;
            s_prevMouse = mp;
            s_prevMouseDown = down;
#else
            MouseState ms = Mouse.GetState();
            Vector2 m = DisplayManager.WindowToBackBuffer(new Vector2(ms.X, ms.Y));
            Point mp = new Point((int)m.X, (int)m.Y);
            bool moved = mp != s_prevMouse;
            s_prevMouse = mp;
            // MonoGame da el boton aunque el clic sea en otra ventana: sin el foco no cuenta.
            bool down = ms.LeftButton == ButtonState.Pressed && s_game.IsActive;
            // Al soltar, como un boton normal. Perder el foco con el boton pulsado (clic en otra ventana) no es un clic.
            bool clicked = !down && s_prevMouseDown && s_game.IsActive;
            s_prevMouseDown = down;
#endif

            var ctx = ContextProvider();
            UpdTick(ctx);
            s_hoverTab = s_hoverArrow = s_hoverBtn = -1;
            if (s_updOpen)
            {
                s_hoverButton = s_hoverUpd = false;
                UpdUpdateMouse(ctx, mp, clicked);
                return consumedEsc;
            }
            s_hoverButton = !IsOpen && ctx != OptionsContext.None && InGear(ctx, mp);
            s_hoverUpd = !IsOpen && ctx == OptionsContext.MainMenu && InUpdButton(mp);
            if (!IsOpen)
            {
                if (s_hoverButton && clicked) { PlayClick?.Invoke(); Open(); }
                else if (s_hoverUpd && clicked) { PlayClick?.Invoke(); OpenUpdates(); }
                return consumedEsc;
            }

            Layout L = GetLayout();
            for (int t = 0; t < TabCount; t++)
                if (L.TabRect(t).Contains(mp)) { s_hoverTab = t; if (clicked) s_tab = (Tab)t; }
            for (int b = 0; b < 2; b++)
                if (L.ButtonRect(b).Contains(mp))
                {
                    s_hoverBtn = b;
                    if (clicked) { if (b == 0) RestoreTab(); else { Close(); return consumedEsc; } }
                }
            List<int> rws = Rows;
            for (int i = 0; i < rws.Count; i++)
            {
                if (!L.RowRect(i).Contains(mp)) continue;
                if (moved) Sel = i;
                bool left = L.ArrowRect(i, 0).Contains(mp), right = L.ArrowRect(i, 1).Contains(mp);
                if (left) s_hoverArrow = i * 2;
                if (right) s_hoverArrow = i * 2 + 1;
                if (clicked)
                {
                    Sel = i;
                    // Flecha izquierda = anterior; flecha derecha o el propio valor = siguiente.
                    if (left) ChangeRow(rws[i], -1);
                    else if (right || L.SlotRect(i).Contains(mp)) ChangeRow(rws[i], +1);
                }
            }
            if (clicked && !L.Book.Contains(mp) && s_hoverTab < 0) Close(); // clic fuera del libro = cerrar
            return consumedEsc;
        }

        // ================================================================== disposicion

        /// <summary>Pixeles por unidad de diseno (el libro mide 1000 x 640 mas la linea de ayuda).</summary>
        private static float ComputeK(Rectangle area) =>
            Math.Max(0.35f, Math.Min(area.Height * 0.95f / 694f, area.Width * 0.95f / GrimoireArt.BookW));

        private readonly struct Layout
        {
            public readonly float K;
            public readonly Vector2 O;        // esquina superior izquierda del libro
            public readonly Rectangle Book;

            public Layout(Rectangle area)
            {
                K = ComputeK(area);
                O = new Vector2((float)Math.Round(area.Center.X - GrimoireArt.BookW * K / 2f), (float)Math.Round(area.Center.Y - 694f * K / 2f));
                Book = new Rectangle((int)O.X, (int)O.Y, (int)(GrimoireArt.BookW * K), (int)(GrimoireArt.BookH * K));
            }

            public Vector2 P(float x, float y) => new Vector2(O.X + x * K, O.Y + y * K);
            public Rectangle R(float x, float y, float w, float h) =>
                new Rectangle((int)Math.Round(O.X + x * K), (int)Math.Round(O.Y + y * K), (int)Math.Round(w * K), (int)Math.Round(h * K));

            public Rectangle TabRect(int t) => R(84f + t * 212f, 90f, 196f, GrimoireArt.TabSize.Height);

            /// <summary>Filas 0-2 en la pagina izquierda, 3-5 en la derecha.</summary>
            public Vector2 RowOrigin(int i) => new Vector2(i < 3 ? 90f : 530f, 166f + (i % 3) * 114f);
            public Rectangle RowRect(int i) { Vector2 o = RowOrigin(i); return R(o.X - 8f, o.Y - 6f, 396f, 104f); }
            public Rectangle SlotRect(int i) { Vector2 o = RowOrigin(i); return R(o.X, o.Y + 40f, GrimoireArt.SlotSize.Width, GrimoireArt.SlotSize.Height); }
            public Rectangle ArrowRect(int i, int side)
            {
                Vector2 o = RowOrigin(i);
                float x = side == 0 ? o.X + 2f : o.X + GrimoireArt.SlotSize.Width - GrimoireArt.ArrowSize - 2f;
                return R(x, o.Y + 42f, GrimoireArt.ArrowSize, GrimoireArt.ArrowSize);
            }
            public Rectangle ButtonRect(int b) => R(b == 0 ? 170f : 610f, 530f, GrimoireArt.PlaqueSize.Width, GrimoireArt.PlaqueSize.Height);
        }

        private static Layout GetLayout() => new Layout(DisplayManager.Destination);

        /// <summary>Centro y radios (px del backbuffer) del engranaje. Coordenadas logicas 800x480 del juego:
        /// menu principal = esquina superior derecha (libre: el logo acaba en x ~707); partida = barra superior,
        /// justo entre los botones circulares de menu (x 681) y pausa (x 761), con su mismo tamano (37).</summary>
        private static void GearGeometry(OptionsContext ctx, out Vector2 center, out Vector2 radius)
        {
            Rectangle g = DisplayManager.GameRect;
            float sx = g.Width / 800f, sy = g.Height / 480f;
            Vector2 logical = ctx == OptionsContext.MainMenu ? new Vector2(768f, 30f) : new Vector2(721f, 28.7f);
            float diameter = ctx == OptionsContext.MainMenu ? 46f : 37f;
            center = new Vector2(g.X + logical.X * sx, g.Y + logical.Y * sy);
            radius = new Vector2(diameter * 0.5f * sx, diameter * 0.5f * sy);
        }

        private static bool InGear(OptionsContext ctx, Point p)
        {
            GearGeometry(ctx, out Vector2 c, out Vector2 r);
            float nx = (p.X - c.X) / r.X, ny = (p.Y - c.Y) / r.Y;
            return nx * nx + ny * ny <= 1f;
        }

        // ================================================================== recursos al tamano de la pantalla

        /// <summary>
        /// Arte listo para el tamano actual sin esperar nunca: si falta, se calcula en segundo plano. Antes el primer
        /// fotograma se quedaba bloqueado hasta terminarlo (en Android salia "la aplicacion no responde").
        /// </summary>
        private static bool ArtReady()
        {
            float k = ComputeK(DisplayManager.Destination);
            if (s_art != null && Math.Abs(s_art.K - k) <= 0.01f) return true;
            if (s_artTask != null)
            {
                if (!s_artTask.IsCompleted) return false;
                if (s_artTask.IsFaulted || Math.Abs(s_artTask.Result.K - k) <= 0.01f) return true;
            }
            s_artTask = Task.Run(() => GrimoireArt.Generate(k));
            return false;
        }

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            s_art?.Dispose();
            s_art = null;
            GpuResources.Drop(ref s_fTitle); GpuResources.Drop(ref s_fTab); GpuResources.Drop(ref s_fLabel);
            GpuResources.Drop(ref s_fValue); GpuResources.Drop(ref s_fButton); GpuResources.Drop(ref s_fHint);
            GpuResources.Drop(ref s_fTip); GpuResources.Drop(ref s_fNotes); GpuResources.Drop(ref s_fVersion);
        }

        private static void EnsureResources(GraphicsDevice gd)
        {
            Rectangle area = DisplayManager.Destination;
            float k = ComputeK(area);
            if (s_art == null || Math.Abs(s_art.K - k) > 0.01f)
            {
                GrimoireArt.Cpu cpu = null;
                if (s_artTask != null)
                {
                    // Normalmente ya terminado (se lanzo al arrancar). Si fallo en segundo plano (p. ej. sin memoria) se
                    // descarta y se genera aqui: leer su resultado relanzaria aquel error y cerraria el juego.
                    try { cpu = s_artTask.Result; } catch (AggregateException) { cpu = null; }
                    s_artTask = null;
                    if (cpu != null && Math.Abs(cpu.K - k) > 0.01f) cpu = null;
                }
                cpu ??= GrimoireArt.Generate(k); // cambio de resolucion: se rehace al nuevo tamano
                s_art?.Dispose();
                s_art = GrimoireArt.Upload(gd, cpu);
            }
            if (s_fTitle == null || Math.Abs(s_fontK - k) > 0.01f)
            {
                foreach (GdiFont f in new[] { s_fTitle, s_fTab, s_fLabel, s_fValue, s_fButton, s_fHint }) f?.Dispose();
                const string serif = "Georgia";
                s_fTitle = GdiFont.Create(gd, serif, (int)Math.Round(40f * k), true);
                s_fTab = GdiFont.Create(gd, serif, (int)Math.Round(22f * k), true);
                s_fLabel = GdiFont.Create(gd, serif, (int)Math.Round(25f * k), true);
                s_fValue = GdiFont.Create(gd, serif, (int)Math.Round(21f * k), true);
                s_fButton = GdiFont.Create(gd, serif, (int)Math.Round(21f * k), true);
                s_fHint = GdiFont.Create(gd, serif, (int)Math.Round(15f * k), false);
                s_fontK = k;
            }
            if (area != s_lastArea) { s_lastArea = area; RefreshValues(); } // p. ej. "Nativa (W x H)"
            int tipPx = Math.Max(11, (int)Math.Round(13f * DisplayManager.GameRect.Height / 480f));
            if (s_fTip == null || tipPx != s_tipPx)
            {
                s_fTip?.Dispose();
                s_fTip = GdiFont.Create(gd, "Georgia", tipPx, true);
                s_tipPx = tipPx;
            }
        }

        // ================================================================== dibujo

        private static readonly BlendState Additive = BlendState.Additive;
        private static readonly Color InkC = new Color(74, 40, 18);
        private static readonly Color InkSel = new Color(140, 34, 12);
        private static readonly Color ValueC = new Color(52, 28, 10);
        private static readonly Color OutlineC = new Color(34, 16, 6);

        public static void Draw(SpriteBatch sb)
        {
            if (s_font == null) return;
            var ctx = ContextProvider();
            if (!IsOpen && !s_updOpen && ctx == OptionsContext.None) return;
            if (!IsOpen && !s_updOpen && !ArtReady()) return; // el engranaje aparece en cuanto su arte esta listo
            GraphicsDevice gd = sb.GraphicsDevice;
            EnsureResources(gd);
            float time = (float)s_clock.Elapsed.TotalSeconds;

            if (s_updOpen)
            {
                DrawUpdatesPanel(sb, time);
                return;
            }
            if (!IsOpen)
            {
                DrawGear(sb, ctx, time);
                if (ctx == OptionsContext.MainMenu) DrawUpdButton(sb, time); // solo en el menu principal
                return;
            }

            Layout L = GetLayout();
            float k = L.K;
            List<int> rows = Rows;

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            // Fondo atenuado azul noche (75 %).
            sb.Draw(s_art.Glow, DisplayManager.Destination, new Rectangle(64, 64, 1, 1), new Color(6, 8, 22) * 0.75f);
            sb.End();

            // Resplandor de las calabazas detras del libro.
            sb.Begin(SpriteSortMode.Deferred, Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            DrawGlow(sb, L, 52f, 72f, 330f, 0.40f, time, 0f);
            DrawGlow(sb, L, 950f, 600f, 280f, 0.32f, time, 2.1f);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_art.Book, L.R(0, 0, GrimoireArt.BookW, GrimoireArt.BookH), Color.White);

            // Pestanas (la activa encima, algo levantada).
            for (int t = 0; t < TabCount; t++) if (t != (int)s_tab) DrawTab(sb, L, t, false);
            DrawTab(sb, L, (int)s_tab, true);

            // Filas de la pestana.
            int sel = Math.Min(Sel, rows.Count - 1);
            for (int i = 0; i < rows.Count; i++)
            {
                int g = rows[i];
                bool isSel = i == sel;
                Vector2 o = L.RowOrigin(i);
                if (isSel)
                {
                    // Marcador: calabacita junto a la etiqueta.
                    Vector2 mk = L.P(o.X - 6f, o.Y + 16f);
                    float ms = 26f * k / s_art.Pumpkin.Width;
                    sb.Draw(s_art.Pumpkin, mk, null, Color.White, 0f, new Vector2(s_art.Pumpkin.Width / 2f), ms * 1.0f, SpriteEffects.None, 0f);
                }
                s_fLabel.Draw(sb, s_rows[g].Label, L.P(o.X + (isSel ? 14f : 6f), o.Y), isSel ? InkSel : InkC);
                Rectangle slot = L.SlotRect(i);
                sb.Draw(s_art.Slot, slot, isSel ? Color.White : new Color(236, 236, 236));
                if (s_rows[g].MeterFraction != null)
                {
                    float frac = MathHelper.Clamp(s_rows[g].MeterFraction(), 0f, 1f);
                    int padX = (int)Math.Round((GrimoireArt.ArrowSize + 10f) * k);
                    int padY = (int)Math.Round(10f * k);
                    int trackW = Math.Max(1, slot.Width - padX * 2);
                    int trackH = Math.Max(4, slot.Height - padY * 2);
                    var track = new Rectangle(slot.X + padX, slot.Y + padY, trackW, trackH);
                    sb.Draw(s_art.Glow, track, new Rectangle(64, 64, 1, 1), new Color(36, 20, 10) * 0.28f);
                    int fillW = (int)Math.Round(trackW * frac);
                    if (fillW > 0)
                    {
                        var fill = new Rectangle(track.X, track.Y, fillW, track.Height);
                        Color barCol = isSel ? new Color(235, 140, 36) * 0.62f : new Color(195, 118, 38) * 0.48f;
                        sb.Draw(s_art.Glow, fill, new Rectangle(64, 64, 1, 1), barCol);
                    }
                }
                for (int side = 0; side < 2; side++)
                {
                    bool hov = s_hoverArrow == i * 2 + side;
                    Color ac = hov ? Color.White : isSel ? new Color(240, 240, 240) : new Color(205, 205, 205);
                    sb.Draw(s_art.Arrow, L.ArrowRect(i, side), null, ac, 0f, Vector2.Zero, side == 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
                }
                // Valor centrado entre las flechas (se reduce si no cabe).
                string v = s_values[g];
                float avail = (GrimoireArt.SlotSize.Width - 2f * GrimoireArt.ArrowSize - 16f) * k;
                float w = s_fValue.Measure(v);
                float vs = w > avail ? avail / w : 1f;
                Vector2 vp = new Vector2(slot.Center.X - w * vs / 2f, slot.Center.Y - s_fValue.LineHeight * vs / 2f);
                s_fValue.Draw(sb, v, vp, isSel ? InkSel : ValueC, vs);
            }

            // Botones Restaurar / Cerrar.
            for (int b = 0; b < 2; b++)
            {
                Rectangle r = L.ButtonRect(b);
                sb.Draw(s_art.Plaque, r, s_hoverBtn == b ? Color.White : new Color(222, 222, 222));
                DrawCenteredOutlined(sb, s_fButton, b == 0 ? "Restaurar" : "Cerrar", r, s_hoverBtn == b ? new Color(255, 236, 190) : Color.White, OutlineC, Math.Max(1f, 1.6f * k));
            }

            // Cartel del titulo.
            Rectangle title = L.R(270f, 4f, GrimoireArt.TitleSize.Width, GrimoireArt.TitleSize.Height);
            sb.Draw(s_art.Title, title, Color.White);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            DrawGlow(sb, L, 500f, 46f, 300f, 0.16f, time, 4.2f);                 // brillo calido del titulo
            DrawGlow(sb, L, 250f, 48f, 120f, 0.35f, time, 1.3f);
            DrawGlow(sb, L, 750f, 48f, 120f, 0.35f, time, 3.7f);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            // El titulo cabe siempre entre las dos calabacitas (78 % del cartel).
            float ts = Math.Min(1f, title.Width * 0.78f / Math.Max(1f, s_fTitle.Measure(TitleText)));
            DrawCenteredOutlined(sb, s_fTitle, TitleText, new Rectangle(title.X, title.Y - (int)(2 * k), title.Width, title.Height),
                Color.White, OutlineC, Math.Max(1.5f, 3.2f * k), ts);

            // Calabazas talladas y murcielagos.
            DrawPumpkin(sb, L, 52f, 72f, 150f, -0.12f);
            DrawPumpkin(sb, L, 950f, 598f, 128f, 0.10f);
            DrawPumpkin(sb, L, 250f, 50f, 64f, -0.08f);
            DrawPumpkin(sb, L, 750f, 50f, 64f, 0.08f);
            DrawBat(sb, L, 150f, 8f, 100f, time, 0.0f, true);
            DrawBat(sb, L, 222f, -16f, 66f, time, 1.7f, true);
            DrawBat(sb, L, 842f, 0f, 92f, time, 0.9f, true);
            DrawBat(sb, L, 934f, 66f, 72f, time, 2.6f, false);   // posado en la esquina de hierro

            // Ayuda.
            // Pie: 12 unidades por debajo del libro (ya no lo cruzan las raices) y sobre una franja oscura translucida.
            Rectangle hint = L.R(0f, 660f, GrimoireArt.BookW, 30f);
            float hs = Math.Min(1f, hint.Width * 0.92f / Math.Max(1f, s_fHint.Measure(HintText)));
            float hw = s_fHint.Measure(HintText, hs) + 34f * k;
            sb.Draw(s_art.Glow, new Rectangle((int)(hint.Center.X - hw / 2f), hint.Y + (int)(1 * k), (int)hw, hint.Height - (int)(2 * k)),
                new Rectangle(64, 64, 1, 1), new Color(6, 4, 14) * 0.62f);
            DrawCenteredOutlined(sb, s_fHint, HintText, hint, new Color(215, 205, 230), new Color(10, 6, 20), Math.Max(1f, 1.2f * k), hs);
            sb.End();
        }

        /// <summary>Boton de engranaje: escala ligera, brillo calido y giro suave al pasar el raton; etiqueta debajo.</summary>
        private static void DrawGear(SpriteBatch sb, OptionsContext ctx, float time)
        {
            float dt = Math.Min(0.1f, Math.Max(0f, time - s_gearLast));
            s_gearLast = time;
            s_gearHover += ((s_hoverButton ? 1f : 0f) - s_gearHover) * (1f - (float)Math.Exp(-dt / 0.06f));
            s_gearAngle += dt * 1.6f * s_gearHover;      // ~1/4 de vuelta por segundo con el raton encima
            if (s_gearAngle > MathHelper.TwoPi) s_gearAngle -= MathHelper.TwoPi;

            GearGeometry(ctx, out Vector2 c, out Vector2 r);
            float grow = 1f + 0.08f * s_gearHover;
            Vector2 btnScale = new Vector2(2f * r.X * grow / s_art.GearButton.Width, 2f * r.Y * grow / s_art.GearButton.Height);
            Vector2 half = new Vector2(s_art.GearButton.Width / 2f, s_art.GearButton.Height / 2f);

            if (s_gearHover > 0.01f)
            {
                sb.Begin(SpriteSortMode.Deferred, Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                Vector2 gs = btnScale * (s_art.GearButton.Width / (float)s_art.Glow.Width) * 1.9f;
                sb.Draw(s_art.Glow, c, null, new Color(1f, 0.55f, 0.15f) * (0.55f * s_gearHover), 0f,
                    new Vector2(s_art.Glow.Width / 2f), gs, SpriteEffects.None, 0f);
                sb.End();
            }
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_art.GearButton, c, null, Color.White, 0f, half, btnScale, SpriteEffects.None, 0f);
            Color iconC = Color.Lerp(new Color(235, 225, 205), Color.White, s_gearHover);
            sb.Draw(s_art.GearIcon, c, null, iconC, s_gearAngle, half, btnScale * 0.62f, SpriteEffects.None, 0f);

            if (s_gearHover > 0.05f)
            {
                // Etiqueta: debajo del boton, pegada al borde derecho si no cabe centrada.
                float w = s_fTip.Measure(GearTip), h = s_fTip.LineHeight;
                float pad = h * 0.45f;
                Rectangle dest = DisplayManager.Destination;
                float x = Math.Min(c.X - w / 2f, dest.Right - w - pad * 2f);
                float y = c.Y + r.Y * grow + pad * 0.8f;
                var box = new Rectangle((int)(x - pad), (int)(y - pad * 0.5f), (int)(w + pad * 2f), (int)(h + pad));
                float a = Clamp01((s_gearHover - 0.05f) / 0.6f);
                sb.Draw(s_art.Glow, box, new Rectangle(64, 64, 1, 1), new Color(8, 12, 26) * (0.85f * a));
                int line = Math.Max(1, box.Height / 14);
                sb.Draw(s_art.Glow, new Rectangle(box.X, box.Bottom - line, box.Width, line), new Rectangle(64, 64, 1, 1), new Color(255, 170, 60) * (0.9f * a));
                s_fTip.Draw(sb, GearTip, new Vector2(x + pad, y), new Color(255, 236, 200) * a);
            }
            sb.End();
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        private static void DrawTab(SpriteBatch sb, Layout L, int t, bool active)
        {
            Rectangle r = L.TabRect(t);
            if (active) r.Offset(0, -(int)(5 * L.K));
            bool hov = s_hoverTab == t;
            Rectangle shadow = r; shadow.Offset((int)(3 * L.K), (int)(4 * L.K));
            sb.Draw(active ? s_art.TabOn : s_art.TabOff, shadow, Color.Black * 0.35f);
            sb.Draw(active ? s_art.TabOn : s_art.TabOff, r, hov && !active ? Color.White : active ? Color.White : new Color(225, 225, 225));
            Rectangle text = new Rectangle(r.X, r.Y, r.Width, (int)(r.Height * 0.80f));
            Color fill = active ? Color.White : hov ? new Color(235, 240, 255) : new Color(190, 200, 230);
            float tabScale = Math.Min(1f, (r.Width * 0.84f) / Math.Max(1f, s_fTab.Measure(TabNames[t])));
            DrawCenteredOutlined(sb, s_fTab, TabNames[t], text, fill, OutlineC, Math.Max(1f, 1.8f * L.K), tabScale);
        }

        private static void DrawGlow(SpriteBatch sb, Layout L, float x, float y, float size, float strength, float time, float phase)
        {
            float flick = 0.82f + 0.12f * (float)Math.Sin(time * 7.3f + phase) + 0.06f * (float)Math.Sin(time * 13.1f + phase * 2f);
            float s = size * L.K / s_art.Glow.Width;
            sb.Draw(s_art.Glow, L.P(x, y), null, new Color(1f, 0.52f, 0.12f) * (strength * flick), 0f,
                new Vector2(s_art.Glow.Width / 2f), s, SpriteEffects.None, 0f);
        }

        private static void DrawPumpkin(SpriteBatch sb, Layout L, float x, float y, float size, float rot)
        {
            float s = size * L.K / s_art.Pumpkin.Width;
            sb.Draw(s_art.Pumpkin, L.P(x, y), null, Color.White, rot, new Vector2(s_art.Pumpkin.Width / 2f, s_art.Pumpkin.Height * 0.6f), s, SpriteEffects.None, 0f);
        }

        private static void DrawBat(SpriteBatch sb, Layout L, float x, float y, float size, float time, float phase, bool flying)
        {
            Texture2D tex = flying && ((int)(time * 7f + phase * 3f) & 1) == 0 ? s_art.Bat1 : s_art.Bat0;
            float bob = flying ? 5f * (float)Math.Sin(time * 2.2f + phase) : 0f;
            float s = size * L.K / tex.Width;
            sb.Draw(tex, L.P(x, y + bob), null, Color.White, flying ? 0.12f * (float)Math.Sin(time * 1.3f + phase) : 0f,
                new Vector2(tex.Width / 2f, tex.Height / 2f), s, SpriteEffects.None, 0f);
        }

        private static void DrawCenteredOutlined(SpriteBatch sb, GdiFont f, string text, Rectangle r, Color fill, Color outline, float radius, float scale = 1f)
        {
            float w = f.Measure(text, scale), h = f.LineHeight * scale;
            f.DrawOutlined(sb, text, new Vector2(r.X + (r.Width - w) / 2f, r.Y + (r.Height - h) / 2f), fill, outline, radius, scale);
        }

        /// <summary>La fuente original del juego puede no tener tildes: si falta un caracter, se usa sin tilde.</summary>
        public static string Safe(string text)
        {
            if (string.IsNullOrEmpty(text) || text.All(c => s_fontChars.Contains(c))) return text;
            var sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (s_fontChars.Contains(c)) { sb.Append(c); continue; }
                string plain = new string(c.ToString().Normalize(NormalizationForm.FormD)
                    .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark).ToArray());
                foreach (char p in plain) sb.Append(s_fontChars.Contains(p) ? p : (c == '·' ? '-' : '?'));
            }
            return sb.ToString();
        }
    }
}
