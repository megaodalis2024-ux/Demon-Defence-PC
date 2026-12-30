// Cielo de cada mundo: luz de sol o de luna que cubre TODO el mapa, partida por nubes que pasan.
//
//  - LUZ COMPLETA: el tono del suelo (Ground) ya es el del mundo a plena luz; no hay focos, conos ni manchas.
//  - NUBES: dos capas de ruido organico que encaja consigo mismo por los cuatro lados, cada una con su tamano, su giro y
//    su viento. Donde hay nube oscurecen suelo Y unidades; en los claros dejan pasar un poco mas de luz del color del
//    cielo. En el fondo marino la segunda capa son causticas; en el espacio, velos de nebulosa muy tenues.
//  - ORDEN: se dibujan encima de torres, enemigos y rompibles, y debajo de la luz de proyectiles y explosiones, de las
//    particulas y del HUD (BattleCloudLayer). Cerca de una explosion la nube se aclara: su luz manda.
//  - SOMBRAS: SkyShadow() da la direccion de la luz del cielo, con una deriva muy lenta, y CloudAt() cuanta nube hay
//    encima de un punto. Lee una copia pequena de las mismas nubes en memoria: O(1), sin tocar la grafica.
//
// Cada capa es una sola pasada: destino x (1 + luz x claro - sombra x nube). Las texturas se crean una vez en LoadContent
// y no hay asignaciones por fotograma. Solo dibujo: no lee ni escribe nada de la logica del juego.
//
// PARA AJUSTAR: WorldLight (todos los mundos a la vez) y la tabla Presets (un mundo).
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    /// <summary>Ajustes generales del cielo. 1 = valor de referencia.</summary>
    public static class WorldLight
    {
        /// <summary>Velocidad del viento que mueve las nubes (0 = quietas).</summary>
        public static float Speed = 1f;
        /// <summary>Oscuridad de la sombra de las nubes.</summary>
        public static float CloudOpacity = 1f;
        /// <summary>Luz que entra por los claros.</summary>
        public static float ClearLight = 1f;
    }

    public enum AtmosphereKind { Moonlight, Sunlight }

    /// <summary>Dibujo de la segunda capa de nubes.</summary>
    public enum SkyDetail { Clouds, Caustics, Nebula }

    /// <summary>Cielo de un mundo. Moon() y Sun() dan los valores base; en la tabla se cambia lo que haga falta.</summary>
    public sealed class WorldAtmospherePreset
    {
        public string World;
        public AtmosphereKind Kind;
        public SkyDetail Detail;
        /// <summary>Tono del suelo en todo el mapa, a plena luz de este cielo.</summary>
        public Vector3 Ground;
        /// <summary>Color de la luz que entra por los claros de cada capa.</summary>
        public Vector3 LightColor, DetailColor;
        /// <summary>Luz de los claros y oscuridad bajo las nubes: capa principal y capa de detalle.</summary>
        public float Clear, Shade, DetailClear, DetailShade;
        /// <summary>Direccion en la que caen las sombras, en grados (0 = derecha, -90 = hacia la camara).</summary>
        public float ShadowAngle;
        /// <summary>Viento, en unidades del tablero por segundo.</summary>
        public Vector2 Wind;
        public Color MoteColor;
        public int Motes;
        public float MoteSpeed;

        public static WorldAtmospherePreset Moon(string world, float r, float g, float b) => new WorldAtmospherePreset
        {
            World = world, Kind = AtmosphereKind.Moonlight, Ground = new Vector3(r, g, b),
            LightColor = new Vector3(0.72f, 0.88f, 1f), DetailColor = new Vector3(0.72f, 0.88f, 1f),
            Clear = 0.30f, Shade = 0.44f, DetailClear = 0.10f, DetailShade = 0.18f,
            ShadowAngle = -31f, Wind = new Vector2(17f, 5f),
            MoteColor = new Color(190, 220, 255), Motes = 12, MoteSpeed = 7f
        };

        public static WorldAtmospherePreset Sun(string world, float r, float g, float b) => new WorldAtmospherePreset
        {
            World = world, Kind = AtmosphereKind.Sunlight, Ground = new Vector3(r, g, b),
            LightColor = new Vector3(1f, 0.84f, 0.56f), DetailColor = new Vector3(1f, 0.84f, 0.56f),
            Clear = 0.24f, Shade = 0.44f, DetailClear = 0.08f, DetailShade = 0.18f,
            ShadowAngle = -36f, Wind = new Vector2(20f, 6f),
            MoteColor = new Color(255, 214, 140), Motes = 14, MoteSpeed = 10f
        };
    }

    public static class WorldAtmosphere
    {
        /// <summary>Un cielo por mundo, en el orden del juego (0..9).</summary>
        public static readonly WorldAtmospherePreset[] Presets = BuildPresets();

        private static WorldAtmospherePreset[] BuildPresets()
        {
            var p = new[]
            {
                WorldAtmospherePreset.Moon("Cementerio embrujado", 0.57f, 0.66f, 0.92f),
                WorldAtmospherePreset.Moon("Mundo helado", 0.62f, 0.71f, 0.88f),
                WorldAtmospherePreset.Moon("Espacio", 0.54f, 0.54f, 0.80f),
                WorldAtmospherePreset.Sun("Inframundo de lava", 0.90f, 0.71f, 0.61f),
                WorldAtmospherePreset.Moon("Costa pirata", 0.59f, 0.70f, 0.93f),
                WorldAtmospherePreset.Sun("Antigua China", 0.90f, 0.81f, 0.71f),
                WorldAtmospherePreset.Sun("Selva prehistorica", 0.88f, 0.91f, 0.74f),
                WorldAtmospherePreset.Moon("Fondo marino", 0.60f, 0.80f, 0.97f),
                WorldAtmospherePreset.Sun("Desierto de Egipto", 0.88f, 0.79f, 0.65f),
                WorldAtmospherePreset.Sun("Ruinas mayas", 0.89f, 0.83f, 0.70f),
            };
            // Hielo: el suelo ya es casi blanco; menos luz en los claros para no quemarlo.
            p[1].Clear = 0.15f; p[1].LightColor = p[1].DetailColor = new Vector3(0.82f, 0.92f, 1f);
            // Espacio: velos de nebulosa lentos y tenues, violeta y turquesa.
            p[2].Detail = SkyDetail.Nebula; p[2].LightColor = new Vector3(0.86f, 0.70f, 1f); p[2].DetailColor = new Vector3(0.50f, 0.88f, 1f);
            p[2].Clear = 0.20f; p[2].Shade = 0.24f; p[2].DetailClear = 0.13f; p[2].DetailShade = 0.10f; p[2].Wind = new Vector2(9f, -4f);
            p[2].MoteColor = new Color(215, 215, 255);
            // Inframundo: el sol llega rojizo a traves de la ceniza, con nubes mas densas.
            p[3].LightColor = p[3].DetailColor = new Vector3(1f, 0.66f, 0.42f); p[3].Shade = 0.48f; p[3].MoteColor = new Color(255, 160, 90);
            // Fondo marino: ondas amplias de claridad y, encima, la red de causticas de la superficie.
            p[7].Detail = SkyDetail.Caustics; p[7].LightColor = new Vector3(0.55f, 0.90f, 1f); p[7].DetailColor = new Vector3(0.62f, 1f, 0.96f);
            p[7].Clear = 0.16f; p[7].Shade = 0.24f; p[7].DetailClear = 0.42f; p[7].DetailShade = 0.05f; p[7].ShadowAngle = -48f;
            p[7].Wind = new Vector2(11f, 7f); p[7].MoteColor = new Color(170, 235, 255); p[7].MoteSpeed = 5f;
            // Egipto: arena clara y dorada; los claros justos para que el fuego siga destacando.
            p[8].Clear = 0.17f; p[8].Shade = 0.45f;
            return p;
        }

        /// <summary>Tope de motas. En Android la mitad.</summary>
#if ANDROID
        internal const int MaxMotes = 8;
#else
        internal const int MaxMotes = 16;
#endif

        private static WorldAtmospherePreset s_preset;
        private static double s_time, s_lastClock;
        private static bool s_drawn;

        /// <summary>True si este frame ya se dibujo el cielo (incluye la caida de luz de los bordes, que PostProcess no repite).</summary>
        internal static bool TakeDrawn() { bool d = s_drawn; s_drawn = false; return d; }

        /// <summary>Interruptor general (comparaciones y pruebas).</summary>
        public static bool Enabled = true;

        public static WorldAtmospherePreset Current => s_preset;

        private static bool Active => Enabled && s_preset != null && DynamicLighting.Enabled;

        /// <summary>1 con la iluminacion al 60 % o mas. Con el medidor bajo se queda en algo mas de la mitad.</summary>
        private static float Strength => 0.55f + 0.45f * Math.Min(1f, DisplayManager.Settings.LightingScale / 0.6f);

        /// <summary>Al entrar en un mundo: elige su cielo y pone el tono del suelo y de los sprites.</summary>
        internal static void Configure(int themeId, ref Vector3 ground, ref Vector3 sprites)
        {
            s_preset = Presets[Math.Clamp(themeId, 0, Presets.Length - 1)];
            // Cada partida empieza con otras nubes.
            s_time = (long)(PcTime.Seconds * 1000.0) % 9000;
            s_lastClock = PcTime.Seconds;
            MoveSky();
            if (!Enabled) return;
            ground = s_preset.Ground;
            sprites = Vector3.Lerp(sprites, Vector3.One, s_preset.Kind == AtmosphereKind.Sunlight ? 0.45f : 0.15f);
        }

        // ------------------------------------------------------------------ cielo en movimiento

        /// <summary>Colocacion de una capa sobre el tablero: uv = giro x punto / tamano + desplazamiento.</summary>
        private struct Layer
        {
            public float Cos, Sin, Tile; // giro propio (las repeticiones nunca se alinean) y tamano
            public float U, V;

            public Layer(float degrees, float tile)
            {
                Cos = (float)Math.Cos(MathHelper.ToRadians(degrees)); Sin = (float)Math.Sin(MathHelper.ToRadians(degrees));
                Tile = tile; U = V = 0f;
            }

            /// <summary>Lleva la capa a donde la ha empujado el viento. En double y sin la parte entera: no pierde precision.</summary>
            public void Move(double x, double y)
            {
                double u = -(Cos * x + Sin * y) / Tile, v = -(Cos * y - Sin * x) / Tile;
                U = (float)(u - Math.Floor(u)); V = (float)(v - Math.Floor(v));
            }

            public Vector2 Uv(float x, float y) => new Vector2((Cos * x + Sin * y) / Tile + U, (Cos * y - Sin * x) / Tile + V);
        }

        private static Layer s_main = new Layer(-14f, 1500f), s_detail = new Layer(37f, 860f);
        private static Vector2 s_shadowDir = new Vector2(0.84f, -0.54f);

        /// <summary>Una vez por fotograma, antes de dibujar ninguna sombra.</summary>
        internal static void Advance()
        {
            double now = PcTime.Seconds;
            s_time += Math.Clamp(now - s_lastClock, 0.0, 0.1) * WorldLight.Speed; // un tiron no hace saltar el cielo
            s_lastClock = now;
            if (s_preset != null) MoveSky();
        }

        private static void MoveSky()
        {
            Vector2 w = s_preset.Wind;
            s_main.Move(s_time * w.X, s_time * w.Y);
            // La capa alta corre mas y algo cruzada: los claros cambian de forma en vez de solo desplazarse.
            s_detail.Move(s_time * (w.X * 1.7 - w.Y * 0.6), s_time * (w.Y * 1.7 + w.X * 0.35));
            // Deriva muy lenta de la luz del cielo.
            float a = MathHelper.ToRadians(s_preset.ShadowAngle + 8f * (float)Math.Sin(s_time * 0.119) + 4f * (float)Math.Sin(s_time * 0.203 + 1.3));
            s_shadowDir = new Vector2((float)Math.Cos(a), (float)Math.Sin(a));
        }

        /// <summary>Direccion (unitaria) en la que caen las sombras de la luz del cielo.</summary>
        internal static Vector2 SkyShadow => s_shadowDir;

        /// <summary>Nube (0 = claro, 1 = cubierto) encima de un punto del tablero. O(1): lee la copia en memoria.</summary>
        internal static float CloudAt(float x, float y)
        {
            if (!Active || s_mainMap == null) return 0.35f; // sin cielo dibujado, un valor medio igual en todo el mapa
            float c = Sample(s_mainMap, s_main.Uv(x, y));
            if (s_preset.Detail == SkyDetail.Clouds) c = 0.76f * c + 0.24f * Sample(s_detailMap, s_detail.Uv(x, y));
            return c;
        }

        private static float Sample(float[] map, Vector2 uv)
        {
            if (!(Math.Abs(uv.X) < 1e4f && Math.Abs(uv.Y) < 1e4f)) return 0f; // posicion no valida
            float x = uv.X * MapSize - 0.5f, y = uv.Y * MapSize - 0.5f;
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            x -= ix; y -= iy;
            const int m = MapSize - 1; // potencia de dos: la mascara hace que encaje por los bordes
            float a = map[(iy & m) * MapSize + (ix & m)], b = map[(iy & m) * MapSize + (ix + 1 & m)];
            float c = map[(iy + 1 & m) * MapSize + (ix & m)], d = map[(iy + 1 & m) * MapSize + (ix + 1 & m)];
            return MathHelper.Lerp(MathHelper.Lerp(a, b, x), MathHelper.Lerp(c, d, x), y);
        }

        /// <summary>Luz del cielo (0..1) que llega a un punto (motas y polvo del ambiente).</summary>
        internal static float LightAt(Vector2 p) => Active ? 1f - CloudAt(p.X, p.Y) : 0f;

        // ------------------------------------------------------------------ texturas (se crean una vez)

        private const int TexSize = 256, MapSize = 64;
        private static Texture2D s_clouds, s_wisps, s_caustics;
        private static float[] s_mainMap, s_detailMap;

        /// <summary>Crea las texturas (Game1.LoadContent). Si se pierde el contexto grafico se rehacen al dibujar.</summary>
        internal static void LoadContent(GraphicsDevice gd)
        {
            if (Alive(s_clouds) && Alive(s_wisps) && Alive(s_caustics)) return;
            ReleaseGpu();
            var px = new Color[TexSize * TexSize];
            var v = new float[TexSize * TexSize];

            FillClouds(v, 5, 11, 0.075f, 0.42f, 0.63f);
            s_clouds = Upload(gd, v, px);
            s_mainMap = Shrink(v);
            FillClouds(v, 4, 47, 0.10f, 0.42f, 0.66f);
            s_wisps = Upload(gd, v, px);
            s_detailMap = Shrink(v);
            FillCaustics(v);
            s_caustics = Upload(gd, v, px);
        }

        private static bool Alive(Texture2D t) => t != null && !t.IsDisposed;

        /// <summary>Nubes: ruido de cinco octavas deformado por otro ruido (bordes deshilachados, nunca ovalos).</summary>
        private static void FillClouds(float[] v, int cells, int seed, float warp, float from, float to)
        {
            for (int y = 0; y < TexSize; y++)
                for (int x = 0; x < TexSize; x++)
                {
                    float u = x / (float)TexSize, w = y / (float)TexSize;
                    float du = 0.65f * Noise(u, w, 4, seed + 1) + 0.35f * Noise(u, w, 9, seed + 2) - 0.5f;
                    float dv = 0.65f * Noise(u, w, 4, seed + 3) + 0.35f * Noise(u, w, 9, seed + 4) - 0.5f;
                    float a = u + du * warp * 2f, b = w + dv * warp * 2f;
                    float n = 0.50f * Noise(a, b, cells, seed) + 0.26f * Noise(a, b, cells * 2, seed + 5) + 0.13f * Noise(a, b, cells * 4, seed + 6)
                            + 0.07f * Noise(a, b, cells * 8, seed + 7) + 0.04f * Noise(a, b, cells * 16, seed + 8);
                    v[y * TexSize + x] = Smooth(from, to, n);
                }
        }

        /// <summary>Causticas: red de lineas de luz entre celdas de agua. 0 = linea brillante.</summary>
        private static void FillCaustics(float[] v)
        {
            for (int y = 0; y < TexSize; y++)
                for (int x = 0; x < TexSize; x++)
                {
                    float u = x / (float)TexSize, w = y / (float)TexSize;
                    float a = u + 0.05f * (Noise(u, w, 6, 71) - 0.5f), b = w + 0.05f * (Noise(u, w, 6, 73) - 0.5f);
                    float r1 = 1f - Math.Abs(2f * Noise(a, b, 9, 79) - 1f), r2 = 1f - Math.Abs(2f * Noise(a, b, 13, 83) - 1f);
                    float line = 0.7f * (float)Math.Pow(r1, 7.0) + 0.5f * (float)Math.Pow(r2, 8.0);
                    v[y * TexSize + x] = 1f - MathHelper.Clamp(line, 0f, 1f);
                }
        }

        /// <summary>RGB = claro (luz que pasa), alfa = nube (sombra).</summary>
        private static Texture2D Upload(GraphicsDevice gd, float[] v, Color[] px)
        {
            for (int i = 0; i < v.Length; i++)
            {
                byte cloud = (byte)(MathHelper.Clamp(v[i], 0f, 1f) * 255f + 0.5f), clear = (byte)(255 - cloud);
                px[i] = new Color(clear, clear, clear, cloud);
            }
            var t = new Texture2D(gd, TexSize, TexSize, false, SurfaceFormat.Color);
            t.SetData(px);
            return t;
        }

        /// <summary>Copia reducida de una capa para consultarla desde la CPU.</summary>
        private static float[] Shrink(float[] v)
        {
            const int k = TexSize / MapSize;
            var map = new float[MapSize * MapSize];
            for (int y = 0; y < TexSize; y++)
                for (int x = 0; x < TexSize; x++)
                    map[y / k * MapSize + x / k] += v[y * TexSize + x] / (k * k);
            return map;
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                h = (h ^ (h >> 16)) * 2246822519u;
                return ((h ^ (h >> 13)) & 0xFFFFFF) / 16777215f;
            }
        }

        /// <summary>Ruido de valores suavizado con periodo entero: encaja por los bordes.</summary>
        private static float Noise(float u, float v, int cells, int seed)
        {
            float x = (u - (float)Math.Floor(u)) * cells, y = (v - (float)Math.Floor(v)) * cells;
            int x0 = (int)x, y0 = (int)y;
            float fx = Smooth(0f, 1f, x - x0), fy = Smooth(0f, 1f, y - y0);
            x0 %= cells; y0 %= cells;
            int x1 = (x0 + 1) % cells, y1 = (y0 + 1) % cells;
            return MathHelper.Lerp(MathHelper.Lerp(Hash(x0, y0, seed), Hash(x1, y0, seed), fx),
                                   MathHelper.Lerp(Hash(x0, y1, seed), Hash(x1, y1, seed), fx), fy);
        }

        /// <summary>Suelta las texturas (fin del juego o contexto grafico perdido); se crean de nuevo si hace falta.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_clouds);
            GpuResources.Drop(ref s_wisps);
            GpuResources.Drop(ref s_caustics);
        }

        private static float Smooth(float a, float b, float x)
        {
            float t = MathHelper.Clamp((x - a) / (b - a), 0f, 1f);
            return t * t * (3f - 2f * t);
        }

        // ------------------------------------------------------------------ dibujo

        /// <summary>destino x (1 + color - alfa): aclara y oscurece en la misma pasada, siempre con el color de lo que hay debajo.</summary>
        private static readonly BlendState SkyBlend = new BlendState
        {
            ColorSourceBlend = Blend.DestinationColor, ColorDestinationBlend = Blend.InverseSourceAlpha,
            AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One
        };

        // Rejilla sobre el tablero; el borde exterior cubre el margen de la camara 2.5D.
        private const int CellsX = 32, CellsY = 20;
        private const float X0 = -320f, X1 = 1120f, Y0 = -165f, Y1 = 645f;
        private const float QuadX0 = -800f, QuadX1 = 1600f, QuadY0 = -500f, QuadY1 = 1100f;
        private static readonly VertexPositionColorTexture[] s_grid = new VertexPositionColorTexture[(CellsX + 1) * (CellsY + 1)];
        /// <summary>Caida de luz fuera del tablero (0 en el centro).</summary>
        private static readonly float[] s_edge = BuildGrid();
        private static readonly short[] s_gridIdx = GridIndices();

        private static float[] BuildGrid()
        {
            var edge = new float[s_grid.Length];
            for (int j = 0; j <= CellsY; j++)
                for (int i = 0; i <= CellsX; i++)
                {
                    float x = i == 0 ? QuadX0 : i == CellsX ? QuadX1 : X0 + (X1 - X0) * (i - 1) / (CellsX - 2);
                    float y = j == 0 ? QuadY0 : j == CellsY ? QuadY1 : Y0 + (Y1 - Y0) * (j - 1) / (CellsY - 2);
                    int n = j * (CellsX + 1) + i;
                    s_grid[n].Position = new Vector3(x, y, 0f);
                    float ex = Math.Abs(x - 400f) / 400f, ey = Math.Abs(y - 240f) / 240f;
                    edge[n] = Smooth(0.95f, 1.6f, (float)Math.Sqrt(ex * ex + ey * ey));
                }
            return edge;
        }

        private static short[] GridIndices()
        {
            var idx = new short[CellsX * CellsY * 6];
            int n = 0;
            for (int j = 0; j < CellsY; j++)
                for (int i = 0; i < CellsX; i++)
                {
                    int a = j * (CellsX + 1) + i, b = a + CellsX + 1;
                    idx[n++] = (short)a; idx[n++] = (short)(a + 1); idx[n++] = (short)b;
                    idx[n++] = (short)(a + 1); idx[n++] = (short)(b + 1); idx[n++] = (short)b;
                }
            return idx;
        }

        /// <summary>Las dos capas de nubes sobre suelo y unidades (BattleCloudLayer, dentro de su DrawScope).</summary>
        internal static void DrawClouds(BasicEffect fx, GraphicsDevice gd)
        {
            if (!Active) return;
            LoadContent(gd);
            gd.BlendState = SkyBlend;
            gd.SamplerStates[0] = SamplerState.LinearWrap;
            WorldAtmospherePreset p = s_preset;
            DrawLayer(fx, gd, s_clouds, s_main, p.LightColor * p.Clear, p.Shade);
            DrawLayer(fx, gd, p.Detail == SkyDetail.Caustics ? s_caustics : s_wisps, s_detail, p.DetailColor * p.DetailClear, p.DetailShade);
            s_drawn = true;
        }

        private static void DrawLayer(BasicEffect fx, GraphicsDevice gd, Texture2D tex, in Layer layer, Vector3 clear, float shade)
        {
            clear *= WorldLight.ClearLight * Strength;
            shade *= WorldLight.CloudOpacity * Strength;
            for (int n = 0; n < s_grid.Length; n++)
            {
                ref VertexPositionColorTexture v = ref s_grid[n];
                Vector3 q = v.Position;
                float e = s_edge[n], light = 1f - 0.85f * e;
                // Junto a una explosion la nube apenas se nota: alli manda la otra luz.
                float s = (shade + 0.16f * e) * (1f - 0.7f * WorldShadows.LightNear(new Vector2(q.X, q.Y)));
                v.Color = new Color(clear.X * light, clear.Y * light, clear.Z * light, Math.Min(0.7f, s));
                v.TextureCoordinate = layer.Uv(q.X, q.Y);
            }
            fx.Texture = tex;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_grid, 0, s_grid.Length, s_gridIdx, 0, s_gridIdx.Length / 3);
            }
        }

        // ------------------------------------------------------------------ motas

        /// <summary>Motas que debe haber ahora, segun el mundo y el medidor de particulas.</summary>
        internal static int TargetMotes => !Active ? 0
            : Math.Clamp((int)(Math.Min(s_preset.Motes, MaxMotes) * DisplayManager.Settings.ParticleScale * Strength), 0, MaxMotes);

        /// <summary>Punto al azar en un claro del mapa y velocidad en la direccion de la luz.</summary>
        internal static void PlaceMote(Random rng, out Vector2 pos, out Vector2 vel)
        {
            pos = default;
            float best = 2f;
            for (int i = 0; i < 3; i++)
            {
                var p = new Vector2((float)rng.NextDouble() * 860f - 30f, (float)rng.NextDouble() * 500f - 10f);
                float c = CloudAt(p.X, p.Y);
                if (c < best) { best = c; pos = p; }
            }
            vel = s_shadowDir * (s_preset.MoteSpeed * (0.7f + 0.6f * (float)rng.NextDouble()));
        }
    }
}
