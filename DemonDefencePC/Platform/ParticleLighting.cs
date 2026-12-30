// Mapa de luz dinamico 2D: cada proyectil, explosion y particula de energia proyecta una luz radial suave.
//
//  1. Antes de dibujar la escena (BuildMap) se pintan todas las luces en un RenderTarget pequeno (640x360) que
//     cubre el tablero y sus margenes EN COORDENADAS DEL TABLERO. Una sola draw call, sin cambiar de RenderTarget
//     a mitad de la escena.
//  2. Se suman con mezcla "pantalla" (s + d - s*d): muchas luces juntas se acercan a 1 sin pasarse, asi que una
//     oleada llena de explosiones conserva el color en vez de quemarse en blanco.
//  3. DrawGround: suelo x (1 + luz), debajo de las unidades. DrawUnits: lo mismo, mas flojo, sobre torres y enemigos, y
//     luz pura por encima de la sombra de las nubes. Las dos van por debajo de las particulas, del selector de torres y del HUD.
//
// Al estar en coordenadas del tablero se inclina con la camara 2.5D. No usa shaders compilados (igual en PC y Android)
// ni reserva memoria por frame. Es solo dibujo: no lee ni escribe nada de la logica del juego.
using System;
using cocos2d;
using DemonDefence;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class ParticleLighting
    {
        // ---- ajustes de aspecto ----
        /// <summary>Cuanto ilumina el mapa el suelo (1 = duplica el brillo donde la luz es maxima).</summary>
        public const float GroundStrength = 2.6f;
        /// <summary>Luz pura sobre el suelo: tine tambien las zonas casi negras.</summary>
        public const float GroundGlow = 0.20f;
        /// <summary>Luz pura encima de las nubes, sobre suelo y unidades.</summary>
        public const float SkyGlow = 0.26f;
        /// <summary>Cuanto ilumina el mapa a torres y enemigos.</summary>
        public const float UnitStrength = 0.65f;

        /// <summary>Fuerza de proyectiles y explosiones dentro del mapa.</summary>
        public const float BulletAndBlastLight = 0.72f;

        // ---- limites ----
        /// <summary>Tope de luces por frame (pool fijo). Las que no caben se descartan.</summary>
#if ANDROID
        public const int MaxLights = 500;
#else
        public const int MaxLights = 1200;
#endif

        // Zona del tablero que cubre el mapa (el tablero es 0..800 x 0..480) y pixeles del mapa por unidad logica.
        private const float X0 = -240f, Y0 = -120f, X1 = 1040f, Y1 = 600f, TexelsPerUnit = 0.5f;

        private static RenderTarget2D s_map;
        private static BasicEffect s_fx;
        private static readonly VertexPositionColorTexture[] s_verts = new VertexPositionColorTexture[MaxLights * 4];
        private static readonly short[] s_idx = BuildIndices();
        private static int s_count;
        // Zona del mapa con alguna luz: solo ahi se combina con la escena (menos pixeles que pintar).
        private static float s_minX, s_minY, s_maxX, s_maxY;
        private static readonly VertexPositionColorTexture[] s_cover = new VertexPositionColorTexture[4];

        private static readonly BlendState ScreenBlend = new BlendState
        {
            ColorSourceBlend = Blend.InverseDestinationColor, ColorDestinationBlend = Blend.One,
            AlphaSourceBlend = Blend.One, AlphaDestinationBlend = Blend.One
        };

        /// <summary>True si este frame hay mapa de luz listo para combinar con la escena.</summary>
        public static bool Ready { get; private set; }

        /// <summary>Luces dibujadas en el mapa en el ultimo frame (panel F3).</summary>
        public static int LightCount { get; private set; }

        internal static bool HasRoom => s_count < MaxLights;
        internal static int Room => MaxLights - s_count;

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            Ready = false;
            GpuResources.Drop(ref s_map);
        }

        private static short[] BuildIndices()
        {
            var idx = new short[MaxLights * 6];
            for (int i = 0; i < MaxLights; i++)
            {
                int v = i * 4, k = i * 6;
                idx[k] = (short)v; idx[k + 1] = (short)(v + 1); idx[k + 2] = (short)(v + 2);
                idx[k + 3] = (short)(v + 2); idx[k + 4] = (short)(v + 1); idx[k + 5] = (short)(v + 3);
            }
            return idx;
        }

        /// <summary>Anade una luz radial al mapa del frame. rgb ya va multiplicado por su intensidad.</summary>
        internal static void Add(float x, float y, float radius, Vector3 rgb)
        {
            if (s_count >= MaxLights) return;
            // Escrito en positivo: una posicion no valida (NaN) tambien se descarta y no estropea la zona iluminada.
            if (!(x + radius >= X0 && x - radius <= X1 && y + radius >= Y0 && y - radius <= Y1)) return;
            s_minX = Math.Min(s_minX, x - radius); s_maxX = Math.Max(s_maxX, x + radius);
            s_minY = Math.Min(s_minY, y - radius); s_maxY = Math.Max(s_maxY, y + radius);
            var c = new Color(Math.Min(rgb.X, 1f), Math.Min(rgb.Y, 1f), Math.Min(rgb.Z, 1f), 1f);
            int o = s_count++ * 4;
            s_verts[o] = new VertexPositionColorTexture(new Vector3(x - radius, y - radius, 0f), c, new Vector2(0f, 1f));
            s_verts[o + 1] = new VertexPositionColorTexture(new Vector3(x + radius, y - radius, 0f), c, new Vector2(1f, 1f));
            s_verts[o + 2] = new VertexPositionColorTexture(new Vector3(x - radius, y + radius, 0f), c, new Vector2(0f, 0f));
            s_verts[o + 3] = new VertexPositionColorTexture(new Vector3(x + radius, y + radius, 0f), c, new Vector2(1f, 0f));
        }

        /// <summary>Se llama una vez por frame ANTES de empezar la escena.</summary>
        public static void BuildMap(GraphicsDevice gd)
        {
            Ready = false;
            s_count = 0;
            LightCount = 0;
            s_minX = X1; s_minY = Y1; s_maxX = X0; s_maxY = Y0;
            DynamicLighting.LightsCollected = false;
            BattleScene board = BattleScene.current;
            if (!DynamicLighting.Enabled || !VfxParticleSystem.Enabled || board == null || !board.isRunning) return;

            DynamicLighting.CollectLights(board);
            DynamicLighting.LightsCollected = true;
            // Primero lo importante (explosiones y proyectiles); el sitio que quede es para las particulas sueltas.
            foreach (PointLight2D l in DynamicLighting.Lights)
                if (l.Dynamic) Add(l.Position.X, l.Position.Y, l.Radius, l.LightColor.ToVector3() * (l.Intensity * BulletAndBlastLight));
            VfxParticleSystem.AddParticleLights();
            LightCount = s_count;
            if (s_count == 0) return;

            int w = (int)((X1 - X0) * TexelsPerUnit), h = (int)((Y1 - Y0) * TexelsPerUnit);
            if (s_map == null || s_map.IsDisposed)
                s_map = new RenderTarget2D(gd, w, h, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.DiscardContents);
            if (s_fx == null || s_fx.IsDisposed)
                s_fx = new BasicEffect(gd)
                {
                    TextureEnabled = true, VertexColorEnabled = true, LightingEnabled = false,
                    World = Matrix.Identity, View = Matrix.Identity,
                    Projection = Matrix.CreateOrthographicOffCenter(X0, X1, Y0, Y1, -1f, 1f)
                };

            gd.SetRenderTarget(s_map);
            gd.Clear(Color.Black);
            gd.BlendState = ScreenBlend;
            gd.DepthStencilState = DepthStencilState.None;
            gd.RasterizerState = RasterizerState.CullNone;
            s_fx.Texture = DynamicLighting.RadialTexture(gd);
            foreach (EffectPass pass in s_fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.SamplerStates[0] = SamplerState.LinearClamp;
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_verts, 0, s_count * 4, s_idx, 0, s_count * 2);
            }
            gd.SetRenderTarget(null); // BeginScene activa a continuacion el RenderTarget de la escena
            Ready = true;
        }

        /// <summary>Combina el mapa con el suelo (lo llama DynamicLighting.DrawDynamicGround, dentro de su DrawScope).</summary>
        internal static void DrawGround(BasicEffect fx, GraphicsDevice gd, BlendState modulateAdd, BlendState add)
        {
            if (!Ready) return;
            float s = DisplayManager.Settings.LightingScale * DynamicLighting.GroundBalance;
            gd.BlendState = modulateAdd;
            Modulate(fx, gd, GroundStrength * s);
            gd.BlendState = add;
            Cover(fx, gd, GroundGlow * s);
        }

        /// <summary>Ilumina torres y enemigos ya dibujados (y otro poco el suelo que tienen debajo).</summary>
        internal static void DrawUnits(BasicEffect fx, GraphicsDevice gd, BlendState modulateAdd, BlendState add)
        {
            if (!Ready) return;
            gd.BlendState = modulateAdd;
            float s = DisplayManager.Settings.LightingScale;
            Modulate(fx, gd, UnitStrength * s);
            gd.BlendState = add;
            Cover(fx, gd, SkyGlow * s * DynamicLighting.GroundBalance);
        }

        // La mezcla "destino + destino x luz" no pasa de x2 por pasada: con mas fuerza se reparte en varias.
        private static void Modulate(BasicEffect fx, GraphicsDevice gd, float strength)
        {
            for (int pass = 0; pass < 3 && strength > (pass == 0 ? 0.02f : 0.12f); pass++) // un resto minimo no justifica otra pasada
            {
                Cover(fx, gd, Math.Min(strength, 1f));
                strength -= 1f;
            }
        }

        private static void Cover(BasicEffect fx, GraphicsDevice gd, float k)
        {
            k = MathHelper.Clamp(k, 0f, 1f);
            var c = new Color(k, k, k, 1f);
            float x0 = Math.Max(X0, s_minX), x1 = Math.Min(X1, s_maxX), y0 = Math.Max(Y0, s_minY), y1 = Math.Min(Y1, s_maxY);
            if (x1 <= x0 || y1 <= y0) return;
            float u0 = (x0 - X0) / (X1 - X0), u1 = (x1 - X0) / (X1 - X0), v0 = (Y1 - y1) / (Y1 - Y0), v1 = (Y1 - y0) / (Y1 - Y0);
            s_cover[0] = new VertexPositionColorTexture(new Vector3(x0, y0, 0f), c, new Vector2(u0, v1));
            s_cover[1] = new VertexPositionColorTexture(new Vector3(x1, y0, 0f), c, new Vector2(u1, v1));
            s_cover[2] = new VertexPositionColorTexture(new Vector3(x0, y1, 0f), c, new Vector2(u0, v0));
            s_cover[3] = new VertexPositionColorTexture(new Vector3(x1, y1, 0f), c, new Vector2(u1, v0));
            fx.Texture = s_map;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_cover, 0, 4, s_idx, 0, 2);
            }
        }
    }
}

namespace DemonDefence
{
    /// <summary>Encima de torres y enemigos, debajo de las particulas, del selector de torres y del HUD.</summary>
    internal class BattleUnitLightLayer : CCNode
    {
        public override void draw() => DemonDefencePC.DynamicLighting.DrawUnitLight();
    }
}
