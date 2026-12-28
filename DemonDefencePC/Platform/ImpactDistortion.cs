// Distorsion radial corta al destruir sprinters o rocas.
//
// Diseno sin perdida de nitidez 2.5D:
//  - Pool fijo de 12 ondas simultaneas (~220-280 ms): cero allocations.
//  - Si no hay ninguna onda activa, el coste es 0 y la escena queda 100 % intacta.
//  - Cuando hay ondas activas, solo se dibuja una malla anular localizada alrededor del impacto
//    muestreando la escena ya renderizada con UV desplazadas radialmente (refraccion tipo onda de choque),
//    con alfa = 0 en los bordes interno/externo del anillo: el resto del tablero permanece 1:1 nitido.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class ImpactDistortion
    {
        private const int MaxWaves = 12;
        private const int Segments = 24;
        /// <summary>Alto de la barra superior (unidades logicas): ahi no se deforma nada.</summary>
        private const float HudHeight = 46f;

        private struct Wave
        {
            public Vector2 BoardPos;
            public float Age, Life;
            public float MaxRadius;
            public float Strength;
        }

        private static readonly Wave[] s_waves = new Wave[MaxWaves];
        private static int s_count;

        // Anillo de 3 radios (interior 0%, cresta 100%, exterior 0%) x (Segments + 1)
        private static readonly VertexPositionColorTexture[] s_verts = new VertexPositionColorTexture[(Segments + 1) * 3];
        private static readonly short[] s_indices = BuildRingIndices();
        private static BasicEffect s_fx;

        public static bool HasActiveWaves => s_count > 0;

        private static short[] BuildRingIndices()
        {
            // 2 bandas concentricas (inner->mid, mid->outer) x Segments x 2 triangulos x 3 indices
            var idx = new short[Segments * 12];
            int k = 0;
            for (int i = 0; i < Segments; i++)
            {
                int i0 = i * 3;
                int i1 = (i + 1) * 3;
                // Banda interior -> cresta
                idx[k++] = (short)(i0 + 0); idx[k++] = (short)(i1 + 0); idx[k++] = (short)(i0 + 1);
                idx[k++] = (short)(i0 + 1); idx[k++] = (short)(i1 + 0); idx[k++] = (short)(i1 + 1);
                // Banda cresta -> exterior
                idx[k++] = (short)(i0 + 1); idx[k++] = (short)(i1 + 1); idx[k++] = (short)(i0 + 2);
                idx[k++] = (short)(i0 + 2); idx[k++] = (short)(i1 + 1); idx[k++] = (short)(i1 + 2);
            }
            return idx;
        }

        public static void Clear() => s_count = 0;

        /// <summary>Lanza una onda corta de distorsion radial en coordenadas logicas del tablero (800x480).</summary>
        public static void Spawn(Vector2 boardPos, float maxRadius, float duration, float strength)
        {
            if (DisplayManager.Settings.VfxParticles == VfxQuality.Classic) return;
            if (DisplayManager.Settings.RenderProfile == RenderQualityProfile.Clean60) return;

            int slot = s_count < MaxWaves ? s_count++ : 0;
            s_waves[slot] = new Wave
            {
                BoardPos = boardPos,
                Age = 0f,
                Life = Math.Max(0.12f, duration),
                MaxRadius = maxRadius,
                Strength = strength
            };
        }

        public static void Update(float dt)
        {
            if (s_count == 0 || dt <= 0f) return;
            dt = Math.Min(dt, 0.05f);
            for (int i = 0; i < s_count; )
            {
                s_waves[i].Age += dt;
                if (s_waves[i].Age >= s_waves[i].Life)
                {
                    s_waves[i] = s_waves[--s_count];
                    continue;
                }
                i++;
            }
        }

        /// <summary>Dibuja las ondas de distorsion radial directamente sobre el backbuffer usando la textura de escena.</summary>
        public static void Composite(GraphicsDevice gd, Texture2D scene, Rectangle destination)
        {
            if (s_count == 0 || scene == null || scene.IsDisposed) return;

            if (s_fx == null)
            {
                s_fx = new BasicEffect(gd)
                {
                    TextureEnabled = true,
                    VertexColorEnabled = true,
                    LightingEnabled = false
                };
            }

            var pp = gd.PresentationParameters;
            int bw = Math.Max(1, pp.BackBufferWidth);
            int bh = Math.Max(1, pp.BackBufferHeight);

            s_fx.World = Matrix.Identity;
            s_fx.View = Matrix.Identity;
            s_fx.Projection = Matrix.CreateOrthographicOffCenter(0f, bw, bh, 0f, 0f, 1f);
            s_fx.Texture = scene;

            BlendState prevBlend = gd.BlendState;
            SamplerState prevSampler = gd.SamplerStates[0];
            RasterizerState prevRaster = gd.RasterizerState;
            DepthStencilState prevDepth = gd.DepthStencilState;

            gd.BlendState = BlendState.AlphaBlend;
            gd.SamplerStates[0] = SamplerState.LinearClamp;
            gd.RasterizerState = RasterizerState.CullNone;
            gd.DepthStencilState = DepthStencilState.None;

            Rectangle gameRect = DisplayManager.GameRect;
            float sx = gameRect.Width / (float)DisplayManager.LogicalWidth;
            float sy = gameRect.Height / (float)DisplayManager.LogicalHeight;
            float invDestW = 1f / Math.Max(1f, destination.Width);
            float invDestH = 1f / Math.Max(1f, destination.Height);

            for (int w = 0; w < s_count; w++)
            {
                ref Wave wave = ref s_waves[w];
                float t = MathHelper.Clamp(wave.Age / wave.Life, 0f, 1f);
                float easeOut = 1f - (1f - t) * (1f - t);
                float fade = (1f - t) * (1f - t);

                // Posicion en pantalla (respeta camara 2.5D inclinada o 2D clasica).
                Vector2 screenLogical = Camera25D.TiltedThisFrame
                    ? Camera25D.BoardToScreen(wave.BoardPos)
                    : new Vector2(wave.BoardPos.X, DisplayManager.LogicalHeight - wave.BoardPos.Y);

                float cx = gameRect.X + screenLogical.X * sx;
                float cy = gameRect.Y + screenLogical.Y * sy;

                float radiusPx = Math.Max(8f, wave.MaxRadius * easeOut * sx);
                float ringHalfWidth = Math.Max(6f, radiusPx * 0.28f);
                float rIn = Math.Max(0f, radiusPx - ringHalfWidth);
                float rMid = radiusPx;
                float rOut = radiusPx + ringHalfWidth;
                float aspectY = Camera25D.TiltedThisFrame ? 0.84f : 1.0f;

                // Desplazamiento UV radial en la cresta de la onda (sutil y nítido).
                float dispPx = wave.Strength * fade * sx;
                float crestAlpha = MathHelper.Clamp(0.82f * fade, 0f, 0.85f);
                Color colZero = new Color(0f, 0f, 0f, 0f);
                float hudBottom = gameRect.Y + HudHeight * sy; // la onda se apaga antes de tocar la barra superior

                for (int i = 0; i <= Segments; i++)
                {
                    float ang = i * MathHelper.TwoPi / Segments;
                    float cos = (float)Math.Cos(ang);
                    float sin = (float)Math.Sin(ang);

                    // Interior (sin distorsion, alfa 0)
                    float x0 = cx + cos * rIn;
                    float y0 = cy + sin * rIn * aspectY;
                    Vector2 uv0 = new Vector2(
                        MathHelper.Clamp((x0 - destination.X) * invDestW, 0.001f, 0.999f),
                        MathHelper.Clamp((y0 - destination.Y) * invDestH, 0.001f, 0.999f));

                    // Cresta (refraccion radial hacia afuera, alfa suave)
                    float x1 = cx + cos * rMid;
                    float y1 = cy + sin * rMid * aspectY;
                    Vector2 uv1 = new Vector2(
                        MathHelper.Clamp((x1 - cos * dispPx - destination.X) * invDestW, 0.001f, 0.999f),
                        MathHelper.Clamp((y1 - sin * dispPx * aspectY - destination.Y) * invDestH, 0.001f, 0.999f));

                    // Exterior (sin distorsion, alfa 0)
                    float x2 = cx + cos * rOut;
                    float y2 = cy + sin * rOut * aspectY;
                    Vector2 uv2 = new Vector2(
                        MathHelper.Clamp((x2 - destination.X) * invDestW, 0.001f, 0.999f),
                        MathHelper.Clamp((y2 - destination.Y) * invDestH, 0.001f, 0.999f));

                    float ca = crestAlpha * MathHelper.Clamp((y2 - hudBottom) / (14f * sy), 0f, 1f);
                    var colCrest = new Color(ca, ca, ca, ca);
                    int v = i * 3;
                    s_verts[v + 0] = new VertexPositionColorTexture(new Vector3(x0, y0, 0f), colZero, uv0);
                    s_verts[v + 1] = new VertexPositionColorTexture(new Vector3(x1, y1, 0f), colCrest, uv1);
                    s_verts[v + 2] = new VertexPositionColorTexture(new Vector3(x2, y2, 0f), colZero, uv2);
                }

                foreach (EffectPass pass in s_fx.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_verts, 0, s_verts.Length, s_indices, 0, Segments * 4);
                }
            }

            gd.BlendState = prevBlend;
            gd.SamplerStates[0] = prevSampler;
            gd.RasterizerState = prevRaster;
            gd.DepthStencilState = prevDepth;
        }
    }
}
