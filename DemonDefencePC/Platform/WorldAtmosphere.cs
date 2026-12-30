// Lumbrera de cada mundo: un claro de luna (fria) o de sol bajo (calida) que recorre el mapa.
//
//  - Dos focos que se relevan. Cada uno entra, recorre el tablero con ondas de frecuencias distintas en X y en Y, se
//    atenua y vuelve a entrar por otro sitio con otro recorrido: nunca se repite el mismo dibujo.
//  - MANCHA: se dibuja sobre el suelo y el camino, dentro de DynamicLighting.DrawGround: por debajo de sombras, torres,
//    enemigos y particulas, que quedan de pie encima de la luz.
//  - SOMBRAS: la direccion del haz (TowardsLight) y la mancha (ShadowPool) deciden las de todo el tablero (WorldShadows).
//  - HAZ: cae desde un punto lejano fijo hasta el centro de su mancha (por eso se inclina segun donde este). Va por encima
//    de torres y enemigos, pero por debajo de las particulas y del HUD: no les lava el color.
//  - NUBES: una penumbra suave que se desplaza en sentido contrario y se abre donde da la luz.
//  - Las motas ambientales brillan mas al cruzar la luz (LightAt) y las unidades se aclaran sobre la mancha (UnitLight).
//
// La luz multiplica el color del suelo y lo que suma lo hace en modo "pantalla" (suma menos cuanto mas claro es el
// destino): no lleva nada a blanco. Las tres texturas se crean una sola vez y no hay asignaciones por fotograma.
//
// Solo dibujo: no lee ni escribe nada de la logica del juego. Sigue el medidor "Iluminacion" de las opciones.
//
// PARA AJUSTAR: WorldLight (todos los mundos a la vez) y la tabla Presets (un mundo).
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    /// <summary>Ajustes generales de la lumbrera. 1 = valor de referencia en los multiplicadores.</summary>
    public static class WorldLight
    {
        /// <summary>Velocidad del recorrido (1 = unos 25 px/s de media; 0 = quieto).</summary>
        public static float Speed = 1f;
        /// <summary>Fuerza de la mancha sobre el suelo (0..1).</summary>
        public static float GroundLightOpacity = 0.75f;
        /// <summary>Opacidad del haz que cae del cielo (0..1).</summary>
        public static float BeamOpacity = 0.36f;
        /// <summary>Ritmo de la "respiracion" de intensidad y tamano.</summary>
        public static float PulseSpeed = 1f;
        /// <summary>Tamano de la mancha y del haz.</summary>
        public static float LightScale = 1f;
        /// <summary>Oscuridad maxima de las sombras de nubes (0..1).</summary>
        public static float CloudOpacity = 0.30f;
    }

    public enum AtmosphereKind { Moonlight, Sunlight }

    /// <summary>Ambiente de un mundo. Moon() y Sun() dan los valores base; en la tabla se cambia lo que haga falta.</summary>
    public sealed class WorldAtmospherePreset
    {
        public string World;
        public AtmosphereKind Kind;
        /// <summary>Tinte del suelo: multiplica al ambiente del mundo.</summary>
        public Vector3 Tint;
        public Vector3 LightColor;
        /// <summary>Fuerza de la mancha y del haz en este mundo (multiplica a WorldLight).</summary>
        public float Ground, Beam;
        /// <summary>Inclinacion del haz en el centro del tablero, en grados sobre la horizontal (90 = vertical).</summary>
        public float BeamAngle;
        /// <summary>La luz viene de la derecha. Las sombras la siguen solas (WorldShadows).</summary>
        public bool FromRight;
        /// <summary>Oscurecimiento de la esquina opuesta y de los bordes, y color de esa sombra (tambien el de las nubes).</summary>
        public float Penumbra, EdgeVignette;
        public Vector3 ShadeColor;
        /// <summary>Cuanto aclara la mancha a torres y enemigos.</summary>
        public float UnitLight;
        public Color MoteColor;
        public int Motes;
        public float MoteSpeed;

        public static WorldAtmospherePreset Moon(string world) => new WorldAtmospherePreset
        {
            World = world, Kind = AtmosphereKind.Moonlight,
            Tint = new Vector3(0.97f, 1.02f, 1.10f),
            LightColor = new Vector3(0.70f, 0.86f, 1f), Ground = 1f, Beam = 1f, BeamAngle = 56f,
            Penumbra = 0.24f, EdgeVignette = 0.36f, ShadeColor = new Vector3(0.03f, 0.05f, 0.12f),
            UnitLight = 0.22f, MoteColor = new Color(190, 220, 255), Motes = 12, MoteSpeed = 7f
        };

        public static WorldAtmospherePreset Sun(string world) => new WorldAtmospherePreset
        {
            World = world, Kind = AtmosphereKind.Sunlight,
            Tint = new Vector3(1.10f, 1.01f, 0.90f),
            LightColor = new Vector3(1f, 0.76f, 0.40f), Ground = 1f, Beam = 1f, BeamAngle = 52f,
            Penumbra = 0.22f, EdgeVignette = 0.38f, ShadeColor = new Vector3(0.10f, 0.05f, 0.06f),
            UnitLight = 0.22f, MoteColor = new Color(255, 214, 140), Motes = 14, MoteSpeed = 10f
        };
    }

    public static class WorldAtmosphere
    {
        /// <summary>Un ambiente por mundo, en el orden del juego (0..9).</summary>
        public static readonly WorldAtmospherePreset[] Presets = BuildPresets();

        private static WorldAtmospherePreset[] BuildPresets()
        {
            var p = new[]
            {
                WorldAtmospherePreset.Moon("Cementerio embrujado"),
                WorldAtmospherePreset.Moon("Mundo helado"),
                WorldAtmospherePreset.Moon("Espacio"),
                WorldAtmospherePreset.Sun("Inframundo de lava"),
                WorldAtmospherePreset.Sun("Costa pirata"),
                WorldAtmospherePreset.Sun("Antigua China"),
                WorldAtmospherePreset.Sun("Selva prehistorica"),
                WorldAtmospherePreset.Moon("Fondo marino"),
                WorldAtmospherePreset.Sun("Desierto de Egipto"),
                WorldAtmospherePreset.Sun("Ruinas mayas"),
            };
            // Hielo: el fondo ya es claro y azul, la luz es mas blanca y floja.
            p[1].LightColor = new Vector3(0.80f, 0.91f, 1f); p[1].Ground = 0.66f; p[1].Beam = 1.1f;
            // Espacio: luz de estrella, plateada tirando a violeta.
            p[2].LightColor = new Vector3(0.80f, 0.80f, 1f); p[2].Tint = new Vector3(1f, 0.99f, 1.08f); p[2].MoteColor = new Color(215, 215, 255);
            // Inframundo: no hay sol; resplandor rojizo de la lava.
            p[3].LightColor = new Vector3(1f, 0.50f, 0.24f); p[3].Ground = 0.9f; p[3].Beam = 0.8f; p[3].Tint = new Vector3(1.06f, 0.98f, 0.94f);
            p[3].ShadeColor = new Vector3(0.10f, 0.02f, 0.02f); p[3].MoteColor = new Color(255, 160, 90);
            // Fondo marino: claridad verdeazulada que baja de la superficie, mas vertical.
            p[7].LightColor = new Vector3(0.60f, 0.95f, 1f); p[7].Ground = 1.25f; p[7].Beam = 1.25f; p[7].BeamAngle = 70f;
            p[7].MoteColor = new Color(170, 235, 255); p[7].MoteSpeed = 5f;
            // Egipto: la arena ya es clara y dorada; menos tinte y menos luz para que el fuego siga destacando.
            p[8].Tint = new Vector3(1.04f, 0.98f, 0.92f); p[8].Ground = 0.72f; p[8].Beam = 0.85f;
            // Costa pirata: tinte minimo para que el mar siga siendo azul; la calidez la pone la luz.
            p[4].Tint = new Vector3(1.04f, 1f, 0.98f); p[4].Ground = 0.78f;
            return p;
        }

        // ---- limites generales ----
        /// <summary>Ningun canal del ambiente baja de aqui: de noche se ve oscuro, nunca negro plano.</summary>
        private const float MinAmbient = 0.28f;
        /// <summary>Tope de motas. En Android la mitad.</summary>
#if ANDROID
        internal const int MaxMotes = 8;
#else
        internal const int MaxMotes = 16;
#endif

        // ---- focos ----
        private const int FocusCount = 2;
        /// <summary>Segundos que dura el recorrido de un foco; el otro va medio ciclo desfasado, asi siempre hay uno pleno.</summary>
        private const double Cycle = 38.0;
        /// <summary>Semiejes de la mancha: a lo largo de la luz y a lo ancho.</summary>
        private const float PoolLength = 178f, PoolWidth = 122f;
        private const float MaxYield = 0.45f;
        private const float SourceDistance = 1700f, BeamTop = 880f;

        private struct Focus
        {
            public Vector2 Center, Up, Side; // centro de la mancha, direccion hacia el origen de la luz y su perpendicular
            public float Length, Width, Power;
        }
        private static readonly Focus[] s_focus = new Focus[FocusCount];
        private static double s_time, s_lastClock;
        /// <summary>Cuanto conserva cada mancha cuando cae sobre luces de torres (1 = todo). Cambia despacio.</summary>
        private static readonly float[] s_yield = { 1f, 1f };

        private static WorldAtmospherePreset s_preset;
        private static Vector2 s_source;
        private static bool s_drawn;

        /// <summary>True si este frame ya se dibujo (incluye la vineta de los bordes, que PostProcess no repite).</summary>
        internal static bool TakeDrawn() { bool d = s_drawn; s_drawn = false; return d; }

        /// <summary>Interruptor general (comparaciones y pruebas).</summary>
        public static bool Enabled = true;

        public static WorldAtmospherePreset Current => s_preset;

        /// <summary>1 con la iluminacion al 60 % o mas. Con el medidor bajo se queda en algo mas de la mitad: es la luz del
        /// mundo, no un destello; para quitarla se apaga la iluminacion dinamica.</summary>
        private static float Strength => 0.55f + 0.45f * Math.Min(1f, DisplayManager.Settings.LightingScale / 0.6f);

        /// <summary>Al entrar en un mundo: elige su preset y ajusta el tono ambiente del suelo y de los sprites.</summary>
        internal static void Configure(int themeId, ref Vector3 ground, ref Vector3 sprites)
        {
            s_preset = Presets[Math.Clamp(themeId, 0, Presets.Length - 1)];
            float a = MathHelper.ToRadians(s_preset.BeamAngle);
            s_source = new Vector2(400f + (s_preset.FromRight ? 1f : -1f) * (float)Math.Cos(a) * SourceDistance, 240f + (float)Math.Sin(a) * SourceDistance);
            // Empieza con un foco ya encendido y en un ciclo distinto cada vez.
            s_time = Cycle * (0.3 + (long)(PcTime.Seconds * 1000.0) % 500);
            s_lastClock = PcTime.Seconds;
            BuildShade();
            MoveLights();
            if (!Enabled) return;
            ground = Vector3.Max(ground * s_preset.Tint, new Vector3(MinAmbient));
            sprites *= Vector3.Lerp(Vector3.One, s_preset.Tint, 0.2f); // casi nada: los sprites conservan su color
        }

        // ------------------------------------------------------------------ movimiento

        private static float Hash(double cycle, int focus, int n)
        {
            double v = Math.Sin(cycle * 127.1 + focus * 311.7 + n * 74.7) * 43758.5453;
            return (float)(v - Math.Floor(v));
        }
        private static float Pick(double cycle, int focus, int n, float a, float b) => a + (b - a) * Hash(cycle, focus, n);

        private static void Advance()
        {
            double now = PcTime.Seconds, dt = Math.Clamp(now - s_lastClock, 0.0, 0.1); // un tiron no hace saltar la luz
            s_time += dt * WorldLight.Speed;
            s_lastClock = now;
            MoveLights();
            YieldToTowers((float)dt);
        }

        private static void MoveLights()
        {
            double breath = PcTime.Seconds * WorldLight.PulseSpeed;
            for (int i = 0; i < FocusCount; i++)
            {
                double turns = s_time / Cycle + i * 0.5, k = Math.Floor(turns);
                float f = (float)(turns - k), t = f * (float)Cycle;
                // Entra y sale con suavidad.
                float power = Smooth(0f, 0.2f, f) * (1f - Smooth(0.8f, 1f, f));
                // Recorrido: dos ondas por eje, de periodos que no encajan entre si, mas una deriva.
                float wx = MathHelper.TwoPi / Pick(k, i, 1, 39f, 55f), wy = MathHelper.TwoPi / Pick(k, i, 2, 23f, 35f);
                float px = Pick(k, i, 3, 0f, MathHelper.TwoPi), py = Pick(k, i, 4, 0f, MathHelper.TwoPi);
                float x = Pick(k, i, 5, 290f, 510f) + Pick(k, i, 6, 140f, 200f) * ((float)Math.Sin(wx * t + px) + 0.35f * (float)Math.Sin(wx * 2.37f * t + py))
                        + (f - 0.5f) * Pick(k, i, 7, -160f, 160f);
                float y = Pick(k, i, 8, 175f, 265f) + Pick(k, i, 9, 60f, 95f) * ((float)Math.Sin(wy * t + py) + 0.35f * (float)Math.Sin(wy * 1.71f * t + px));
                // Al acercarse a un borde frena sin llegar a salir: siempre hay luz dentro del mapa.
                x = 400f + 340f * (float)Math.Tanh((x - 400f) / 340f);
                y = 222f + 165f * (float)Math.Tanh((y - 222f) / 165f);
                // Respiracion: como nubes finas que pasan por delante.
                power *= 0.86f + 0.09f * (float)Math.Sin(breath * 0.53 + i * 2.1) + 0.05f * (float)Math.Sin(breath * 1.31 + i * 4.7);
                float size = WorldLight.LightScale * (1f + 0.06f * (float)Math.Sin(breath * 0.37 + i * 1.3) + 0.03f * (float)Math.Sin(breath * 0.83 + i));

                ref Focus l = ref s_focus[i];
                l.Center = new Vector2(x, y);
                l.Up = Vector2.Normalize(s_source - l.Center);
                l.Side = new Vector2(l.Up.Y, -l.Up.X);
                l.Length = PoolLength * size * (1f + 0.05f * (float)Math.Sin(breath * 0.29 + i * 3f));
                l.Width = PoolWidth * size;
                l.Power = power * (i == 0 ? 1f : 0.86f);
            }
            // Si se cruzan, la segunda cede: dos manchas juntas no se suman.
            float near = 1f - Vector2.Distance(s_focus[0].Center, s_focus[1].Center) / (PoolLength * 1.7f * WorldLight.LightScale);
            if (near > 0f) s_focus[1].Power *= 1f - 0.75f * Smooth(0f, 0.8f, near) * Math.Min(1f, s_focus[0].Power);
        }

        /// <summary>Donde las torres ya iluminan mucho, la mancha se modera: las dos luces juntas quemarian el suelo.</summary>
        private static void YieldToTowers(float dt)
        {
            for (int i = 0; i < FocusCount; i++)
            {
                float busy = 0f;
                foreach (PointLight2D t in DynamicLighting.Lights)
                {
                    if (t.Dynamic) continue;
                    float d = Vector2.Distance(t.Position, s_focus[i].Center) / (PoolWidth * WorldLight.LightScale + t.Radius * 0.5f);
                    if (d < 1f) busy += t.Intensity * (1f - d);
                }
                float target = 1f - MaxYield * Math.Min(1f, busy * 0.5f);
                s_yield[i] += (target - s_yield[i]) * Math.Min(1f, dt * 1.5f);
            }
        }

        /// <summary>Luz de la mancha (0..1) en un punto del suelo.</summary>
        /// <param name="shown">Cuenta tambien lo que la mancha cede ante las luces de las torres (lo que se ve en el suelo).</param>
        private static float PoolAt(Vector2 p, bool shown = false)
        {
            float sum = 0f;
            for (int i = 0; i < FocusCount; i++)
            {
                ref Focus l = ref s_focus[i];
                if (l.Power <= 0.01f) continue;
                Vector2 v = p - l.Center;
                float a = Vector2.Dot(v, l.Up) / l.Length, b = Vector2.Dot(v, l.Side) / l.Width, r = a * a + b * b;
                if (r < 1f) sum += l.Power * (shown ? s_yield[i] : 1f) * Smooth(0f, 0.6f, 1f - (float)Math.Sqrt(r));
            }
            return Math.Min(1f, sum);
        }

        // ------------------------------------------------------------------ sombras

        /// <summary>Direccion (unitaria) desde un punto del suelo hacia el origen del haz de este mundo. Las sombras van al reves.</summary>
        internal static Vector2 TowardsLight(Vector2 p) => s_preset == null ? new Vector2(-0.56f, 0.83f) : Vector2.Normalize(s_source - p);

        /// <summary>Luz (0..1) de la mancha que se ve en el suelo. Sin lumbrera dibujada, un valor medio igual en todo el mapa.</summary>
        internal static float ShadowPool(Vector2 p) => !Enabled || s_preset == null || !DynamicLighting.Enabled ? 0.6f : PoolAt(p, true);

        /// <summary>Luz (0..1) en un punto del tablero: dentro de una mancha o de un haz.</summary>
        internal static float LightAt(Vector2 p)
        {
            if (!Enabled || s_preset == null || !DynamicLighting.Enabled) return 0f;
            float best = PoolAt(p);
            for (int i = 0; i < FocusCount; i++)
            {
                ref Focus l = ref s_focus[i];
                Vector2 v = p - l.Center;
                float along = Vector2.Dot(v, l.Up);
                if (along <= 0f || l.Power <= 0.01f) continue;
                float x = Vector2.Dot(v, l.Side) / BeamHalfWidth(l, along);
                if (x > -1f && x < 1f) best = Math.Max(best, l.Power * 0.8f * (1f - x * x));
            }
            return best;
        }

        /// <summary>Luz que anade la mancha a un sprite del tablero.</summary>
        internal static Vector3 UnitLight(Vector2 pos) =>
            !Enabled || s_preset == null ? Vector3.Zero : s_preset.LightColor * (PoolAt(pos) * s_preset.UnitLight * Strength);

        // ------------------------------------------------------------------ texturas (se crean una vez)

        private const int PoolSize = 128, BeamW = 64, BeamH = 128, CloudSize = 128;
        /// <summary>Parte de la textura del haz (desde abajo) que se funde con la mancha.</summary>
        private const float CapV = 0.3f;
        private static Texture2D s_pool, s_beam, s_cloud;

        /// <summary>Crea las texturas (Game1.LoadContent). Si se pierde el contexto grafico se rehacen al dibujar.</summary>
        internal static void LoadContent(GraphicsDevice gd)
        {
            if (s_pool != null && !s_pool.IsDisposed && s_beam != null && !s_beam.IsDisposed && s_cloud != null && !s_cloud.IsDisposed) return;
            ReleaseGpu();

            // Mancha: borde irregular y suave, con claros y sombras como entre hojas o nubes.
            var px = new Color[PoolSize * PoolSize];
            for (int y = 0; y < PoolSize; y++)
                for (int x = 0; x < PoolSize; x++)
                {
                    float dx = (x + 0.5f) / PoolSize * 2f - 1f, dy = (y + 0.5f) / PoolSize * 2f - 1f;
                    float r = (float)Math.Sqrt(dx * dx + dy * dy), a = (float)Math.Atan2(dy, dx);
                    float edge = 0.86f + 0.06f * (float)Math.Sin(a * 3f + 0.7f) + 0.045f * (float)Math.Sin(a * 5f + 2.1f) + 0.03f * (float)Math.Sin(a * 8f + 4f);
                    float v = Smooth(0f, 0.52f, 1f - r / edge);
                    float dapple = Noise(x / 128f, y / 128f, 5, 11);
                    v *= 1f - 0.34f * Smooth(0.35f, 0.75f, dapple) * (0.35f + 0.65f * r);
                    px[y * PoolSize + x] = Gray(v);
                }
            s_pool = new Texture2D(gd, PoolSize, PoolSize, false, SurfaceFormat.Color);
            s_pool.SetData(px);

            // Haz: bordes muy difusos, vetas finas a lo largo y pie redondeado que cae en la mancha.
            px = new Color[BeamW * BeamH];
            for (int y = 0; y < BeamH; y++)
                for (int x = 0; x < BeamW; x++)
                {
                    float u = (x + 0.5f) / BeamW * 2f - 1f, v = (y + 0.5f) / BeamH, foot = Math.Min(1f, v / CapV);
                    float open = (float)Math.Sqrt(Math.Max(0.0001f, 1f - (1f - foot) * (1f - foot)));
                    float e = u / open, k = Math.Max(0f, 1f - e * e);
                    float rays = 0.74f + 0.16f * (float)Math.Sin(u * 9f + 0.6f) + 0.10f * (float)Math.Sin(u * 21f + 1.9f);
                    px[y * BeamW + x] = Gray(k * k * Smooth(0f, 1f, foot) * rays);
                }
            s_beam = new Texture2D(gd, BeamW, BeamH, false, SurfaceFormat.Color);
            s_beam.SetData(px);

            // Nubes: ruido suave que encaja consigo mismo por los cuatro lados.
            px = new Color[CloudSize * CloudSize];
            for (int y = 0; y < CloudSize; y++)
                for (int x = 0; x < CloudSize; x++)
                {
                    float u = x / (float)CloudSize, v = y / (float)CloudSize;
                    float n = 0.62f * Noise(u, v, 3, 3) + 0.27f * Noise(u, v, 6, 17) + 0.11f * Noise(u, v, 12, 29);
                    px[y * CloudSize + x] = Gray(0.12f + 0.88f * Smooth(0.36f, 0.68f, n));
                }
            s_cloud = new Texture2D(gd, CloudSize, CloudSize, false, SurfaceFormat.Color);
            s_cloud.SetData(px);
        }

        private static Color Gray(float v)
        {
            byte b = (byte)(MathHelper.Clamp(v, 0f, 1f) * 255f + 0.5f);
            return new Color(b, b, b, b);
        }

        /// <summary>Ruido de valores suavizado con periodo entero: encaja por los bordes.</summary>
        private static float Noise(float u, float v, int cells, int seed)
        {
            float x = u * cells, y = v * cells;
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            float fx = Smooth(0f, 1f, x - x0), fy = Smooth(0f, 1f, y - y0);
            float a = Hash(x0 % cells, y0 % cells, seed), b = Hash((x0 + 1) % cells, y0 % cells, seed);
            float c = Hash(x0 % cells, (y0 + 1) % cells, seed), d = Hash((x0 + 1) % cells, (y0 + 1) % cells, seed);
            return MathHelper.Lerp(MathHelper.Lerp(a, b, fx), MathHelper.Lerp(c, d, fx), fy);
        }

        /// <summary>Suelta las texturas (fin del juego o contexto grafico perdido); se crean de nuevo si hace falta.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_pool);
            GpuResources.Drop(ref s_beam);
            GpuResources.Drop(ref s_cloud);
        }

        private static float Smooth(float a, float b, float x)
        {
            float t = MathHelper.Clamp((x - a) / (b - a), 0f, 1f);
            return t * t * (3f - 2f * t);
        }

        // ------------------------------------------------------------------ dibujo

        /// <summary>Pantalla: destino + color x (1 - destino). Aclara lo oscuro y nunca pasa de blanco.</summary>
        private static readonly BlendState ScreenBlend = new BlendState
        {
            ColorSourceBlend = Blend.InverseDestinationColor, ColorDestinationBlend = Blend.One,
            AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One
        };

        // Nubes, penumbra y vineta: una sola pasada sobre una rejilla. El borde exterior cubre el margen de la camara 2.5D.
        private const int CellsX = 32, CellsY = 20;
        private const float X0 = -320f, X1 = 1120f, Y0 = -165f, Y1 = 645f;
        private const float QuadX0 = -800f, QuadX1 = 1600f, QuadY0 = -500f, QuadY1 = 1100f;
        private const float CloudTile = 720f;
        private static readonly VertexPositionColorTexture[] s_shade = new VertexPositionColorTexture[(CellsX + 1) * (CellsY + 1)];
        private static readonly float[] s_fixedShade = new float[(CellsX + 1) * (CellsY + 1)];
        private static readonly short[] s_shadeIdx = GridIndices(CellsX, CellsY, 1);

        private static readonly VertexPositionColorTexture[] s_poolVerts = new VertexPositionColorTexture[FocusCount * 4];
        private static readonly short[] s_poolIdx = GridIndices(1, 1, FocusCount);

        // Haz: 6 x 9 celdas por foco (es un trapecio: con dos triangulos la textura se torceria).
        private const int BeamX = 6, BeamY = 9, BeamCapRows = 3;
        private static readonly VertexPositionColorTexture[] s_beamVerts = new VertexPositionColorTexture[FocusCount * (BeamX + 1) * (BeamY + 1)];
        private static readonly short[] s_beamIdx = GridIndices(BeamX, BeamY, FocusCount);

        private static short[] GridIndices(int cx, int cy, int grids)
        {
            var idx = new short[cx * cy * 6 * grids];
            int n = 0;
            for (int g = 0; g < grids; g++)
                for (int j = 0; j < cy; j++)
                    for (int i = 0; i < cx; i++)
                    {
                        int a = g * (cx + 1) * (cy + 1) + j * (cx + 1) + i, b = a + cx + 1;
                        idx[n++] = (short)a; idx[n++] = (short)(a + 1); idx[n++] = (short)b;
                        idx[n++] = (short)(a + 1); idx[n++] = (short)(b + 1); idx[n++] = (short)b;
                    }
            return idx;
        }

        /// <summary>Parte fija de la sombra (penumbra de la esquina opuesta y vineta), una vez por mundo.</summary>
        private static void BuildShade()
        {
            Vector2 center = new Vector2(400f, 240f), away = Vector2.Normalize(center - s_source);
            for (int j = 0; j <= CellsY; j++)
                for (int i = 0; i <= CellsX; i++)
                {
                    float x = i == 0 ? QuadX0 : i == CellsX ? QuadX1 : X0 + (X1 - X0) * (i - 1) / (CellsX - 2);
                    float y = j == 0 ? QuadY0 : j == CellsY ? QuadY1 : Y0 + (Y1 - Y0) * (j - 1) / (CellsY - 2);
                    int n = j * (CellsX + 1) + i;
                    s_shade[n].Position = new Vector3(x, y, 0f);
                    float ex = Math.Abs(x - 400f) / 400f, ey = Math.Abs(y - 240f) / 240f;
                    s_fixedShade[n] = s_preset.Penumbra * Smooth(-60f, 420f, Vector2.Dot(new Vector2(x, y) - center, away))
                                    + s_preset.EdgeVignette * Smooth(0.8f, 1.35f, (float)Math.Sqrt(ex * ex + ey * ey));
                }
        }

        private static void Draw(BasicEffect fx, GraphicsDevice gd, Texture2D tex, VertexPositionColorTexture[] v, short[] idx)
        {
            fx.Texture = tex;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, v, 0, v.Length, idx, 0, idx.Length / 3);
            }
        }

        private static Color Light(float k) => new Color(
            Math.Min(1f, s_preset.LightColor.X * k), Math.Min(1f, s_preset.LightColor.Y * k), Math.Min(1f, s_preset.LightColor.Z * k), 1f);

        /// <summary>Sombras de nubes y manchas de luz. Lo llama DynamicLighting.DrawGround dentro de su DrawScope.</summary>
        internal static void DrawGround(BasicEffect fx, GraphicsDevice gd, BlendState modulateAdd)
        {
            if (!Enabled || s_preset == null) return;
            LoadContent(gd);
            Advance();
            float strength = Strength;

            // Las nubes van en sentido contrario a la luz principal, con un viento propio muy lento.
            double wind = PcTime.Seconds * WorldLight.Speed;
            float u0 = (float)((wind * 0.0085) % 1.0) + s_focus[0].Center.X * 0.00035f, v0 = (float)((wind * 0.0031) % 1.0) - s_focus[0].Center.Y * 0.00035f;
            Vector3 shadeColor = s_preset.ShadeColor;
            for (int n = 0; n < s_shade.Length; n++)
            {
                ref VertexPositionColorTexture v = ref s_shade[n];
                float a = Math.Min(0.62f, WorldLight.CloudOpacity + s_fixedShade[n]) * strength * (1f - 0.9f * PoolAt(new Vector2(v.Position.X, v.Position.Y)));
                v.Color = new Color(shadeColor.X * a, shadeColor.Y * a, shadeColor.Z * a, a);
                v.TextureCoordinate = new Vector2(v.Position.X / CloudTile + u0, v.Position.Y / CloudTile + v0);
            }
            gd.BlendState = BlendState.AlphaBlend;
            gd.SamplerStates[0] = SamplerState.LinearWrap;
            Draw(fx, gd, s_cloud, s_shade, s_shadeIdx);
            gd.SamplerStates[0] = SamplerState.LinearClamp;

            float ground = WorldLight.GroundLightOpacity * s_preset.Ground * strength;
            gd.BlendState = modulateAdd; // el suelo, iluminado: conserva su color y su dibujo
            BuildPools(ground * 1.0f);
            Draw(fx, gd, s_pool, s_poolVerts, s_poolIdx); // dos veces: (1 + luz)^2, el centro llega a triplicar el suelo en penumbra
            Draw(fx, gd, s_pool, s_poolVerts, s_poolIdx);
            gd.BlendState = ScreenBlend; // un velo de color, para que tambien se note donde el suelo es casi negro
            BuildPools(ground * 0.30f);
            Draw(fx, gd, s_pool, s_poolVerts, s_poolIdx);
            s_drawn = true;
        }

        private static void BuildPools(float k)
        {
            for (int i = 0; i < FocusCount; i++)
            {
                ref Focus l = ref s_focus[i];
                Color c = Light(l.Power * s_yield[i] * k);
                Vector2 a = l.Up * l.Length, b = l.Side * l.Width;
                float flip = i == 0 ? 0f : 1f; // la segunda usa la forma en espejo
                SetVertex(ref s_poolVerts[i * 4], l.Center - b + a, c, flip, 0f);
                SetVertex(ref s_poolVerts[i * 4 + 1], l.Center + b + a, c, 1f - flip, 0f);
                SetVertex(ref s_poolVerts[i * 4 + 2], l.Center - b - a, c, flip, 1f);
                SetVertex(ref s_poolVerts[i * 4 + 3], l.Center + b - a, c, 1f - flip, 1f);
            }
        }

        private static void SetVertex(ref VertexPositionColorTexture v, Vector2 p, Color c, float tu, float tv)
        {
            v.Position = new Vector3(p, 0f);
            v.Color = c;
            v.TextureCoordinate = new Vector2(tu, tv);
        }

        /// <summary>El haz se estrecha hacia el cielo.</summary>
        private static float BeamHalfWidth(in Focus l, float along) => l.Width * (0.92f - 0.42f * Math.Min(1f, Math.Max(0f, along) / 900f));

        /// <summary>Haces: encima de torres y enemigos, debajo de particulas y HUD (BattleBeamLayer).</summary>
        internal static void DrawBeams(BasicEffect fx, GraphicsDevice gd)
        {
            if (!Enabled || s_preset == null) return;
            LoadContent(gd);
            float opacity = WorldLight.BeamOpacity * s_preset.Beam * Strength;
            double t = PcTime.Seconds * WorldLight.PulseSpeed;
            int n = 0;
            for (int i = 0; i < FocusCount; i++)
            {
                ref Focus l = ref s_focus[i];
                float foot = -0.5f * l.Length, cap = 0.75f * l.Length;
                float top = Math.Max(cap + 60f, (BeamTop - l.Center.Y) / Math.Max(0.3f, l.Up.Y));
                for (int j = 0; j <= BeamY; j++)
                {
                    bool inCap = j <= BeamCapRows;
                    float s = inCap ? j / (float)BeamCapRows : (j - BeamCapRows) / (float)(BeamY - BeamCapRows);
                    float along = inCap ? MathHelper.Lerp(foot, cap, s) : MathHelper.Lerp(cap, top, s);
                    float tv = inCap ? CapV * s : MathHelper.Lerp(CapV, 1f, s);
                    float fade = inCap ? 1f : 1f - 0.45f * s, half = BeamHalfWidth(l, along);
                    for (int c = 0; c <= BeamX; c++)
                    {
                        float x = c / (float)BeamX;
                        // Cada veta late a su ritmo: el haz parece aire con polvo, no un cristal.
                        float shimmer = 0.86f + 0.14f * (float)Math.Sin(t * (0.41 + 0.13 * c) + c * 2.3 + i * 1.7);
                        SetVertex(ref s_beamVerts[n++], l.Center + l.Up * along + l.Side * ((x * 2f - 1f) * half), Light(opacity * l.Power * fade * shimmer), x, tv);
                    }
                }
            }
            gd.BlendState = ScreenBlend;
            Draw(fx, gd, s_beam, s_beamVerts, s_beamIdx);
        }

        // ------------------------------------------------------------------ motas

        /// <summary>Motas que debe haber ahora, segun el mundo y el medidor de particulas.</summary>
        internal static int TargetMotes => !Enabled || s_preset == null || !DynamicLighting.Enabled ? 0
            : Math.Clamp((int)(Math.Min(s_preset.Motes, MaxMotes) * DisplayManager.Settings.ParticleScale * Strength), 0, MaxMotes);

        /// <summary>Punto al azar dentro del foco mas encendido (haz o mancha) y velocidad en la direccion de la luz.</summary>
        internal static void PlaceMote(Random rng, out Vector2 pos, out Vector2 vel)
        {
            float total = s_focus[0].Power + s_focus[1].Power;
            ref Focus l = ref s_focus[rng.NextDouble() * total < s_focus[0].Power ? 0 : 1];
            float along = ((float)rng.NextDouble() * 2.6f - 0.6f) * l.Length;
            float across = ((float)rng.NextDouble() * 1.5f - 0.75f) * BeamHalfWidth(l, along);
            pos = l.Center + l.Up * along + l.Side * across;
            vel = l.Up * (-s_preset.MoteSpeed * (0.7f + 0.6f * (float)rng.NextDouble()));
        }
    }
}
