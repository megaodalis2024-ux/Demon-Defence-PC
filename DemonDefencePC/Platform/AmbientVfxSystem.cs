// VFX ambientales por mapa (ceniza, polvo, chispas, bruma) con pools fijos reutilizables.
// Cero allocations en Next y por frame: todas las particulas y los buffers de vertices/indices
// se preasignan una sola vez. Se dibuja en coordenadas del tablero 2.5D con una sola llamada
// por pase (mezcla normal para ceniza/bruma/polvo y aditiva para chispas/brasas).
using System;
using cocos2d;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class AmbientVfxSystem
    {
        private const int MaxParticles = 140;
        private const int MaxMist = 24;
        private const int TotalSlots = MaxParticles + MaxMist + WorldAtmosphere.MaxMotes;

        private enum Kind : byte { Ash, Dust, Spark, Mist, Mote }

        private struct AmbientParticle
        {
            public float X, Y, Z;
            public float Vx, Vy, Vz;
            public float Age, Life;
            public float Size0, Size1;
            public float Alpha, Phase, SwayAmp, SwayFreq;
            public Color C0, C1;
            public Kind Kind;
            public bool Additive;
        }

        private readonly struct MapProfile
        {
            public readonly Color AshColor, DustColor, SparkColor, MistColor;
            public readonly float WindX, WindY;
            public readonly float AshWeight, DustWeight, SparkWeight, MistAlpha;

            public MapProfile(Color ash, Color dust, Color spark, Color mist,
                float wx, float wy, float aw, float dw, float sw, float ma)
            {
                AshColor = ash; DustColor = dust; SparkColor = spark; MistColor = mist;
                WindX = wx; WindY = wy;
                AshWeight = aw; DustWeight = dw; SparkWeight = sw; MistAlpha = ma;
            }
        }

        // 10 temas oficiales (0..9): combinacion calibrada de ceniza, polvo, chispas y bruma.
        private static readonly MapProfile[] Profiles =
        {
            // 0: Cementerio embrujado (ceniza + bruma verdosa + chispas espectrales)
            new MapProfile(new Color(140, 155, 160), new Color(165, 200, 185), new Color(145, 255, 195), new Color(95, 150, 145),
                14f, 4f, 0.38f, 0.24f, 0.38f, 0.14f),
            // 1: Mundo helado (polvo de nieve + bruma gelida + destellos frios)
            new MapProfile(new Color(235, 245, 255), new Color(215, 235, 255), new Color(185, 235, 255), new Color(195, 225, 250),
                -26f, -6f, 0.45f, 0.35f, 0.20f, 0.13f),
            // 2: Espacio (polvo cosmico + chispas estelares + bruma nebulosa)
            new MapProfile(new Color(150, 145, 210), new Color(180, 205, 255), new Color(195, 225, 255), new Color(105, 90, 185),
                6f, 2f, 0.20f, 0.35f, 0.45f, 0.12f),
            // 3: Inframundo de lava (ceniza volcanica + chispas/brasas + bruma calida)
            new MapProfile(new Color(110, 95, 90), new Color(180, 130, 100), new Color(255, 140, 45), new Color(190, 85, 42),
                18f, 10f, 0.42f, 0.13f, 0.45f, 0.15f),
            // 4: Costa pirata (bruma marina + polvo salino + destellos)
            new MapProfile(new Color(210, 225, 232), new Color(225, 238, 245), new Color(255, 235, 185), new Color(160, 198, 212),
                22f, 3f, 0.25f, 0.50f, 0.25f, 0.13f),
            // 5: Antigua China (polvo dorado + ceniza de incienso + bruma rosada)
            new MapProfile(new Color(235, 185, 200), new Color(245, 220, 175), new Color(255, 210, 140), new Color(210, 180, 185),
                16f, -3f, 0.40f, 0.35f, 0.25f, 0.11f),
            // 6: Selva prehistorica (polen/polvo + ceniza organica + bruma verde)
            new MapProfile(new Color(145, 175, 95), new Color(230, 215, 135), new Color(215, 255, 130), new Color(130, 165, 105),
                12f, 2f, 0.35f, 0.40f, 0.25f, 0.12f),
            // 7: Fondo marino (polvo abisal + burbujas/destellos + bruma azul)
            new MapProfile(new Color(175, 225, 245), new Color(145, 205, 235), new Color(165, 240, 255), new Color(72, 145, 188),
                8f, 14f, 0.30f, 0.45f, 0.25f, 0.14f),
            // 8: Desierto de Egipto (polvo de arena + bruma calida + chispas doradas)
            new MapProfile(new Color(215, 180, 125), new Color(235, 202, 142), new Color(255, 225, 145), new Color(212, 176, 118),
                36f, -4f, 0.20f, 0.60f, 0.20f, 0.14f),
            // 9: Ruinas mayas (ceniza ritual + polvo de piedra + chispas ambar)
            new MapProfile(new Color(165, 152, 128), new Color(215, 195, 145), new Color(255, 205, 110), new Color(172, 158, 118),
                14f, 4f, 0.35f, 0.35f, 0.30f, 0.13f),
        };

        private static readonly AmbientParticle[] s_pool = new AmbientParticle[TotalSlots];
        private static int s_activeCount;
        private static int s_mistCount;
        private static int s_moteCount; // motas del haz de luna o sol (WorldAtmosphere)
        private static readonly VertexPositionColorTexture[] s_verts = new VertexPositionColorTexture[TotalSlots * 4];
        private static readonly short[] s_indices = BuildIndices();
        private static readonly Random s_rng = new Random(20261222);

        private static Texture2D s_softTex;
        private static int s_themeId;
        private static float s_spawnAcc;
        private static bool s_initializedForBattle;

        public static int ActiveCount => s_activeCount;

        private static int TargetParticles => Math.Clamp((int)Math.Round((DisplayManager.Settings.RenderProfile switch
        {
            RenderQualityProfile.Ultra => 96,
            RenderQualityProfile.Balanced => 56,
            _ => 24
        }) * DisplayManager.Settings.ParticleScale), 0, MaxParticles);

        private static int TargetMist => Math.Clamp((int)Math.Round((DisplayManager.Settings.RenderProfile switch
        {
            RenderQualityProfile.Ultra => 18,
            RenderQualityProfile.Balanced => 11,
            _ => 0
        }) * DisplayManager.Settings.ParticleScale), 0, MaxMist);

        private static short[] BuildIndices()
        {
            var idx = new short[TotalSlots * 6];
            for (int i = 0; i < TotalSlots; i++)
            {
                int v = i * 4, k = i * 6;
                idx[k] = (short)v; idx[k + 1] = (short)(v + 1); idx[k + 2] = (short)(v + 2);
                idx[k + 3] = (short)(v + 2); idx[k + 4] = (short)(v + 1); idx[k + 5] = (short)(v + 3);
            }
            return idx;
        }

        /// <summary>Configura el tema del mapa sin reservar memoria (reutiliza el pool completo).</summary>
        public static void Configure(int themeId)
        {
            s_themeId = Math.Clamp(themeId, 0, Profiles.Length - 1);
            s_activeCount = 0;
            s_mistCount = 0;
            s_moteCount = 0;
            s_spawnAcc = 0f;
            s_initializedForBattle = true;

            // Sembrado inicial instantaneo en el pool ya preasignado (sin allocations).
            int initP = TargetParticles;
            for (int i = 0; i < initP; i++) SpawnParticle(prewarm: true);
            int initM = TargetMist;
            for (int i = 0; i < initM; i++) SpawnMist(prewarm: true);
            for (int i = WorldAtmosphere.TargetMotes; i > 0; i--) SpawnMote(prewarm: true);
        }

        public static void Clear()
        {
            s_activeCount = 0;
            s_mistCount = 0;
            s_moteCount = 0;
            s_spawnAcc = 0f;
            s_initializedForBattle = false;
        }

        public static void Update(float dt)
        {
            if (!s_initializedForBattle || dt <= 0f) return;
            if (DisplayManager.Settings.VfxParticles == VfxQuality.Classic) return;
            dt = Math.Min(dt, 0.05f);

            int targetP = TargetParticles;
            int targetM = TargetMist;

            for (int i = 0; i < s_activeCount; )
            {
                ref AmbientParticle p = ref s_pool[i];
                p.Age += dt;
                if (p.Age >= p.Life)
                {
                    if (p.Kind == Kind.Mist) s_mistCount--;
                    else if (p.Kind == Kind.Mote) s_moteCount--;
                    s_pool[i] = s_pool[--s_activeCount];
                    continue;
                }
                float sway = (float)Math.Sin(p.Age * p.SwayFreq + p.Phase) * p.SwayAmp;
                p.X += (p.Vx + sway) * dt;
                p.Y += p.Vy * dt;
                p.Z = Math.Max(0f, p.Z + p.Vz * dt);
                i++;
            }

            int nonMist = s_activeCount - s_mistCount - s_moteCount;
            s_spawnAcc += dt * (targetP * 0.45f);
            while (s_spawnAcc >= 1f && nonMist < targetP && s_activeCount < TotalSlots)
            {
                s_spawnAcc -= 1f;
                SpawnParticle(prewarm: false);
                nonMist++;
            }
            if (s_spawnAcc > 4f) s_spawnAcc = 0f;

            while (s_mistCount < targetM && s_activeCount < TotalSlots)
            {
                SpawnMist(prewarm: false);
            }
            for (int target = WorldAtmosphere.TargetMotes; s_moteCount < target && s_activeCount < TotalSlots; ) SpawnMote(prewarm: false);
        }

        private static void SpawnParticle(bool prewarm)
        {
            if (s_activeCount >= TotalSlots) return;
            MapProfile prof = Profiles[s_themeId];
            ref AmbientParticle p = ref s_pool[s_activeCount++];

            float roll = (float)s_rng.NextDouble();
            float totalW = prof.AshWeight + prof.DustWeight + prof.SparkWeight;
            float r = roll * totalW;

            // Distribucion sobre el lienzo 2.5D (incluyendo bordes y una presencia ligera sobre el tablero).
            p.X = R(-180f, 980f);
            p.Y = R(-40f, 540f);
            p.Phase = R(0f, MathHelper.TwoPi);

            if (r < prof.AshWeight)
            {
                p.Kind = Kind.Ash;
                p.Z = R(18f, 110f);
                p.Vx = prof.WindX * R(0.6f, 1.3f);
                p.Vy = prof.WindY * R(0.5f, 1.2f) + R(-6f, 6f);
                p.Vz = R(-14f, -5f);
                p.Life = R(4.5f, 8.0f);
                p.Size0 = R(2.2f, 4.2f);
                p.Size1 = p.Size0 * 0.85f;
                p.Alpha = R(0.45f, 0.72f);
                p.SwayAmp = R(8f, 18f);
                p.SwayFreq = R(1.4f, 2.8f);
                p.C0 = prof.AshColor;
                p.C1 = Color.Lerp(prof.AshColor, Color.Black, 0.35f);
                p.Additive = false;
            }
            else if (r < prof.AshWeight + prof.DustWeight)
            {
                p.Kind = Kind.Dust;
                p.Z = R(6f, 68f);
                p.Vx = prof.WindX * R(0.8f, 1.8f);
                p.Vy = prof.WindY * R(0.4f, 1.2f) + R(-4f, 4f);
                p.Vz = R(-3f, 4f);
                p.Life = R(3.5f, 6.5f);
                p.Size0 = R(2.0f, 3.8f);
                p.Size1 = p.Size0 * 1.15f;
                p.Alpha = R(0.32f, 0.58f);
                p.SwayAmp = R(4f, 12f);
                p.SwayFreq = R(1.0f, 2.0f);
                p.C0 = prof.DustColor;
                p.C1 = prof.DustColor;
                p.Additive = false;
            }
            else
            {
                p.Kind = Kind.Spark;
                p.Z = R(4f, 42f);
                p.Vx = prof.WindX * R(0.5f, 1.4f) + R(-10f, 10f);
                p.Vy = prof.WindY * R(0.5f, 1.3f) + R(-6f, 8f);
                p.Vz = R(8f, 26f);
                p.Life = R(2.2f, 4.8f);
                p.Size0 = R(2.0f, 3.6f);
                p.Size1 = p.Size0 * 0.55f;
                p.Alpha = R(0.65f, 0.95f);
                p.SwayAmp = R(6f, 16f);
                p.SwayFreq = R(2.2f, 4.2f);
                p.C0 = Color.White;
                p.C1 = prof.SparkColor;
                p.Additive = true;
            }
            p.Age = prewarm ? R(0f, p.Life * 0.9f) : 0f;
        }

        /// <summary>Mota que flota despacio dentro del haz, en la direccion de la luz.</summary>
        private static void SpawnMote(bool prewarm)
        {
            if (s_activeCount >= TotalSlots) return;
            ref AmbientParticle p = ref s_pool[s_activeCount++];
            s_moteCount++;
            WorldAtmosphere.PlaceMote(s_rng, out Vector2 pos, out Vector2 vel);
            p.X = pos.X; p.Y = pos.Y; p.Z = R(4f, 40f);
            p.Vx = vel.X; p.Vy = vel.Y; p.Vz = R(-1.5f, 1.5f);
            p.Life = R(5f, 9f);
            p.Age = prewarm ? R(0f, p.Life * 0.9f) : 0f;
            p.Size0 = R(2.6f, 5f); p.Size1 = p.Size0;
            p.Alpha = R(0.3f, 0.6f);
            p.Phase = R(0f, MathHelper.TwoPi); p.SwayAmp = R(2f, 6f); p.SwayFreq = R(0.4f, 1f);
            p.C0 = p.C1 = WorldAtmosphere.Current.MoteColor;
            p.Kind = Kind.Mote; p.Additive = true;
        }

        private static void SpawnMist(bool prewarm)
        {
            if (s_activeCount >= TotalSlots) return;
            MapProfile prof = Profiles[s_themeId];
            ref AmbientParticle p = ref s_pool[s_activeCount++];
            s_mistCount++;

            // Bruma suave concentrada en bordes y profundidad lejana para no lavar el centro jugable.
            bool topBand = s_rng.Next(2) == 0;
            p.X = R(-240f, 1040f);
            p.Y = topBand ? R(370f, 600f) : R(-120f, 95f);
            p.Z = R(2f, 14f);
            p.Vx = prof.WindX * R(0.35f, 0.75f);
            p.Vy = prof.WindY * R(0.15f, 0.45f);
            p.Vz = 0f;
            p.Life = R(7.5f, 13.0f);
            p.Age = prewarm ? R(0f, p.Life * 0.9f) : 0f;
            p.Size0 = R(75f, 135f);
            p.Size1 = p.Size0 * 1.22f;
            p.Alpha = prof.MistAlpha * R(0.75f, 1.15f);
            p.Phase = R(0f, MathHelper.TwoPi);
            p.SwayAmp = R(3f, 8f);
            p.SwayFreq = R(0.4f, 0.8f);
            p.C0 = prof.MistColor;
            p.C1 = prof.MistColor;
            p.Kind = Kind.Mist;
            p.Additive = false;
        }

        public static void Draw()
        {
            if (!s_initializedForBattle || s_activeCount == 0) return;
            if (DisplayManager.Settings.VfxParticles == VfxQuality.Classic) return;

            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            EnsureTexture(gd);

            int quads = 0;
            for (int i = 0; i < s_activeCount; i++)
            {
                ref AmbientParticle p = ref s_pool[i];
                float t = MathHelper.Clamp(p.Age / Math.Max(0.01f, p.Life), 0f, 1f);
                float env = t < 0.18f ? (t / 0.18f) : (t > 0.72f ? (1f - t) / 0.28f : 1f);
                if (p.Kind == Kind.Spark)
                    env *= 0.65f + 0.35f * (float)Math.Sin(p.Age * 9f + p.Phase);
                else if (p.Kind == Kind.Mote)
                    env *= 0.7f + 0.3f * (float)Math.Sin(p.Age * 1.6f + p.Phase);
                if (p.Kind != Kind.Mist) // el polvo brilla al cruzar la luz del mundo
                {
                    float lit = WorldAtmosphere.LightAt(new Vector2(p.X, p.Y));
                    env *= p.Kind == Kind.Mote ? 0.45f + 1.35f * lit : 0.9f + 0.7f * lit;
                }
                float a = MathHelper.Clamp(p.Alpha * env, 0f, 1f);
                if (a <= 0.01f) continue;

                float half = (p.Size0 + (p.Size1 - p.Size0) * t) * 0.5f;
                float cx = p.X;
                float cy = p.Y + p.Z;
                float hx = p.Kind == Kind.Mist ? half * 1.65f : half;
                float hy = p.Kind == Kind.Mist ? half * 0.72f : half;

                Color baseCol = Color.Lerp(p.C0, p.C1, t);
                // Alfa premultiplicado: alfa = 0 en particulas aditivas => suma pura en el mismo draw call.
                Color col = p.Additive
                    ? new Color((byte)(baseCol.R * a), (byte)(baseCol.G * a), (byte)(baseCol.B * a), (byte)0)
                    : new Color((byte)(baseCol.R * a), (byte)(baseCol.G * a), (byte)(baseCol.B * a), (byte)(a * 255f));

                int v = quads * 4;
                s_verts[v + 0] = new VertexPositionColorTexture(new Vector3(cx - hx, cy - hy, 0f), col, new Vector2(0f, 1f));
                s_verts[v + 1] = new VertexPositionColorTexture(new Vector3(cx + hx, cy - hy, 0f), col, new Vector2(1f, 1f));
                s_verts[v + 2] = new VertexPositionColorTexture(new Vector3(cx - hx, cy + hy, 0f), col, new Vector2(0f, 0f));
                s_verts[v + 3] = new VertexPositionColorTexture(new Vector3(cx + hx, cy + hy, 0f), col, new Vector2(1f, 0f));
                quads++;
            }

            if (quads == 0) return;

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
            fx.Texture = s_softTex;
            fx.TextureEnabled = true;
            fx.VertexColorEnabled = true;
            fx.Alpha = 1f;
            fx.DiffuseColor = Vector3.One;
            gd.BlendState = BlendState.AlphaBlend;
            gd.SamplerStates[0] = SamplerState.LinearClamp;
            gd.RasterizerState = RasterizerState.CullNone;

            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_verts, 0, quads * 4, s_indices, 0, quads * 2);
            }

            fx.World = savedWorld; fx.Texture = savedTex; fx.TextureEnabled = savedTexOn; fx.VertexColorEnabled = savedVcOn;
            fx.Alpha = savedAlpha; fx.DiffuseColor = savedDiffuse;
            gd.BlendState = savedBlend; gd.SamplerStates[0] = savedSampler; gd.RasterizerState = savedRaster;
        }

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_softTex);
        }

        private static void EnsureTexture(GraphicsDevice gd)
        {
            if (s_softTex != null && !s_softTex.IsDisposed) return;
            const int size = 64;
            var data = new Color[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float r = (float)Math.Sqrt(dx * dx + dy * dy);
                    float a = MathHelper.Clamp(1f - r, 0f, 1f);
                    a = a * a * (3f - 2f * a);
                    byte b = (byte)(a * 255f);
                    data[y * size + x] = new Color(b, b, b, b);
                }
            }
            s_softTex = new Texture2D(gd, size, size, false, SurfaceFormat.Color);
            s_softTex.SetData(data);
        }

        private static float R(float min, float max) => min + (float)s_rng.NextDouble() * (max - min);
    }
}
