// Entorno tematico alrededor del tablero en 2.5D (opcion "Entorno 2.5D en bordes").
//
// Lienzo unificado: con la camara inclinada TODO el mundo (fondo del nivel, camino, torres, enemigos y este
// escenario) se dibuja con las mismas matrices View/Projection sobre el mismo plano Z = 0; con el overscan de
// DisplayManager ese plano llena la ventana entera. Aqui solo se extiende lo que hay en ese plano:
//
//  1. Suelo continuo (X -620..1420, Y -320..820): el MISMO rectangulo del fondo del nivel, reflejado en espejo en
//     cada borde (el texel x=0 se une con x=0, el x=799 con x=799...) y con el MISMO brillo que el tablero
//     (blanco, sin oscurecer): no hay salto de brillo ni linea diagonal. Recorte por UV con 1 texel de margen,
//     nunca muestrea sprites vecinos del atlas. Si existe ContentHD/Borders/theme_{id}.png se usa de panorama.
//  2. Vineta suave: degradado de 0 % (15 px dentro del tablero) hasta 45 % en el extremo exterior. Sin negro
//     solido ni bandas rectas.
//  3. Composicion densa con los sprites reales del tema (semilla fija tema + nivel):
//       - fondo: siluetas grandes (anclas) al 52-68 % de brillo;
//       - enmarcado: anclas grandes al 78-94 % con sombra 2.5D;
//       - detalles al 74-95 % con sombra; franja superior al 58-80 %.
//     Los props se dibujan DESPUES del fondo del tablero (nada queda cortado por su borde) y nunca encima de
//     casillas jugables. Reciben la misma luz dinamica (Lightmap) que el tablero.
//  4. Niebla viva: 24 manchas de bruma que se desplazan por los margenes y entran como mucho ~70 px.
//     Motas del tema (luciernagas, nieve, polvo...) del pool de VfxParticleSystem en las mismas franjas.
// Todo sin asignar memoria por frame y antes del selector y del HUD. No intercepta clics.
using System;
using System.Collections.Generic;
using System.IO;
using cocos2d;
using DemonDefence;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class ThemeSceneryBorder
    {
        public const float ExtLeft = -620f, ExtRight = 1420f, ExtBottom = -320f, ExtTop = 820f;
        private const float W = 800f, H = 480f;

        public static BorderSceneryMode Mode => DisplayManager.Settings.BorderScenery;

        /// <summary>Preset de un mundo: props de su atlas (anclas grandes y detalles), niebla y motas.</summary>
        public sealed class ThemePreset
        {
            public string Name;
            public int[] Anchors, Details;   // indices objectN.png
            public string[] PropNames;       // nombre de cada objectN (para el informe)
            public Color Fog;
            public VfxParticleSystem.AmbientKind Ambient;
            public Color AmbA, AmbB;
        }

        // Los 10 mundos del juego, identificados por su atlas res_theme_N_object (object0..object9).
        public static readonly ThemePreset[] Presets =
        {
            new ThemePreset { Name = "Cementerio embrujado",
                PropNames = new[] { "ataud", "arbol seco", "lapida", "cruz", "roca musgosa", "tocon oscuro", "calabaza", "piedras", "calavera", "roca" },
                Anchors = new[] { 1, 3, 5, 1, 7 }, Details = new[] { 0, 2, 4, 6, 8, 9 },
                Fog = new Color(110, 170, 165), Ambient = VfxParticleSystem.AmbientKind.Fireflies, AmbA = new Color(210, 255, 200), AmbB = new Color(80, 230, 170) },
            new ThemePreset { Name = "Mundo helado",
                PropNames = new[] { "abeto nevado", "cofre nevado", "trineo", "bloque de hielo", "esquis", "muneco de nieve", "pico", "bola de nieve", "cubo de hielo", "pinguino" },
                Anchors = new[] { 0, 3, 8, 0, 5 }, Details = new[] { 1, 2, 4, 6, 7, 9 },
                Fog = new Color(215, 232, 250), Ambient = VfxParticleSystem.AmbientKind.Snow, AmbA = new Color(240, 248, 255), AmbB = new Color(210, 230, 255) },
            new ThemePreset { Name = "Espacio",
                PropNames = new[] { "planeta anillado", "ovni", "cohete", "asteroide grande", "asteroides", "astronauta", "planeta azul", "galaxia", "agujero negro", "meteorito" },
                Anchors = new[] { 0, 3, 6, 7, 2 }, Details = new[] { 1, 4, 5, 9, 3 },
                Fog = new Color(120, 105, 210), Ambient = VfxParticleSystem.AmbientKind.Stars, AmbA = new Color(255, 255, 255), AmbB = new Color(150, 210, 255) },
            new ThemePreset { Name = "Inframundo de lava",
                PropNames = new[] { "calavera", "cadenas", "craneo de carnero", "volcan", "rocas de lava", "columna rota", "calavera de piedra", "lava solida", "magma", "calavera con cuerno" },
                Anchors = new[] { 3, 5, 4, 2 }, Details = new[] { 0, 1, 6, 7, 8, 9 },
                Fog = new Color(200, 95, 50), Ambient = VfxParticleSystem.AmbientKind.Embers, AmbA = new Color(255, 200, 120), AmbB = new Color(255, 90, 30) },
            new ThemePreset { Name = "Costa pirata",
                PropNames = new[] { "barco pirata", "cofre del tesoro", "barril", "salvavidas", "catalejo", "ancla", "caja de municion", "reloj de bolsillo", "timon", "sombrero pirata" },
                Anchors = new[] { 0, 8, 5, 2 }, Details = new[] { 1, 3, 4, 6, 7, 9 },
                Fog = new Color(175, 205, 215), Ambient = VfxParticleSystem.AmbientKind.SeaSpray, AmbA = new Color(235, 245, 255), AmbB = new Color(200, 230, 245) },
            new ThemePreset { Name = "Antigua China",
                PropNames = new[] { "caldero ding", "brujula", "leon de piedra", "abanico", "abaco", "jarron", "campana de bronce", "tambor", "mascara de opera", "moneda" },
                Anchors = new[] { 0, 2, 6, 5 }, Details = new[] { 1, 3, 4, 7, 8, 9 },
                Fog = new Color(225, 195, 195), Ambient = VfxParticleSystem.AmbientKind.Petals, AmbA = new Color(255, 175, 200), AmbB = new Color(255, 225, 170) },
            new ThemePreset { Name = "Selva prehistorica",
                PropNames = new[] { "craneo de dinosaurio", "palmeras", "arbusto", "helecho", "insecto fosil", "planta", "trilobite", "amonita", "hoja de ginkgo", "piedra" },
                Anchors = new[] { 1, 2, 3, 5, 0 }, Details = new[] { 4, 6, 7, 8, 9 },
                Fog = new Color(150, 180, 115), Ambient = VfxParticleSystem.AmbientKind.LeavesPollen, AmbA = new Color(120, 170, 60), AmbB = new Color(255, 220, 120) },
            new ThemePreset { Name = "Fondo marino",
                PropNames = new[] { "coral", "estrella de mar", "algas", "caracola", "calamar", "algas altas", "caracol marino", "anemona", "pez", "concha" },
                Anchors = new[] { 0, 5, 2, 7 }, Details = new[] { 1, 3, 4, 6, 8, 9 },
                Fog = new Color(80, 160, 200), Ambient = VfxParticleSystem.AmbientKind.Bubbles, AmbA = new Color(200, 240, 255), AmbB = new Color(150, 220, 255) },
            new ThemePreset { Name = "Desierto de Egipto",
                PropNames = new[] { "piramide", "esfinge", "sarcofago", "gato de bastet", "cetro", "obelisco", "vasija", "mascara dorada", "escarabajo", "tablilla" },
                Anchors = new[] { 0, 1, 5, 2 }, Details = new[] { 3, 4, 6, 7, 8, 9 },
                Fog = new Color(225, 190, 130), Ambient = VfxParticleSystem.AmbientKind.Sand, AmbA = new Color(225, 190, 130), AmbB = new Color(255, 225, 160) },
            new ThemePreset { Name = "Ruinas mayas",
                PropNames = new[] { "piramide escalonada", "idolo", "moai", "mascara de jade", "ruinas", "totem", "idolo de piedra", "calendario", "mascara ritual", "piedra rosa" },
                Anchors = new[] { 0, 2, 5, 4, 8 }, Details = new[] { 1, 3, 6, 7, 9 },
                Fog = new Color(190, 175, 125), Ambient = VfxParticleSystem.AmbientKind.Dust, AmbA = new Color(200, 180, 130), AmbB = new Color(240, 215, 150) },
        };

        public static ThemePreset For(int themeId) => Presets[Math.Clamp(themeId, 0, Presets.Length - 1)];

        // ------------------------------------------------------------------ estado de la batalla actual

        private static ThemePreset s_preset;
        private static CCSprite s_bg;
        private static CCNode s_props;
        private static readonly List<CCSprite> s_shadowProps = new List<CCSprite>(64);
        private static Texture2D s_panorama;
        private static int s_panoramaTheme = -1;
        private static Texture2D s_white;
        private static int s_theme, s_level;
        private static Vector4 s_builtExtent;

        /// <summary>Resumen de lo colocado en este mapa (lo escribe el log y el informe).</summary>
        public static string LastLayout { get; private set; } = "";

        /// <summary>Props del escenario de bordes colocados en este mapa (se muestra en el panel F3).</summary>
        public static int PropCount { get; private set; }

        /// <summary>Props de la composicion completa (antes del culling de camara).</summary>
        public static int PropTotal { get; private set; }

        /// <summary>Lo llama BattleScene despues de crear el fondo del nivel y cargar los atlas del tema.</summary>
        internal static void Build(BattleScene scene, CCSprite bg, int themeId, int levelId)
        {
            s_preset = For(themeId);
            s_bg = bg;
            s_theme = themeId;
            s_level = levelId;
            LoadPanorama(themeId);
            VfxParticleSystem.SetAmbient(s_preset.Ambient, s_preset.AmbA, s_preset.AmbB);

            // Debajo del fondo del tablero: el suelo extendido (el fondo lo tapa en 0..800 x 0..480).
            scene.addChild(new SceneryGroundNode { pcBaked = true }, -10);
            BakeVersion++;
            // Mismo z que el fondo pero anadidos despues: se dibujan encima de el y debajo del camino, de las
            // torres y de la capa de luz (z 2), asi comparten el Lightmap y nada queda recortado por su borde.
            scene.addChild(new SceneryVignetteNode(), BattleScene.zOrderBack);
            s_props = new CCNode();
            scene.addChild(s_props, BattleScene.zOrderBack);
            BuildFog(themeId, levelId);
            Layout();
            scene.addChild(new SceneryFogNode(), BattleScene.zorderTowerSelecter - 5);
        }

        private static void Layout()
        {
            BakeVersion++;
            s_builtExtent = DisplayManager.OverscanLogical;
            s_props.removeAllChildrenWithCleanup(true);
            s_shadowProps.Clear();
            VfxParticleSystem.SetAmbientSpots(MoteSpots());
            PlaceProps(s_theme, s_level);
        }

        // ------------------------------------------------------------------ visibilidad con la camara

        /// <summary>True si el punto del tablero (GL, Y hacia arriba) cae en la pantalla 2.5D (con overscan, la
        /// ventana entera).</summary>
        private static bool OnScreen(Vector2 boardGl, float margin = 0f)
        {
            Vector2 s = Camera25D.BoardToScreen(boardGl);
            Vector4 v = DisplayManager.OverscanLogical;
            return s.X >= v.X - margin && s.X <= v.Z + margin && s.Y >= v.Y - margin && s.Y <= v.W + margin;
        }

        /// <summary>Puntos para las motas: franjas laterales X -250..40 y 760..1050 (solo donde se ven).</summary>
        private static Vector2[] MoteSpots()
        {
            var list = new List<Vector2>();
            for (float y = -10f; y <= 510f; y += 14f)
            {
                for (float x = -250f; x <= 40f; x += 14f) if (OnScreen(new Vector2(x, y), 6f)) list.Add(new Vector2(x, y));
                for (float x = 760f; x <= 1050f; x += 14f) if (OnScreen(new Vector2(x, y), 6f)) list.Add(new Vector2(x, y));
            }
            if (list.Count == 0) list.Add(new Vector2(-20f, 400f));
            return list.ToArray();
        }

        // ------------------------------------------------------------------ composicion de props

        private struct PropSpec
        {
            public int Id;
            public Vector2 Pos;      // GL (Y hacia arriba)
            public float Scale, RotationDeg, Shade;
            public bool Flip, Shadow;
        }

        private static readonly List<PropSpec> s_specs = new List<PropSpec>(64);

        // Las franjas se describen en coordenadas de pantalla del juego original (Y hacia abajo, 0 = arriba) y
        // se pasan a GL (Y hacia arriba) al colocar: yGl = 480 - y.
        private static void PlaceProps(int themeId, int levelId)
        {
            s_specs.Clear();
            var rng = new Random(themeId * 1009 + levelId * 97 + 1337);
            int[] anchors = s_preset.Anchors, details = s_preset.Details.Length > 0 ? s_preset.Details : s_preset.Anchors;

            // 1. Fondo: siluetas grandes que cierran el paisaje exterior (52-68 %).
            SideBand(rng, anchors, true, -255f, -105f, -30f, 500f, 7, 1.25f, 1.65f, 0.52f, 0.68f, false);
            SideBand(rng, anchors, false, 905f, 1055f, -30f, 500f, 7, 1.25f, 1.65f, 0.52f, 0.68f, false);
            // 2. Enmarcado: anclas grandes pegadas a los lados sin tapar casillas (78-94 %, con sombra).
            SideBand(rng, anchors, true, -135f, -22f, 20f, 470f, 6, 1.05f, 1.40f, 0.78f, 0.94f, true);
            SideBand(rng, anchors, false, 822f, 935f, 20f, 470f, 6, 1.05f, 1.40f, 0.78f, 0.94f, true);
            // 3. Detalles del tema entre las anclas (74-95 %, con sombra).
            SideBand(rng, details, true, -220f, -14f, 10f, 485f, 11, 0.75f, 1.10f, 0.74f, 0.95f, true);
            SideBand(rng, details, false, 814f, 1020f, 10f, 485f, 11, 0.75f, 1.10f, 0.74f, 0.95f, true);
            // 4. Franja superior exterior (Y -55..-10, por encima del borde lejano) que cierra la parte alta.
            for (int i = 0; i < 8; i++)
            {
                int[] src = i % 2 == 0 ? anchors : details;
                int id = src[rng.Next(src.Length)];
                float x = -180f + 1160f / 8f * i + (float)(rng.NextDouble() * 80.0 - 40.0);
                float y = -55f + (float)(rng.NextDouble() * 45.0);
                float shade = 0.58f + (float)rng.NextDouble() * 0.22f;
                // Capa trasera mas oscura: sin sombra 2.5D (apenas se veria y cuesta una pasada mas).
                Add(rng, id, x, y, 0.85f + (float)rng.NextDouble() * 0.35f, shade, false, top: true);
            }

            // Orden por profundidad: lo mas lejano (Y GL mas alta) primero.
            s_specs.Sort((a, b) => b.Pos.Y.CompareTo(a.Pos.Y));
            int anchorsN = 0, detailsN = 0, culled = 0;
            var names = new List<string>(64);
            foreach (PropSpec p in s_specs)
            {
                CCSpriteFrame frame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("object" + p.Id + ".png");
                // Culling: la composicion es siempre la misma (misma semilla), pero solo se crean los props cuya caja
                // proyectada por la camara 2.5D toca la pantalla. Se rehace si cambia la proporcion de la ventana.
                if (!BoxOnScreen(p, frame)) { culled++; continue; }
                CCSprite s = CCSprite.spriteWithSpriteFrame(frame);
                s.anchorPoint = new CCPoint(0.5f, 0.12f);  // base del sprite (12 % desde abajo): pie y sombra
                s.position = new CCPoint(p.Pos.X, p.Pos.Y);
                s.scale = p.Scale;
                s.rotation = p.RotationDeg;
                s.IsFlipX = p.Flip;
                // Tinte ambiental frio y sutil, nunca casi negro.
                s.Color = new ccColor3B((byte)(p.Shade * 0.90f * 255f), (byte)(p.Shade * 0.96f * 255f), (byte)(p.Shade * 255f));
                s_props.addChild(s);
                if (p.Shadow) s_shadowProps.Add(s);
                if (Array.IndexOf(anchors, p.Id) >= 0) anchorsN++; else detailsN++;
                names.Add(s_preset.PropNames[p.Id]);
            }
            PropCount = s_specs.Count - culled;
            PropTotal = s_specs.Count;
            Vector4 v = s_builtExtent;
            LastLayout = $"{s_preset.Name}: {PropCount} props visibles de {s_specs.Count} ({culled} descartados fuera de camara; {anchorsN} anclas grandes + {detailsN} detalles, {s_shadowProps.Count} con sombra) " +
                $"area visible X {v.X:F0}..{v.Z:F0} [{string.Join(", ", names)}]";
            Console.Error.WriteLine("[Bordes] " + LastLayout);
        }

        /// <summary>True si la caja del prop (en el plano del tablero, proyectada con la camara 2.5D) toca el area
        /// visible de la ventana. Margen de 4 px por la rotacion de +-3 grados.</summary>
        private static bool BoxOnScreen(PropSpec p, CCSpriteFrame frame)
        {
            if (frame == null) return false;
            float halfW = frame.Rect.size.width * p.Scale * 0.5f, h = frame.Rect.size.height * p.Scale;
            float x0 = p.Pos.X - halfW, x1 = p.Pos.X + halfW, y0 = p.Pos.Y - h * 0.12f, y1 = p.Pos.Y + h * 0.88f;
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                Vector2 s = Camera25D.BoardToScreen(new Vector2((c & 1) == 0 ? x0 : x1, (c & 2) == 0 ? y0 : y1));
                minX = Math.Min(minX, s.X); maxX = Math.Max(maxX, s.X); minY = Math.Min(minY, s.Y); maxY = Math.Max(maxY, s.Y);
            }
            Vector4 v = DisplayManager.OverscanLogical;
            const float m = 4f;
            return maxX >= v.X - m && minX <= v.Z + m && maxY >= v.Y - m && minY <= v.W + m;
        }

        private static void SideBand(Random rng, int[] ids, bool left, float xMin, float xMax, float yMin, float yMax,
            int count, float sMin, float sMax, float tMin, float tMax, bool shadow)
        {
            float stepY = (yMax - yMin) / Math.Max(1, count);
            for (int i = 0; i < count; i++)
            {
                int id = ids[rng.Next(ids.Length)];
                float y = yMin + stepY * (i + 0.15f + (float)rng.NextDouble() * 0.70f);
                float x = xMin + (float)rng.NextDouble() * (xMax - xMin);
                float scale = sMin + (float)rng.NextDouble() * (sMax - sMin);
                float shade = tMin + (float)rng.NextDouble() * (tMax - tMin);
                Add(rng, id, x, y, scale, shade, shadow, top: false);
            }
        }

        private static void Add(Random rng, int id, float x, float yScreen, float scale, float shade, bool shadow, bool top)
        {
            CCSpriteFrame frame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("object" + id + ".png");
            float rot = (float)(rng.NextDouble() * 0.10 - 0.05) * 57.29578f;
            bool flip = rng.Next(2) == 0;
            if (frame == null) return;
            float halfW = frame.Rect.size.width * scale * 0.5f;
            float hgt = frame.Rect.size.height * scale;
            float y = H - yScreen;
            if (!top)
            {
                // Nunca encima de casillas jugables: el sprite (con un 10 % de margen transparente) queda fuera.
                if (x < W / 2f) x = Math.Min(x, -halfW * 0.9f - 2f);
                else x = Math.Max(x, W + halfW * 0.9f + 2f);
            }
            else
            {
                // Franja superior: el pie por encima del borde lejano del tablero.
                y = Math.Max(y, H + 6f + hgt * 0.12f);
            }
            s_specs.Add(new PropSpec { Id = id, Pos = new Vector2(x, y), Scale = scale, RotationDeg = rot, Shade = shade, Flip = flip, Shadow = shadow });
        }

        // ------------------------------------------------------------------ panorama opcional

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_white);
            GpuResources.Drop(ref s_puff);
            s_groundTex = null; // no es suya: es el panorama o la textura del fondo del nivel
            if (s_panoramaTheme < 0) return;
            int theme = s_panoramaTheme;
            s_panoramaTheme = -1;
            LoadPanorama(theme);
        }

        private static void LoadPanorama(int themeId)
        {
            if (s_panoramaTheme == themeId) return;
            s_panorama?.Dispose();
            s_panorama = null;
            s_panoramaTheme = themeId;
            string path = Path.Combine(HdTextures.Root, "Borders", $"theme_{themeId}.png");
            if (!File.Exists(path)) return;
            try
            {
                using FileStream fs = File.OpenRead(path);
                var img = StbImageSharp.ImageResult.FromStream(fs, StbImageSharp.ColorComponents.RedGreenBlueAlpha);
                byte[] d = img.Data;
                for (int i = 0; i < d.Length; i += 4)
                {
                    int a = d[i + 3];
                    d[i] = (byte)(d[i] * a / 255); d[i + 1] = (byte)(d[i + 1] * a / 255); d[i + 2] = (byte)(d[i + 2] * a / 255);
                }
                var tex = new Texture2D(CCApplication.sharedApplication().GraphicsDevice, img.Width, img.Height, false, SurfaceFormat.Color);
                tex.SetData(d);
                s_panorama = tex;
                Console.Error.WriteLine($"[Bordes] panorama {path} ({img.Width}x{img.Height})");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Bordes] no se pudo cargar {path}: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ suelo continuo

        /// <summary>Margen interior (px logicos) que se descarta al espejar: varios fondos (hielo...) traen una
        /// sombra oscura en sus ultimos 12-16 px; reflejar alrededor de x = 16 / x = 784 la deja fuera.</summary>
        private const float SeamInset = 16f;

        private static readonly float[] GroundX = { ExtLeft, -400f, -200f, -100f, 0f, SeamInset, 200f, 400f, 600f, W - SeamInset, W, 900f, 1000f, 1200f, ExtRight };
        private static readonly float[] GroundY = { ExtBottom, -180f, -90f, 0f, SeamInset, 160f, 320f, H - SeamInset, H, 560f, 630f, 720f, ExtTop };
        private static readonly VertexPositionColorTexture[] s_groundVerts = new VertexPositionColorTexture[GroundX.Length * GroundY.Length];
        private static int s_groundIdxCount, s_seamIdxCount;
        private static short[] s_seamIdx;
        private static readonly short[] s_groundIdx = BuildGroundIndices();
        private static Texture2D s_groundTex;

        private static short[] BuildGroundIndices()
        {
            var idx = new List<short>();
            var seam = new List<short>();
            int nx = GroundX.Length;
            for (int j = 0; j < GroundY.Length - 1; j++)
                for (int i = 0; i < nx - 1; i++)
                {
                    short a = (short)(j * nx + i), b = (short)(a + 1), c = (short)(a + nx), d = (short)(c + 1);
                    bool inside = GroundX[i] >= 0f && GroundX[i + 1] <= W && GroundY[j] >= 0f && GroundY[j + 1] <= H;
                    bool core = GroundX[i] >= SeamInset && GroundX[i + 1] <= W - SeamInset && GroundY[j] >= SeamInset && GroundY[j + 1] <= H - SeamInset;
                    // Fuera del tablero: suelo extendido (debajo del fondo). Franja de 16 px dentro del borde: se
                    // dibuja ENCIMA del fondo con el mismo reflejo, tapando su sombra de borde (union invisible).
                    if (!inside) idx.AddRange(new[] { a, b, c, c, b, d });
                    else if (!core) seam.AddRange(new[] { a, b, c, c, b, d });
                }
            s_groundIdxCount = idx.Count;
            s_seamIdxCount = seam.Count;
            s_seamIdx = seam.ToArray();
            return idx.ToArray();
        }

        private static float OutsideDistance(float x, float y)
        {
            float dx = Math.Max(Math.Max(-x, x - W), 0f), dy = Math.Max(Math.Max(-y, y - H), 0f);
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static float Smooth(float e0, float e1, float x)
        {
            float t = MathHelper.Clamp((x - e0) / (e1 - e0), 0f, 1f);
            return t * t * (3f - 2f * t);
        }

        /// <summary>Fraccion (0..1) reflejada en espejo alrededor de SeamInset y size - SeamInset: la franja
        /// del borde (con su sombra) nunca se repite fuera; dentro del nucleo es la identidad (union continua).</summary>
        private static float Mirror(float v, float size)
        {
            float lo = SeamInset, hi = size - SeamInset;
            if (v < lo) v = 2f * lo - v;
            else if (v > hi) v = 2f * hi - v;
            if (v > size) v = 2f * hi - v; // por si un margen muy grande vuelve a salirse
            return MathHelper.Clamp(v / size, 0f, 1f);
        }

        private static Vector2 Bilinear(Vector2 bl, Vector2 br, Vector2 tl, Vector2 tr, float fx, float fy) =>
            Vector2.Lerp(Vector2.Lerp(bl, br, fx), Vector2.Lerp(tl, tr, fx), fy);

        private static void BuildGroundVerts()
        {
            Vector2 uvBL, uvBR, uvTL, uvTR;
            bool panorama = s_panorama != null;
            if (panorama)
            {
                s_groundTex = s_panorama;
                uvBL = new Vector2(0f, 1f); uvBR = new Vector2(1f, 1f); uvTL = new Vector2(0f, 0f); uvTR = new Vector2(1f, 0f);
            }
            else
            {
                s_groundTex = s_bg.Texture.getTexture2D();
                ccV3F_C4B_T2F_Quad q = s_bg.quad;
                Vector2 bl = new Vector2(q.bl.texCoords.u, q.bl.texCoords.v), br = new Vector2(q.br.texCoords.u, q.br.texCoords.v);
                Vector2 tl = new Vector2(q.tl.texCoords.u, q.tl.texCoords.v), tr = new Vector2(q.tr.texCoords.u, q.tr.texCoords.v);
                // Recorte limpio del rectangulo del fondo: 1 texel hacia dentro (centro del texel del borde), asi el
                // espejo continua exactamente el mismo color del borde y nunca toca sprites vecinos del atlas.
                float ex = 1f / Math.Max(1f, Vector2.Distance(bl, br) * s_groundTex.Width);
                float ey = 1f / Math.Max(1f, Vector2.Distance(bl, tl) * s_groundTex.Height);
                uvBL = Bilinear(bl, br, tl, tr, ex, ey); uvBR = Bilinear(bl, br, tl, tr, 1f - ex, ey);
                uvTL = Bilinear(bl, br, tl, tr, ex, 1f - ey); uvTR = Bilinear(bl, br, tl, tr, 1f - ex, 1f - ey);
            }
            int nx = GroundX.Length;
            for (int j = 0; j < GroundY.Length; j++)
                for (int i = 0; i < nx; i++)
                {
                    float x = GroundX[i], y = GroundY[j];
                    float fx, fy;
                    if (panorama) { fx = (x - ExtLeft) / (ExtRight - ExtLeft); fy = (y - ExtBottom) / (ExtTop - ExtBottom); }
                    else { fx = Mirror(x, W); fy = Mirror(y, H); }
                    // Mismo brillo que el fondo del tablero (blanco): el oscurecimiento lo hace la vineta, suave.
                    s_groundVerts[j * nx + i] = new VertexPositionColorTexture(new Vector3(x, y, 0f), Color.White,
                        Bilinear(uvBL, uvBR, uvTL, uvTR, fx, fy));
                }
        }

        /// <summary>Estado por frame que antes fijaba el dibujo del suelo (tambien con el escenario horneado, cuando
        /// el suelo no se visita). Devuelve true si hay suelo que dibujar.</summary>
        internal static bool PreFrame()
        {
            bool tilted = Camera25D.TiltedThisFrame;
            BorderSceneryMode mode = Mode;
            bool thematic = tilted && mode == BorderSceneryMode.Thematic;
            if (s_props != null) s_props.visible = thematic;
            VfxParticleSystem.AmbientActive = thematic;
            if (!tilted || mode == BorderSceneryMode.Off || s_bg == null || s_preset == null) return false;
            // La ventana cambio de proporcion (16:9 <-> 21:9, pantalla completa...): se recolocan las motas.
            if (s_props != null && DisplayManager.OverscanLogical != s_builtExtent) Layout();
            return true;
        }

        /// <summary>Cambia cada vez que se reconstruye o recoloca el escenario (rehace el horneado).</summary>
        internal static int BakeVersion { get; private set; }

        internal static void DrawGround()
        {
            if (!PreFrame()) return;

            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            BasicEffect fx = app.basicEffect;
            BuildGroundVerts();
            using (new FxScope(fx, gd))
            {
                // Mismo filtro que el fondo del tablero (para que el texel del borde se vea igual a ambos lados).
                gd.SamplerStates[0] = DisplayManager.SceneSampler == SamplerState.PointClamp ? SamplerState.PointClamp : SamplerState.LinearClamp;
                gd.BlendState = BlendState.Opaque;
                fx.Texture = s_groundTex;
                Submit(gd, fx, s_groundVerts, s_groundVerts.Length, s_groundIdx, s_groundIdxCount / 3);
            }
        }

        // ------------------------------------------------------------------ vineta + sombras de props

        // Rejilla fina cerca del borde del tablero (degradado suave) y amplia lejos.
        private static readonly float[] GridX = { ExtLeft, -440f, -280f, -200f, -130f, -70f, -30f, 0f, 400f, W, 830f, 870f, 930f, 1000f, 1080f, 1240f, ExtRight };
        private static readonly float[] GridY = { ExtBottom, -200f, -110f, -60f, -25f, 0f, 240f, H, 505f, 540f, 590f, 660f, 720f, ExtTop };
        private static readonly VertexPositionColorTexture[] s_vigVerts = BuildVignetteVerts();
        private static int s_vigIdxCount;
        private static readonly short[] s_vigIdx = BuildGridIndices(s_vigVerts, out s_vigIdxCount);

        /// <summary>Distancia con signo al rectangulo jugable 0..800 x 0..480 (negativa dentro).</summary>
        private static float EdgeDistance(float x, float y)
        {
            const float inset = 0f; // la vineta empieza FUERA del tablero: el area de juego no se oscurece
            float dx = Math.Max(inset - x, x - (W - inset));
            float dy = Math.Max(inset - y, y - (H - inset));
            if (dx <= 0f && dy <= 0f) return Math.Max(dx, dy);
            float ox = Math.Max(dx, 0f), oy = Math.Max(dy, 0f);
            return (float)Math.Sqrt(ox * ox + oy * oy);
        }

        private static VertexPositionColorTexture[] BuildVignetteVerts()
        {
            var v = new VertexPositionColorTexture[GridX.Length * GridY.Length];
            for (int j = 0; j < GridY.Length; j++)
                for (int i = 0; i < GridX.Length; i++)
                {
                    float x = GridX[i], y = GridY[j];
                    // 0 % en el borde del tablero -> 45 % a 280 px fuera (X = -280 / 1080). Negro premultiplicado.
                    float a = 0.45f * Smooth(0f, 280f, EdgeDistance(x, y));
                    v[j * GridX.Length + i] = new VertexPositionColorTexture(new Vector3(x, y, 0f), new Color(0f, 0f, 0f, a), Vector2.Zero);
                }
            return v;
        }

        private static short[] BuildGridIndices(VertexPositionColorTexture[] v, out int count)
        {
            var idx = new List<short>();
            int nx = GridX.Length;
            for (int j = 0; j < GridY.Length - 1; j++)
                for (int i = 0; i < nx - 1; i++)
                {
                    short a = (short)(j * nx + i), b = (short)(a + 1), c = (short)(a + nx), d = (short)(c + 1);
                    float m = Math.Max(Math.Max(v[a].Color.A, v[b].Color.A), Math.Max(v[c].Color.A, v[d].Color.A));
                    if (m < 1f) continue; // centro del tablero: nada que oscurecer
                    idx.AddRange(new[] { a, b, c, c, b, d });
                }
            count = idx.Count;
            return idx.ToArray();
        }

        internal static void DrawVignette()
        {
            if (!Camera25D.TiltedThisFrame || Mode == BorderSceneryMode.Off || s_preset == null) return;
            // Con el escenario horneado la costura y la vineta ya estan en la textura: solo quedan las sombras.
            if (!StaticMapBake.Active) DrawVignetteBase();
            // Sombras 2.5D de los props: encima del suelo y del fondo del tablero (nunca recortadas por su borde).
            if (Mode == BorderSceneryMode.Thematic) BattleShadowLayer.CastProps(s_shadowProps);
        }

        /// <summary>Costura del suelo + vineta exterior (parte estatica, la que se hornea).</summary>
        internal static void DrawVignetteBase()
        {
            if (!Camera25D.TiltedThisFrame || Mode == BorderSceneryMode.Off || s_preset == null) return;
            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            BasicEffect fx = app.basicEffect;
            if (s_white == null)
            {
                s_white = new Texture2D(gd, 1, 1); s_white.SetData(new[] { Color.White });
                // Crear una textura deja otra enlazada en OpenGL sin que MonoGame lo sepa: sin esto la costura saldria blanca.
                gd.Textures[0] = null;
            }
            using (new FxScope(fx, gd))
            {
                if (s_groundTex != null && s_seamIdxCount > 0)
                {
                    gd.BlendState = BlendState.Opaque;
                    gd.SamplerStates[0] = DisplayManager.SceneSampler == SamplerState.PointClamp ? SamplerState.PointClamp : SamplerState.LinearClamp;
                    fx.Texture = s_groundTex;
                    Submit(gd, fx, s_groundVerts, s_groundVerts.Length, s_seamIdx, s_seamIdxCount / 3);
                }
                gd.BlendState = BlendState.AlphaBlend;
                gd.SamplerStates[0] = SamplerState.PointClamp;
                fx.Texture = s_white;
                Submit(gd, fx, s_vigVerts, s_vigVerts.Length, s_vigIdx, s_vigIdxCount / 3);
            }
        }

        private static void Submit(GraphicsDevice gd, BasicEffect fx, VertexPositionColorTexture[] v, int vcount, short[] idx, int tris)
        {
            if (tris <= 0) return;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, v, 0, vcount, idx, 0, tris);
            }
        }

        /// <summary>Guarda y restaura el estado de BasicEffect y del dispositivo que comparte con cocos2d.</summary>
        private readonly struct FxScope : IDisposable
        {
            private readonly BasicEffect m_fx; private readonly GraphicsDevice m_gd;
            private readonly Matrix m_world; private readonly Texture2D m_tex; private readonly bool m_texOn, m_vcOn;
            private readonly float m_alpha; private readonly Vector3 m_diffuse;
            private readonly BlendState m_blend; private readonly SamplerState m_sampler; private readonly RasterizerState m_raster;

            public FxScope(BasicEffect fx, GraphicsDevice gd)
            {
                m_fx = fx; m_gd = gd;
                m_world = fx.World; m_tex = fx.Texture; m_texOn = fx.TextureEnabled; m_vcOn = fx.VertexColorEnabled;
                m_alpha = fx.Alpha; m_diffuse = fx.DiffuseColor;
                m_blend = gd.BlendState; m_sampler = gd.SamplerStates[0]; m_raster = gd.RasterizerState;
                fx.World = Matrix.Identity; fx.TextureEnabled = true; fx.VertexColorEnabled = true; fx.Alpha = 1f; fx.DiffuseColor = Vector3.One;
                gd.RasterizerState = RasterizerState.CullNone;
            }

            public void Dispose()
            {
                m_fx.World = m_world; m_fx.Texture = m_tex; m_fx.TextureEnabled = m_texOn; m_fx.VertexColorEnabled = m_vcOn;
                m_fx.Alpha = m_alpha; m_fx.DiffuseColor = m_diffuse;
                m_gd.BlendState = m_blend; m_gd.SamplerStates[0] = m_sampler; m_gd.RasterizerState = m_raster;
            }
        }

        // ------------------------------------------------------------------ niebla: 24 manchas moviles

        private struct FogBlob
        {
            public float X0, Y, XMin, Range, Speed, Size, Alpha, Phase;
        }

        private const int FogBlobs = 24;
        private static readonly FogBlob[] s_fog = new FogBlob[FogBlobs];
        private static readonly VertexPositionColorTexture[] s_fogVerts = new VertexPositionColorTexture[FogBlobs * 4];
        private static readonly short[] s_fogIdx = BuildQuadIndices(FogBlobs);
        private static Texture2D s_puff;

        private static short[] BuildQuadIndices(int n)
        {
            var idx = new short[n * 6];
            for (int i = 0; i < n; i++)
            {
                short b = (short)(i * 4);
                idx[i * 6] = b; idx[i * 6 + 1] = (short)(b + 1); idx[i * 6 + 2] = (short)(b + 2);
                idx[i * 6 + 3] = (short)(b + 2); idx[i * 6 + 4] = (short)(b + 1); idx[i * 6 + 5] = (short)(b + 3);
            }
            return idx;
        }

        private static void BuildFog(int themeId, int levelId)
        {
            var rng = new Random(themeId * 1009 + levelId * 97 + 4242);
            for (int i = 0; i < FogBlobs; i++)
            {
                bool left = i < FogBlobs / 2;
                // Izquierda: de -240 a +70 (entra suave en el tablero); derecha: de 730 a 1040.
                float xMin = left ? -240f : 730f;
                s_fog[i] = new FogBlob
                {
                    XMin = xMin,
                    Range = 310f,
                    X0 = (float)rng.NextDouble() * 310f,
                    Y = H - (-40f + (float)rng.NextDouble() * 540f),
                    Speed = (left ? 1f : -1f) * (6f + (float)rng.NextDouble() * 10f),
                    Size = 64f * (1.8f + (float)rng.NextDouble() * 2.2f),
                    Alpha = 0.14f + (float)rng.NextDouble() * 0.14f,
                    Phase = (float)(rng.NextDouble() * Math.PI * 2.0),
                };
            }
        }

        /// <summary>Mancha de bruma: caida radial suave modulada por ruido (blanco premultiplicado).</summary>
        private static Texture2D BuildPuff(GraphicsDevice gd)
        {
            const int size = 128;
            var px = new Color[size * size];
            var rng = new Random(77);
            var noise = new float[16 * 16];
            for (int i = 0; i < noise.Length; i++) noise[i] = (float)rng.NextDouble();
            float N(float x, float y)
            {
                int x0 = (int)x, y0 = (int)y; float fx = x - x0, fy = y - y0;
                fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
                float S(int a, int b) => noise[(b & 15) * 16 + (a & 15)];
                return MathHelper.Lerp(MathHelper.Lerp(S(x0, y0), S(x0 + 1, y0), fx), MathHelper.Lerp(S(x0, y0 + 1), S(x0 + 1, y0 + 1), fx), fy);
            }
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                    float r2 = dx * dx + dy * dy;
                    float fall = r2 >= 1f ? 0f : (1f - r2) * (1f - r2);
                    float n = 0.55f * N(x / 16f, y / 16f) + 0.3f * N(x / 8f, y / 8f) + 0.15f * N(x / 4f, y / 4f);
                    float v = MathHelper.Clamp(fall * (0.55f + 0.9f * n), 0f, 1f);
                    px[y * size + x] = new Color(v, v, v, v);
                }
            var tex = new Texture2D(gd, size, size, false, SurfaceFormat.Color);
            tex.SetData(px);
            return tex;
        }

        internal static void DrawFog()
        {
            if (!Camera25D.TiltedThisFrame || Mode != BorderSceneryMode.Thematic || s_preset == null) return;
            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            BasicEffect fx = app.basicEffect;
            s_puff ??= BuildPuff(gd);
            float t = (float)PcTime.Seconds;
            Vector3 rgb = s_preset.Fog.ToVector3();
            for (int i = 0; i < FogBlobs; i++)
            {
                ref FogBlob b = ref s_fog[i];
                // Avanza y da la vuelta dentro de su franja; entra y sale con un fundido (sin saltos).
                float u = ((b.X0 + b.Speed * t) % b.Range + b.Range) % b.Range / b.Range;
                float x = b.XMin + u * b.Range;
                float a = b.Alpha * (float)Math.Sin(Math.PI * u) * (0.85f + 0.15f * (float)Math.Sin(t * 0.5f + b.Phase));
                var c = new Color(rgb.X * a, rgb.Y * a, rgb.Z * a, a);
                float h = b.Size * 0.5f, hy = h * 0.62f; // aplastada en el plano: bruma baja
                int k = i * 4;
                s_fogVerts[k] = new VertexPositionColorTexture(new Vector3(x - h, b.Y - hy, 0f), c, new Vector2(0f, 1f));
                s_fogVerts[k + 1] = new VertexPositionColorTexture(new Vector3(x + h, b.Y - hy, 0f), c, new Vector2(1f, 1f));
                s_fogVerts[k + 2] = new VertexPositionColorTexture(new Vector3(x - h, b.Y + hy, 0f), c, new Vector2(0f, 0f));
                s_fogVerts[k + 3] = new VertexPositionColorTexture(new Vector3(x + h, b.Y + hy, 0f), c, new Vector2(1f, 0f));
            }
            using (new FxScope(fx, gd))
            {
                gd.BlendState = BlendState.AlphaBlend;
                gd.SamplerStates[0] = SamplerState.LinearClamp;
                fx.Texture = s_puff;
                Submit(gd, fx, s_fogVerts, s_fogVerts.Length, s_fogIdx, FogBlobs * 2);
            }
        }
    }
}

namespace DemonDefence
{
    /// <summary>Suelo continuo debajo del fondo del tablero.</summary>
    internal class SceneryGroundNode : CCNode
    {
        public override void draw() => DemonDefencePC.ThemeSceneryBorder.DrawGround();
    }

    /// <summary>Vineta suave y sombras de los props (encima del fondo del tablero, debajo del camino).</summary>
    internal class SceneryVignetteNode : CCNode
    {
        public override void draw() => DemonDefencePC.ThemeSceneryBorder.DrawVignette();
    }

    /// <summary>Manchas de niebla (sobre torres y enemigos, debajo de las particulas, el selector y el HUD).</summary>
    internal class SceneryFogNode : CCNode
    {
        public override void draw() => DemonDefencePC.ThemeSceneryBorder.DrawFog();
    }
}
