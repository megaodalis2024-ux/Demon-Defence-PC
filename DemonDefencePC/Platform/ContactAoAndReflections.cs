// Oclusion ambiental (AO) cinematografica por nivel y reflejos en el suelo tipo path tracing en 2.5D.
//
//  1. AO de contacto + AO ambiental por nivel: cada uno de los 10 mundos tiene su propio tinte e intensidad
//     de oclusion (azul noche en Cementerio, obsidiana calida en Lava, azul glacial en Hielo, ocre en Desierto...)
//     aplicada en la base de torres, sprinters y rocas/objetos del mapa para dar peso real sobre el suelo 2.5D.
//  2. Reflejos aproximados tipo path tracing en el suelo 2.5D:
//     - Nucleo especular directo bajo cada emisor luminoso (torres, proyectiles, diamantes, impactos).
//     - Lobe Fresnel multi-rebote alargado hacia la camara 2.5D (simulando reflexion rasante GGX en piedra
//       humeda, hielo, lava, agua o baldosas) con rebote indirecto de color segun la reflectividad del nivel.
//     - Escalado por perfil: Ultra (PC i9/Tesla P4: 4 rebotes + doble anillo AO), Balanced (Android Redmi Note 10S /
//       Galaxy S10: 3 rebotes + AO completo), Clean60 (solo AO ligero).
using System;
using cocos2d;
using DemonDefence;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class ContactAoAndReflections
    {
        private const int MaxQuads = 640;
        private static readonly VertexPositionColorTexture[] s_verts = new VertexPositionColorTexture[MaxQuads * 4];
        private static readonly short[] s_indices = BuildIndices();
        private static Texture2D s_aoTex;
        private static Texture2D s_reflTex;

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_aoTex);
            GpuResources.Drop(ref s_reflTex);
        }
        private static int s_themeId;

        private readonly struct ThemeVisualProfile
        {
            public readonly Color AoTint;
            public readonly float AoStrength;
            public readonly float Reflectivity;
            public readonly float SpecularStretch;

            public ThemeVisualProfile(Color aoTint, float aoStrength, float reflectivity, float stretch)
            {
                AoTint = aoTint;
                AoStrength = aoStrength;
                Reflectivity = reflectivity;
                SpecularStretch = stretch;
            }
        }

        // Perfil cinematografico de AO + reflectividad del suelo por cada uno de los 10 mundos.
        private static readonly ThemeVisualProfile[] ThemeProfiles =
        {
            // 0 Cementerio embrujado (piedra humeda, AO azul noche intenso, reflejo nitido)
            new ThemeVisualProfile(new Color(6, 10, 24), 0.62f, 0.78f, 1.15f),
            // 1 Mundo helado (hielo pulido, AO azul glacial, reflejo especular muy alto)
            new ThemeVisualProfile(new Color(14, 28, 52), 0.54f, 0.95f, 1.35f),
            // 2 Espacio (metal/cristal cosmico, AO indigo profundo, reflejo alto)
            new ThemeVisualProfile(new Color(10, 6, 28), 0.60f, 0.84f, 1.20f),
            // 3 Inframundo de lava (basalto oscuro + magma, AO obsidiana calida, reflejo intenso)
            new ThemeVisualProfile(new Color(26, 8, 4), 0.66f, 0.88f, 1.25f),
            // 4 Costa pirata (madera humeda y agua, AO marino, reflejo alto)
            new ThemeVisualProfile(new Color(10, 20, 28), 0.56f, 0.82f, 1.20f),
            // 5 Antigua China (baldosa imperial, AO sepia profundo, reflejo medio-alto)
            new ThemeVisualProfile(new Color(24, 14, 12), 0.56f, 0.72f, 1.05f),
            // 6 Selva prehistorica (musgo y tierra humeda, AO verde oscuro, reflejo moderado)
            new ThemeVisualProfile(new Color(8, 22, 10), 0.60f, 0.58f, 0.95f),
            // 7 Fondo marino (agua y causticas, AO abisal, reflejo maximo)
            new ThemeVisualProfile(new Color(4, 16, 34), 0.58f, 0.96f, 1.35f),
            // 8 Desierto de Egipto (piedra y arena, AO ocre oscuro, reflejo calido)
            new ThemeVisualProfile(new Color(32, 20, 8), 0.54f, 0.56f, 0.95f),
            // 9 Ruinas mayas (piedra tallada, AO piedra oscura, reflejo medio-alto)
            new ThemeVisualProfile(new Color(18, 16, 10), 0.60f, 0.68f, 1.05f),
        };

        private static readonly BlendState AddBlend = new BlendState
        {
            ColorSourceBlend = Blend.One,
            ColorDestinationBlend = Blend.One,
            AlphaSourceBlend = Blend.Zero,
            AlphaDestinationBlend = Blend.One
        };

        private static short[] BuildIndices()
        {
            var idx = new short[MaxQuads * 6];
            for (int i = 0; i < MaxQuads; i++)
            {
                int v = i * 4, k = i * 6;
                idx[k] = (short)v; idx[k + 1] = (short)(v + 1); idx[k + 2] = (short)(v + 2);
                idx[k + 3] = (short)(v + 2); idx[k + 4] = (short)(v + 1); idx[k + 5] = (short)(v + 3);
            }
            return idx;
        }

        public static void ConfigureTheme(int themeId)
        {
            s_themeId = Math.Clamp(themeId, 0, ThemeProfiles.Length - 1);
        }

        internal static void Draw(CCNode board)
        {
            if (board?.children == null) return;
            RenderQualityProfile profile = DisplayManager.Settings.RenderProfile;
            if (!DisplayManager.Settings.Shadows && !DisplayManager.Settings.DynamicLighting) return;

            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            EnsureTextures(gd);

            ThemeVisualProfile tp = ThemeProfiles[s_themeId];

            BasicEffect fx = app.basicEffect;
            Matrix savedWorld = fx.World;
            Texture2D savedTex = fx.Texture;
            bool savedTexOn = fx.TextureEnabled, savedVcOn = fx.VertexColorEnabled;
            float savedAlpha = fx.Alpha;
            Vector3 savedDiffuse = fx.DiffuseColor;
            BlendState savedBlend = gd.BlendState;
            SamplerState savedSampler = gd.SamplerStates[0];
            RasterizerState savedRaster = gd.RasterizerState;

            fx.World = Matrix.Identity;
            fx.TextureEnabled = true;
            fx.VertexColorEnabled = true;
            fx.Alpha = 1f;
            fx.DiffuseColor = Vector3.One;
            gd.SamplerStates[0] = SamplerState.LinearClamp;
            gd.RasterizerState = RasterizerState.CullNone;

            // ---- Pase 1: AO de contacto cinematografico calibrado por nivel ----
            int quads = 0;
            bool multiRing = profile != RenderQualityProfile.Clean60;
            float aoStrength = profile == RenderQualityProfile.Clean60 ? tp.AoStrength * 0.65f : tp.AoStrength;
            Color aoOuter = Premul(tp.AoTint, aoStrength * 0.72f);
            Color aoCore = Premul(tp.AoTint, Math.Min(0.88f, aoStrength * 1.15f));

            foreach (CCNode node in board.children)
            {
                if (node == null || !node.visible) continue;
                switch (node)
                {
                    case Tower t when t.towerBase != null || t.sprite != null:
                    {
                        CCSprite refSprite = t.towerBase ?? t.sprite;
                        Vector2 foot = FootOf(refSprite, 0.14f, out float w, out _);
                        float rx = Math.Max(22f, w * 0.68f);
                        float ry = rx * 0.48f;
                        PushQuad(ref quads, foot.X, foot.Y, rx, ry, aoOuter);
                        if (multiRing)
                            PushQuad(ref quads, foot.X, foot.Y - 1f, rx * 0.58f, ry * 0.56f, aoCore);
                        break;
                    }
                    case Enemy e when e.sprite != null && e.sprite.visible:
                    {
                        Vector2 foot = FootOf(e.sprite, Math.Min(0.22f, e.sprite.anchorPoint.y), out float w, out _);
                        float rx = Math.Max(15f, w * 0.52f);
                        float ry = rx * 0.44f;
                        PushQuad(ref quads, foot.X, foot.Y, rx, ry, Premul(tp.AoTint, aoStrength * 0.92f));
                        break;
                    }
                    case GameMapObject obj when obj.visible:
                    {
                        CCSprite s = obj.sprite;
                        if (s != null && s.visible)
                        {
                            Vector2 foot = FootOf(s, 0.14f, out float w, out _);
                            float rx = Math.Max(20f, w * 0.64f);
                            float ry = rx * 0.46f;
                            PushQuad(ref quads, foot.X, foot.Y, rx, ry, aoOuter);
                            if (multiRing)
                                PushQuad(ref quads, foot.X, foot.Y - 1f, rx * 0.56f, ry * 0.54f, aoCore);
                        }
                        break;
                    }
                }
                if (quads >= MaxQuads - 4) break;
            }

            if (quads > 0)
            {
                gd.BlendState = BlendState.AlphaBlend;
                fx.Texture = s_aoTex;
                foreach (EffectPass pass in fx.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_verts, 0, quads * 4, s_indices, 0, quads * 2);
                }
            }

            // ---- Pase 2: Reflejos en el suelo tipo Path Tracing (nucleo especular + rebotes Fresnel 2.5D) ----
            if (DynamicLighting.Enabled && profile != RenderQualityProfile.Clean60 && DynamicLighting.Lights.Count > 0)
            {
                int bounceSamples = profile == RenderQualityProfile.Ultra ? 4 : 3;
                float reflBase = tp.Reflectivity * (Camera25D.TiltedThisFrame ? 1.0f : 0.72f) * DisplayManager.Settings.LightingScale;
                quads = 0;

                var lights = DynamicLighting.Lights;
                int maxLights = profile == RenderQualityProfile.Ultra ? 56 : 32;
                int count = Math.Min(lights.Count, maxLights);

                for (int i = 0; i < count; i++)
                {
                    PointLight2D l = lights[i];
                    if (l.Intensity < 0.2f) continue;

                    Vector3 rgb = l.LightColor.ToVector3();
                    // Mezcla sutil hacia blanco en el nucleo especular (comportamiento Fresnel realista).
                    Vector3 specRgb = Vector3.Lerp(rgb, Vector3.One, 0.35f);
                    float energy = Math.Min(1.65f, l.Intensity) * reflBase;

                    // 1) Nucleo especular rasante justo frente a la base (hacia la camara 2.5D).
                    if (quads < MaxQuads)
                    {
                        float specI = energy * 0.48f;
                        Color specCol = new Color(
                            Math.Min(1f, specRgb.X * specI),
                            Math.Min(1f, specRgb.Y * specI),
                            Math.Min(1f, specRgb.Z * specI),
                            1f);
                        PushQuad(ref quads, l.Position.X, l.Position.Y - 12f * tp.SpecularStretch,
                            l.Radius * 0.34f, l.Radius * 0.16f * tp.SpecularStretch, specCol);
                    }

                    // 2) Rebotes indirectos multi-muestra estirados sobre el plano inclinado 2.5D.
                    for (int s = 0; s < bounceSamples; s++)
                    {
                        if (quads >= MaxQuads) break;
                        float frac = (s + 1f) / bounceSamples;
                        float yOff = (-8f - frac * (l.Radius * 0.44f)) * tp.SpecularStretch;
                        float rx = l.Radius * (0.34f + 0.28f * frac);
                        float ry = l.Radius * (0.16f + 0.14f * frac) * tp.SpecularStretch;
                        float sampleEnergy = energy * (0.38f / (1f + s * 0.72f));
                        Color col = new Color(
                            Math.Min(1f, rgb.X * sampleEnergy),
                            Math.Min(1f, rgb.Y * sampleEnergy),
                            Math.Min(1f, rgb.Z * sampleEnergy),
                            1f);
                        PushQuad(ref quads, l.Position.X, l.Position.Y + yOff, rx, ry, col);
                    }
                }

                if (quads > 0)
                {
                    gd.BlendState = AddBlend;
                    fx.Texture = s_reflTex;
                    foreach (EffectPass pass in fx.CurrentTechnique.Passes)
                    {
                        pass.Apply();
                        gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_verts, 0, quads * 4, s_indices, 0, quads * 2);
                    }
                }
            }

            fx.World = savedWorld; fx.Texture = savedTex; fx.TextureEnabled = savedTexOn; fx.VertexColorEnabled = savedVcOn;
            fx.Alpha = savedAlpha; fx.DiffuseColor = savedDiffuse;
            gd.BlendState = savedBlend; gd.SamplerStates[0] = savedSampler; gd.RasterizerState = savedRaster;
        }

        private static Color Premul(Color tint, float alpha)
        {
            alpha = MathHelper.Clamp(alpha, 0f, 1f);
            return new Color(
                (byte)(tint.R * alpha),
                (byte)(tint.G * alpha),
                (byte)(tint.B * alpha),
                (byte)(alpha * 255f));
        }

        private static Vector2 FootOf(CCSprite s, float footFrac, out float width, out float height)
        {
            CCSize size = s.contentSize;
            width = size.width * Math.Abs(s.scaleX);
            height = size.height * Math.Abs(s.scaleY);
            Vector2 center = Vector2.Transform(new Vector2(size.width * 0.5f, size.height * 0.5f), s.nodeToWorldMatrix());
            return new Vector2(center.X, center.Y - (0.5f - footFrac) * height);
        }

        private static void PushQuad(ref int quads, float cx, float cy, float rx, float ry, Color col)
        {
            int v = quads * 4;
            s_verts[v + 0] = new VertexPositionColorTexture(new Vector3(cx - rx, cy - ry, 0f), col, new Vector2(0f, 1f));
            s_verts[v + 1] = new VertexPositionColorTexture(new Vector3(cx + rx, cy - ry, 0f), col, new Vector2(1f, 1f));
            s_verts[v + 2] = new VertexPositionColorTexture(new Vector3(cx - rx, cy + ry, 0f), col, new Vector2(0f, 0f));
            s_verts[v + 3] = new VertexPositionColorTexture(new Vector3(cx + rx, cy + ry, 0f), col, new Vector2(1f, 0f));
            quads++;
        }

        private static void EnsureTextures(GraphicsDevice gd)
        {
            if (s_aoTex != null && !s_aoTex.IsDisposed) return;

            const int size = 64;
            var aoData = new Color[size * size];
            var reflData = new Color[size * size];
            float half = size * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float r = (float)Math.Sqrt(dx * dx + dy * dy);

                    // AO de contacto blanco en RGB para permitir tinte por tema via vertex color.
                    float ao = MathHelper.Clamp(1f - r, 0f, 1f);
                    ao = ao * ao * (3f - 2f * ao);
                    byte ab = (byte)(ao * 255f);
                    aoData[y * size + x] = new Color(ab, ab, ab, ab);

                    // Lobe especular tipo GGX (nucleo brillante + halo reflejado suave).
                    float lobe = (float)Math.Exp(-r * r * 3.2f) * MathHelper.Clamp(1f - r * 0.90f, 0f, 1f);
                    byte rb = (byte)(MathHelper.Clamp(lobe, 0f, 1f) * 255f);
                    reflData[y * size + x] = new Color(rb, rb, rb, rb);
                }
            }

            s_aoTex = new Texture2D(gd, size, size, false, SurfaceFormat.Color);
            s_aoTex.SetData(aoData);
            s_reflTex = new Texture2D(gd, size, size, false, SurfaceFormat.Color);
            s_reflTex.SetData(reflData);
        }
    }
}

namespace DemonDefence
{
    /// <summary>Capa de AO cinematografico por nivel y reflejos 2.5D en el suelo (debajo de torres y enemigos).</summary>
    internal class BattleContactAoLayer : CCNode
    {
        public override void draw()
        {
            if (parent == null) return;
            DemonDefencePC.ContactAoAndReflections.Draw(parent);
        }
    }
}
