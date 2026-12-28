// Post-procesado opcional (opcion "Bloom y vineta"): resplandor suave y vineta sutil.
// Hecho solo con SpriteBatch y estados de mezcla (sin shaders compilados):
//   1. Paso de brillo: escena reducida a 1/4 menos un umbral (mezcla ReverseSubtract), asi solo
//      sobrevive lo que es mas claro que el umbral.
//   2. Desenfoque: reduccion a 1/8 con filtrado lineal y dos pasadas de 4 muestras desplazadas.
//   3. Composicion: se suma (aditivo) sobre la imagen final y se reescala con filtrado lineal.
//   4. Vineta: textura radial generada en codigo, negra y semitransparente en los bordes.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class PostProcess
    {
        /// <summary>Umbral calibrado para Bloom cinematografico realista (+20 % intensidad):
        /// resplandecen emisivos, fuego, laser, impactos y reflejos sin lavar el contraste 2.5D.</summary>
        public const float Threshold = 0.64f;

        /// <summary>Intensidad del halo cercano (1/4) y del halo amplio suave (1/8), +20 % reforzado.</summary>
        public const float BloomTightIntensity = 0.46f;
        public const float BloomWideIntensity = 0.56f;

        /// <summary>Oscurecimiento maximo de la vineta calibrada en las esquinas extremas.</summary>
        public const float VignetteStrength = 0.30f;

        private static RenderTarget2D s_half, s_quarter, s_blurA, s_blurB;
        private static readonly Vector2[] s_taps = new Vector2[4];
        private static Texture2D s_pixel, s_vignette;

        // dest - src: resta un gris constante a la escena (umbral), sin tocar el alfa.
        private static readonly BlendState s_subtract = new BlendState
        {
            ColorBlendFunction = BlendFunction.ReverseSubtract,
            ColorSourceBlend = Blend.One,
            ColorDestinationBlend = Blend.One,
            AlphaBlendFunction = BlendFunction.Add,
            AlphaSourceBlend = Blend.Zero,
            AlphaDestinationBlend = Blend.One,
        };

        private static RenderTarget2D Ensure(GraphicsDevice gd, ref RenderTarget2D rt, int w, int h)
        {
            w = Math.Max(1, w);
            h = Math.Max(1, h);
            if (rt == null || rt.IsDisposed || rt.Width != w || rt.Height != h)
            {
                rt?.Dispose();
                rt = new RenderTarget2D(gd, w, h, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.DiscardContents);
            }
            return rt;
        }

        private static void Blit(GraphicsDevice gd, SpriteBatch sb, Texture2D src, RenderTarget2D dst)
        {
            gd.SetRenderTarget(dst);
            gd.Clear(Color.Black);
            sb.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(src, new Rectangle(0, 0, dst.Width, dst.Height), Color.White);
            sb.End();
        }

        /// <summary>Desenfoque barato: 4 copias desplazadas en diagonal, cada una al 25 %, sumadas.</summary>
        private static void Blur(GraphicsDevice gd, SpriteBatch sb, Texture2D src, RenderTarget2D dst, float texels)
        {
            gd.SetRenderTarget(dst);
            gd.Clear(Color.Black);
            // Deferred: las 4 muestras salen en una sola draw call, en el mismo orden.
            sb.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            float sx = texels * dst.Width / src.Width;
            float sy = texels * dst.Height / src.Height;
            s_taps[0] = new Vector2(-sx, -sy); s_taps[1] = new Vector2(sx, -sy); s_taps[2] = new Vector2(-sx, sy); s_taps[3] = new Vector2(sx, sy);
            var scale = new Vector2((float)dst.Width / src.Width, (float)dst.Height / src.Height);
            for (int i = 0; i < 4; i++)
                sb.Draw(src, s_taps[i], null, Color.White * 0.25f, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            sb.End();
        }

        /// <summary>Calcula el resplandor a partir de la escena. Se llama antes de pasar al backbuffer.</summary>
        public static void PrepareBloom(GraphicsDevice gd, SpriteBatch sb, RenderTarget2D scene)
        {
            if (scene == null) return;
            EnsurePixel(gd);
            Ensure(gd, ref s_half, scene.Width / 2, scene.Height / 2);
            Ensure(gd, ref s_quarter, scene.Width / 4, scene.Height / 4);
            Ensure(gd, ref s_blurA, scene.Width / 8, scene.Height / 8);
            Ensure(gd, ref s_blurB, scene.Width / 8, scene.Height / 8);

            Blit(gd, sb, scene, s_half);
            Blit(gd, sb, s_half, s_quarter);

            // Umbral alto: quarter = max(quarter - Threshold, 0)
            sb.Begin(SpriteSortMode.Immediate, s_subtract, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_pixel, new Rectangle(0, 0, s_quarter.Width, s_quarter.Height), new Color(Threshold, Threshold, Threshold, 0f));
            sb.End();

            // Caida suave progresiva (halo amplio en 1/8) manteniendo s_quarter para el nucleo cercano.
            Blur(gd, sb, s_quarter, s_blurA, 1.35f);
            Blur(gd, sb, s_blurA, s_blurB, 2.25f);
            if (DisplayManager.Settings.RenderProfile == RenderQualityProfile.Ultra)
                Blur(gd, sb, s_blurB, s_blurA, 3.1f);
            else
                Blur(gd, sb, s_blurB, s_blurA, 2.6f);
        }

        /// <summary>True si el resplandor de este frame ya se sumo al mundo, por debajo del HUD.</summary>
        public static bool WorldBloomDone;
        private static SpriteBatch s_sb;

        /// <summary>Resplandor de la batalla: se suma al mundo ya dibujado ANTES del selector de torres y del HUD, que
        /// quedan nitidos por encima. En los menus se sigue aplicando al final del frame.</summary>
        public static void ApplyWorldBloom()
        {
            if (!DisplayManager.Settings.Bloom || DisplayManager.CurrentSceneTarget == null) return;
            GraphicsDevice gd = cocos2d.CCApplication.sharedApplication().GraphicsDevice;
            s_sb ??= new SpriteBatch(gd);
            RenderTarget2D scene = DisplayManager.FinishWithoutMsaa(gd, s_sb);
            PrepareBloom(gd, s_sb, scene);
            gd.SetRenderTarget(scene);
            var all = new Rectangle(0, 0, scene.Width, scene.Height);
            AddBloom(s_sb, all);
            // Vineta tambien antes del HUD (sus esquinas no se oscurecen); la luz de ambiente del mundo ya trae la suya.
            if (!WorldAtmosphere.TakeDrawn()) DrawVignette(gd, s_sb, all);
            // Estados que espera cocos2d para seguir dibujando.
            gd.BlendState = BlendState.AlphaBlend;
            gd.DepthStencilState = DepthStencilState.None;
            gd.RasterizerState = RasterizerState.CullNone;
            gd.SamplerStates[0] = DisplayManager.SceneSampler;
            WorldBloomDone = true;
        }

        private static void AddBloom(SpriteBatch sb, Rectangle destination)
        {
            if (s_quarter == null || s_quarter.IsDisposed) return;
            sb.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_quarter, destination, Color.White * BloomTightIntensity);
            if (s_blurA != null && !s_blurA.IsDisposed)
                sb.Draw(s_blurA, destination, Color.White * BloomWideIntensity);
            sb.End();
        }

        /// <summary>Suma el resplandor realista (doble radio) y aplica la vineta calibrada sin lavar el contraste 2.5D.</summary>
        public static void Composite(GraphicsDevice gd, SpriteBatch sb, Rectangle destination)
        {
            if (WorldBloomDone) return; // en batalla ya se aplicaron al mundo, por debajo del HUD
            AddBloom(sb, destination);
            DrawVignette(gd, sb, destination);
        }

        private static void DrawVignette(GraphicsDevice gd, SpriteBatch sb, Rectangle destination)
        {
            EnsureVignette(gd);
            // En 2.5D con overscan se atenua para enmarcar solo los bordes exteriores sin oscurecer el tablero jugable.
            float vigAlpha = DisplayManager.Overscan ? 0.65f : 1.0f;
            sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            sb.Draw(s_vignette, destination, Color.White * vigAlpha);
            sb.End();
        }

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_half);
            GpuResources.Drop(ref s_quarter);
            GpuResources.Drop(ref s_blurA);
            GpuResources.Drop(ref s_blurB);
            GpuResources.Drop(ref s_pixel);
            GpuResources.Drop(ref s_vignette);
        }

        private static void EnsurePixel(GraphicsDevice gd)
        {
            if (s_pixel != null && !s_pixel.IsDisposed) return;
            s_pixel = new Texture2D(gd, 1, 1);
            s_pixel.SetData(new[] { Color.White });
        }

        private static void EnsureVignette(GraphicsDevice gd)
        {
            if (s_vignette != null && !s_vignette.IsDisposed) return;
            const int w = 320, h = 192;
            var data = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x + 0.5f) / w * 2f - 1f;
                    float ny = (y + 0.5f) / h * 2f - 1f;
                    float d = (float)Math.Sqrt(nx * nx + ny * ny) / 1.41421356f; // 0 centro, 1 esquina
                    // Inicio en d > 0.62: zona central jugable 100 % libre de oscurecimiento.
                    float t = MathHelper.Clamp((d - 0.62f) / (1f - 0.62f), 0f, 1f);
                    t = t * t * t; // caida cubica suave solo en los bordes
                    float a = t * VignetteStrength;
                    data[y * w + x] = new Color(0f, 0f, 0f, a); // negro premultiplicado
                }
            }
            s_vignette = new Texture2D(gd, w, h);
            s_vignette.SetData(data);
        }
    }
}
