// Profundidad de campo cinematografica 2.5D en los 4 bordes (arriba, abajo, izquierda y derecha)
// con proteccion estricta de nitidez en el plano de juego (torres, camino y sprinters).
//
//  1. La escena se reduce a media resolucion (W/2 x H/2) y se desenfoca con un gaussiano separable
//     de 7 muestras en 2 pasadas (radio notable para que la profundidad se sienta de verdad).
//  2. Composicion en UNA sola draw call mediante una malla 2D (24x16) cuyo alfa por vertice es
//     el Circulo de Confusion (CoC):
//       - Zona central jugable (superelipse dentro de GameRect): CoC = 0 -> 100 % nitido 1:1.
//       - Los 4 bordes (horizonte superior, primer plano inferior y margenes laterales 2.5D):
//         transicion quintica suave hacia un desenfoque diorama cinematografico.
// Cero shaders compilados y cero allocations por frame (funciona identico en PC y Android).
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class DepthOfField
    {
        private const int GridCols = 24;
        private const int GridRows = 16;

        private static RenderTarget2D s_half, s_blurA, s_blurB;
        private static SpriteBatch s_sb;
        private static BasicEffect s_fx;
        private static readonly VertexPositionColorTexture[] s_mesh = new VertexPositionColorTexture[(GridCols + 1) * (GridRows + 1)];
        private static readonly short[] s_meshIdx = BuildMeshIndices();

        // Pesos gaussianos (sigma ~1,7) de las 7 muestras, suman 1.
        private static readonly float[] Weights = { 0.0702f, 0.1311f, 0.1907f, 0.2160f, 0.1907f, 0.1311f, 0.0702f };

        private static readonly BlendState AddRgb = new BlendState
        {
            ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.One,
            AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One,
            ColorWriteChannels = ColorWriteChannels.Red | ColorWriteChannels.Green | ColorWriteChannels.Blue,
        };

        private static readonly BlendState CopyRgb = new BlendState
        {
            ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.Zero,
            AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One,
            ColorWriteChannels = ColorWriteChannels.Red | ColorWriteChannels.Green | ColorWriteChannels.Blue,
        };

        public static DofMode Mode => LoadGovernor.SkipBlur ? DofMode.Off : DisplayManager.Settings.DepthOfField;

        /// <summary>Lo llama Camera25D cuando termina de dibujarse el mundo (antes del selector y el HUD).</summary>
        public static void Apply()
        {
            float dofScale = DisplayManager.Settings.DofScale;
            if (Mode == DofMode.Off || dofScale <= 0.01f || !Camera25D.TiltedThisFrame) return;
            RenderTarget2D scene = DisplayManager.CurrentSceneTarget;
            if (scene == null) return;
            GraphicsDevice gd = cocos2d.CCApplication.sharedApplication().GraphicsDevice;
            s_sb ??= new SpriteBatch(gd);

            int hw = Math.Max(1, scene.Width / 2), hh = Math.Max(1, scene.Height / 2);
            Ensure(gd, ref s_half, hw, hh);
            Ensure(gd, ref s_blurA, hw, hh);
            Ensure(gd, ref s_blurB, hw, hh);

            bool cinematic = Mode == DofMode.Cinematic;

            // 1) Reduccion a media resolucion (cubre los 4 bordes del lienzo 2.5D).
            gd.SetRenderTarget(s_half);
            gd.Clear(Color.Black);
            s_sb.Begin(SpriteSortMode.Immediate, CopyRgb, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            s_sb.Draw(scene, new Rectangle(0, 0, hw, hh), Color.White);
            s_sb.End();

            // 2) Desenfoque gaussiano separable de 2 etapas escalado por el medidor de profundidad de campo.
            float radiusMul = 0.55f + 0.55f * dofScale;
            float step1 = (cinematic ? 2.0f : 1.45f) * radiusMul;
            float step2 = (cinematic ? 3.8f : 2.55f) * radiusMul;
            BlurPass(gd, s_half, s_blurA, new Vector2(step1, 0f));
            BlurPass(gd, s_blurA, s_blurB, new Vector2(0f, step1));
            BlurPass(gd, s_blurB, s_blurA, new Vector2(step2, 0f));
            BlurPass(gd, s_blurA, s_blurB, new Vector2(0f, step2));

            // 3) Composicion 2D sobre la escena (centro jugable CoC = 0, 4 bordes con profundidad real).
            RenderTarget2D finish = DisplayManager.FinishWithoutMsaa(gd, s_sb);
            if (finish == scene) gd.SetRenderTarget(scene);
            Composite(gd, finish.Width, finish.Height, cinematic);

            // Restaurar estados para cocos2d (selector de torres y HUD).
            gd.BlendState = BlendState.AlphaBlend;
            gd.DepthStencilState = DepthStencilState.None;
            gd.RasterizerState = RasterizerState.CullNone;
            gd.SamplerStates[0] = DisplayManager.SceneSampler;
        }

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_half);
            GpuResources.Drop(ref s_blurA);
            GpuResources.Drop(ref s_blurB);
        }

        private static void BlurPass(GraphicsDevice gd, Texture2D src, RenderTarget2D dst, Vector2 stepTexels)
        {
            gd.SetRenderTarget(dst);
            gd.Clear(Color.Black);
            var dest = new Rectangle(0, 0, dst.Width, dst.Height);
            s_sb.Begin(SpriteSortMode.Deferred, AddRgb, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            for (int i = 0; i < Weights.Length; i++)
            {
                float o = i - 3;
                var srcRect = new Rectangle((int)(stepTexels.X * o), (int)(stepTexels.Y * o), src.Width, src.Height);
                s_sb.Draw(src, dest, srcRect, Color.White * Weights[i]);
            }
            s_sb.End();
        }

        private static short[] BuildMeshIndices()
        {
            var idx = new short[GridCols * GridRows * 6];
            int k = 0;
            int stride = GridCols + 1;
            for (int r = 0; r < GridRows; r++)
            {
                for (int c = 0; c < GridCols; c++)
                {
                    int v0 = r * stride + c;
                    int v1 = v0 + 1;
                    int v2 = v0 + stride;
                    int v3 = v2 + 1;
                    idx[k++] = (short)v0; idx[k++] = (short)v1; idx[k++] = (short)v2;
                    idx[k++] = (short)v2; idx[k++] = (short)v1; idx[k++] = (short)v3;
                }
            }
            return idx;
        }

        /// <summary>CoC 2D en pixeles del RenderTarget: 0 en el plano jugable central (torres, camino y sprinters),
        /// y transicion suave hacia los 4 bordes (arriba, abajo, izquierda y derecha).</summary>
        private static float CocAtTarget(float px, float py, float w, float h, bool cinematic)
        {
            // Area jugable dentro del RenderTarget (respeta overscan 2.5D).
            float ss = DisplayManager.Supersample;
            Rectangle dest = DisplayManager.Destination;
            Rectangle game = DisplayManager.GameRect;
            float gx = (game.X - dest.X) * ss;
            float gy = (game.Y - dest.Y) * ss;
            float gw = Math.Max(1f, game.Width * ss);
            float gh = Math.Max(1f, game.Height * ss);

            float cx = gx + gw * 0.5f;
            float cy = gy + gh * 0.52f; // ligero sesgo hacia abajo para proteger el tablero bajo la barra HUD

            // Coordenadas normalizadas respecto al tablero jugable (0 centro, 1 borde del tablero, >1 entorno 2.5D).
            float nx = Math.Abs(px - cx) / (gw * 0.5f);
            float ny = Math.Abs(py - cy) / (gh * 0.5f);

            // Zona protegida de nitidez (superelipse: protege esquinas del tablero donde van torres y camino).
            float rx = nx / 0.80f;
            float ry = ny / 0.72f;
            float radial = (float)Math.Pow(rx * rx * rx * rx + ry * ry * ry * ry, 0.25);

            // Fuerza adicional en bordes superior/inferior (inclinacion 2.5D) y laterales (entorno diorama).
            float edgeStart = 0.88f;
            float edgeFull = cinematic ? 1.24f : 1.32f;
            float t = MathHelper.Clamp((radial - edgeStart) / (edgeFull - edgeStart), 0f, 1f);
            t = t * t * t * (t * (t * 6f - 15f) + 10f); // smootherstep quintico

            float maxCoc = MathHelper.Clamp((cinematic ? 0.96f : 0.84f) * DisplayManager.Settings.DofScale, 0f, 0.98f);
            // En el borde superior lejano se acentua un poco mas para reforzar la perspectiva 2.5D.
            float farBoost = py < cy ? 1.0f : 0.92f;
            return MathHelper.Clamp(t * maxCoc * farBoost, 0f, maxCoc);
        }

        private static void Composite(GraphicsDevice gd, int w, int h, bool cinematic)
        {
            if (s_fx == null)
            {
                s_fx = new BasicEffect(gd) { TextureEnabled = true, VertexColorEnabled = true, LightingEnabled = false };
            }
            s_fx.World = Matrix.Identity;
            s_fx.View = Matrix.Identity;
            s_fx.Projection = Matrix.CreateOrthographicOffCenter(0, w, h, 0, 0f, 1f);
            s_fx.Texture = s_blurB;

            int n = 0;
            for (int r = 0; r <= GridRows; r++)
            {
                float v = r / (float)GridRows;
                float py = v * h;
                for (int c = 0; c <= GridCols; c++)
                {
                    float u = c / (float)GridCols;
                    float px = u * w;
                    float a = CocAtTarget(px, py, w, h, cinematic);
                    var col = new Color(a, a, a, a);
                    s_mesh[n++] = new VertexPositionColorTexture(new Vector3(px, py, 0f), col, new Vector2(u, v));
                }
            }

            gd.BlendState = BlendState.AlphaBlend;
            gd.SamplerStates[0] = SamplerState.LinearClamp;
            gd.RasterizerState = RasterizerState.CullNone;
            gd.DepthStencilState = DepthStencilState.None;
            foreach (EffectPass pass in s_fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_mesh, 0, s_mesh.Length, s_meshIdx, 0, GridCols * GridRows * 2);
            }
        }

        private static void Ensure(GraphicsDevice gd, ref RenderTarget2D rt, int w, int h)
        {
            if (rt != null && !rt.IsDisposed && rt.Width == w && rt.Height == h) return;
            rt?.Dispose();
            rt = new RenderTarget2D(gd, w, h, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.DiscardContents);
        }
    }
}
