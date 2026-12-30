// Oclusion ambiental (AO) cinematografica por nivel y reflejos en el suelo tipo path tracing en 2.5D.
//
//  1. AO de contacto + AO ambiental por nivel: cada uno de los 10 mundos tiene su propio tinte e intensidad
//     de oclusion (azul noche en Cementerio, obsidiana calida en Lava, azul glacial en Hielo, ocre en Desierto...)
//     aplicada en la base de torres, sprinters y rocas/objetos del mapa para dar peso real sobre el suelo 2.5D.
//     Con la opcion "Sombras" se anade aqui la parte difusa de las sombras proyectadas (WorldShadows): todo en una draw call.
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
        /// <summary>Contacto (mitad izquierda) y sombra tendida (mitad derecha) comparten textura: una sola draw call.</summary>
        private const float HalfU = 0.5f, UvInset = 0.004f;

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

        /// <summary>Sombras de contacto y parte difusa de las proyectadas: torres, enemigos y objetos rompibles.</summary>
        internal static void Draw(CCNode board)
        {
            if (board?.children == null) return;
            RenderQualityProfile profile = DisplayManager.Settings.RenderProfile;
            if (!DisplayManager.Settings.Shadows && !DisplayManager.Settings.DynamicLighting) return;

            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            LoadContent(gd);

            ThemeVisualProfile tp = ThemeProfiles[s_themeId];
            BasicEffect fx = app.basicEffect;
            bool cast = BattleShadowLayer.Enabled;
            int quads = 0;
            bool multiRing = profile != RenderQualityProfile.Clean60;
            float aoStrength = profile == RenderQualityProfile.Clean60 ? tp.AoStrength * 0.65f : tp.AoStrength;
            float aoOuter = aoStrength * 0.72f, aoCore = Math.Min(0.88f, aoStrength * 1.15f);

            foreach (CCNode node in board.children)
            {
                if (node == null || !node.visible) continue;
                switch (node)
                {
                    case Tower t when t.towerBase != null || t.sprite != null:
                    {
                        Vector2 foot = WorldShadows.VisibleFoot(t.towerBase ?? t.sprite, WorldShadows.TowerFoot, out float w, out float h);
                        ShadowSample shadow = WorldShadows.At(foot);
                        if (t.towerBase != null && t.sprite != null) h = Math.Max(h, t.sprite.contentSize.height * 0.8f);
                        if (cast) PushSoft(ref quads, foot, w, h, shadow, tp.AoTint);
                        PushContact(ref quads, foot, w * 0.68f, 0.44f, shadow.Keep, tp.AoTint, aoOuter, multiRing ? aoCore : 0f);
                        break;
                    }
                    case Enemy e when e.sprite != null && e.sprite.visible:
                    {
                        Vector2 foot = FootOf(e.sprite, Math.Min(0.22f, e.sprite.anchorPoint.y), out float w, out _);
                        PushContact(ref quads, foot, Math.Max(15f, w * 0.52f), 0.44f, WorldShadows.KeepAt(foot), tp.AoTint, aoStrength * 0.92f, 0f);
                        break;
                    }
                    case CCSprite s when s.tag == BattleScene.fishTag: // el personaje que se defiende
                    {
                        Vector2 foot = FootOf(s, WorldShadows.ObjectFoot, out float w, out _);
                        PushContact(ref quads, foot, w * 0.52f, 0.42f, WorldShadows.KeepAt(foot), tp.AoTint, aoOuter, 0f);
                        break;
                    }
                    case GameMapObject obj when obj.sprite != null && obj.sprite.visible && obj.currentHealth > 0f:
                    {
                        // Proporcional a lo que se ve del objeto, no a su casilla: una calabaza no lleva la mancha de un ataud.
                        Vector2 foot = WorldShadows.VisibleFoot(obj.sprite, WorldShadows.ObjectFoot, out float w, out float h);
                        ShadowSample shadow = WorldShadows.At(foot);
                        if (cast) PushSoft(ref quads, foot, w, h, shadow, tp.AoTint);
                        PushContact(ref quads, foot, w * 0.62f, 0.42f, shadow.Keep, tp.AoTint, aoOuter, multiRing ? aoCore : 0f);
                        break;
                    }
                }
                if (quads >= MaxQuads - 4) break;
            }

            if (quads == 0) return;
            using (new DynamicLighting.DrawScope(fx, gd))
            {
                gd.BlendState = BlendState.AlphaBlend;
                Submit(fx, gd, s_aoTex, quads);
            }
        }

        /// <summary>Reflejos en el suelo tipo Path Tracing (nucleo especular + rebotes Fresnel 2.5D). Son luz: van despues de las
        /// sombras. Lo llama DynamicLighting.DrawDynamicGround dentro de su DrawScope.</summary>
        internal static void DrawReflections(BasicEffect fx, GraphicsDevice gd)
        {
            RenderQualityProfile profile = DisplayManager.Settings.RenderProfile;
            LoadContent(gd);
            ThemeVisualProfile tp = ThemeProfiles[s_themeId];
            int quads;
            if (profile != RenderQualityProfile.Clean60 && DynamicLighting.Lights.Count > 0)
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
                    Submit(fx, gd, s_reflTex, quads);
                }
            }
        }

        private static void Submit(BasicEffect fx, GraphicsDevice gd, Texture2D tex, int quads)
        {
            fx.Texture = tex;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_verts, 0, quads * 4, s_indices, 0, quads * 2);
            }
        }

        /// <summary>Sombra de contacto: mancha pegada al pie y, si core > 0, un nucleo mas oscuro justo debajo.</summary>
        private static void PushContact(ref int quads, Vector2 foot, float rx, float flat, float keep, Color tint, float outer, float core)
        {
            // Junto a una explosion se aclara, pero menos que la proyectada: bajo el objeto casi no entra luz.
            float k = 0.45f + 0.55f * keep;
            PushQuad(ref quads, foot.X, foot.Y, rx, rx * flat, Premul(tint, outer * k), HalfU - UvInset);
            if (core > 0f) PushQuad(ref quads, foot.X, foot.Y - 1f, rx * 0.57f, rx * flat * 0.55f, Premul(tint, core * k), HalfU - UvInset);
        }

        /// <summary>Parte difusa de la sombra proyectada: nace oscura en el pie y se pierde en la direccion de la sombra. Domina
        /// en penumbra; dentro de la mancha de luz manda la silueta nitida de BattleShadowLayer.</summary>
        private static void PushSoft(ref int quads, Vector2 foot, float width, float height, in ShadowSample shadow, Color tint)
        {
            float slope = shadow.Vector.Length();
            if (slope < 1e-3f || shadow.SoftOpacity <= 0.01f) return;
            Vector2 dir = shadow.Vector / slope, side = new Vector2(-dir.Y, dir.X);
            float reach = slope * height;
            // Desde un poco detras del pie (tapado por el propio objeto) hasta algo mas alla de la punta de la silueta.
            Vector2 a = foot - dir * (width * 0.16f), v = dir * (reach * 1.25f + width * 0.34f), u = side * (width * 0.62f);
            Color col = Premul(tint, shadow.SoftOpacity);
            int n = quads++ * 4;
            s_verts[n] = new VertexPositionColorTexture(new Vector3(a - u, 0f), col, new Vector2(HalfU + UvInset, 0f));
            s_verts[n + 1] = new VertexPositionColorTexture(new Vector3(a + u, 0f), col, new Vector2(1f, 0f));
            s_verts[n + 2] = new VertexPositionColorTexture(new Vector3(a - u + v, 0f), col, new Vector2(HalfU + UvInset, 1f));
            s_verts[n + 3] = new VertexPositionColorTexture(new Vector3(a + u + v, 0f), col, new Vector2(1f, 1f));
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

        private static void PushQuad(ref int quads, float cx, float cy, float rx, float ry, Color col, float maxU = 1f)
        {
            int v = quads * 4;
            s_verts[v + 0] = new VertexPositionColorTexture(new Vector3(cx - rx, cy - ry, 0f), col, new Vector2(0f, 1f));
            s_verts[v + 1] = new VertexPositionColorTexture(new Vector3(cx + rx, cy - ry, 0f), col, new Vector2(maxU, 1f));
            s_verts[v + 2] = new VertexPositionColorTexture(new Vector3(cx - rx, cy + ry, 0f), col, new Vector2(0f, 0f));
            s_verts[v + 3] = new VertexPositionColorTexture(new Vector3(cx + rx, cy + ry, 0f), col, new Vector2(maxU, 0f));
            quads++;
        }

        /// <summary>Crea las texturas (Game1.LoadContent). Si se pierde el contexto grafico se rehacen al dibujar.</summary>
        internal static void LoadContent(GraphicsDevice gd)
        {
            if (s_aoTex != null && !s_aoTex.IsDisposed) return;

            const int size = 64;
            var aoData = new Color[size * 2 * size];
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
                    aoData[y * size * 2 + x] = new Color(ab, ab, ab, ab);

                    // Sombra tendida: maxima junto al pie, se estrecha un poco y se apaga hacia la punta.
                    float along = (y + 0.5f) / size, across = Math.Abs(dx) / (1f - 0.25f * along);
                    float cast = Math.Max(0f, 1f - across * across);
                    cast *= cast * MathHelper.Clamp(along / 0.14f, 0f, 1f) * (float)Math.Pow(1f - along, 1.35);
                    byte cb = (byte)(MathHelper.Clamp(cast, 0f, 1f) * 255f);
                    aoData[y * size * 2 + size + x] = new Color(cb, cb, cb, cb);

                    // Lobe especular tipo GGX (nucleo brillante + halo reflejado suave).
                    float lobe = (float)Math.Exp(-r * r * 3.2f) * MathHelper.Clamp(1f - r * 0.90f, 0f, 1f);
                    byte rb = (byte)(MathHelper.Clamp(lobe, 0f, 1f) * 255f);
                    reflData[y * size + x] = new Color(rb, rb, rb, rb);
                }
            }

            s_aoTex = new Texture2D(gd, size * 2, size, false, SurfaceFormat.Color);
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
