// Segunda parte de VfxParticleSystem: estelas de los proyectiles y efectos propios de cada elemento.
//
//  - Limites: MaxActive segun la calidad, y al llenarse la pantalla cada efecto nace con menos particulas
//    (LoadScale). Las estelas son lo primero que se recorta; los destellos tienen una reserva propia.
//  - Brillo: PF.Core dibuja un halo difuminado y un nucleo casi blanco alrededor de la particula.
//  - Luz: LightR / LightI apuntan una luz radial en el mapa de ParticleLighting.
//  - Fuego: llamas, brasas que suben y humo encendido por dentro. Hielo: cristales, destellos y escarcha.
//    Rayo: arco ramificado. Tornado: particulas en espiral.
//
// Solo dibujo: de los proyectiles se lee la posicion del sprite y nada mas. El azar sale de s_rng, que el juego no usa.
using System;
using cocos2d;
using DemonDefence;
using Microsoft.Xna.Framework;

namespace DemonDefencePC
{
    public static partial class VfxParticleSystem
    {
        // ---- limites ----
        private const int PrioLow = 0, PrioNormal = 1, PrioKey = 2;
        /// <summary>Sitio extra para fogonazos, nucleos y ondas cuando el resto esta lleno (duran menos de 0,4 s).</summary>
        private const int KeyReserve = 300;
        /// <summary>Quads por frame: particula + halo + nucleo (cabe en indices de 16 bits).</summary>
        private const int MaxQuads = Capacity * 3;

        /// <summary>Tope de particulas vivas segun la calidad elegida.</summary>
#if ANDROID
        public static int MaxActive => Ultra ? 1500 : 850;
#else
        public static int MaxActive => Ultra ? 3000 : 1500;
#endif

        /// <summary>1 con la pantalla tranquila; baja hasta 0,3 segun se acerca al tope.</summary>
        private static float LoadScale
        {
            get
            {
                float load = s_count / (float)MaxActive;
                return load <= 0.45f ? 1f : MathHelper.Lerp(1f, 0.3f, Math.Min(1f, (load - 0.45f) / 0.5f));
            }
        }

        // ---- brillo ----
        private const float HaloSize = 3.2f, HaloAlpha = 0.36f, CoreSize = 0.42f, CoreAlpha = 0.8f;
        private static readonly Vector4 GlowUv = CellUv(CellGlow);
        private static readonly Color FireHeat = new Color(255, 105, 25);

        /// <summary>Freno del pico aditivo: cada particula tapa un poco de lo que tiene debajo, en proporcion a su brillo.
        /// Apilando muchas, el color tiende a "color / AdditiveSoftLimit" en vez de subir sin fin hasta el blanco: el
        /// fuego se queda naranja, el hielo azul y el veneno verde. 0 = suma pura (se quema), 1 = no pasa de su color.</summary>
        private const float AdditiveSoftLimit = 0.62f;

        private static Color Dim(Vector3 rgb, float k)
        {
            float r = rgb.X * k, g = rgb.Y * k, b = rgb.Z * k;
            return new Color(r, g, b, Math.Max(r, Math.Max(g, b)) * AdditiveSoftLimit);
        }

        private static Vector3 ParticleColor(ref Particle p, float t) =>
            (p.Flags & PF.Thermal) != 0 ? Thermal(t)
            : (p.Flags & PF.Cool) != 0 ? CoolRamp(t)
            : Vector3.Lerp(p.C0.ToVector3(), p.C1.ToVector3(), t);

        private static float ParticleAlpha(ref Particle p, float t, bool add)
        {
            float a = p.Alpha;
            if (p.FadeIn > 0f && t < p.FadeIn) a *= t / p.FadeIn;
            if ((p.Flags & PF.Ambient) != 0)
            {
                // Ambiente: aparece y se va suave en los dos extremos de su vida.
                a *= Math.Min(1f, (1f - t) * 4f);
                if ((p.Flags & PF.Twinkle) != 0) a *= 0.55f + 0.45f * (float)Math.Sin(p.Age * 3.3f + p.Length);
                return a;
            }
            // Las chispas (estiradas) mantienen el brillo casi toda su vida y se apagan al final.
            return a * (add ? (p.Stretch > 0f ? 1f - t * t * t : (1f - t) * (1f - t * 0.5f)) : 1f - t * t);
        }

        // ---- exposicion local: donde se amontona mucha luz, cada particula brilla menos y el color no se quema ----
        /// <summary>Energia por celda a partir de la cual se empieza a bajar el brillo.</summary>
        private const float ExposureKnee = 0.24f;
        private const float ExposureStrength = 3.6f;
        private const int GridW = 44, GridH = 28;
        private const float GridCell = 32f, GridX = -304f, GridY = -160f;
        private static readonly float[] s_energy = new float[GridW * GridH];

        private static void MeasureEnergy()
        {
            Array.Clear(s_energy, 0, s_energy.Length);
            for (int i = 0; i < s_count; i++)
            {
                ref Particle p = ref s_p[i];
                if ((p.Flags & (PF.Additive | PF.Ambient)) != PF.Additive) continue;
                float t = p.Age / p.Life;
                float size = MathHelper.Lerp(p.Size0, p.Size1, 1f - (1f - t) * (1f - t));
                float len = (p.Flags & PF.Oriented) != 0 ? p.Length : size;
                if (p.Stretch > 0f) len += new Vector2(p.Vel.X, p.Vel.Y + p.Vel.Z).Length() * p.Stretch;
                float e = ParticleAlpha(ref p, t, true) * size * len * ((p.Flags & PF.Core) != 0 ? 0.46f : 0.18f) / (GridCell * GridCell);
                if ((p.Flags & PF.Ground) != 0) e *= 0.6f;
                float half = Math.Max(size * 0.35f, GridCell * 0.5f);
                Spread(p.Pos.X, p.Pos.Y + p.Pos.Z, half, e);
            }
        }

        // Reparte la energia en las celdas que cubre (minimo 2x2, con pesos continuos para que no haya saltos).
        private static void Spread(float x, float y, float half, float e)
        {
            float x0 = (x - half - GridX) / GridCell, x1 = (x + half - GridX) / GridCell;
            float y0 = (y - half - GridY) / GridCell, y1 = (y + half - GridY) / GridCell;
            float k = e / ((x1 - x0) * (y1 - y0));
            int cx1 = Math.Min(GridW - 1, (int)x1), cy1 = Math.Min(GridH - 1, (int)y1);
            for (int cy = Math.Max(0, (int)y0); cy <= cy1; cy++)
            {
                float hy = Math.Min(cy + 1f, y1) - Math.Max(cy, y0);
                if (hy <= 0f) continue;
                for (int cx = Math.Max(0, (int)x0); cx <= cx1; cx++)
                {
                    float hx = Math.Min(cx + 1f, x1) - Math.Max(cx, x0);
                    if (hx > 0f) s_energy[cy * GridW + cx] += k * hx * hy;
                }
            }
        }

        private static float Exposure(float x, float y)
        {
            float gx = (x - GridX) / GridCell - 0.5f, gy = (y - GridY) / GridCell - 0.5f;
            if (!(gx >= 0f && gy >= 0f && gx < GridW - 1 && gy < GridH - 1)) return 1f; // en positivo: descarta tambien NaN
            int ix = (int)gx, iy = (int)gy, o = iy * GridW + ix;
            float fx = gx - ix, fy = gy - iy;
            float e = MathHelper.Lerp(MathHelper.Lerp(s_energy[o], s_energy[o + 1], fx),
                MathHelper.Lerp(s_energy[o + GridW], s_energy[o + GridW + 1], fx), fy);
            return e <= ExposureKnee ? 1f : 1f / (1f + ExposureStrength * (e - ExposureKnee));
        }

        // ================================================================== luces

        /// <summary>Luz de un proyectil en vuelo: color, radio y fuerza segun su elemento.</summary>
        internal static void BulletLight(Bullet b, double time, out Color color, out float radius, out float intensity)
        {
            VfxElement e = ElementForTower(b.towerID);
            color = DynamicLighting.ColorForTower(b.towerID);
            radius = 82f; intensity = 1.3f;
            float flicker = 0f;
            switch (e)
            {
                case VfxElement.Fire: color = new Color(255, 125, 32); radius = 120f; intensity = 1.6f; flicker = 0.16f; break;
                case VfxElement.Explosive: color = new Color(255, 145, 55); radius = 112f; intensity = 1.5f; flicker = 0.18f; break;
                case VfxElement.Ice: color = new Color(110, 200, 255); radius = 112f; intensity = 1.5f; break;
                case VfxElement.Dark: radius = 110f; intensity = 1.55f; flicker = 0.08f; break;
                case VfxElement.Wind:
                    radius = 104f; intensity = 1.35f;
                    if (IsFireTornado(b)) { color = new Color(255, 120, 35); radius = 200f; intensity = 1.8f; flicker = 0.14f; }
                    break;
                case VfxElement.Mud: case VfxElement.Wood: case VfxElement.Bone: radius = 46f; intensity = 0.7f; break;
            }
            if (flicker > 0f)
            {
                double ph = time * 23.0 + b.pcTrailPos.X * 0.05;
                intensity *= 1f + flicker * (float)(Math.Sin(ph) * 0.6 + Math.Sin(ph * 2.3) * 0.4);
            }
        }

        /// <summary>Apunta en el mapa de luz las particulas que brillan (las mas nuevas primero, hasta llenar el tope).</summary>
        internal static void AddParticleLights()
        {
            for (int i = s_count - 1; i >= 0 && ParticleLighting.HasRoom; i--)
            {
                ref Particle p = ref s_p[i];
                if (p.LightR <= 0f) continue;
                float t = p.Age / p.Life;
                float k = p.LightI * (1f - t);
                if (k < 0.015f) continue;
                ParticleLighting.Add(p.Pos.X, p.Pos.Y + p.Pos.Z * 0.5f, p.LightR, ParticleColor(ref p, t) * k);
            }
        }

        // ================================================================== piezas comunes

        /// <summary>Halo, luz y chispas secundarias de una rafaga: solo en parte de ella, para no saturar.</summary>
        private static void Sparkle(ref Particle p, int k)
        {
            if (Ultra || (k & 1) == 0) p.Flags |= PF.Core;
            if (k % 3 == 0) { p.LightR = 20f; p.LightI = 0.24f; }
            if (k % (Ultra ? 4 : 8) == 1) p.Flags |= PF.Trail;
        }

        /// <summary>Chispa secundaria: mota que se queda atras, cae un poco y mengua hasta desaparecer.</summary>
        private static void EmitSecondary(ref Particle src, float dt)
        {
            src.TrailAcc += dt;
            if (src.TrailAcc < 0.035f || src.Age > src.Life * 0.7f) return;
            src.TrailAcc = 0f;
            int i = New(PrioLow); if (i < 0) return;
            ref Particle p = ref s_p[i];
            p.Pos = src.Pos;
            p.Vel = src.Vel * 0.12f + new Vector3(R(-14f, 14f), R(-10f, 10f), R(-6f, 16f));
            p.Gravity = 90f; p.Drag = 1.6f;
            p.Life = R(0.22f, 0.42f); p.Size0 = src.Size0 * 0.55f; p.Size1 = 0.4f; p.Alpha = 0.9f;
            p.C0 = src.C0; p.C1 = src.C1; p.Cell = CellEmber;
            p.Flags = PF.Additive | (src.Flags & (PF.Thermal | PF.Cool));
        }

        /// <summary>Humo translucido que nace encendido por dentro y se va apagando.</summary>
        private static void HotSmoke(Vector3 pos, int n, Color c0, Color c1, float size0, float size1, float life,
            float alpha, float rise, float spreadSpeed, Color heat)
        {
            int from = s_count;
            Smoke(pos, n, c0, c1, size0, size1, life, alpha, rise, spreadSpeed);
            for (int i = from; i < s_count; i++) { s_p[i].Flags |= PF.Lit; s_p[i].Heat = heat; }
        }

        /// <summary>Brasas que suben con el calor, se balancean y se apagan encogiendo.</summary>
        private static void RisingEmbers(Vector3 pos, int n, float life, float spread)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos + new Vector3(R(-spread, spread), R(-spread, spread) * 0.6f, R(-4f, 6f));
                p.Vel = new Vector3(R(-22f, 22f), R(-12f, 12f), R(20f, 70f));
                p.Gravity = -48f; p.Drag = 0.9f; p.Length = R(0f, MathHelper.TwoPi);
                p.Life = life * R(0.55f, 1.25f); p.Size0 = R(2.8f, 4.6f); p.Size1 = 0.5f; p.Alpha = 1f; p.FadeIn = 0.05f;
                p.Cell = CellEmber; p.Flags = PF.Additive | PF.Thermal | PF.Core | PF.Sway;
                p.LightR = 22f; p.LightI = 0.26f;
            }
        }

        private static void Flames(Vector3 pos, int n, float size)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos + new Vector3(R(-6f, 6f), R(-4f, 4f), R(-4f, 3f));
                p.Vel = new Vector3(R(-12f, 12f), R(-6f, 6f), R(24f, 55f));
                p.Drag = 1.4f; p.Rot = R(-0.35f, 0.35f); p.RotVel = R(-1f, 1f);
                p.Life = R(0.28f, 0.5f); p.Size0 = size * R(0.9f, 1.4f); p.Size1 = p.Size0 * 0.35f; p.Alpha = 0.85f;
                p.Cell = CellFlame; p.Flags = PF.Additive | PF.Thermal;
                p.LightR = 30f; p.LightI = 0.25f;
            }
        }

        /// <summary>Destellos en estrella que flotan y se apagan (hielo y magia).</summary>
        private static void Glints(Vector3 pos, int n, Color c, float speed, float life, float size)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos; p.Vel = Burst(speed * 0.2f, speed, 5f, 70f);
                p.Gravity = 60f; p.Drag = 2.2f; p.Rot = R(-0.5f, 0.5f); p.RotVel = R(-2.5f, 2.5f);
                p.Life = life * R(0.6f, 1.3f); p.Size0 = size * R(1.2f, 2.2f); p.Size1 = 1f; p.Alpha = 1f;
                p.C0 = Mix(Color.White, c, 0.3f); p.C1 = c; p.Cell = CellStar; p.Flags = PF.Additive;
                p.LightR = 20f; p.LightI = 0.22f;
            }
        }

        /// <summary>Escarcha brillante pegada al suelo que se derrite despacio.</summary>
        private static void FrostPatch(Vector2 ground, float size, float life)
        {
            int i = New(); if (i < 0) return;
            ref Particle p = ref s_p[i];
            p.Pos = V3(ground, 0f); p.Life = life; p.Size0 = size * 0.7f; p.Size1 = size; p.Alpha = 0.3f;
            p.C0 = new Color(110, 190, 255); p.C1 = new Color(30, 110, 255); p.Cell = CellGlow; p.Flags = PF.Additive | PF.Ground;
        }

        // ================================================================== rayo ramificado

        private static void BoltSegment(Vector3 a, Vector3 b, Color c, float width, float life)
        {
            var d = new Vector2(b.X - a.X, b.Y + b.Z - a.Y - a.Z);
            int i = New(); if (i < 0) return;
            ref Particle p = ref s_p[i];
            p.Pos = (a + b) * 0.5f; p.Rot = (float)Math.Atan2(d.Y, d.X); p.Length = d.Length() * 1.35f;
            p.Size0 = width; p.Size1 = width * 0.7f; p.Life = life; p.Alpha = 1f;
            p.C0 = Color.White; p.C1 = c; p.Cell = CellSpark; p.Flags = PF.Additive | PF.Oriented | PF.Core;
            p.LightR = 30f; p.LightI = 0.28f;
        }

        /// <summary>Arco electrico en zigzag de un punto a otro, del que salen ramas mas finas.</summary>
        private static void BranchBolt(Vector3 from, Vector3 to, Color c, float width, int branches, float life)
        {
            Vector3 d = to - from;
            float len = new Vector2(d.X, d.Y + d.Z).Length();
            if (len < 4f) return;
            int segs = Math.Clamp((int)(len / 11f), 3, 14);
            var side = new Vector3(-(d.Y + d.Z) / len, d.X / len, 0f);
            float amp = Math.Min(9f, len * 0.16f);
            Vector3 prev = from;
            for (int s = 1; s <= segs; s++)
            {
                Vector3 next = from + d * (s / (float)segs);
                if (s < segs) next += side * R(-amp, amp);
                BoltSegment(prev, next, c, width, life);
                if (branches > 0 && s < segs && s_rng.Next(segs) < branches * 2)
                {
                    branches--;
                    // Rama: sigue hacia delante, abriendose a un lado, cada vez mas fina.
                    float turn = R(0.5f, 1.1f) * (s_rng.Next(2) == 0 ? -1f : 1f);
                    Vector3 dir = d / len + side * turn, p0 = next;
                    int n = 2 + s_rng.Next(3);
                    for (int k = 0; k < n; k++)
                    {
                        Vector3 p1 = p0 + dir * R(6f, 11f) + side * R(-4f, 4f);
                        BoltSegment(p0, p1, c, width * (0.65f - 0.12f * k), life * 0.85f);
                        p0 = p1;
                    }
                }
                prev = next;
            }
        }

        // ================================================================== tornado

        private static bool IsFireTornado(Bullet b) => b.towerID == 4 && b.sprite != null && b.sprite.contentSize.width > 80f;

        /// <summary>Particula que gira alrededor de un eje que avanza, cada una a su velocidad.</summary>
        private static int Swirl(Vector2 axis, float z, float rad, Vector2 drift, float life, int prio)
        {
            int i = New(prio); if (i < 0) return -1;
            ref Particle p = ref s_p[i];
            p.Flags = PF.Swirl; p.Anchor = axis; p.Drift = drift;
            p.Ang = R(0f, MathHelper.TwoPi); p.Omega = R(6f, 15f); p.Rad = rad; p.RadVel = R(6f, 26f);
            p.Pos.Z = z; p.Vel.Z = R(12f, 46f); p.Life = life * R(0.7f, 1.3f); p.FadeIn = 0.12f;
            SwirlStep(ref p, 0f);
            return i;
        }

        private static void SwirlStep(ref Particle p, float dt)
        {
            p.Ang += p.Omega * dt; p.Rad += p.RadVel * dt;
            p.Anchor += p.Drift * dt; p.Drift *= 1f / (1f + 1.5f * dt);
            float cos = (float)Math.Cos(p.Ang), sin = (float)Math.Sin(p.Ang);
            p.Pos = new Vector3(p.Anchor.X + cos * p.Rad, p.Anchor.Y + sin * p.Rad * 0.42f, p.Pos.Z + p.Vel.Z * dt);
            // Velocidad aparente: orienta y alarga la estela luminosa.
            p.Vel.X = -sin * p.Rad * p.Omega; p.Vel.Y = cos * p.Rad * p.Omega * 0.42f;
            p.Rot += p.RotVel * dt;
        }

        private static void SwirlStreak(ref Particle p, Color c, float size, bool fire)
        {
            p.Size0 = size; p.Size1 = size * 0.4f; p.Alpha = 0.95f; p.Stretch = 0.07f; p.Cell = CellSpark;
            p.C0 = Color.White; p.C1 = c;
            p.Flags |= PF.Additive | PF.Core | (fire ? PF.Thermal : PF.None);
            p.LightR = 20f; p.LightI = 0.18f;
        }

        private static void SwirlDust(ref Particle p, Color c, float size)
        {
            p.Size0 = size; p.Size1 = size * 2.2f; p.Alpha = 0.34f; p.C0 = c; p.C1 = Mix(c, Color.DimGray, 0.5f);
            p.Rot = R(0f, MathHelper.TwoPi); p.RotVel = R(-3f, 3f); p.Cell = (byte)(CellSmoke0 + s_rng.Next(3));
        }

        private static void SwirlBurst(Vector2 ground, float h, int n, Color c)
        {
            for (int k = 0; k < n; k++)
            {
                int i = Swirl(ground, R(0f, h), R(5f, 16f), Vector2.Zero, 0.5f, PrioNormal); if (i < 0) return;
                if (k % 3 == 2) SwirlDust(ref s_p[i], new Color(200, 200, 180), 7f);
                else SwirlStreak(ref s_p[i], c, 4.2f, false);
            }
        }

        private static void Tornado(Bullet b, Vector2 pos, Vector2 vel, Color c, float dt)
        {
            bool fire = IsFireTornado(b);
            CCSize size = b.sprite.contentSize;
            float w = size.width * 0.5f, h = size.height * 0.8f;
            var foot = new Vector2(pos.X, pos.Y - h * 0.5f);
            b.pcTrailAcc += dt * (fire ? 95f : 52f) * CountScale;
            for (int guard = 0; b.pcTrailAcc >= 1f && guard < 12; guard++)
            {
                b.pcTrailAcc -= 1f;
                float up = R(0f, 1f);
                int i = Swirl(foot, up * h, w * MathHelper.Lerp(0.3f, 0.95f, up), vel * 0.85f, 0.5f, PrioLow);
                if (i < 0) { b.pcTrailAcc = 0f; return; }
                int kind = s_rng.Next(10);
                if (kind < 6) SwirlStreak(ref s_p[i], c, fire ? 5f : 4f, fire);
                else if (kind < 9)
                {
                    // Polvo que levanta el pie del remolino.
                    s_p[i].Pos.Z = R(0f, h * 0.25f);
                    SwirlDust(ref s_p[i], fire ? new Color(120, 80, 60) : new Color(205, 200, 175), 6f);
                    if (fire) { s_p[i].Flags |= PF.Lit; s_p[i].Heat = FireHeat; }
                }
                else if (fire) RisingEmbers(V3(foot, h * 0.4f), 1, 1.1f, w * 0.5f);
                else { s_p[i].Size0 = 8f; s_p[i].Size1 = 1f; s_p[i].Alpha = 0.9f; s_p[i].C0 = Color.White; s_p[i].C1 = c; s_p[i].Cell = CellStar; s_p[i].Flags |= PF.Additive; }
            }
            if (b.pcTrailAcc > 2f) b.pcTrailAcc = 2f;
        }

        // ================================================================== estelas de proyectiles

        private static void UpdateTrails(float dt)
        {
            BattleScene board = BattleScene.current;
            if (!Enabled || board == null || board.children == null) return;
            foreach (CCNode node in board.children)
                if (node is Bullet b && b.sprite != null && b.sprite.visible && b.towerID > 0) Trail(b, dt);
        }

        private static void Trail(Bullet b, float dt)
        {
            Vector2 pos = DynamicLighting.Center(b.sprite);
            if (!b.pcTrailReady) { b.pcTrailReady = true; b.pcTrailPos = pos; return; }
            Vector2 d = pos - b.pcTrailPos;
            b.pcTrailPos = pos;
            float dist = d.Length();
            if (dist > 160f) return; // salto, no recorrido
            VfxElement e = ElementForTower(b.towerID);
            Color c = DynamicLighting.ColorForTower(b.towerID);
            if (e == VfxElement.Wind) { Tornado(b, pos, d / dt, c, dt); return; }
            if (dist < 0.05f) return;
            Vector2 dir = d / dist;
            // Una mota cada pocos pixeles recorridos: la estela sale igual de densa a x1, a x2 y a cualquier FPS.
            float step = (e == VfxElement.Fire || e == VfxElement.Explosive ? 5f : 6.5f) / MathHelper.Clamp(CountScale, 0.3f, 1.4f);
            float acc = b.pcTrailAcc + dist;
            float size = MathHelper.Clamp(b.sprite.contentSize.height, 12f, 48f);
            while (acc >= step)
            {
                acc -= step;
                TrailMote(e, pos - dir * (acc + size * 0.25f), dir, c, size);
            }
            b.pcTrailAcc = acc;
        }

        private static void TrailMote(VfxElement e, Vector2 at, Vector2 dir, Color c, float size)
        {
            const float z = 8f;
            int i = New(PrioLow); if (i < 0) return;
            int dice = s_rng.Next(12);
            ref Particle p = ref s_p[i];
            p.Pos = new Vector3(at.X + R(-1.5f, 1.5f), at.Y - z + R(-1.5f, 1.5f), z);
            p.Vel = new Vector3(-dir.X * R(8f, 30f) + R(-9f, 9f), -dir.Y * R(8f, 30f) + R(-9f, 9f), R(-4f, 10f));
            p.Drag = 1.6f; p.Alpha = 0.8f; p.C0 = Color.White; p.C1 = c; p.Cell = CellGlow; p.Flags = PF.Additive;
            switch (e)
            {
                case VfxElement.Fire:
                case VfxElement.Explosive:
                    if (dice == 0)
                    {
                        // Humo encendido que queda flotando.
                        p.Flags = PF.Lit; p.Heat = FireHeat; p.C0 = new Color(120, 105, 95); p.C1 = new Color(65, 62, 62);
                        p.Cell = (byte)(CellSmoke0 + s_rng.Next(3)); p.Rot = R(0f, MathHelper.TwoPi); p.RotVel = R(-1f, 1f);
                        p.Vel.Z = R(14f, 28f); p.Life = R(0.6f, 1f); p.Size0 = size * 0.35f; p.Size1 = size * 0.95f; p.Alpha = 0.34f; p.FadeIn = 0.15f;
                        return;
                    }
                    p.Flags |= PF.Thermal;
                    if (dice < 4)
                    {
                        // Brasa suelta que sube y se apaga.
                        p.Cell = CellEmber; p.Flags |= PF.Core | PF.Sway; p.Gravity = -45f; p.Length = R(0f, MathHelper.TwoPi);
                        p.Vel.X += R(-22f, 22f); p.Vel.Y += R(-16f, 16f);
                        p.Life = R(0.7f, 1.3f); p.Size0 = R(3.2f, 5f); p.Size1 = 0.4f; p.LightR = 20f; p.LightI = 0.22f;
                        return;
                    }
                    float side = R(-0.3f, 0.3f) * size; // tan ancha como el proyectil
                    p.Pos.X -= dir.Y * side; p.Pos.Y += dir.X * side;
                    p.Life = R(0.4f, 0.72f); p.Size0 = size * R(0.5f, 0.75f); p.Size1 = size * 0.1f; p.Alpha = 0.66f;
                    p.LightR = 26f; p.LightI = 0.16f;
                    return;
                case VfxElement.Ice:
                    if (dice < 5)
                    {
                        p.Cell = CellStar; p.Gravity = 26f; p.Rot = R(-0.6f, 0.6f); p.RotVel = R(-2f, 2f); p.Alpha = 1f;
                        p.Life = R(0.4f, 0.9f); p.Size0 = R(7f, 13f); p.Size1 = 1f; p.LightR = 18f; p.LightI = 0.18f;
                    }
                    else if (dice < 7)
                    {
                        // Niebla fria.
                        p.Flags = PF.None; p.C0 = new Color(215, 238, 255); p.C1 = new Color(170, 210, 245);
                        p.Cell = (byte)(CellSmoke0 + s_rng.Next(3)); p.Rot = R(0f, MathHelper.TwoPi);
                        p.Life = R(0.6f, 1f); p.Size0 = size * 0.25f; p.Size1 = size * 0.75f; p.Alpha = 0.2f; p.FadeIn = 0.2f;
                    }
                    else
                    {
                        p.Flags |= PF.Cool; p.Life = R(0.35f, 0.62f); p.Size0 = size * 0.56f; p.Size1 = size * 0.1f; p.Alpha = 0.72f;
                        p.LightR = 24f; p.LightI = 0.14f;
                    }
                    return;
                case VfxElement.Mud:
                    p.Flags = PF.Bounce; p.Cell = CellDrop; p.C0 = p.C1 = new Color(135, 98, 58); p.Gravity = 260f; p.Restitution = 0.1f; p.Friction = 0.3f;
                    p.Life = R(0.3f, 0.5f); p.Size0 = R(2f, 3.4f); p.Size1 = 1f;
                    return;
                case VfxElement.Water:
                    if (dice < 5)
                    {
                        p.Flags = PF.Bounce; p.Cell = CellDrop; p.C0 = p.C1 = new Color(190, 235, 255); p.Gravity = 240f; p.Restitution = 0.2f; p.Friction = 0.4f;
                        p.Life = R(0.35f, 0.6f); p.Size0 = R(2f, 3.4f); p.Size1 = 0.8f;
                        return;
                    }
                    break;
                case VfxElement.Metal:
                    // Trazo caliente y corto detras de la bala.
                    p.Cell = CellSpark; p.Flags |= PF.Oriented | PF.Thermal; p.Rot = (float)Math.Atan2(dir.Y, dir.X);
                    p.Vel = Vector3.Zero; p.Length = 15f; p.Life = 0.16f; p.Size0 = 3.4f; p.Size1 = 0.6f; p.Alpha = 0.6f;
                    return;
                case VfxElement.Wood:
                case VfxElement.Bone:
                    p.Life = 0.2f; p.Size0 = size * 0.22f; p.Size1 = 0.6f; p.Alpha = 0.3f;
                    return;
            }
            // Magia, energia, veneno y agua: cinta luminosa de su color con destellos sueltos.
            if (dice < 3)
            {
                p.Cell = CellStar; p.Gravity = 14f; p.Rot = R(-0.6f, 0.6f); p.RotVel = R(-2f, 2f); p.Alpha = 1f;
                p.Life = R(0.35f, 0.7f); p.Size0 = R(6f, 11f); p.Size1 = 0.8f; p.LightR = 18f; p.LightI = 0.2f;
                return;
            }
            p.C0 = Mix(Color.White, c, 0.45f);
            p.Life = R(0.32f, 0.6f); p.Size0 = size * R(0.48f, 0.66f); p.Size1 = size * 0.08f; p.Alpha = 0.82f;
            p.LightR = 24f; p.LightI = 0.16f;
        }
    }
}
