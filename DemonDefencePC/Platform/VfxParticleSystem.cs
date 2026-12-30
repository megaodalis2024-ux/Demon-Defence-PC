// Particulas de disparo, impacto y muerte con fisica 3D sobre el plano 2.5D (opcion "Particulas VFX").
//
//  - Pool preasignado de 4000 structs, vertices e indices tambien preasignados: cero asignaciones por frame.
//    El tope real de particulas vivas (MaxActive) depende de la calidad; ver VfxElementEffects.cs.
//  - Cada particula vive en (X, Y, Z): X/Y sobre el tablero, Z = altura sobre el suelo. Se dibuja elevada en
//    (X, Y + Z) (en coordenadas GL del tablero, Y hacia arriba) y su sombra cae en el suelo segun la luz del mundo:
//    los escombros siempre; chispas, brasas y gotas solo en Ultra.
//  - Gravedad en Z, arrastre del aire, rotacion, tamano/opacidad por curva de vida y rebote al tocar el suelo
//    (VZ = -VZ * restitucion, friccion horizontal).
//  - Texturas procedurales generadas al arrancar en un atlas 512x512 con mipmaps: humo FBM, chispa alargada,
//    onda expansiva, fogonazo, esquirla, cristal de hielo, brasa, gota y halo.
//  - Un solo draw call para todas las particulas: alfa premultiplicado, y las aditivas se escriben con alfa 0
//    (con BlendState.AlphaBlend premultiplicado, alfa 0 = suma pura). Otro draw call para las sombras.
//  - Destellos de luz de 50-80 ms que se suman a la iluminacion dinamica (rebotan en el suelo y en las torres).
using System;
using System.Collections.Generic;
using cocos2d;
using DemonDefence;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public enum VfxElement { Metal, Fire, Explosive, Ice, Electric, Energy, Water, Poison, Mud, Wood, Gold, Dark, Bone, Wind }

    public static partial class VfxParticleSystem
    {
        public const int Capacity = 4000;

        // ---- celdas del atlas (4x4 de 128 px) ----
        private const int CellSmoke0 = 0, CellSmoke1 = 1, CellSmoke2 = 2, CellGlow = 3, CellSpark = 4, CellRing = 5,
            CellMuzzle = 6, CellShard = 7, CellCrystal = 8, CellEmber = 9, CellDrop = 10, CellShard2 = 11,
            CellStar = 12, CellFlame = 13, CellCount = 14;

        [Flags]
        private enum PF : ushort
        {
            None = 0,
            Additive = 1,   // luz pura (chispas, fogonazos, nucleos)
            Thermal = 2,    // color por temperatura: blanco -> amarillo -> naranja -> rojo oscuro
            Shadow = 4,     // proyecta sombra en el suelo
            Ground = 8,     // tumbada en el plano del suelo (onda expansiva)
            Bounce = 16,    // rebota al tocar el suelo
            Oriented = 32,  // quad alargado con angulo fijo (segmentos de arco electrico)
            Cool = 64,      // rampa fria: blanco -> cian -> azul (torres de energia/hielo)
            Ambient = 128,  // particula ambiental de los bordes (cuenta aparte, tope 60-90)
            Twinkle = 256,  // parpadeo suave (luciernagas, estrellas, polen)
            Settle = 512,   // al tocar el suelo se posa y se desvanece (nieve, hojas)
            Sway = 1024,    // vaiven lateral (hojas, petalos, burbujas)
            Swirl = 2048,   // gira en espiral alrededor de un eje que avanza (tornado)
            Core = 4096,    // nucleo blanco + halo difuminado alrededor
            Lit = 8192,     // humo iluminado por dentro (color Heat al nacer)
            Trail = 16384,  // va soltando chispas secundarias
        }

        public enum AmbientKind { None, Fireflies, Snow, LeavesPollen, Sand, Embers, Bubbles, Stars, SeaSpray, Petals, Dust }

        private static AmbientKind s_ambientKind;
        private static Color s_ambA, s_ambB;
        private static int s_ambientCount;
        /// <summary>Particulas ambientales vivas (panel F3).</summary>
        public static int AmbientCount => s_ambientCount;
        private static float s_ambientAcc;

        /// <summary>Lo activa ThemeSceneryBorder cada frame (modo Tematico con la camara 2.5D en batalla).</summary>
        public static bool AmbientActive;

        public static void SetAmbient(AmbientKind kind, Color a, Color b)
        {
            s_ambientKind = kind; s_ambA = a; s_ambB = b;
        }

        private static int AmbientCap => Quality switch { VfxQuality.Ultra => 50, VfxQuality.High => 44, _ => 36 }; // motas de los bordes (sin GC)

        // ---- ajustes finos de presencia (ver informe) ----
        /// <summary>Opacidad de la nube blanca original de muerte con VFX en Alto/Ultra (64/255 = 25 %).</summary>
        public const byte OriginalCloudOpacity = 64;
        private const float SparkSizeMul = 2.6f;      // chispas 2,6x mas grandes que antes
        private const float SparkStretch = 0.075f;    // estela por velocidad (antes 0,035): ~2,1x mas larga
        private const float SparkRestitution = 0.55f; // rebote claro en el suelo (antes 0,45)
        private const int DeathSparksUltra = 40, DeathSparksHigh = 28;
        private const float BeamSparksPerSecond = 55f; // chorro continuo del rayo (Ultra; x0,55 en Alto)
        private const float BeamMuzzleInterval = 0.06f;

        private struct Particle
        {
            public Vector3 Pos, Vel;
            public float Gravity, Drag, Restitution, Friction;
            public float Rot, RotVel;
            public float Age, Life;
            public float Size0, Size1, Alpha, FadeIn, Stretch, Length;
            public Color C0, C1;
            public byte Cell;
            public PF Flags;
            public float LightR, LightI;      // luz que proyecta en el mapa de ParticleLighting (0 = ninguna)
            public Color Heat;                // brillo interior del humo (PF.Lit)
            public Vector2 Anchor, Drift;     // PF.Swirl: eje de giro y su avance
            public float Ang, Omega, Rad, RadVel, TrailAcc;
        }

        private struct Flash
        {
            public Vector2 Pos;
            public Color Color;
            public float Radius, Intensity, Age, Life;
        }

        private static readonly Particle[] s_p = new Particle[Capacity];
        private static int s_count;
        private static readonly VertexPositionColorTexture[] s_verts = new VertexPositionColorTexture[MaxQuads * 4];
        private static readonly VertexPositionColorTexture[] s_shadowVerts = new VertexPositionColorTexture[Capacity * 4];
        private static readonly short[] s_indices = BuildIndices();
        private static readonly Flash[] s_flashes = new Flash[80];
        private static int s_flashCount;
        private static readonly Random s_rng = new Random(20261218);
        private static Texture2D s_atlas;

        // Disparos pendientes: la bala se coloca justo despues de anadirse a la escena, asi que el fogonazo
        // se emite en el siguiente tick, cuando ya tiene posicion y objetivo.
        private static readonly Bullet[] s_pendingShots = new Bullet[64];
        private static int s_pendingCount;

        // Rayos continuos activos (torre de rayo): se refrescan desde la torre y emiten cada frame.
        public struct BeamState { internal int Slot, Token; }
        private struct Beam
        {
            public Vector2 From;
            public ToBeatObject Target;
            public int TowerId, Level, Token;
            public float Ttl, SparkAcc, MuzzleAcc;
        }
        private static readonly Beam[] s_beams = new Beam[32];
        private static int s_beamToken;

        public static VfxQuality Quality => DisplayManager.Settings.VfxParticles;
        public static bool Enabled => Quality != VfxQuality.Classic && DisplayManager.Settings.ParticleLevel > 0;
        private static bool Ultra => Quality == VfxQuality.Ultra;
        private static float CountScale => (Ultra ? 1f : 0.55f) * DisplayManager.Settings.ParticleScale * LoadScale * LoadGovernor.Particles;

        public static int ActiveCount => s_count;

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

        public static void Clear()
        {
            s_count = 0;
            s_flashCount = 0;
            Array.Clear(s_pendingShots, 0, s_pendingCount);
            s_pendingCount = 0;
            Array.Clear(s_beams, 0, s_beams.Length);
            s_ambientCount = 0;
            s_ambientAcc = 0f;
        }

        // ================================================================== ambiente de los bordes

        private static Vector2[] s_ambientSpots;

        /// <summary>Puntos del margen que la camara 2.5D ve de verdad (los calcula ThemeSceneryBorder).</summary>
        public static void SetAmbientSpots(Vector2[] spots) => s_ambientSpots = spots;

        /// <summary>Punto del margen exterior (o como mucho ~60 px dentro de una esquina del tablero).</summary>
        private static Vector2 AmbientSpot()
        {
            if (s_ambientSpots != null && s_ambientSpots.Length > 0)
                return s_ambientSpots[s_rng.Next(s_ambientSpots.Length)] + new Vector2(R(-8f, 8f), R(-8f, 8f));
            for (int tries = 0; tries < 6; tries++)
            {
                var p = new Vector2(R(-170f, 970f), R(-20f, 620f));
                bool outside = p.X < 0f || p.X > 800f || p.Y < 0f || p.Y > 480f;
                if (outside) return p;
                float cx = p.X < 400f ? p.X : 800f - p.X, cy = p.Y < 240f ? p.Y : 480f - p.Y;
                if (cx * cx + cy * cy < 60f * 60f) return p; // entra un 5-8 % por las esquinas
            }
            return new Vector2(R(-170f, -10f), R(0f, 600f));
        }

        private static void SpawnAmbient()
        {
            int i = New(PrioLow); if (i < 0) return;
            ref Particle p = ref s_p[i];
            Vector2 g = AmbientSpot();
            p.Flags = PF.Ambient;
            p.Length = R(0f, MathHelper.TwoPi); // fase del parpadeo / vaiven
            switch (s_ambientKind)
            {
                case AmbientKind.Fireflies: // esporas/luciernagas lentas y brillantes
                    p.Pos = V3(g, R(4f, 34f)); p.Vel = new Vector3(R(-10f, 10f), R(-8f, 8f), R(-3f, 5f));
                    p.Life = R(3.5f, 6.5f); p.Size0 = R(3.2f, 5f); p.Size1 = p.Size0 * 0.8f; p.Alpha = 0.95f; p.FadeIn = 0.25f;
                    p.C0 = s_ambA; p.C1 = s_ambB; p.Cell = CellEmber; p.Drag = 0.15f;
                    p.Flags |= PF.Additive | PF.Twinkle | PF.Sway;
                    break;
                case AmbientKind.Stars: // polvo cosmico que titila casi quieto
                    p.Pos = V3(g, R(10f, 60f)); p.Vel = new Vector3(R(-4f, 4f), R(-3f, 3f), 0f);
                    p.Life = R(2.5f, 5f); p.Size0 = R(2.4f, 4.2f); p.Size1 = p.Size0; p.Alpha = 1f; p.FadeIn = 0.3f;
                    p.C0 = s_ambA; p.C1 = s_ambB; p.Cell = CellGlow; p.Flags |= PF.Additive | PF.Twinkle;
                    break;
                case AmbientKind.Snow: // copos finos cruzando en diagonal
                    p.Pos = V3(g + new Vector2(40f, 0f), R(50f, 130f)); p.Vel = new Vector3(R(-38f, -24f), R(-6f, 4f), R(-30f, -20f));
                    p.Life = 6f; p.Size0 = R(1.8f, 3.2f); p.Size1 = p.Size0; p.Alpha = R(0.7f, 0.95f); p.FadeIn = 0.15f;
                    p.C0 = s_ambA; p.C1 = s_ambB; p.Cell = CellGlow; p.Flags |= PF.Settle | PF.Sway;
                    break;
                case AmbientKind.LeavesPollen:
                case AmbientKind.Petals:
                    if (s_rng.Next(3) == 0) goto case AmbientKind.Dust; // motas de polen calido
                    p.Pos = V3(g, R(60f, 120f)); p.Vel = new Vector3(R(8f, 22f), R(-4f, 4f), R(-20f, -12f));
                    p.Life = 8f; p.Size0 = R(3.6f, 5.4f); p.Size1 = p.Size0; p.Alpha = 0.95f; p.FadeIn = 0.15f;
                    p.Rot = R(0f, MathHelper.TwoPi); p.RotVel = R(-2.6f, 2.6f);
                    p.C0 = s_ambA; p.C1 = Mix(s_ambA, s_ambB, R(0f, 1f));
                    p.Cell = (byte)(s_ambientKind == AmbientKind.Petals ? CellCrystal : CellShard2);
                    p.Flags |= PF.Settle | PF.Sway;
                    break;
                case AmbientKind.Dust: // motas de polen o polvo flotando
                    p.Pos = V3(g, R(6f, 40f)); p.Vel = new Vector3(R(-8f, 8f), R(-5f, 5f), R(-2f, 6f));
                    p.Life = R(3f, 5.5f); p.Size0 = R(1.8f, 3f); p.Size1 = p.Size0; p.Alpha = 0.8f; p.FadeIn = 0.25f;
                    p.C0 = s_ambB; p.C1 = s_ambB; p.Cell = CellEmber; p.Drag = 0.2f;
                    p.Flags |= PF.Additive | PF.Twinkle;
                    break;
                case AmbientKind.Sand: // rafagas translucidas de arena + granos
                    if (s_rng.Next(2) == 0) goto case AmbientKind.Dust;
                    p.Pos = V3(new Vector2(g.X - 60f, g.Y), R(4f, 22f)); p.Vel = new Vector3(R(110f, 180f), R(-10f, 10f), R(-2f, 4f));
                    p.Life = R(1.6f, 2.6f); p.Size0 = R(18f, 26f); p.Size1 = R(40f, 60f); p.Alpha = R(0.12f, 0.2f); p.FadeIn = 0.25f;
                    p.Rot = R(0f, MathHelper.TwoPi); p.RotVel = R(-0.5f, 0.5f);
                    p.C0 = s_ambA; p.C1 = s_ambA; p.Cell = (byte)(CellSmoke0 + s_rng.Next(3)); p.Drag = 0.25f;
                    break;
                case AmbientKind.Embers: // brasas y cenizas subiendo despacio
                    p.Pos = V3(g, R(0f, 10f)); p.Vel = new Vector3(R(-8f, 8f), R(-5f, 5f), R(14f, 32f));
                    p.Gravity = -6f; p.Life = R(3f, 5f); p.Size0 = R(2.4f, 3.8f); p.Size1 = p.Size0 * 0.4f; p.Alpha = 1f; p.FadeIn = 0.1f;
                    p.Cell = CellEmber; p.Drag = 0.3f;
                    p.Flags |= PF.Additive | PF.Thermal | PF.Twinkle | PF.Sway;
                    break;
                case AmbientKind.Bubbles: // burbujas subiendo con vaiven
                    p.Pos = V3(g, R(0f, 8f)); p.Vel = new Vector3(R(-4f, 4f), R(-3f, 3f), R(22f, 40f));
                    p.Life = R(3f, 5f); p.Size0 = R(2.4f, 4.4f); p.Size1 = p.Size0 * 1.25f; p.Alpha = 0.75f; p.FadeIn = 0.15f;
                    p.C0 = s_ambA; p.C1 = s_ambB; p.Cell = CellDrop; p.Drag = 0.2f; p.Flags |= PF.Sway;
                    break;
                case AmbientKind.SeaSpray: // brisa marina: gotitas y sal en horizontal
                    p.Pos = V3(g, R(8f, 45f)); p.Vel = new Vector3(R(26f, 48f), R(-6f, 6f), R(-4f, 4f));
                    p.Life = R(3f, 5f); p.Size0 = R(1.8f, 2.8f); p.Size1 = p.Size0; p.Alpha = 0.7f; p.FadeIn = 0.2f;
                    p.C0 = s_ambA; p.C1 = s_ambB; p.Cell = CellGlow; p.Drag = 0.1f; p.Flags |= PF.Sway;
                    break;
                default:
                    s_count--; return;
            }
            s_ambientCount++;
        }

        private static void UpdateAmbient(float dt)
        {
            if (!AmbientActive || s_ambientKind == AmbientKind.None) return;
            int cap = AmbientCap;
            s_ambientAcc += dt * cap / 3.5f;          // ~tope / vida media por segundo
            if (s_ambientCount == 0) s_ambientAcc = Math.Max(s_ambientAcc, cap * 0.5f); // al entrar ya hay ambiente
            while (s_ambientAcc >= 1f && s_ambientCount < cap)
            {
                s_ambientAcc -= 1f;
                SpawnAmbient();
            }
            if (s_ambientAcc > 4f) s_ambientAcc = 4f;
        }

        private static bool IsCool(VfxElement e) =>
            e == VfxElement.Energy || e == VfxElement.Ice || e == VfxElement.Electric || e == VfxElement.Water || e == VfxElement.Gold || e == VfxElement.Dark || e == VfxElement.Wind;

        // ================================================================== ganchos del juego

        public static VfxElement ElementForTower(int id)
        {
            switch (id)
            {
                case 1: case 14: return VfxElement.Poison;
                case 2: return VfxElement.Mud;
                case 3: return VfxElement.Metal;
                case 4: return VfxElement.Wind;                       // tornados
                case 8: case 18: return VfxElement.Electric;          // rayo continuo
                case 6: return VfxElement.Wood;
                case 7: return VfxElement.Ice;
                case 9: return VfxElement.Gold;
                case 13: case 15: return VfxElement.Explosive;
                case 16: return VfxElement.Water;
                case 10: case 17: return VfxElement.Fire;             // bolas de fuego del girasol y farol
                case 19: case 20: return VfxElement.Dark;
                case 21: return VfxElement.Bone;
                default: return VfxElement.Energy; // 5, 11, 12
            }
        }

        /// <summary>Lo llama Bullet.onEnter: el fogonazo se emite en el siguiente tick.</summary>
        internal static void OnBulletSpawned(Bullet b)
        {
            if (!Enabled || s_pendingCount >= s_pendingShots.Length) return;
            s_pendingShots[s_pendingCount++] = b;
        }

        private static void EmitPendingShots()
        {
            for (int i = 0; i < s_pendingCount; i++)
            {
                Bullet b = s_pendingShots[i];
                s_pendingShots[i] = null;
                if (b == null || !b.isRunning || b.towerID <= 0) continue;
                CCPoint start = b.startPoint ?? b.position;
                var from = new Vector2(start.x, start.y);
                Vector2 dir;
                if (b.tarPos != null && (b.tarPos.x != start.x || b.tarPos.y != start.y))
                    dir = new Vector2(b.tarPos.x - start.x, b.tarPos.y - start.y);
                else
                {
                    float r = MathHelper.ToRadians(-(b.sprite != null ? b.sprite.rotation + b.rotation : b.rotation));
                    dir = new Vector2((float)Math.Cos(r), (float)Math.Sin(r));
                }
                if (dir.LengthSquared() < 1e-4f) dir = Vector2.UnitY;
                dir.Normalize();
                Shot(from, dir, b.towerID);
            }
            s_pendingCount = 0;
        }

        /// <summary>Lo llama ToBeatObject.showHurtEffect: impacto de un proyectil o ataque sobre un objetivo.</summary>
        internal static void OnHit(ToBeatObject target, int towerID, int towerLevel)
        {
            if (!Enabled || target == null || target.sprite == null || !target.isRunning) return;
            CCPoint mid = target.getTargetMiddlePosition();
            float foot = target.position.y;
            float h = MathHelper.Clamp(mid.y - foot, 4f, 60f);
            Impact(new Vector2(mid.x, foot), h, towerID, towerLevel);
        }

        /// <summary>Lo llama Enemy.hurt cuando el enemigo muere.</summary>
        internal static void OnEnemyDeath(ToBeatObject enemy)
        {
            if (!Enabled || enemy == null || enemy.sprite == null) return;
            float h = MathHelper.Clamp(enemy.sprite.contentSize.height * 0.45f, 6f, 50f);
            Death(new Vector2(enemy.position.x, enemy.position.y), h, enemy.pcLastTowerId);
        }

        /// <summary>Lo llama GameMapObject.hurt cuando una roca u objeto del mapa se destruye.</summary>
        internal static void OnObjectDestroyed(ToBeatObject obj)
        {
            if (!Enabled || obj == null) return;
            CCPoint mid = obj.getTargetMiddlePosition();
            const float h = 12f;
            ObjectBlast(new Vector2(mid.x, mid.y - h), h, obj.pcLastTowerId);
        }

        /// <summary>Lo llama TowerBall en cada tick de dano del rayo: mantiene vivo el chorro de chispas.</summary>
        internal static void OnBeamTick(ref BeamState state, CCPoint from, ToBeatObject target, int towerId, int level, float dt)
        {
            if (!Enabled || target == null || from == null) return;
            int slot = state.Slot - 1;
            if (slot < 0 || slot >= s_beams.Length || s_beams[slot].Token != state.Token || s_beams[slot].Ttl <= 0f)
            {
                slot = -1;
                for (int i = 0; i < s_beams.Length; i++) if (s_beams[i].Ttl <= 0f) { slot = i; break; }
                if (slot < 0) return;
                s_beams[slot] = new Beam { Token = ++s_beamToken, MuzzleAcc = BeamMuzzleInterval };
                state.Slot = slot + 1; state.Token = s_beams[slot].Token;
            }
            ref Beam b = ref s_beams[slot];
            b.From = new Vector2(from.x, from.y);
            b.Target = target; b.TowerId = towerId; b.Level = level;
            b.Ttl = Math.Max(0.16f, dt * 1.6f); // el tick llega cada 0,1 s: sigue vivo hasta el siguiente
        }

        // ================================================================== efectos

        private static float R(float a, float b) => a + (float)s_rng.NextDouble() * (b - a);
        private static int N(float n) => Math.Max(1, (int)(n * CountScale + 0.5f));
        private static Vector3 V3(Vector2 g, float z) => new Vector3(g.X, g.Y, z);

        /// <summary>Velocidad aleatoria en un cono alrededor de dir (en el plano), con componente vertical.</summary>
        private static Vector3 Cone(Vector2 dir, float spreadDeg, float speedMin, float speedMax, float upMin, float upMax)
        {
            float a = (float)Math.Atan2(dir.Y, dir.X) + MathHelper.ToRadians(R(-spreadDeg, spreadDeg));
            float s = R(speedMin, speedMax);
            return new Vector3((float)Math.Cos(a) * s, (float)Math.Sin(a) * s, R(upMin, upMax));
        }

        private static Vector3 Burst(float speedMin, float speedMax, float upMin, float upMax)
        {
            float a = R(0f, MathHelper.TwoPi);
            float s = R(speedMin, speedMax);
            // El eje Y del tablero se ve aplastado por la inclinacion: se compensa un poco.
            return new Vector3((float)Math.Cos(a) * s, (float)Math.Sin(a) * s * 0.8f, R(upMin, upMax));
        }

        private static int New(int prio = PrioNormal)
        {
            // Tope por importancia: con la pantalla llena se pierden antes las estelas que los destellos.
            int max = MaxActive;
            if (s_count >= (prio == PrioKey ? Math.Min(Capacity, max + KeyReserve) : prio == PrioLow ? max * 7 / 10 : max)) return -1;
            s_p[s_count] = default;
            return s_count++;
        }

        private static void Glow(Vector3 pos, float size0, float size1, float life, Color c0, Color c1, float alpha = 1f)
        {
            int i = New(PrioKey); if (i < 0) return;
            ref Particle p = ref s_p[i];
            p.Pos = pos; p.Life = life; p.Size0 = size0; p.Size1 = size1; p.Alpha = alpha;
            p.C0 = c0; p.C1 = c1; p.Cell = CellGlow; p.Flags = PF.Additive | PF.Core;
            p.LightR = size1 * 1.5f; p.LightI = 0.4f * alpha;
        }

        private static void Ring(Vector2 ground, float size0, float size1, float life, Color c, float alpha)
        {
            int i = New(PrioKey); if (i < 0) return;
            ref Particle p = ref s_p[i];
            p.Pos = V3(ground, 0f); p.Life = life; p.Size0 = size0; p.Size1 = size1; p.Alpha = alpha;
            p.C0 = Color.White; p.C1 = c; p.Cell = CellRing; p.Flags = PF.Additive | PF.Ground;
        }

        private static void Sparks(Vector3 pos, int n, Vector2? dir, float spread, float speedMin, float speedMax,
            float upMin, float upMax, float life, Color? tint, float size = 2.4f, bool cool = false)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos;
                p.Vel = dir.HasValue ? Cone(dir.Value, spread, speedMin, speedMax, upMin, upMax)
                                     : Burst(speedMin, speedMax, upMin, upMax);
                p.Gravity = 460f; p.Drag = 1.3f;
                p.Life = life * R(0.75f, 1.35f); p.Size0 = size * SparkSizeMul * R(0.8f, 1.2f); p.Size1 = p.Size0 * 0.55f;
                p.Alpha = 1f; p.Stretch = SparkStretch; p.Cell = CellSpark;
                p.Flags = PF.Additive | PF.Bounce | (Ultra ? PF.Shadow : PF.None);
                p.Restitution = SparkRestitution; p.Friction = 0.75f;
                if (cool) p.Flags |= PF.Cool;
                else if (tint.HasValue) { p.C0 = Color.White; p.C1 = tint.Value; }
                else p.Flags |= PF.Thermal;
                Sparkle(ref p, k);
            }
        }

        /// <summary>Rafaga semiesferica de chispas incandescentes que suben, caen y rebotan en el suelo (Z = 0).</summary>
        private static void SparkBurst(Vector3 pos, int n, bool cool, float power = 1f)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos;
                p.Vel = Burst(70f * power, 270f * power, 90f * power, 330f * power);
                p.Gravity = 620f; p.Drag = 0.9f;
                p.Life = R(0.75f, 1.35f);
                p.Size0 = R(2.2f, 3.2f) * SparkSizeMul * 0.85f; p.Size1 = p.Size0 * 0.5f;
                p.Alpha = 1f; p.Stretch = SparkStretch; p.Cell = CellSpark;
                p.Flags = PF.Additive | PF.Bounce | (cool ? PF.Cool : PF.Thermal) | (Ultra ? PF.Shadow : PF.None);
                p.Restitution = SparkRestitution; p.Friction = 0.78f;
                Sparkle(ref p, k);
            }
        }

        private static int BurstCount => Math.Max(0, (int)Math.Round((Ultra ? DeathSparksUltra : DeathSparksHigh) * DisplayManager.Settings.ParticleScale * LoadGovernor.Particles));

        /// <summary>Humo volumetrico (mezcla alfa normal) que se expande detras del nucleo brillante:
        /// oscuro y semitransparente para dar contraste real sobre el fondo azul.</summary>
        private static void VolumeSmoke(Vector3 pos, int n, Color c0, Color c1, float size0, float size1, float alpha = 0.6f)
        {
            Smoke(pos, n, c0, c1, size0, size1, 1.9f, alpha, 24f, 48f);
        }

        /// <summary>Fogonazo direccional (cono con rayos y nucleo blanco) en la boca de la torre.</summary>
        private static void MuzzleFlash(Vector3 pos, float ang, Color tint, float length, float width, float life)
        {
            int i = New(PrioKey); if (i < 0) return;
            ref Particle p = ref s_p[i];
            p.Pos = pos; p.Rot = ang; p.Length = length;
            p.Size0 = width; p.Size1 = width * 1.3f; p.Life = life; p.Alpha = 1f;
            p.C0 = new Color(255, 250, 225); p.C1 = tint;
            p.Cell = CellMuzzle; p.Flags = PF.Additive | PF.Oriented;
        }

        private static void Embers(Vector3 pos, int n, float life)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos; p.Vel = Burst(30f, 120f, 60f, 190f);
                p.Gravity = 260f; p.Drag = 0.9f;
                p.Life = life * R(0.7f, 1.3f); p.Size0 = R(2.6f, 4.2f); p.Size1 = p.Size0 * 0.25f;
                p.LightR = 17f; p.LightI = 0.22f;
                p.Alpha = 1f; p.Cell = CellEmber; p.Stretch = 0.012f;
                p.Flags = PF.Additive | PF.Thermal | PF.Bounce | PF.Core | (Ultra ? PF.Shadow : PF.None);
                p.Restitution = 0.3f; p.Friction = 0.55f;
            }
        }

        private static void Smoke(Vector3 pos, int n, Color c0, Color c1, float size0, float size1, float life,
            float alpha, float rise, float spreadSpeed, Vector2 drift = default)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos + new Vector3(R(-4f, 4f), R(-3f, 3f), R(-2f, 4f));
                Vector3 v = Burst(spreadSpeed * 0.3f, spreadSpeed, 0f, 0f);
                p.Vel = new Vector3(v.X + drift.X, v.Y + drift.Y, rise * R(0.6f, 1.2f));
                p.Gravity = 0f; p.Drag = 1.8f;
                p.Rot = R(0f, MathHelper.TwoPi); p.RotVel = R(-0.9f, 0.9f);
                p.Life = life * R(0.75f, 1.25f); p.Size0 = size0 * R(0.8f, 1.2f); p.Size1 = size1 * R(0.85f, 1.2f);
                p.Alpha = alpha * R(0.75f, 1f); p.FadeIn = 0.12f;
                p.C0 = c0; p.C1 = c1; p.Cell = (byte)(CellSmoke0 + s_rng.Next(3));
            }
        }

        private static void Debris(Vector3 pos, int n, byte cell, Color c0, Color c1, float size, float speed, float life,
            float restitution = 0.38f, bool additive = false)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos; p.Vel = Burst(speed * 0.3f, speed, 70f, 210f);
                p.Gravity = 520f; p.Drag = 0.5f;
                p.Rot = R(0f, MathHelper.TwoPi); p.RotVel = R(-12f, 12f);
                p.Life = life * R(0.75f, 1.25f); p.Size0 = size * R(0.7f, 1.3f); p.Size1 = p.Size0 * 0.85f;
                p.Alpha = 1f; p.C0 = c0; p.C1 = c1; p.Cell = cell;
                p.Flags = PF.Bounce | PF.Shadow | (additive ? PF.Additive : PF.None);
                p.Restitution = restitution; p.Friction = 0.6f;
            }
        }

        private static void Arcs(Vector3 center, int bolts, Color c, float reach)
        {
            for (int b = 0; b < bolts; b++)
            {
                float a = R(0f, MathHelper.TwoPi);
                Vector3 pos = center;
                int segs = 4 + s_rng.Next(3);
                float segLen = reach / segs;
                float life = R(0.08f, 0.14f);
                for (int s = 0; s < segs; s++)
                {
                    a += R(-0.9f, 0.9f);
                    Vector3 step = new Vector3((float)Math.Cos(a) * segLen, (float)Math.Sin(a) * segLen * 0.8f, R(-segLen, segLen) * 0.4f);
                    int i = New(); if (i < 0) return;
                    ref Particle p = ref s_p[i];
                    p.Pos = pos + step * 0.5f; p.Rot = (float)Math.Atan2(step.Y + step.Z, step.X);
                    p.Length = segLen * 1.25f; p.Size0 = p.Size1 = 3.2f;
                    p.Life = life; p.Alpha = 1f; p.C0 = Color.White; p.C1 = c;
                    p.Cell = CellSpark; p.Flags = PF.Additive | PF.Oriented;
                    pos += step;
                }
            }
        }

        private static void Droplets(Vector3 pos, int n, Color c, float speed, float life)
        {
            for (int k = 0; k < n; k++)
            {
                int i = New(); if (i < 0) return;
                ref Particle p = ref s_p[i];
                p.Pos = pos; p.Vel = Burst(speed * 0.3f, speed, 60f, 180f);
                p.Gravity = 480f; p.Drag = 0.7f;
                p.Life = life * R(0.7f, 1.3f); p.Size0 = R(2.2f, 3.6f); p.Size1 = p.Size0 * 0.6f;
                p.Alpha = 0.9f; p.C0 = c; p.C1 = c; p.Cell = CellDrop; p.Stretch = 0.01f;
                p.Flags = PF.Bounce | (Ultra ? PF.Shadow : PF.None);
                p.Restitution = 0.2f; p.Friction = 0.4f;
            }
        }

        private static void AddFlash(Vector2 pos, Color c, float radius, float intensity, float life)
        {
            if (!DynamicLighting.Enabled) return;
            if (s_flashCount >= s_flashes.Length) return;
            s_flashes[s_flashCount++] = new Flash { Pos = pos, Color = c, Radius = radius, Intensity = intensity, Life = life };
        }

        private static Color Mix(Color a, Color b, float t) => Color.Lerp(a, b, t);

        // ---- disparo ----
        private static void Shot(Vector2 start, Vector2 dir, int towerId)
        {
            VfxElement e = ElementForTower(towerId);
            Color c = DynamicLighting.ColorForTower(towerId);
            // La boca esta en el punto de salida de la bala: se dibuja en (X, Y + Z), asi que se baja Y lo mismo
            // que se eleva Z (la sombra y el humo nacen a 6 px del suelo, pero el fogonazo queda en la boca).
            const float z = 6f;
            Vector3 muzzle = new Vector3(start.X + dir.X * 8f, start.Y + dir.Y * 8f - z, z);
            float ang = (float)Math.Atan2(dir.Y, dir.X);

            bool gun = e == VfxElement.Metal || e == VfxElement.Explosive || e == VfxElement.Fire;
            if (gun)
            {
                // Fogonazo direccional grande con nucleo blanco caliente.
                MuzzleFlash(muzzle + new Vector3(dir.X * 10f, dir.Y * 10f, 0f), ang, Mix(c, new Color(255, 120, 30), 0.5f), 40f, 20f, 0.09f);
                Glow(muzzle, 12f, 20f, 0.07f, Color.White, c);
                Smoke(muzzle, N(4), new Color(150, 145, 140), new Color(90, 88, 86), 8f, 24f, 0.8f, 0.5f, 22f, 20f, dir * 30f);
                Sparks(muzzle, N(e == VfxElement.Metal ? 7 : 4), dir, 22f, 130f, 240f, 10f, 80f, 0.25f, null, 1.6f);
                AddFlash(new Vector2(muzzle.X, muzzle.Y), new Color(255, 200, 130), 80f, 1.35f, 0.07f);
                return;
            }

            bool cool = IsCool(e);
            MuzzleFlash(muzzle + new Vector3(dir.X * 7f, dir.Y * 7f, 0f), ang, c, 30f, 15f, 0.08f);
            switch (e)
            {
                case VfxElement.Electric:
                case VfxElement.Energy:
                case VfxElement.Gold:
                case VfxElement.Dark:
                    Glow(muzzle, 10f, 18f, 0.08f, Color.White, c);
                    Sparks(muzzle, N(5), dir, 35f, 70f, 160f, 0f, 60f, 0.22f, c, 1.5f, cool);
                    if (e == VfxElement.Electric) Arcs(muzzle, N(2), c, 18f);
                    break;
                case VfxElement.Wind:
                    Glow(muzzle, 9f, 17f, 0.08f, Color.White, c);
                    SwirlBurst(new Vector2(muzzle.X, muzzle.Y), 8f, N(6), c);
                    break;
                case VfxElement.Ice:
                    Glow(muzzle, 9f, 16f, 0.08f, Color.White, c);
                    Smoke(muzzle, N(2), new Color(220, 240, 255), new Color(200, 225, 255), 6f, 16f, 0.6f, 0.35f, 8f, 18f, dir * 18f);
                    Debris(muzzle, N(3), CellCrystal, new Color(220, 245, 255), new Color(160, 215, 255), 2.6f, 70f, 0.5f);
                    break;
                case VfxElement.Water:
                    Glow(muzzle, 8f, 14f, 0.07f, Color.White, c);
                    Droplets(muzzle, N(5), new Color(200, 235, 255), 90f, 0.5f);
                    break;
                default: // veneno, barro, madera, hueso
                    Glow(muzzle, 7f, 12f, 0.06f, Color.White, c, 0.75f);
                    Smoke(muzzle, N(2), Mix(c, Color.Gray, 0.5f), Mix(c, Color.DimGray, 0.7f), 5f, 14f, 0.5f, 0.35f, 10f, 14f, dir * 16f);
                    break;
            }
            AddFlash(new Vector2(muzzle.X, muzzle.Y), c, 65f, 1.2f, 0.06f);
        }

        // ---- rayo continuo: se llama cada frame por cada rayo activo ----
        private static void BeamFrame(ref Beam b, float dt)
        {
            ToBeatObject t = b.Target;
            if (t == null || !t.isRunning || t.isDead) { b.Ttl = 0f; b.Target = null; return; }
            CCPoint mid = t.getTargetMiddlePosition();
            float foot = t.position.y;
            float h = MathHelper.Clamp(mid.y - foot, 4f, 60f);
            Vector3 hit = new Vector3(mid.x, foot, h);
            Vector2 dir = new Vector2(mid.x - b.From.X, mid.y - b.From.Y);
            if (dir.LengthSquared() < 1e-4f) dir = Vector2.UnitY;
            dir.Normalize();
            VfxElement e = ElementForTower(b.TowerId);
            bool cool = IsCool(e);
            Color c = DynamicLighting.ColorForTower(b.TowerId);

            // Chorro constante: las chispas salen rebotadas hacia atras y a los lados del punto de impacto.
            b.SparkAcc += dt * BeamSparksPerSecond * CountScale;
            while (b.SparkAcc >= 1f)
            {
                b.SparkAcc -= 1f;
                Sparks(hit, 1, -dir, 75f, 90f, 230f, 40f, 200f, 0.5f, cool ? (Color?)null : c, 1.5f, cool);
            }
            // Fogonazo direccional en la boca + nucleo parpadeante en el impacto + luz continua.
            b.MuzzleAcc += dt;
            if (b.MuzzleAcc >= BeamMuzzleInterval)
            {
                b.MuzzleAcc = 0f;
                float ang = (float)Math.Atan2(dir.Y, dir.X);
                const float z = 4f;
                MuzzleFlash(new Vector3(b.From.X + dir.X * 12f, b.From.Y + dir.Y * 12f - z, z), ang, c, R(26f, 34f), R(13f, 17f), 0.075f);
                Glow(hit, R(8f, 11f), R(16f, 22f), 0.08f, Color.White, c);
                AddFlash(new Vector2(hit.X, hit.Y), c, 70f, 1.0f, 0.07f);
                AddFlash(b.From, c, 50f, 0.8f, 0.07f);
                if (e == VfxElement.Electric)
                    BranchBolt(new Vector3(b.From.X, b.From.Y, 0f), hit, c, Ultra ? 3.4f : 2.8f, Ultra ? 3 : 1, 0.075f);
                if (Ultra && s_rng.Next(3) == 0)
                    Smoke(hit, 1, new Color(110, 105, 115), new Color(45, 42, 50), 8f, 26f, 1.0f, 0.4f, 18f, 14f);
            }
        }
        // ---- impacto ----
        private static void Impact(Vector2 ground, float h, int towerId, int level)
        {
            VfxElement e = ElementForTower(towerId);
            Color c = DynamicLighting.ColorForTower(towerId);
            float k = 1f + 0.12f * Math.Max(0, level);
            Vector3 hit = V3(ground, h);
            Vector2 g2 = ground;

            switch (e)
            {
                case VfxElement.Explosive:
                {
                    Glow(hit, 18f * k, 46f * k, 0.16f, new Color(255, 250, 225), new Color(255, 120, 30));
                    Ring(g2, 10f, 80f * k, 0.28f, new Color(255, 150, 60), 0.85f);
                    Sparks(hit, N(30 * k), null, 0f, 90f, 270f, 90f, 280f, 0.6f, null, 2.4f);
                    Embers(hit, N(8 * k), 1.3f);
                    RisingEmbers(hit, N(12 * k), 1.5f, 14f * k);
                    HotSmoke(hit, N(8 * k), new Color(120, 100, 85), new Color(60, 58, 58), 16f * k, 54f * k, 1.7f, 0.6f, 26f, 55f, FireHeat);
                    if (Ultra) Debris(hit, N(8), CellShard, new Color(150, 130, 110), new Color(90, 80, 70), 4.2f, 160f, 1.2f);
                    AddFlash(g2, new Color(255, 190, 110), 120f * k, 1.6f, 0.08f);
                    AddFlash(g2, new Color(255, 110, 30), 150f * k, 1.5f, 0.38f); // resplandor que se apaga despacio
                    return;
                }
                case VfxElement.Fire:
                    Glow(hit, 14f, 34f, 0.13f, new Color(255, 245, 200), new Color(255, 110, 25));
                    Ring(g2, 8f, 44f, 0.22f, new Color(255, 140, 50), 0.6f);
                    Sparks(hit, N(18), null, 0f, 70f, 200f, 60f, 220f, 0.5f, null, 2f);
                    Embers(hit, N(5), 1.1f);
                    RisingEmbers(hit, N(9), 1.3f, 9f);
                    Flames(hit, N(5), 13f);
                    HotSmoke(hit, N(4), new Color(140, 110, 90), new Color(70, 64, 62), 10f, 34f, 1.3f, 0.45f, 30f, 35f, FireHeat);
                    AddFlash(g2, new Color(255, 170, 80), 90f, 1.4f, 0.075f);
                    AddFlash(g2, new Color(255, 105, 28), 110f, 1.2f, 0.32f);
                    return;
                case VfxElement.Metal:
                    Glow(hit, 10f, 22f, 0.09f, Color.White, new Color(255, 220, 150));
                    Ring(g2, 6f, 30f, 0.16f, new Color(255, 230, 170), 0.5f);
                    Sparks(hit, N(20), null, 0f, 110f, 290f, 50f, 240f, 0.45f, null, 1.8f);
                    Smoke(hit, N(2), new Color(160, 155, 150), new Color(100, 98, 96), 6f, 18f, 0.8f, 0.35f, 18f, 25f);
                    if (Ultra) Debris(hit, N(4), CellShard2, new Color(200, 200, 205), new Color(120, 120, 130), 2.2f, 150f, 0.9f, 0.5f);
                    AddFlash(g2, new Color(255, 220, 160), 70f, 1.2f, 0.06f);
                    return;
                case VfxElement.Ice:
                    Glow(hit, 12f, 30f, 0.12f, new Color(200, 235, 255), new Color(60, 160, 255));
                    Ring(g2, 8f, 46f, 0.25f, new Color(170, 230, 255), 0.7f);
                    Debris(hit, N(12), CellCrystal, new Color(235, 250, 255), new Color(150, 210, 255), 3.4f, 150f, 1.1f, 0.42f);
                    Sparks(hit, N(8), null, 0f, 50f, 150f, 40f, 150f, 0.4f, null, 1.6f, cool: true);
                    HotSmoke(hit, N(4), new Color(170, 215, 250), new Color(85, 145, 215), 10f, 34f, 1.2f, 0.26f, 12f, 28f, new Color(20, 80, 190));
                    Glints(hit, N(6), new Color(70, 165, 255), 95f, 0.8f, 7f);
                    FrostPatch(g2, 30f * k, 1.1f);
                    AddFlash(g2, new Color(130, 205, 255), 85f, 1.3f, 0.07f);
                    AddFlash(g2, new Color(70, 165, 255), 105f, 1.15f, 0.34f);
                    return;
                case VfxElement.Electric:
                    Glow(hit, 12f, 28f, 0.1f, Color.White, c);
                    Ring(g2, 6f, 40f, 0.18f, c, 0.6f);
                    for (int b = 0, n = Math.Min(4, N(3)); b < n; b++)
                    {
                        float a = R(0f, MathHelper.TwoPi), reach = R(26f, 42f) * k;
                        BranchBolt(hit, hit + new Vector3((float)Math.Cos(a) * reach, (float)Math.Sin(a) * reach * 0.8f, 0f), c, 3.4f, 2, R(0.09f, 0.16f));
                    }
                    Sparks(hit, N(14), null, 0f, 190f, 420f, 40f, 190f, 0.32f, null, 1.9f, cool: true);
                    AddFlash(g2, new Color(215, 230, 255), 120f * k, 1.9f, 0.06f); // destello instantaneo
                    AddFlash(g2, new Color(80, 130, 255), 95f, 1.1f, 0.2f);
                    return;
                case VfxElement.Wind:
                    Glow(hit, 9f, 24f, 0.1f, Color.White, c, 0.8f);
                    SwirlBurst(g2, h, N(12), c);
                    Smoke(hit, N(3), new Color(205, 215, 205), new Color(150, 160, 155), 8f, 26f, 0.9f, 0.32f, 16f, 40f);
                    AddFlash(g2, c, 80f, 1.1f, 0.12f);
                    return;
                case VfxElement.Water:
                    Glow(hit, 10f, 26f, 0.1f, Color.White, new Color(200, 235, 255));
                    Ring(g2, 8f, 52f, 0.3f, new Color(210, 240, 255), 0.7f);
                    Droplets(hit, N(14), new Color(205, 235, 255), 150f, 0.8f);
                    Smoke(hit, N(4), new Color(235, 245, 255), new Color(205, 225, 245), 10f, 34f, 1.1f, 0.35f, 14f, 35f);
                    AddFlash(g2, new Color(90, 205, 255), 90f, 1.2f, 0.16f);
                    return;
                case VfxElement.Poison:
                    Glow(hit, 9f, 22f, 0.1f, Color.White, c);
                    Droplets(hit, N(8), Mix(c, Color.White, 0.2f), 110f, 0.6f);
                    Smoke(hit, N(5), Mix(c, Color.White, 0.25f), Mix(c, Color.Black, 0.35f), 10f, 32f, 1.3f, 0.42f, 10f, 26f);
                    AddFlash(g2, c, 70f, 1.1f, 0.06f);
                    return;
                case VfxElement.Mud:
                    Debris(hit, N(10), CellShard2, new Color(140, 100, 60), new Color(95, 65, 40), 3.2f, 130f, 1f, 0.25f);
                    Smoke(hit, N(4), new Color(160, 130, 95), new Color(110, 90, 70), 9f, 28f, 1f, 0.4f, 8f, 30f);
                    return;
                case VfxElement.Wood:
                    Glow(hit, 6f, 14f, 0.07f, Color.White, c, 0.6f);
                    Debris(hit, N(7), CellShard2, new Color(210, 170, 110), new Color(150, 110, 70), 2.6f, 120f, 0.8f, 0.3f);
                    Sparks(hit, N(5), null, 0f, 60f, 150f, 30f, 120f, 0.25f, null, 1.6f);
                    return;
                case VfxElement.Bone:
                    Glow(hit, 10f, 24f, 0.1f, Color.White, c);
                    Debris(hit, N(8), CellShard, new Color(240, 235, 215), new Color(180, 175, 160), 3f, 140f, 1f, 0.4f);
                    Smoke(hit, N(3), Mix(c, Color.White, 0.3f), Mix(c, Color.Black, 0.4f), 8f, 26f, 1f, 0.35f, 14f, 24f);
                    AddFlash(g2, c, 70f, 1.1f, 0.06f);
                    return;
                default: // energia, oro, oscuro
                    Glow(hit, 12f, 30f, 0.12f, Color.White, c);
                    Ring(g2, 8f, 44f, 0.22f, c, 0.65f);
                    Sparks(hit, N(14), null, 0f, 80f, 220f, 40f, 180f, 0.45f, null, 2f, cool: e != VfxElement.Dark);
                    if (e == VfxElement.Dark)
                        HotSmoke(hit, N(4), new Color(110, 60, 150), new Color(40, 25, 60), 10f, 30f, 1.1f, 0.45f, 16f, 24f, c);
                    Glints(hit, N(6), c, 80f, 0.6f, 6.5f);
                    AddFlash(g2, c, 85f, 1.35f, 0.07f);
                    AddFlash(g2, c, 105f, 1.05f, 0.28f);
                    return;
            }
        }

        // ---- muerte de enemigo ----
        private static void Death(Vector2 ground, float h, int towerId)
        {
            Vector3 c = V3(ground, h);
            VfxElement e = towerId > 0 ? ElementForTower(towerId) : VfxElement.Fire;
            bool cool = towerId > 0 && IsCool(e);
            Color soul = new Color(200, 120, 255);
            Color hot = cool ? new Color(120, 230, 255) : new Color(255, 150, 50);

            // 1) Humo volumetrico oscuro detras (pasada normal, se dibuja antes que las aditivas).
            HotSmoke(c, N(9), new Color(95, 88, 104), new Color(34, 32, 40), 18f, 64f, 1.9f, 0.6f, 24f, 48f, cool ? new Color(40, 130, 255) : FireHeat);
            // 2) Nucleo brillante doble (blanco caliente + halo del color del golpe).
            Glow(c, 26f, 70f, 0.22f, Color.White, hot);
            Glow(c, 12f, 30f, 0.1f, Color.White, Color.White);
            Ring(ground, 12f, 86f, 0.34f, hot, 0.85f);
            // 3) Rafaga de 28-40 chispas con rebote fisico y rampa termica (o fria).
            SparkBurst(c, BurstCount, cool);
            if (!cool) { Embers(c, N(5), 1.3f); RisingEmbers(c, N(9), 1.6f, 12f); }
            else Glints(c, N(7), hot, 80f, 0.7f, 6.5f);
            // Motas de alma que suben.
            for (int k = 0, n = N(10); k < n; k++)
            {
                int i = New(); if (i < 0) break;
                ref Particle p = ref s_p[i];
                p.Pos = c + new Vector3(R(-10f, 10f), R(-6f, 6f), R(-6f, 6f));
                p.Vel = new Vector3(R(-25f, 25f), R(-15f, 15f), R(40f, 110f));
                p.Gravity = -30f; p.Drag = 1.1f;
                p.Life = R(0.8f, 1.6f); p.Size0 = R(2.4f, 4f); p.Size1 = 0.6f; p.Alpha = 1f; p.FadeIn = 0.1f;
                p.C0 = Color.White; p.C1 = soul; p.Cell = CellEmber; p.Flags = PF.Additive;
            }
            if (Ultra) Debris(c, N(6), CellShard, new Color(90, 70, 100), new Color(50, 40, 60), 3.4f, 150f, 1.1f);
            // Iluminacion de impacto reforzada (doble etapa: nucleo blanco rapido + rebote cromatico amplio)
            // y onda corta de distorsion radial al destruir sprinter.
            AddFlash(ground, Color.White, 92f, 2.15f, 0.065f);
            AddFlash(ground, hot, 165f, 2.25f, 0.145f);
            AddFlash(ground, hot, 125f, 0.95f, 0.42f);
            ImpactDistortion.Spawn(ground, 72f, 0.22f, 8.5f);
        }

        // ---- destruccion de roca / objeto del mapa ----
        private static void ObjectBlast(Vector2 ground, float h, int towerId)
        {
            Vector3 c = V3(ground, h);
            bool cool = towerId > 0 && IsCool(ElementForTower(towerId));
            Color hot = cool ? new Color(120, 230, 255) : new Color(255, 160, 60);
            HotSmoke(c, N(12), new Color(120, 112, 105), new Color(48, 45, 44), 22f, 80f, 1.9f, 0.65f, 24f, 48f, cool ? new Color(40, 130, 255) : FireHeat);
            Glow(c, 30f, 84f, 0.24f, Color.White, hot);
            Glow(c, 14f, 36f, 0.1f, Color.White, Color.White);
            Ring(ground, 14f, 110f, 0.38f, hot, 0.9f);
            SparkBurst(c, BurstCount, cool, 1.15f);
            Debris(c, N(14), CellShard, new Color(170, 165, 160), new Color(95, 92, 90), 4.4f, 190f, 1.4f, 0.42f);
            Debris(c, N(8), CellShard2, new Color(140, 135, 130), new Color(80, 78, 76), 3f, 160f, 1.2f, 0.35f);
            if (!cool) { Embers(c, N(6), 1.5f); RisingEmbers(c, N(12), 1.8f, 16f); }
            // Iluminacion de impacto reforzada + onda corta de distorsion radial al destruir roca.
            AddFlash(ground, Color.White, 110f, 2.35f, 0.075f);
            AddFlash(ground, hot, 190f, 2.50f, 0.165f);
            AddFlash(ground, hot, 140f, 1.0f, 0.48f);
            ImpactDistortion.Spawn(ground, 92f, 0.26f, 11.0f);
        }
        // ================================================================== simulacion

        public static void Update(float dt)
        {
            if (dt <= 0f) return;
            EmitPendingShots();
            dt = Math.Min(dt, 0.05f);
            UpdateAmbient(dt);
            UpdateTrails(dt);
            for (int b = 0; b < s_beams.Length; b++)
            {
                if (s_beams[b].Ttl <= 0f) continue;
                s_beams[b].Ttl -= dt;
                BeamFrame(ref s_beams[b], dt);
            }
            for (int i = 0; i < s_count; )
            {
                ref Particle p = ref s_p[i];
                p.Age += dt;
                // Una posicion no valida (NaN o infinito) no se puede dibujar: la particula se retira como si acabara.
                if (p.Age >= p.Life || !float.IsFinite(p.Pos.X + p.Pos.Y + p.Pos.Z))
                {
                    if ((p.Flags & PF.Ambient) != 0) s_ambientCount--;
                    s_p[i] = s_p[--s_count]; // quita sin huecos (orden no importa salvo aditivas/normales)
                    continue;
                }
                if ((p.Flags & PF.Sway) != 0)
                    p.Vel.X += (float)Math.Cos(p.Age * 2.1f + p.Length) * 26f * dt;
                if ((p.Flags & PF.Settle) != 0 && p.Pos.Z <= 0f && p.Gravity >= 0f)
                {
                    // Copos y hojas: se posan en el suelo y se desvanecen.
                    p.Pos.Z = 0f; p.Vel = Vector3.Zero; p.RotVel = 0f;
                    p.Flags &= ~(PF.Settle | PF.Sway);
                    p.Life = Math.Min(p.Life, p.Age + 0.8f);
                }
                if ((p.Flags & PF.Trail) != 0) EmitSecondary(ref p, dt);
                if ((p.Flags & PF.Swirl) != 0) SwirlStep(ref p, dt);
                else if ((p.Flags & (PF.Ground | PF.Oriented)) == 0 || p.Vel != Vector3.Zero)
                {
                    p.Vel.Z -= p.Gravity * dt;
                    float drag = 1f / (1f + p.Drag * dt);
                    p.Vel *= drag;
                    p.Pos += p.Vel * dt;
                    p.Rot += p.RotVel * dt;
                    if ((p.Flags & PF.Bounce) != 0 && p.Pos.Z <= 0f)
                    {
                        p.Pos.Z = 0f;
                        if (p.Vel.Z < 0f)
                        {
                            // Rebote fisico: invierte VZ con perdida de energia y friccion en el suelo.
                            p.Vel.Z = -p.Vel.Z * p.Restitution;
                            p.Vel.X *= p.Friction;
                            p.Vel.Y *= p.Friction;
                            p.RotVel *= 0.5f;
                            if (p.Vel.Z < 14f) { p.Vel.Z = 0f; p.Gravity = 0f; p.Drag = Math.Max(p.Drag, 6f); }
                        }
                    }
                }
                i++;
            }
            for (int i = 0; i < s_flashCount; )
            {
                s_flashes[i].Age += dt;
                if (s_flashes[i].Age >= s_flashes[i].Life) { s_flashes[i] = s_flashes[--s_flashCount]; continue; }
                i++;
            }
        }

        /// <summary>Anade los destellos activos a la lista de luces de la iluminacion dinamica.</summary>
        internal static void AppendLights(List<PointLight2D> lights)
        {
            for (int i = 0; i < s_flashCount; i++)
            {
                ref Flash f = ref s_flashes[i];
                float t = f.Age / f.Life;
                float fade = 1f - t * t;
                PointLight2D l = DynamicLighting.RentLight(f.Pos, f.Color, f.Radius * (0.8f + 0.2f * fade), f.Intensity * fade);
                l.Dynamic = true;
                lights.Add(l);
            }
        }

        // ================================================================== dibujo

        // Rampa termica intensa: blanco puro mas tiempo, amarillo saturado, naranja y rojo brasa.
        private static readonly Vector3 ThermalWhite = new Vector3(1f, 1f, 0.95f);
        private static readonly Vector3 ThermalYellow = new Vector3(1f, 0.88f, 0.25f);
        private static readonly Vector3 ThermalOrange = new Vector3(1f, 0.45f, 0.05f);
        private static readonly Vector3 ThermalRed = new Vector3(0.75f, 0.08f, 0.02f);
        // Rampa fria (energia/hielo): blanco -> cian -> azul electrico.
        private static readonly Vector3 CoolCyan = new Vector3(0.45f, 1f, 1f);
        private static readonly Vector3 CoolBlue = new Vector3(0.15f, 0.55f, 1f);
        private static readonly Vector3 CoolDeep = new Vector3(0.08f, 0.2f, 0.75f);

        private static Vector3 Thermal(float t)
        {
            if (t < 0.18f) return Vector3.Lerp(ThermalWhite, ThermalYellow, t / 0.18f);
            if (t < 0.45f) return Vector3.Lerp(ThermalYellow, ThermalOrange, (t - 0.18f) / 0.27f);
            return Vector3.Lerp(ThermalOrange, ThermalRed, (t - 0.45f) / 0.55f);
        }

        private static Vector3 CoolRamp(float t)
        {
            if (t < 0.2f) return Vector3.Lerp(Vector3.One, CoolCyan, t / 0.2f);
            if (t < 0.55f) return Vector3.Lerp(CoolCyan, CoolBlue, (t - 0.2f) / 0.35f);
            return Vector3.Lerp(CoolBlue, CoolDeep, (t - 0.55f) / 0.45f);
        }

        private static Vector4 CellUv(int cell)
        {
            const float inset = 1.5f / 512f;
            float u0 = (cell % 4) * 0.25f, v0 = (cell / 4) * 0.25f;
            return new Vector4(u0 + inset, v0 + inset, u0 + 0.25f - inset, v0 + 0.25f - inset);
        }

        /// <summary>Factor extra de estela de las chispas con el desenfoque de movimiento activo.</summary>
        /// <summary>Chispas y esquirlas estiradas por su velocidad en el ultimo frame (panel F3).</summary>
        public static int StretchedCount { get; private set; }
        private static int s_stretchedNow;
        internal static void RollFrameCounters() { StretchedCount = s_stretchedNow; s_stretchedNow = 0; }

        private static float StretchBoost => DisplayManager.Settings.MotionBlur switch
        {
            MotionBlurMode.High => 1.9f,
            MotionBlurMode.Light => 1.4f,
            _ => 1f
        };

        private static int WriteQuad(VertexPositionColorTexture[] v, int q, Vector2 c, Vector2 axisU, Vector2 axisV, Color col, Vector4 uv)
        {
            int o = q * 4;
            // axisU: semieje "derecha" (u), axisV: semieje "arriba" (v). Y GL hacia arriba, V de textura hacia abajo.
            v[o].Position = new Vector3(c - axisU + axisV, 0f); v[o].TextureCoordinate = new Vector2(uv.X, uv.Y); v[o].Color = col;
            v[o + 1].Position = new Vector3(c + axisU + axisV, 0f); v[o + 1].TextureCoordinate = new Vector2(uv.Z, uv.Y); v[o + 1].Color = col;
            v[o + 2].Position = new Vector3(c - axisU - axisV, 0f); v[o + 2].TextureCoordinate = new Vector2(uv.X, uv.W); v[o + 2].Color = col;
            v[o + 3].Position = new Vector3(c + axisU - axisV, 0f); v[o + 3].TextureCoordinate = new Vector2(uv.Z, uv.W); v[o + 3].Color = col;
            return q + 1;
        }

        private static int BuildParticles(bool additivePass, int q)
        {
            float boost = StretchBoost;
            if (additivePass) MeasureEnergy();
            for (int i = 0; i < s_count; i++)
            {
                ref Particle p = ref s_p[i];
                bool add = (p.Flags & PF.Additive) != 0;
                if (add != additivePass) continue;
                float t = p.Age / p.Life;
                float size = MathHelper.Lerp(p.Size0, p.Size1, 1f - (1f - t) * (1f - t));
                float a = ParticleAlpha(ref p, t, add);
                float expo = add ? Exposure(p.Pos.X, p.Pos.Y + p.Pos.Z) : 1f;
                a *= expo;
                if (a <= 0.004f) continue;

                Vector3 rgb = ParticleColor(ref p, t);
                bool core = (p.Flags & PF.Core) != 0;
                if ((p.Flags & PF.Lit) != 0)
                {
                    // Humo encendido por dentro: luz que se enfria en la primera mitad de su vida.
                    float heat = Math.Max(0f, 1f - t * 2.1f);
                    rgb += p.Heat.ToVector3() * (heat * heat * 1.15f);
                }
                Color col = add ? Dim(rgb, a) : new Color(rgb.X * a, rgb.Y * a, rgb.Z * a, a);
                Vector4 uv = CellUv(p.Cell);

                if ((p.Flags & PF.Ground) != 0)
                {
                    q = WriteQuad(s_verts, q, new Vector2(p.Pos.X, p.Pos.Y), new Vector2(size, 0f), new Vector2(0f, size), col, uv);
                    continue;
                }
                Vector2 c = new Vector2(p.Pos.X, p.Pos.Y + p.Pos.Z);
                if ((p.Flags & PF.Oriented) != 0)
                {
                    var u = new Vector2((float)Math.Cos(p.Rot), (float)Math.Sin(p.Rot));
                    var v = new Vector2(-u.Y, u.X);
                    if (core) q = WriteQuad(s_verts, q, c, u * (p.Length * 0.8f), v * (size * 2.2f), Dim(rgb, a * 0.30f), GlowUv);
                    q = WriteQuad(s_verts, q, c, u * (p.Length * 0.5f), v * (size * 0.5f), col, uv);
                }
                else if (p.Stretch > 0f)
                {
                    // Chispa alargada en la direccion de su velocidad aparente (X, Y + Z).
                    var sv = new Vector2(p.Vel.X, p.Vel.Y + p.Vel.Z);
                    float speed = sv.Length();
                    Vector2 u = speed > 1e-3f ? sv / speed : Vector2.UnitX;
                    var v = new Vector2(-u.Y, u.X);
                    float len = size + speed * p.Stretch * boost;
                    if (speed > MotionBlur.MinSpeed) s_stretchedNow++;
                    Vector2 mid = c - u * ((len - size) * 0.5f);
                    if (core) q = WriteQuad(s_verts, q, mid, u * (len * 0.62f), v * (size * 1.5f), Dim(rgb, a * 0.26f), GlowUv);
                    q = WriteQuad(s_verts, q, mid, u * (len * 0.5f), v * (size * 0.5f), col, uv);
                }
                else
                {
                    var u = new Vector2((float)Math.Cos(p.Rot), (float)Math.Sin(p.Rot)) * (size * 0.5f);
                    var v = new Vector2(-u.Y, u.X);
                    if (core) q = WriteQuad(s_verts, q, c, u * HaloSize, v * HaloSize, Dim(rgb, a * HaloAlpha), GlowUv);
                    q = WriteQuad(s_verts, q, c, u, v, col, uv);
                    if (core) q = WriteQuad(s_verts, q, c, u * CoreSize, v * CoreSize, Dim(Vector3.Lerp(rgb, Vector3.One, 0.55f * expo), a * CoreAlpha), GlowUv); // nucleo menos blanco cuanto mas lleno
                }
            }
            return q;
        }

        private static readonly Vector2 BoardCenter = new Vector2(400f, 240f);
        /// <summary>Lo que se aleja la sombra de un fragmento por cada unidad de altura, y altura a la que desaparece.</summary>
        private const float ShadowDrift = 0.45f, ShadowCeiling = 110f;

        private static int BuildShadows()
        {
            int q = 0;
            Vector4 uv = CellUv(CellGlow);
            // Misma luz que torres y objetos: cuanto mas alto vuela el fragmento, mas lejos cae su sombra.
            Vector2 away = WorldAtmosphere.TowardsLight(BoardCenter) * -ShadowDrift;
            for (int i = 0; i < s_count; i++)
            {
                ref Particle p = ref s_p[i];
                if ((p.Flags & PF.Shadow) == 0) continue;
                float t = p.Age / p.Life;
                // Al subir, la sombra encoge y se aclara; al rebotar en el suelo vuelve a crecer bajo el fragmento.
                float low = MathHelper.Clamp(1f - p.Pos.Z / ShadowCeiling, 0f, 1f);
                float a = ((p.Flags & PF.Additive) != 0 ? 0.22f : 0.50f) * low * (1f - t * t);
                if (a <= 0.01f) continue;
                Vector2 ground = new Vector2(p.Pos.X, p.Pos.Y - 1f) + away * p.Pos.Z;
                a *= WorldShadows.KeepAt(ground);
                float size = MathHelper.Lerp(p.Size0, p.Size1, t) * (0.7f + 1.1f * low);
                var col = new Color(0f, 0f, 0f, a);
                q = WriteQuad(s_shadowVerts, q, ground, new Vector2(size * 0.75f, 0f), new Vector2(0f, size * 0.48f), col, uv);
            }
            return q;
        }

        private static void Submit(GraphicsDevice gd, BasicEffect fx, VertexPositionColorTexture[] verts, int quads)
        {
            if (quads <= 0) return;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, verts, 0, quads * 4, s_indices, 0, quads * 2);
            }
        }

        internal static void DrawShadows()
        {
            if (s_count == 0 || !(DisplayManager.Settings.Shadows || DynamicLighting.Enabled)) return;
            int quads = BuildShadows();
            if (quads == 0) return;
            DrawWith(quads, s_shadowVerts);
        }

        internal static void DrawParticles()
        {
            if (s_count == 0) return;
            int q = BuildParticles(false, 0);
            q = BuildParticles(true, q);
            if (q == 0) return;
            DrawWith(q, s_verts);
        }

        private static void DrawWith(int quads, VertexPositionColorTexture[] verts)
        {
            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            BasicEffect fx = app.basicEffect;
            EnsureAtlas(gd);
            // Guarda y restaura el estado que comparte con cocos2d.
            Matrix world = fx.World; Texture2D tex = fx.Texture; bool texOn = fx.TextureEnabled, vcOn = fx.VertexColorEnabled;
            float alpha = fx.Alpha; Vector3 diffuse = fx.DiffuseColor;
            BlendState blend = gd.BlendState; SamplerState sampler = gd.SamplerStates[0]; RasterizerState raster = gd.RasterizerState;

            fx.World = Matrix.Identity; fx.Texture = s_atlas; fx.TextureEnabled = true; fx.VertexColorEnabled = true;
            fx.Alpha = 1f; fx.DiffuseColor = Vector3.One;
            gd.BlendState = BlendState.AlphaBlend; gd.SamplerStates[0] = SamplerState.LinearClamp; gd.RasterizerState = RasterizerState.CullNone;
            Submit(gd, fx, verts, quads);

            fx.World = world; fx.Texture = tex; fx.TextureEnabled = texOn; fx.VertexColorEnabled = vcOn;
            fx.Alpha = alpha; fx.DiffuseColor = diffuse;
            gd.BlendState = blend; gd.SamplerStates[0] = sampler; gd.RasterizerState = raster;
        }

        // ================================================================== texturas procedurales

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_atlas);
        }

        private static void EnsureAtlas(GraphicsDevice gd)
        {
            if (s_atlas != null && !s_atlas.IsDisposed) return;
            const int size = 512, cell = 128;
            var px = new Color[size * size];
            for (int c = 0; c < CellCount; c++)
            {
                int ox = (c % 4) * cell, oy = (c / 4) * cell;
                for (int y = 0; y < cell; y++)
                    for (int x = 0; x < cell; x++)
                    {
                        Vector4 v = CellPixel(c, x, y, cell);
                        float a = MathHelper.Clamp(v.W, 0f, 1f);
                        px[(oy + y) * size + ox + x] = new Color(MathHelper.Clamp(v.X, 0f, 1f) * a,
                            MathHelper.Clamp(v.Y, 0f, 1f) * a, MathHelper.Clamp(v.Z, 0f, 1f) * a, a);
                    }
            }
            var tex = new Texture2D(gd, size, size, true, SurfaceFormat.Color);
            int level = 0, w = size;
            tex.SetData(level, null, px, 0, px.Length);
            while (w > 1 && ++level < tex.LevelCount)
            {
                int nw = w / 2;
                var dst = new Color[nw * nw];
                for (int y = 0; y < nw; y++)
                    for (int x = 0; x < nw; x++)
                    {
                        Color a = px[(y * 2) * w + x * 2], b = px[(y * 2) * w + x * 2 + 1];
                        Color c2 = px[(y * 2 + 1) * w + x * 2], d = px[(y * 2 + 1) * w + x * 2 + 1];
                        dst[y * nw + x] = new Color((a.R + b.R + c2.R + d.R + 2) >> 2, (a.G + b.G + c2.G + d.G + 2) >> 2,
                            (a.B + b.B + c2.B + d.B + 2) >> 2, (a.A + b.A + c2.A + d.A + 2) >> 2);
                    }
                tex.SetData(level, null, dst, 0, dst.Length);
                px = dst; w = nw;
            }
            s_atlas = tex;
        }

        private static float Smooth(float e0, float e1, float x)
        {
            float t = MathHelper.Clamp((x - e0) / (e1 - e0), 0f, 1f);
            return t * t * (3f - 2f * t);
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
            }
        }

        private static float ValueNoise(float x, float y, int seed)
        {
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = Hash(x0, y0, seed), b = Hash(x0 + 1, y0, seed), c = Hash(x0, y0 + 1, seed), d = Hash(x0 + 1, y0 + 1, seed);
            return MathHelper.Lerp(MathHelper.Lerp(a, b, fx), MathHelper.Lerp(c, d, fx), fy);
        }

        private static float Fbm(float x, float y, int seed)
        {
            float sum = 0f, amp = 0.5f, f = 1f;
            for (int o = 0; o < 5; o++)
            {
                sum += ValueNoise(x * f, y * f, seed + o * 17) * amp;
                f *= 2.03f; amp *= 0.5f;
            }
            return sum; // ~0..1
        }

        /// <summary>Color (rgb sin premultiplicar) y alfa de un pixel de una celda, con coordenadas -1..1.</summary>
        private static Vector4 CellPixel(int cellIndex, int x, int y, int cell)
        {
            float nx = (x + 0.5f) / cell * 2f - 1f, ny = (y + 0.5f) / cell * 2f - 1f;
            float r = (float)Math.Sqrt(nx * nx + ny * ny);
            switch (cellIndex)
            {
                case CellSmoke0:
                case CellSmoke1:
                case CellSmoke2:
                {
                    int seed = 31 + cellIndex * 101;
                    // Bocanada organica: el radio del borde varia con el angulo y la densidad con FBM.
                    float ang = (float)Math.Atan2(ny, nx);
                    float edge = 0.72f + 0.16f * (ValueNoise((float)Math.Cos(ang) * 1.7f + 5f, (float)Math.Sin(ang) * 1.7f + 5f, seed) - 0.5f) * 2f;
                    float shape = 1f - Smooth(edge * 0.35f, edge, r);
                    float n = Fbm(nx * 2.2f + 3f, ny * 2.2f + 7f, seed);
                    float detail = Fbm(nx * 5f + 11f, ny * 5f, seed + 3);
                    float a = shape * MathHelper.Clamp(0.25f + n * 1.15f, 0f, 1f) * (0.75f + 0.25f * detail);
                    float shade = 0.82f + 0.18f * (n - ny * 0.3f); // luz desde arriba
                    return new Vector4(shade, shade, shade, a * 0.95f);
                }
                case CellGlow:
                {
                    float a = (float)Math.Exp(-r * r * 4.5f) * (1f - Smooth(0.85f, 1f, r));
                    return new Vector4(1f, 1f, 1f, a);
                }
                case CellSpark:
                {
                    // Trazo alargado horizontal: nucleo fino y brillante, cola suave.
                    float along = 1f - Smooth(0.55f, 0.98f, Math.Abs(nx));
                    float across = (float)Math.Exp(-(ny * ny) / (2f * 0.16f * 0.16f));
                    float core = (float)Math.Exp(-(ny * ny) / (2f * 0.06f * 0.06f));
                    float a = along * MathHelper.Clamp(across * 0.75f + core * 0.5f, 0f, 1f);
                    return new Vector4(1f, 1f, 1f, a);
                }
                case CellRing:
                {
                    float ring = (float)Math.Exp(-Math.Pow((r - 0.78f) / 0.075f, 2));
                    float inner = Smooth(0.78f, 0.2f, r) * 0.18f * (1f - Smooth(0.85f, 1f, r));
                    return new Vector4(1f, 1f, 1f, MathHelper.Clamp(ring + inner, 0f, 1f) * (1f - Smooth(0.92f, 1f, r)));
                }
                case CellMuzzle:
                {
                    // Fogonazo hacia +X desde el borde izquierdo: cono con rayos y nucleo caliente.
                    float ox = nx + 0.85f, oy = ny;
                    float dist = (float)Math.Sqrt(ox * ox + oy * oy);
                    float ang = (float)Math.Atan2(oy, ox);
                    float rays = 0f;
                    float[] angles = { 0f, 0.42f, -0.42f, 0.85f, -0.85f };
                    float[] lengths = { 1.75f, 1.2f, 1.2f, 0.7f, 0.7f };
                    for (int k = 0; k < angles.Length; k++)
                    {
                        float da = ang - angles[k];
                        float width = 0.11f * (1f - dist / lengths[k] * 0.6f);
                        if (width <= 0f) continue;
                        float w = (float)Math.Exp(-(da * da) / (2f * width * width)) * (1f - Smooth(lengths[k] * 0.55f, lengths[k], dist));
                        rays = Math.Max(rays, w);
                    }
                    float core = (float)Math.Exp(-(dist * dist) / (2f * 0.22f * 0.22f));
                    float a = MathHelper.Clamp(rays * 0.85f + core, 0f, 1f) * (1f - Smooth(0.9f, 1f, Math.Max(Math.Abs(nx), Math.Abs(ny))));
                    return new Vector4(1f, 1f, 1f, a);
                }
                case CellShard:
                case CellShard2:
                {
                    // Esquirla poligonal con caras sombreadas y borde antialias (supermuestreo 4x4).
                    int seed = cellIndex == CellShard ? 7 : 19;
                    int verts = cellIndex == CellShard ? 5 : 6;
                    float cov = 0f, shadeSum = 0f;
                    for (int sy = 0; sy < 4; sy++)
                        for (int sx = 0; sx < 4; sx++)
                        {
                            float px = (x + (sx + 0.5f) / 4f) / cell * 2f - 1f, py = (y + (sy + 0.5f) / 4f) / cell * 2f - 1f;
                            float ang = (float)Math.Atan2(py, px);
                            float pr = (float)Math.Sqrt(px * px + py * py);
                            float step = MathHelper.TwoPi / verts;
                            int k = (int)Math.Floor((ang + MathHelper.Pi) / step) % verts;
                            float a0 = -MathHelper.Pi + k * step, a1 = a0 + step;
                            float r0 = 0.5f + 0.38f * Hash(k, 0, seed), r1 = 0.5f + 0.38f * Hash((k + 1) % verts, 0, seed);
                            var p0 = new Vector2((float)Math.Cos(a0) * r0, (float)Math.Sin(a0) * r0);
                            var p1 = new Vector2((float)Math.Cos(a1) * r1, (float)Math.Sin(a1) * r1);
                            // Dentro si el punto esta del mismo lado que el centro respecto al borde p0-p1.
                            Vector2 e = p1 - p0, q = new Vector2(px, py) - p0;
                            float cross = e.X * q.Y - e.Y * q.X;
                            float crossC = e.X * (-p0.Y) - e.Y * (-p0.X);
                            if (Math.Sign(cross) == Math.Sign(crossC) || pr < 0.3f)
                            {
                                cov += 1f;
                                float facet = 0.62f + 0.38f * Hash(k, 3, seed);
                                shadeSum += facet * (0.85f + 0.15f * (-py)) ;
                            }
                        }
                    cov /= 16f;
                    float shade = cov > 0f ? shadeSum / (cov * 16f) : 0f;
                    return new Vector4(shade, shade, shade, cov);
                }
                case CellCrystal:
                {
                    // Cristal de hielo: rombo alargado con facetas y brillo en el filo.
                    float cov = 0f, shadeSum = 0f;
                    for (int sy = 0; sy < 4; sy++)
                        for (int sx = 0; sx < 4; sx++)
                        {
                            float px = (x + (sx + 0.5f) / 4f) / cell * 2f - 1f, py = (y + (sy + 0.5f) / 4f) / cell * 2f - 1f;
                            float d = Math.Abs(px) / 0.88f + Math.Abs(py) / 0.4f;
                            if (d > 1f) continue;
                            cov += 1f;
                            float facet = px > 0 ? (py < 0 ? 1f : 0.72f) : (py < 0 ? 0.86f : 0.58f);
                            float rim = Smooth(0.78f, 1f, d) * 0.35f;
                            shadeSum += Math.Min(1f, facet + rim);
                        }
                    cov /= 16f;
                    float shade = cov > 0f ? shadeSum / (cov * 16f) : 0f;
                    return new Vector4(shade, shade, shade, cov * 0.92f);
                }
                case CellEmber:
                {
                    float a = (float)Math.Exp(-r * r * 9f) + 0.25f * (float)Math.Exp(-r * r * 2.5f);
                    return new Vector4(1f, 1f, 1f, MathHelper.Clamp(a, 0f, 1f) * (1f - Smooth(0.85f, 1f, r)));
                }
                case CellDrop:
                {
                    float a = 1f - Smooth(0.62f, 0.72f, r);
                    float hl = (float)Math.Exp(-((nx + 0.25f) * (nx + 0.25f) + (ny + 0.3f) * (ny + 0.3f)) * 30f);
                    float shade = 0.7f + 0.3f * (1f - r) + hl * 0.6f;
                    return new Vector4(shade, shade, shade, a * (0.65f + 0.35f * Smooth(0.2f, 0.7f, r)) + hl * 0.3f);
                }
                case CellStar:
                {
                    // Destello de cristal: cuatro puntas finas y nucleo redondo.
                    float ax = Math.Abs(nx), ay = Math.Abs(ny);
                    float rayH = (float)Math.Exp(-ay * ay / 0.0022f) * (1f - Smooth(0.1f, 0.95f, ax));
                    float rayV = (float)Math.Exp(-ax * ax / 0.0022f) * (1f - Smooth(0.1f, 0.95f, ay));
                    float a = Math.Max(rayH, rayV) + (float)Math.Exp(-r * r * 26f) + 0.16f * (float)Math.Exp(-r * r * 6f);
                    return new Vector4(1f, 1f, 1f, MathHelper.Clamp(a, 0f, 1f) * (1f - Smooth(0.85f, 1f, r)));
                }
                case CellFlame:
                {
                    // Lengua de fuego: ancha abajo, puntiaguda arriba y con el borde comido por ruido.
                    float up = (1f - ny) * 0.5f; // 0 abajo, 1 arriba
                    float half = 0.62f * (float)Math.Sqrt(Math.Max(0f, up * 1.6f)) * (1f - up);
                    float noise = (Fbm(nx * 2.6f + 4f, ny * 2.6f + 9f, 77) - 0.5f) * 0.45f;
                    float d = Math.Abs(nx) / Math.Max(0.02f, half * 1.5f) + noise;
                    float a = (1f - Smooth(0.25f, 1f, d)) * (1f - Smooth(0.82f, 1f, up)) * Smooth(0.02f, 0.16f, up);
                    return new Vector4(1f, 1f, 1f, MathHelper.Clamp(a, 0f, 1f));
                }
            }
            return Vector4.Zero;
        }
    }
}

namespace DemonDefence
{
    /// <summary>Sombras de las particulas sobre el suelo (justo encima de las sombras 2.5D del mapa).</summary>
    internal class VfxShadowLayer : CCNode
    {
        public override void draw() => DemonDefencePC.VfxParticleSystem.DrawShadows();
    }

    /// <summary>Particulas, por encima de torres y enemigos y por debajo del selector de torres y del HUD.
    /// Se actualiza con el planificador de cocos: se congela en pausa y sigue la velocidad x2.</summary>
    internal class VfxLayer : CCNode
    {
        public override void onEnter()
        {
            base.onEnter();
            DemonDefencePC.VfxParticleSystem.Clear();
            DemonDefencePC.ImpactDistortion.Clear();
            scheduleUpdate();
        }

        public override void onExit()
        {
            unscheduleUpdate();
            DemonDefencePC.VfxParticleSystem.Clear();
            DemonDefencePC.AmbientVfxSystem.Clear();
            DemonDefencePC.ImpactDistortion.Clear();
            base.onExit();
        }

        public override void update(float dt)
        {
            DemonDefencePC.VfxParticleSystem.Update(dt);
            DemonDefencePC.AmbientVfxSystem.Update(dt);
            DemonDefencePC.ImpactDistortion.Update(dt);
        }

        public override void draw()
        {
            DemonDefencePC.AmbientVfxSystem.Draw();
            DemonDefencePC.VfxParticleSystem.DrawParticles();
        }
    }
}
