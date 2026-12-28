// Iluminacion dinamica con rebote de luz (opcion "Iluminacion dinamica") para la BattleScene.
//
//   [ Mapa (fondo y camino) ]
//        |
//   [ BattleLightLayer ]  el suelo se multiplica por un tono ambiente crepuscular y cada luz
//        |                (torres, proyectiles, diamantes) le devuelve su color: suelo x (ambiente + luz)
//   [ Sombras 2.5D ]      las sombras inclinadas caen sobre el suelo ya iluminado
//        |
//   [ Torres, enemigos ]  cada sprite recibe un tinte de "rebote": ambiente + color de las luces cercanas
//        |                (via BasicEffect.DiffuseColor, que puede pasar de 1 y aclarar hacia el color)
//   [ BattleGlowLayer ]   halos aditivos suaves alrededor de las luces (brillo perimetral)
//        |
//   [ Selector de torres y HUD ]  sin tocar
//
// Las luces que se mueven (proyectiles, explosiones, particulas) se acumulan aparte en el mapa de luz de
// ParticleLighting.cs y se combinan aqui con el suelo y con las unidades.
//
// No usa shaders compilados: todo se dibuja en coordenadas del tablero con el mismo
// BasicEffect de cocos2d, asi que en modo 2.5D la luz se inclina junto con el suelo.
using System;
using System.Collections.Generic;
using cocos2d;
using DemonDefence;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public class PointLight2D
    {
        public Vector2 Position;   // coordenadas del tablero (800x480 logicos)
        public Color LightColor;
        public float Radius;
        public float Intensity;   // 0 .. 1,5
        public bool Pulsates;
        /// <summary>Si orienta las sombras de lo que tiene cerca (torres y diamantes; los proyectiles no,
        /// para que las sombras no tiemblen con cada disparo).</summary>
        public bool CastsShadows;
        /// <summary>Proyectiles, disparos y explosiones: su luz sobre el suelo va en el mapa de ParticleLighting.</summary>
        public bool Dynamic;
        private float m_phase;

        public PointLight2D(Vector2 pos, Color col, float radius, float intensity = 1f, bool pulsates = false, float phase = 0f)
        {
            Position = pos; LightColor = col; Radius = radius; Intensity = intensity; Pulsates = pulsates; m_phase = phase;
        }

        /// <summary>Reutiliza el objeto (pool de luces: sin asignaciones por frame).</summary>
        public void Set(Vector2 pos, Color col, float radius, float intensity, bool pulsates, float phase)
        {
            Position = pos; LightColor = col; Radius = radius; Intensity = intensity; Pulsates = pulsates; m_phase = phase;
            CastsShadows = false;
            Dynamic = false;
        }

        public float CurrentIntensity(double time) =>
            Pulsates ? Intensity * (0.85f + 0.15f * (float)Math.Sin(time * 4.0 + m_phase)) : Intensity;
    }

    public static class DynamicLighting
    {
        // ---- Ajustes de aspecto cinematografico ----
        /// <summary>Tono por el que se multiplica el suelo (calibrado por tema para que las luces destaquen).</summary>
        public static Vector3 GroundAmbient = new Vector3(0.54f, 0.58f, 0.78f);
        /// <summary>Tono base de torres y enemigos (destacan sobre el suelo crepuscular).</summary>
        public static Vector3 SpriteAmbient = new Vector3(0.84f, 0.86f, 0.96f);
        /// <summary>Cuanto tinen las luces a los sprites cercanos (rebote).</summary>
        public const float BounceStrength = 0.96f;
        /// <summary>Cuanto iluminan las luces el suelo (contraste dramatico sobre el ambiente).</summary>
        public const float GroundLightStrength = 1.85f;
        /// <summary>Parte puramente aditiva sobre el suelo (resplandor visible incluso en zonas oscuras).</summary>
        public const float GroundGlowStrength = 0.24f;
        /// <summary>Halo aditivo sobre torres y proyectiles.</summary>
        public const float HaloStrength = 0.34f;

        // Tinte ambiente cinematografico por mundo (0..9) para que cada nivel tenga su propia atmosfera luminica.
        private static readonly Vector3[] ThemeGroundAmbients =
        {
            new Vector3(0.50f, 0.56f, 0.76f), // 0 Cementerio embrujado (azul noche profundo)
            new Vector3(0.58f, 0.66f, 0.84f), // 1 Mundo helado (azul glacial)
            new Vector3(0.48f, 0.50f, 0.74f), // 2 Espacio (indigo cosmico)
            new Vector3(0.64f, 0.48f, 0.46f), // 3 Inframundo de lava (brasa oscura)
            new Vector3(0.56f, 0.62f, 0.74f), // 4 Costa pirata (crepusculo marino)
            new Vector3(0.62f, 0.56f, 0.66f), // 5 Antigua China (atardecer calido)
            new Vector3(0.52f, 0.60f, 0.56f), // 6 Selva prehistorica (sombra verde)
            new Vector3(0.44f, 0.58f, 0.76f), // 7 Fondo marino (azul abisal)
            new Vector3(0.66f, 0.58f, 0.50f), // 8 Desierto de Egipto (ocaso dorado)
            new Vector3(0.58f, 0.56f, 0.52f), // 9 Ruinas mayas (piedra crepuscular)
        };

        // ---- contraste ambiental: noche mas profunda para que el fuego, los rayos y las explosiones destaquen ----
        /// <summary>Cuanto se oscurece el escenario en un mundo nocturno (0 = sin cambio, 0,3 = muy oscuro).</summary>
        public const float AmbientDarkening = 0.28f;
        /// <summary>Parte de ese oscurecimiento que reciben torres y enemigos (poca: tienen que leerse bien).</summary>
        public const float AmbientDarkeningUnits = 0.35f;
        /// <summary>Tono frio que se mezcla con el ambiente segun lo nocturno que sea el mundo.</summary>
        public static readonly Vector3 NightTint = new Vector3(0.93f, 0.97f, 1.06f);

        // Cuanta "noche" tiene cada mundo (0 = pleno dia, 1 = noche cerrada).
        private static readonly float[] ThemeNight = { 1f, 0.7f, 1f, 0.9f, 0.75f, 0.6f, 0.7f, 1f, 0.35f, 0.6f };
        private static readonly Vector3 BaseSpriteAmbient = new Vector3(0.84f, 0.86f, 0.96f);

        public static void ConfigureTheme(int themeId)
        {
            int i = Math.Clamp(themeId, 0, ThemeGroundAmbients.Length - 1);
            float night = ThemeNight[i];
            // El mundo de lava (3) conserva su tono calido: solo se oscurece.
            Vector3 tint = i == 3 ? Vector3.One : Vector3.Lerp(Vector3.One, NightTint, night);
            GroundAmbient = ThemeGroundAmbients[i] * tint * (1f - AmbientDarkening * night);
            SpriteAmbient = BaseSpriteAmbient * (1f - AmbientDarkening * AmbientDarkeningUnits * night);
            WorldAtmosphere.Configure(i, ref GroundAmbient, ref SpriteAmbient); // luz de luna o de sol del mundo
        }

        public static bool Enabled => DisplayManager.Settings.DynamicLighting && DisplayManager.Settings.LightingLevel > 0;

        /// <summary>True mientras se dibujan los sprites del tablero que deben recibir el tinte de rebote.</summary>
        public static bool TintActive { get; private set; }

        public static readonly List<PointLight2D> Lights = new List<PointLight2D>();
        private static readonly List<WeakReference<CCSprite>> s_diamonds = new List<WeakReference<CCSprite>>();
        private static Texture2D s_radial, s_white;
        private static readonly VertexPositionColorTexture[] s_quad = new VertexPositionColorTexture[4];

        private static readonly BlendState MultiplyBlend = new BlendState
        {
            ColorSourceBlend = Blend.Zero, ColorDestinationBlend = Blend.SourceColor,
            AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One
        };
        // destino + fuente x destino: la luz "rebota" con el color del propio suelo.
        private static readonly BlendState ModulateAddBlend = new BlendState
        {
            ColorSourceBlend = Blend.DestinationColor, ColorDestinationBlend = Blend.One,
            AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One
        };
        private static readonly BlendState AddBlend = new BlendState
        {
            ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.One,
            AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One
        };

        /// <summary>Colores de luz por torre (id 1..21).</summary>
        private static readonly Color[] TowerColors =
        {
            Color.White,
            new Color(110, 255, 90),   // 1  botella
            new Color(200, 150, 70),   // 2
            new Color(255, 215, 130),  // 3  francotirador
            new Color(105, 235, 235),  // 4  tornado
            new Color(255, 90, 80),    // 5  potenciador de ataque
            new Color(255, 230, 150),  // 6  flechas
            new Color(110, 205, 255),  // 7  estrella de hielo
            new Color(150, 185, 255),  // 8  rayo
            new Color(255, 190, 80),   // 9  hucha
            new Color(255, 205, 95),   // 10 girasol (bolas de fuego)
            new Color(255, 100, 205),  // 11 dado
            new Color(100, 255, 180),  // 12 ovni
            new Color(255, 140, 50),   // 13 cohete
            new Color(200, 100, 255),  // 14 seta
            new Color(255, 125, 60),   // 15 mortero
            new Color(80, 230, 255),   // 16 hipocampo
            new Color(255, 175, 75),   // 17 farol
            new Color(130, 150, 255),  // 18 bola grande
            new Color(190, 80, 255),   // 19 maligno
            new Color(230, 100, 255),  // 20 sepia
            new Color(150, 255, 150),  // 21 calavera
        };

        public static Color ColorForTower(int id) => id >= 1 && id < TowerColors.Length ? TowerColors[id] : Color.White;

        /// <summary>Los diamantes que sueltan los enemigos brillan en magenta mientras vuelan al contador.</summary>
        public static void TrackDiamond(CCSprite s)
        {
            s_diamonds.Add(new WeakReference<CCSprite>(s));
        }

        public static void BeginFrame()
        {
            TintActive = false;
        }

        // ------------------------------------------------------------------ luces de la escena

        internal static void CollectLights(CCNode board)
        {
            Lights.Clear();
            s_poolUsed = 0;
            double time = PcTime.Seconds;
            if (board?.children == null) return;
            foreach (CCNode node in board.children)
            {
                if (node == null || !node.visible) continue;
                switch (node)
                {
                    case Tower t when t.sprite != null:
                    {
                        Vector2 c = Center(t.sprite);
                        bool pulse = t.towerID == 17 || t.towerID == 13 || t.towerID == 5;
                        float level = 1f + 0.14f * Math.Max(0, t.towerLevel);
                        PointLight2D tl = RentLight(c, ColorForTower(t.towerID), 88f * level, 1.05f, pulse, t.towerID);
                        tl.CastsShadows = true;
                        Lights.Add(tl);
                        break;
                    }
                    case Bullet b when b.sprite != null && b.sprite.visible:
                    {
                        VfxParticleSystem.BulletLight(b, time, out Color bc, out float br, out float bi);
                        PointLight2D bl = RentLight(Center(b.sprite), bc, br, bi);
                        bl.Dynamic = true;
                        Lights.Add(bl);
                        break;
                    }
                }
            }
            for (int i = s_diamonds.Count - 1; i >= 0; i--)
            {
                if (!s_diamonds[i].TryGetTarget(out CCSprite d) || d.parent == null) { s_diamonds.RemoveAt(i); continue; }
                PointLight2D dl = RentLight(Center(d), new Color(255, 80, 230), 60f, 1.2f, true, i);
                dl.CastsShadows = true;
                Lights.Add(dl);
            }
            // Guarda la intensidad del fotograma (las luces pulsantes oscilan con el tiempo).
            foreach (PointLight2D l in Lights) l.Intensity = l.CurrentIntensity(time);
            // Destellos de disparos e impactos (50-80 ms), ya con su intensidad final.
            VfxParticleSystem.AppendLights(Lights);
            SoftTonemap();
        }

        /// <summary>Tonemapping suave: cuando varias luces se solapan (torres juntas, destellos), cada una se
        /// comprime segun la luz que ya recibe de las demas (curva tipo Reinhard), asi el suelo y los props del
        /// borde no se queman en blanco. Una luz aislada no cambia.</summary>
        private static void SoftTonemap()
        {
            int n = Lights.Count;
            if (n < 2) return;
            for (int i = 0; i < n; i++) s_crowd[i < s_crowd.Length ? i : 0] = 0f;
            if (n > s_crowd.Length) n = s_crowd.Length;
            for (int i = 0; i < n; i++)
            {
                PointLight2D a = Lights[i];
                for (int j = i + 1; j < n; j++)
                {
                    PointLight2D b = Lights[j];
                    float d = Vector2.Distance(a.Position, b.Position) / Math.Max(1f, (a.Radius + b.Radius) * 0.6f);
                    if (d >= 1f) continue;
                    float f = (1f - d) * (1f - d);
                    s_crowd[i] += f * b.Intensity;
                    s_crowd[j] += f * a.Intensity;
                }
            }
            for (int i = 0; i < n; i++)
                if (s_crowd[i] > 0f) Lights[i].Intensity /= 1f + (Lights[i].Dynamic ? DynamicCompression : CrowdCompression) * s_crowd[i];

            // Torres apiladas: si una torre comparte suelo con 2 o mas torres (3 juntas), su luz baja un 11 % para
            // que el suelo bajo un grupo de torres de cristal conserve el cian sin llegar a blanco puro.
            for (int i = 0; i < n; i++)
            {
                PointLight2D a = Lights[i];
                if (!IsTowerLight(a)) continue;
                int near = 0;
                for (int j = 0; j < n && near < 2; j++)
                {
                    if (j == i || !IsTowerLight(Lights[j])) continue;
                    if (Vector2.Distance(a.Position, Lights[j].Position) < (a.Radius + Lights[j].Radius) * 0.6f) near++;
                }
                if (near >= 2) a.Intensity *= StackedTowerDim;
            }
        }

        /// <summary>Factor para la luz de una torre con 2 o mas torres vecinas (-11 %).</summary>
        public const float StackedTowerDim = 0.89f;

        // Las torres son las unicas luces que orientan sombras con radio >= 70 (los diamantes usan 60).
        private static bool IsTowerLight(PointLight2D l) => l.CastsShadows && l.Radius >= 69f;

        /// <summary>Compresion por luces solapadas: luz / (1 + luzVecina x 0,15). Con 0,45 cuatro torres juntas
        /// perdian mas de la mitad de su luz (y los proyectiles en vuelo restaban aun mas): eso la "apagaba".</summary>
        public const float CrowdCompression = 0.15f;
        /// <summary>Lo mismo para proyectiles y explosiones: en una oleada grande se juntan decenas en el mismo sitio.</summary>
        public const float DynamicCompression = 0.55f;

        private static readonly float[] s_crowd = new float[256];

        private static readonly List<PointLight2D> s_lightPool = new List<PointLight2D>();
        private static int s_poolUsed;

        /// <summary>Luz del pool (se reutilizan cada frame en lugar de crear objetos nuevos).</summary>
        internal static PointLight2D RentLight(Vector2 pos, Color col, float radius, float intensity, bool pulsates = false, float phase = 0f)
        {
            PointLight2D l;
            if (s_poolUsed < s_lightPool.Count) l = s_lightPool[s_poolUsed];
            else { l = new PointLight2D(pos, col, radius); s_lightPool.Add(l); }
            s_poolUsed++;
            l.Set(pos, col, radius, intensity, pulsates, phase);
            return l;
        }

        internal static Vector2 Center(CCSprite s)
        {
            CCSize size = s.contentSize;
            Matrix m = s.nodeToWorldMatrix(); // sin asignaciones (antes: un CCAffineTransform por antepasado)
            return Vector2.Transform(new Vector2(size.width * 0.5f, size.height * 0.5f), m);
        }

        /// <summary>Tinte de rebote para un sprite cuyo centro esta en pos (coordenadas del tablero).</summary>
        public static Vector3 TintAt(Vector2 pos)
        {
            Vector3 c = SpriteAmbient + WorldAtmosphere.UnitLight(pos);
            float lScale = DisplayManager.Settings.LightingScale;
            foreach (PointLight2D l in Lights)
            {
                float d = Vector2.Distance(pos, l.Position) / (l.Radius * 1.25f);
                if (d >= 1f) continue;
                float f = (1f - d) * (1f - d) * l.Intensity * BounceStrength * lScale;
                c += l.LightColor.ToVector3() * f;
            }
            // Rodilla suave por encima de 1 (en vez de un corte duro): mantiene el color sin quemarse.
            return new Vector3(Knee(c.X), Knee(c.Y), Knee(c.Z));
        }

        private static float Knee(float v)
        {
            if (v <= 1f) return v;
            float e = v - 1f;
            return 1f + 0.7f * e / (0.7f + e); // rodilla mas alta: color saturado sin quemar a blanco
        }

        /// <summary>
        /// Sombras dinamicas: vector en el suelo hacia el que se proyecta la sombra de algo apoyado en foot.
        /// Parte de la luz general (sun) y se suman las luces cercanas, cada una empujando la sombra en
        /// direccion contraria a ella. Cerca de una luz la sombra se alarga y se oscurece un poco.
        /// </summary>
        public static Vector2 ShadowVector(Vector2 foot, Vector2 sun, out float opacityScale)
        {
            opacityScale = 1f;
            if (!Enabled || Lights.Count == 0) return sun;
            Vector2 dir = sun;
            float sunLen = sun.Length();
            float strongest = 0f;
            foreach (PointLight2D l in Lights)
            {
                if (!l.CastsShadows) continue;
                Vector2 away = foot - l.Position;
                float dist = away.Length();
                float reach = l.Radius * 1.6f;
                if (dist < 8f || dist >= reach) continue; // la propia torre (o algo encima) no se proyecta
                float w = (1f - dist / reach);
                w = w * w * l.Intensity * 3f;
                // En el suelo 2.5D la profundidad (eje Y) se ve aplastada: la sombra tambien.
                Vector2 v = away / dist;
                dir += new Vector2(v.X, v.Y * 0.6f) * sunLen * w;
                strongest = Math.Max(strongest, w);
            }
            if (strongest <= 0f) return sun;
            float len = sunLen * (1f + Math.Min(strongest, 1f) * 0.55f);
            opacityScale = 1f + Math.Min(strongest, 1f) * 0.25f;
            return dir.LengthSquared() < 1e-4f ? sun : Vector2.Normalize(dir) * len;
        }

        /// <summary>Lo llama CCSprite.draw: aplica el tinte si toca. Devuelve true si lo aplico.</summary>
        public static bool ApplySpriteTint(CCSprite s, BasicEffect fx)
        {
            if (!TintActive || Camera25D.ShadowPass) return false;
            fx.DiffuseColor = TintAt(Center(s));
            return true;
        }

        // ------------------------------------------------------------------ dibujo

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_radial);
            GpuResources.Drop(ref s_white);
        }

        private static void EnsureTextures(GraphicsDevice gd)
        {
            if (s_radial != null && !s_radial.IsDisposed) return;
            const int size = 128;
            var data = new Color[size * size];
            float half = size / 2f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half)) / half;
                    float a = MathHelper.Clamp(1f - dist, 0f, 1f);
                    a = a * a * (3f - 2f * a);   // caida suave (smoothstep), sin borde visible
                    byte v = (byte)(a * 255f);
                    data[y * size + x] = new Color(v, v, v, v); // blanco premultiplicado
                }
            s_radial = new Texture2D(gd, size, size, false, SurfaceFormat.Color);
            s_radial.SetData(data);
            s_white = new Texture2D(gd, 1, 1);
            s_white.SetData(new[] { Color.White });
        }

        /// <summary>Estado del BasicEffect y del dispositivo para dibujar quads propios, restaurado al final.</summary>
        private readonly struct DrawScope : IDisposable
        {
            private readonly BasicEffect m_fx;
            private readonly GraphicsDevice m_gd;
            private readonly Matrix m_world;
            private readonly Texture2D m_tex;
            private readonly bool m_texOn, m_vcOn;
            private readonly float m_alpha;
            private readonly Vector3 m_diffuse;
            private readonly BlendState m_blend;
            private readonly SamplerState m_sampler;
            private readonly RasterizerState m_raster;

            public DrawScope(BasicEffect fx, GraphicsDevice gd)
            {
                m_fx = fx; m_gd = gd;
                m_world = fx.World; m_tex = fx.Texture; m_texOn = fx.TextureEnabled; m_vcOn = fx.VertexColorEnabled;
                m_alpha = fx.Alpha; m_diffuse = fx.DiffuseColor;
                m_blend = gd.BlendState; m_sampler = gd.SamplerStates[0]; m_raster = gd.RasterizerState;
                fx.World = Matrix.Identity;
                fx.TextureEnabled = true;
                fx.VertexColorEnabled = true;
                fx.Alpha = 1f;
                fx.DiffuseColor = Vector3.One;
                gd.SamplerStates[0] = SamplerState.LinearClamp;
                gd.RasterizerState = RasterizerState.CullNone;
            }

            public void Dispose()
            {
                m_fx.World = m_world; m_fx.Texture = m_tex; m_fx.TextureEnabled = m_texOn; m_fx.VertexColorEnabled = m_vcOn;
                m_fx.Alpha = m_alpha; m_fx.DiffuseColor = m_diffuse;
                m_gd.BlendState = m_blend; m_gd.SamplerStates[0] = m_sampler; m_gd.RasterizerState = m_raster;
            }
        }

        internal static void Quad(BasicEffect fx, GraphicsDevice gd, Texture2D tex, float x0, float y0, float x1, float y1, Color c)
        {
            s_quad[0] = new VertexPositionColorTexture(new Vector3(x0, y0, 0f), c, new Vector2(0f, 1f));
            s_quad[1] = new VertexPositionColorTexture(new Vector3(x1, y0, 0f), c, new Vector2(1f, 1f));
            s_quad[2] = new VertexPositionColorTexture(new Vector3(x0, y1, 0f), c, new Vector2(0f, 0f));
            s_quad[3] = new VertexPositionColorTexture(new Vector3(x1, y1, 0f), c, new Vector2(1f, 0f));
            fx.Texture = tex;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserPrimitives(PrimitiveType.TriangleStrip, s_quad, 0, 2);
            }
        }

        /// <summary>Textura radial blanca con caida suave (la comparte el mapa de luz de las particulas).</summary>
        internal static Texture2D RadialTexture(GraphicsDevice gd) { EnsureTextures(gd); return s_radial; }

        /// <summary>True si las luces de este frame ya se recogieron al construir el mapa de luz.</summary>
        internal static bool LightsCollected;

        /// <summary>Luz de proyectiles, explosiones y particulas sobre torres y enemigos (BattleUnitLightLayer).</summary>
        internal static void DrawUnitLight()
        {
            if (!Enabled || !ParticleLighting.Ready) return;
            CCApplication app = CCApplication.sharedApplication();
            using (new DrawScope(app.basicEffect, app.GraphicsDevice))
                ParticleLighting.DrawUnits(app.basicEffect, app.GraphicsDevice, ModulateAddBlend);
        }

        /// <summary>Haz de luna o sol sobre torres y enemigos (BattleBeamLayer).</summary>
        internal static void DrawBeams()
        {
            if (!Enabled) return;
            CCApplication app = CCApplication.sharedApplication();
            using (new DrawScope(app.basicEffect, app.GraphicsDevice))
                WorldAtmosphere.DrawBeams(app.basicEffect, app.GraphicsDevice);
        }

        private static Color Scaled(Color c, float k)
        {
            Vector3 v = c.ToVector3() * k;
            return new Color(Math.Min(v.X, 1f), Math.Min(v.Y, 1f), Math.Min(v.Z, 1f), 1f);
        }

        /// <summary>Paso del suelo: ambiente multiplicado + luces que rebotan con el color del suelo.</summary>
        internal static void DrawGround(CCNode board)
        {
            if (!LightsCollected) CollectLights(board);
            LightsCollected = false;
            bool map = ParticleLighting.Ready; // con mapa, las luces dinamicas ya van dentro de el
            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            EnsureTextures(gd);
            using (new DrawScope(app.basicEffect, gd))
            {
                BasicEffect fx = app.basicEffect;
                // 1) Suelo x ambiente (el quad cubre de sobra el tablero, tambien inclinado en 2.5D).
                gd.BlendState = MultiplyBlend;
                // Con el escenario horneado este pase ya va dentro de la textura (y lo que se dibuja entre medias,
                // props y camino, se tine con el mismo factor): una pasada a pantalla completa menos.
                if (!StaticMapBake.AmbientFolded)
                    Quad(fx, gd, s_white, -800f, -500f, 1600f, 1100f, new Color(GroundAmbient)); // cubre tambien el overscan 2.5D

                // 2) Suelo + suelo x luz  (la luz se tine del color del suelo: rebote). Todas las luces en UNA draw call
                //    (mismo orden de mezcla que antes) y con un dodecagono en vez de un cuadrado: las esquinas que se
                //    quitan valen 0 en la textura radial, asi que el resultado es el mismo con un 20 % menos de pixeles.
                gd.BlendState = ModulateAddBlend;
                float lScale = DisplayManager.Settings.LightingScale;
                float k = (GroundLightStrength * lScale) / Math.Max(0.2f, (GroundAmbient.X + GroundAmbient.Y + GroundAmbient.Z) / 3f);
                BeginDiscs();
                foreach (PointLight2D l in Lights)
                    if (!map || !l.Dynamic) AddDisc(l.Position.X, l.Position.Y, l.Radius, Scaled(l.LightColor, l.Intensity * k * 0.5f));
                FlushDiscs(fx, gd, s_radial);

                // 3) Un poco de luz pura, para que se vea tambien sobre zonas muy oscuras, y 4) nucleo caliente (el
                //    "bloom sutil" de LightingEffect.fx, ver HotCore): misma mezcla aditiva, una sola draw call.
                gd.BlendState = AddBlend;
                BeginDiscs();
                foreach (PointLight2D l in Lights)
                    if (!map || !l.Dynamic) AddDisc(l.Position.X, l.Position.Y, l.Radius, Scaled(l.LightColor, l.Intensity * GroundGlowStrength * lScale));
                foreach (PointLight2D l in Lights)
                {
                    if (map && l.Dynamic) continue;
                    if (HotCore(l, k, out float r, out Color core)) AddDisc(l.Position.X, l.Position.Y, r, core);
                }
                FlushDiscs(fx, gd, s_radial);

                // Sombras de nubes y mancha de luna o sol. Despues de las luces de las torres y antes del mapa de
                // proyectiles y explosiones, que lucen encima sin atenuarse.
                WorldAtmosphere.DrawGround(fx, gd, ModulateAddBlend);

                // 5) Mapa de luz de proyectiles, explosiones y particulas.
                ParticleLighting.DrawGround(fx, gd, ModulateAddBlend, AddBlend);
            }
            TintActive = true;
        }

        /// <summary>Solo el paso 1 de DrawGround (suelo x ambiente), para hornearlo con el escenario estatico.</summary>
        internal static void DrawAmbientForBake()
        {
            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            EnsureTextures(gd);
            using (new DrawScope(app.basicEffect, gd))
            {
                gd.BlendState = MultiplyBlend;
                Quad(app.basicEffect, gd, s_white, -800f, -500f, 1600f, 1100f, new Color(GroundAmbient));
            }
        }

        /// <summary>Nucleo caliente de una luz (mismo calculo que el paso 4 de DrawGround). False si no tiene.</summary>
        private static bool HotCore(PointLight2D l, float k, out float r, out Color color)
        {
            r = 0f; color = default;
            Vector3 src = l.LightColor.ToVector3() * (l.Intensity * k * 0.5f);
            Vector3 peak = GroundAmbient * (Vector3.One + src);
            float lumPeak = Luminance(peak), lumAmb = Luminance(GroundAmbient);
            if (lumPeak <= HotThreshold) return false;
            Vector3 excess = Vector3.Max(peak - new Vector3(HotThreshold), Vector3.Zero) * HotGain;
            float fAtThreshold = (HotThreshold - lumAmb) / Math.Max(1e-3f, lumPeak - lumAmb);
            float d = CoreDistance(fAtThreshold);
            if (d <= 0.02f) return false;
            r = l.Radius * d * 1.3f;
            color = new Color(Math.Min(excess.X, 1f), Math.Min(excess.Y, 1f), Math.Min(excess.Z, 1f), 1f);
            return true;
        }

        // ------------------------------------------------------------------ discos de luz agrupados

        /// <summary>Lados del poligono que sustituye al cuadrado de cada luz. Con apotema 1 el dodecagono queda
        /// dentro del cuadrado y contiene todo el circulo de radio 1 (fuera de el la textura radial vale 0):
        /// un 19,6 % menos de pixeles por luz con exactamente el mismo resultado.</summary>
        private const int DiscSides = 12;
        private static readonly Vector2[] s_discUnit = BuildDiscUnit();
        private static VertexPositionColorTexture[] s_discVerts = new VertexPositionColorTexture[DiscSides * 64];
        private static short[] s_discIdx = BuildDiscIndices(64);
        private static int s_discCount;

        private static Vector2[] BuildDiscUnit()
        {
            var v = new Vector2[DiscSides];
            float R = 1f / (float)Math.Cos(Math.PI / DiscSides);
            for (int i = 0; i < DiscSides; i++)
            {
                double a = (i + 0.5) * 2.0 * Math.PI / DiscSides;
                v[i] = new Vector2((float)Math.Cos(a) * R, (float)Math.Sin(a) * R);
            }
            return v;
        }

        private static short[] BuildDiscIndices(int discs)
        {
            var idx = new short[discs * (DiscSides - 2) * 3];
            int n = 0;
            for (int d = 0; d < discs; d++)
            {
                int b = d * DiscSides;
                for (int k = 1; k < DiscSides - 1; k++)
                {
                    idx[n++] = (short)b; idx[n++] = (short)(b + k); idx[n++] = (short)(b + k + 1);
                }
            }
            return idx;
        }

        private static void BeginDiscs() => s_discCount = 0;

        /// <summary>Equivale a Quad(x - r, y - r, x + r, y + r): mismas UV en cada punto del plano.</summary>
        private static void AddDisc(float x, float y, float r, Color c)
        {
            if ((s_discCount + 1) * DiscSides > s_discVerts.Length)
            {
                int discs = s_discCount * 2;
                Array.Resize(ref s_discVerts, discs * DiscSides);
                s_discIdx = BuildDiscIndices(discs);
            }
            int b = s_discCount * DiscSides;
            for (int i = 0; i < DiscSides; i++)
            {
                Vector2 u = s_discUnit[i];
                s_discVerts[b + i] = new VertexPositionColorTexture(new Vector3(x + u.X * r, y + u.Y * r, 0f), c,
                    new Vector2(0.5f + u.X * 0.5f, 0.5f - u.Y * 0.5f));
            }
            s_discCount++;
        }

        private static void FlushDiscs(BasicEffect fx, GraphicsDevice gd, Texture2D tex)
        {
            if (s_discCount == 0) return;
            fx.Texture = tex;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_discVerts, 0, s_discCount * DiscSides,
                    s_discIdx, 0, s_discCount * (DiscSides - 2));
            }
            s_discCount = 0;
        }

        /// <summary>Umbral y ganancia del "bloom sutil" de LightingEffect.fx.</summary>
        public const float HotThreshold = 0.8f;
        public const float HotGain = 0.4f;

        private static float Luminance(Vector3 c) => Vector3.Dot(c, new Vector3(0.299f, 0.587f, 0.114f));

        /// <summary>Distancia normalizada (0..1) a la que la caida smoothstep(1 - d) vale f.</summary>
        private static float CoreDistance(float f)
        {
            if (f <= 0f) return 1f;
            if (f >= 1f) return 0f;
            float lo = 0f, hi = 1f;
            for (int i = 0; i < 16; i++)
            {
                float mid = (lo + hi) * 0.5f;
                float a = 1f - mid;
                if (a * a * (3f - 2f * a) > f) lo = mid; else hi = mid;
            }
            return lo;
        }

        /// <summary>Paso final: halos aditivos sobre torres y proyectiles; termina el tinte de sprites.</summary>
        internal static void DrawGlow()
        {
            TintActive = false;
            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            EnsureTextures(gd);
            using (new DrawScope(app.basicEffect, gd))
            {
                BasicEffect fx = app.basicEffect;
                gd.BlendState = AddBlend;
                // Todos los halos en una sola draw call.
                float lScale = DisplayManager.Settings.LightingScale;
                BeginDiscs();
                foreach (PointLight2D l in Lights)
                    AddDisc(l.Position.X, l.Position.Y, l.Radius * 0.55f, Scaled(l.LightColor, l.Intensity * HaloStrength * lScale));
                FlushDiscs(fx, gd, s_radial);
            }
        }
    }
}

namespace DemonDefence
{
    /// <summary>Justo encima del mapa: ilumina el suelo y activa el tinte de rebote de los sprites.</summary>
    internal class BattleLightLayer : CCNode
    {
        public override void draw()
        {
            if (!DemonDefencePC.DynamicLighting.Enabled || parent == null) return;
            DemonDefencePC.DynamicLighting.DrawGround(parent);
        }
    }

    /// <summary>Haz de luz del mundo: encima de torres y enemigos, debajo de las particulas y del HUD.</summary>
    internal class BattleBeamLayer : CCNode
    {
        public override void draw() => DemonDefencePC.DynamicLighting.DrawBeams();
    }

    /// <summary>Encima de torres y enemigos, por debajo del selector de torres y del HUD.</summary>
    internal class BattleGlowLayer : CCNode
    {
        public override void draw()
        {
            if (!DemonDefencePC.DynamicLighting.Enabled) return;
            DemonDefencePC.DynamicLighting.DrawGlow();
        }
    }
}
