// Sombras de la BattleScene (opcion "Sombras"): torres, enemigos, objetos rompibles, proyectiles y escombros.
//
//  - WorldShadows.ComputeDynamicShadow() resuelve la sombra de cualquier punto del suelo, igual para todos:
//      CIELO: direccion de la luz de sol o luna del mundo (con su deriva lenta). Bajo una nube es corta, tenue y difusa;
//        en un claro, larga, oscura y de borde fino.
//      LUCES CERCANAS: proyectiles, tornados, rayos, fuego, explosiones y torres luminosas, pesadas por intensidad y
//        distancia. La mas fuerte arrastra la sombra hacia el lado contrario: gira, se alarga y se marca.
//      LIMITE: nunca se proyecta hacia atras (arriba en pantalla), donde la taparia el propio sprite: se abre al costado.
//  - Resolve() es lo mismo con memoria: cada sprite guarda su sombra (CCSprite.pcShadow) y la lleva a la nueva posicion con
//    un muelle amortiguado, asi que un destello de 60 ms la mueve sin que vibre ni salte.
//  - ShadowAnchor dice donde toca el suelo cada torre y cada rompible, medido en su dibujo.
//  - BattleShadowLayer, justo encima del mapa, dibuja la silueta oscura de cada sprite tumbada sobre el suelo desde ese
//    punto. La parte difusa y la sombra de contacto van en ContactAoAndReflections (una sola draw call para todas).
//
// La capa es hija del tablero: en modo 2.5D las sombras se inclinan con el suelo. No reserva memoria por fotograma.
using System;
using cocos2d;
using DemonDefence;
using DemonDefencePC;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    /// <summary>Como es la sombra de algo apoyado en un punto del suelo.</summary>
    internal struct ShadowSample
    {
        /// <summary>Desplazamiento de la sombra por cada unidad de altura del objeto.</summary>
        public Vector2 Vector;
        /// <summary>Opacidad de la silueta y de la mancha difusa que la acompana.</summary>
        public float Opacity, SoftOpacity;
        /// <summary>Radio del borde difuminado de la silueta, en unidades del tablero.</summary>
        public float Blur;
        /// <summary>Lo que queda de la sombra de contacto con las luces cercanas (1 = intacta).</summary>
        public float Keep;
    }

    /// <summary>Sombra de un sprite de un fotograma a otro (vive en CCSprite: sin tablas ni asignaciones).</summary>
    internal struct ShadowState
    {
        public Vector2 Vector, Velocity;
        public float Cloud, Light;
        public int Frame;
    }

    internal static class WorldShadows
    {
        // ---- luz del cielo: bajo una nube / en un claro ----
        private const float CloudLength = 0.50f, ClearLength = 0.80f;
        private const float CloudOpacity = 0.36f, ClearOpacity = 0.64f;
        private const float CloudSoft = 0.70f, ClearSoft = 0.38f;
        private const float CloudBlur = 2.4f, ClearBlur = 0.6f;
        // ---- luces cercanas ----
        /// <summary>Longitud y opacidad de la sombra cuando manda una luz cercana.</summary>
        private const float LightLength = 0.92f, LightOpacity = 0.72f;
        /// <summary>Alcance sobre las sombras: radio de la luz x Reach + ReachExtra.</summary>
        private const float Reach = 1.4f, ReachExtra = 45f;
        /// <summary>Peso de la luz fija de una torre vecina frente a un proyectil o una explosion.</summary>
        private const float TowerWeight = 0.30f;
        /// <summary>Altura de las luces sobre el suelo: su sitio en el plano del suelo queda mas abajo que su dibujo.</summary>
        private const float LightAltitude = 14f;
        private const float MinLight = 0.15f;
        /// <summary>Caida minima hacia la camara (parte de la longitud). Nunca va hacia atras, donde la taparia el sprite, ni queda
        /// justo de lado, donde la silueta se aplastaria hasta ser una raya.</summary>
        private const float MinFront = 0.30f;
        /// <summary>Segundos del muelle: con una luz cerca y al volver a la luz del cielo.</summary>
        private const float FollowTime = 0.11f, ReturnTime = 0.26f;

        // ---- rejilla de luz dinamica (nodos cada 40 px): para lo que no tiene sprite propio (escombros y nubes) ----
        private const int NX = 27, NY = 17;
        private const float GX = -120f, GY = -80f, Step = 40f;
        private const float LightIn = 0.07f, LightOut = 0.42f;
        private static readonly Vector3[] s_target = new Vector3[NX * NY]; // X, Y = empuje; Z = luz acumulada
        private static readonly Vector3[] s_light = new Vector3[NX * NY];
        private static bool s_quiet = true;

        private static double s_clock;
        private static float s_dt;
        private static int s_frame = 1;

        /// <summary>Al entrar en una partida: nada de la anterior.</summary>
        internal static void Reset()
        {
            Array.Clear(s_light, 0, s_light.Length);
            s_quiet = true;
            s_clock = PcTime.Seconds;
        }

        private static float ReachOf(PointLight2D l) => l.Radius * Reach + ReachExtra;

        /// <summary>Una vez por fotograma, con las luces ya recogidas y antes de dibujar ninguna sombra.</summary>
        internal static void Advance()
        {
            double now = PcTime.Seconds;
            s_dt = (float)Math.Clamp(now - s_clock, 0.0, 0.1);
            s_clock = now;
            s_frame++;

            Array.Clear(s_target, 0, s_target.Length);
            bool any = false;
            if (DynamicLighting.Enabled)
                foreach (PointLight2D l in DynamicLighting.Lights)
                {
                    if (!l.Dynamic || !(l.Intensity >= MinLight)) continue;
                    any = true;
                    float reach = ReachOf(l), lx = l.Position.X, ly = l.Position.Y - LightAltitude;
                    int x0 = Math.Max(0, (int)Math.Ceiling((lx - reach - GX) / Step)), x1 = Math.Min(NX - 1, (int)Math.Floor((lx + reach - GX) / Step));
                    int y0 = Math.Max(0, (int)Math.Ceiling((ly - reach - GY) / Step)), y1 = Math.Min(NY - 1, (int)Math.Floor((ly + reach - GY) / Step));
                    for (int y = y0; y <= y1; y++)
                        for (int x = x0; x <= x1; x++)
                            Push(ref s_target[y * NX + x], GX + x * Step - lx, GY + y * Step - ly, reach, l.Intensity);
                }
            if (!any && s_quiet) return;

            float rise = 1f - (float)Math.Exp(-s_dt / LightIn), fall = 1f - (float)Math.Exp(-s_dt / LightOut);
            float rest = 0f;
            for (int n = 0; n < s_light.Length; n++)
            {
                ref Vector3 s = ref s_light[n];
                Vector3 t = s_target[n];
                float amount = Dominance(t.Z), k = amount > s.Z ? rise : fall, soft = amount / Math.Max(t.Z, 1e-3f);
                s.X += (t.X * soft - s.X) * k;
                s.Y += (t.Y * soft - s.Y) * k;
                s.Z += (amount - s.Z) * k;
                rest = Math.Max(rest, Math.Max(s.Z, Math.Abs(s.X) + Math.Abs(s.Y)));
            }
            s_quiet = !any && rest < 0.003f;
        }

        /// <summary>Suma el empuje de una luz a un punto que esta a (dx, dy) de ella.</summary>
        private static void Push(ref Vector3 sum, float dx, float dy, float reach, float intensity)
        {
            float d2 = dx * dx + dy * dy;
            if (!(d2 < reach * reach)) return;
            float d = (float)Math.Sqrt(d2), w = 1f - d / reach;
            w *= w * intensity * 1.7f;
            // Justo debajo del foco no hay lado: el empuje nace de cero y crece al separarse.
            float push = w / Math.Max(d, 14f);
            sum.X += dx * push; sum.Y += dy * push; sum.Z += w;
        }

        /// <summary>Cuanto manda la luz cercana sobre la del cielo (0..1).</summary>
        private static float Dominance(float light) => 1f - (float)Math.Exp(-2.2f * light);

        private static Vector3 GridAt(Vector2 p)
        {
            float gx = (p.X - GX) / Step, gy = (p.Y - GY) / Step;
            if (s_quiet || !(gx >= 0f && gy >= 0f && gx < NX - 1 && gy < NY - 1)) return Vector3.Zero;
            int x = (int)gx, y = (int)gy, n = y * NX + x;
            gx -= x; gy -= y;
            return Vector3.Lerp(Vector3.Lerp(s_light[n], s_light[n + 1], gx), Vector3.Lerp(s_light[n + NX], s_light[n + NX + 1], gx), gy);
        }

        /// <summary>Luz de proyectiles y explosiones (0..1) en un punto, suavizada en el tiempo.</summary>
        internal static float LightNear(Vector2 p) => GridAt(p).Z;

        /// <summary>
        /// Resolvedor comun. Sombra que corresponde ahora mismo a algo apoyado en (x, y), sin suavizar.
        /// owner: torre o proyectil que la proyecta (su propia luz no cuenta). side: lado al que cae ya, para los empates.
        /// </summary>
        internal static Vector2 ComputeDynamicShadow(float x, float y, CCNode owner, float side, out float cloudFactor, out float light)
        {
            cloudFactor = WorldAtmosphere.CloudAt(x, y);
            Vector3 sum = Vector3.Zero;
            if (DynamicLighting.Enabled)
                foreach (PointLight2D l in DynamicLighting.Lights)
                {
                    if (!(l.Intensity >= MinLight) || (owner != null && ReferenceEquals(l.Owner, owner))) continue;
                    Push(ref sum, x - l.Position.X, y - l.Position.Y + LightAltitude, ReachOf(l), l.Dynamic ? l.Intensity : l.Intensity * TowerWeight);
                }
            light = Dominance(sum.Z);
            return Combine(cloudFactor, new Vector2(sum.X, sum.Y) / Math.Max(sum.Z, 1e-3f), light, side);
        }

        /// <summary>Junta la sombra del cielo con la que proyecta la luz cercana. push: hacia donde empuja (0..1 segun lo clara que
        /// sea la direccion: entre dos luces iguales se anula).</summary>
        private static Vector2 Combine(float cloud, Vector2 push, float light, float side)
        {
            Vector2 dir = WorldAtmosphere.SkyShadow;
            float length = MathHelper.Lerp(ClearLength, CloudLength, cloud);
            float clear = push.Length(), k = light * Math.Min(1f, clear * 1.15f);
            if (k > 0.001f)
            {
                push /= Math.Max(clear, 1e-3f);
                length = MathHelper.Lerp(length, LightLength, k);
                dir = dir * (1f - k) + push * k;
                float d = dir.Length();
                dir = d > 0.05f ? dir / d : push;
            }
            if (dir.Y > -MinFront)
            {
                // Luz justo delante: la sombra se abre hacia el costado por el que ya cae.
                float s = Math.Abs(dir.X) > 0.25f ? dir.X : side;
                dir = new Vector2((s < 0f ? -1f : 1f) * (float)Math.Sqrt(1f - MinFront * MinFront), -MinFront);
            }
            return dir * length;
        }

        /// <summary>Sombra de un sprite apoyado en foot, con memoria: gira y se estira sin brincos. Varias capas pueden pedirla en el
        /// mismo fotograma; solo se calcula una vez.</summary>
        internal static ShadowSample Resolve(CCSprite sprite, Vector2 foot, CCNode owner = null)
        {
            ref ShadowState st = ref sprite.pcShadow;
            if (st.Frame != s_frame)
            {
                Vector2 target = ComputeDynamicShadow(foot.X, foot.Y, owner, st.Vector.X, out float cloud, out float light);
                if (st.Frame == 0 || s_frame - st.Frame > 30)
                {
                    st.Vector = target; st.Velocity = Vector2.Zero; st.Cloud = cloud; st.Light = light;
                }
                else if (s_dt > 0f)
                {
                    SmoothDamp(ref st.Vector, ref st.Velocity, target, MathHelper.Lerp(ReturnTime, FollowTime, Math.Min(1f, light * 1.6f)), s_dt);
                    st.Cloud += (cloud - st.Cloud) * (1f - (float)Math.Exp(-s_dt / 0.35f));
                    st.Light += (light - st.Light) * (1f - (float)Math.Exp(-s_dt / (light > st.Light ? LightIn : LightOut)));
                }
                st.Frame = s_frame;
            }
            float near = st.Light;
            return new ShadowSample
            {
                Vector = st.Vector,
                Opacity = MathHelper.Lerp(MathHelper.Lerp(ClearOpacity, CloudOpacity, st.Cloud), LightOpacity, near),
                SoftOpacity = MathHelper.Lerp(ClearSoft, CloudSoft, st.Cloud) * (1f - 0.35f * near),
                Blur = MathHelper.Lerp(MathHelper.Lerp(ClearBlur, CloudBlur, st.Cloud), 0.7f, near),
                Keep = 1f - 0.30f * near
            };
        }

        /// <summary>Muelle criticamente amortiguado: llega sin pasarse y con velocidad continua, a cualquier FPS.</summary>
        private static void SmoothDamp(ref Vector2 value, ref Vector2 velocity, Vector2 target, float time, float dt)
        {
            float omega = 2f / time, x = omega * dt, decay = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);
            Vector2 change = value - target, temp = (velocity + change * omega) * dt;
            velocity = (velocity - temp * omega) * decay;
            value = target + (change + temp) * decay;
        }

        /// <summary>Escombros: hacia donde se separa su sombra por cada unidad de altura. Misma luz que lo demas, leida de la rejilla.</summary>
        internal static Vector2 DebrisShadow(Vector2 ground, out float keep)
        {
            Vector3 g = GridAt(ground);
            keep = 1f - 0.30f * g.Z;
            return Combine(WorldAtmosphere.CloudAt(ground.X, ground.Y), new Vector2(g.X, g.Y) / Math.Max(g.Z, 1e-3f), g.Z, WorldAtmosphere.SkyShadow.X);
        }
    }

    /// <summary>Punto real de apoyo en el suelo de cada cosa del tablero.</summary>
    internal static class ShadowAnchor
    {
        // Medidos en el dibujo: margen vacio por debajo (parte del alto), centro del apoyo y su medio ancho (partes del ancho).
        private static readonly float[] Towers =
        {
            0f, 0.50f, 0.30f,
            0.03f, 0.42f, 0.24f, // 1  botella (gira sobre su base)
            0.00f, 0.49f, 0.37f, // 2  muneco de nieve
            0.01f, 0.49f, 0.22f, // 3  robot
            0.01f, 0.54f, 0.29f, // 4  ventilador (tornado)
            0.02f, 0.51f, 0.29f, // 5  estandarte
            0.00f, 0.51f, 0.22f, // 6  espantapajaros
            0.01f, 0.52f, 0.38f, // 7  estrella de hielo
            0.01f, 0.51f, 0.36f, // 8  rayo
            0.01f, 0.62f, 0.26f, // 9  hucha
            0.02f, 0.51f, 0.20f, // 10 girasol
            0.04f, 0.51f, 0.24f, // 11 dado
            0.04f, 0.51f, 0.35f, // 12 ovni
            0.02f, 0.46f, 0.28f, // 13 cohete (gira)
            0.02f, 0.53f, 0.25f, // 14 seta
            0.03f, 0.49f, 0.24f, // 15 mortero (gira)
            0.02f, 0.41f, 0.17f, // 16 hipocampo
            0.01f, 0.51f, 0.32f, // 17 farol
            0.02f, 0.48f, 0.27f, // 18 medusa
            0.01f, 0.52f, 0.22f, // 19 escorpion
            0.02f, 0.51f, 0.40f, // 20 sepia
            0.00f, 0.51f, 0.32f, // 21 calavera
        };

        // Diez objetos por mundo. El arte HD deja hasta un 34 % de margen debajo del dibujo.
        private static readonly float[] Objects =
        {
            // 0 Cementerio
            0.19f, 0.61f, 0.25f,  0.09f, 0.61f, 0.16f,  0.05f, 0.51f, 0.26f,  0.10f, 0.56f, 0.19f,  0.11f, 0.53f, 0.29f,
            0.26f, 0.51f, 0.38f,  0.17f, 0.48f, 0.31f,  0.05f, 0.49f, 0.36f,  0.10f, 0.62f, 0.29f,  0.11f, 0.48f, 0.26f,
            // 1 Hielo
            0.01f, 0.49f, 0.32f,  0.04f, 0.50f, 0.40f,  0.13f, 0.54f, 0.37f,  0.04f, 0.51f, 0.31f,  0.04f, 0.22f, 0.17f,
            0.02f, 0.49f, 0.32f,  0.01f, 0.85f, 0.12f,  0.05f, 0.52f, 0.28f,  0.10f, 0.51f, 0.32f,  0.02f, 0.52f, 0.22f,
            // 2 Espacio
            0.13f, 0.54f, 0.32f,  0.21f, 0.61f, 0.24f,  0.08f, 0.56f, 0.15f,  0.21f, 0.60f, 0.22f,  0.08f, 0.52f, 0.25f,
            0.22f, 0.60f, 0.18f,  0.15f, 0.42f, 0.31f,  0.16f, 0.49f, 0.23f,  0.15f, 0.52f, 0.25f,  0.20f, 0.52f, 0.17f,
            // 3 Volcan
            0.00f, 0.36f, 0.21f,  0.02f, 0.49f, 0.40f,  0.01f, 0.50f, 0.45f,  0.07f, 0.50f, 0.42f,  0.09f, 0.49f, 0.33f,
            0.03f, 0.56f, 0.36f,  0.04f, 0.58f, 0.34f,  0.20f, 0.52f, 0.27f,  0.03f, 0.49f, 0.35f,  0.04f, 0.37f, 0.31f,
            // 4 Piratas
            0.01f, 0.51f, 0.38f,  0.01f, 0.53f, 0.34f,  0.01f, 0.47f, 0.32f,  0.02f, 0.49f, 0.28f,  0.06f, 0.79f, 0.13f,
            0.01f, 0.52f, 0.38f,  0.05f, 0.58f, 0.20f,  0.04f, 0.59f, 0.28f,  0.04f, 0.40f, 0.24f,  0.03f, 0.50f, 0.23f,
            // 5 Abanicos
            0.01f, 0.50f, 0.27f,  0.11f, 0.42f, 0.20f,  0.03f, 0.49f, 0.41f,  0.04f, 0.52f, 0.18f,  0.01f, 0.41f, 0.31f,
            0.02f, 0.46f, 0.18f,  0.03f, 0.51f, 0.42f,  0.05f, 0.53f, 0.33f,  0.02f, 0.48f, 0.22f,  0.06f, 0.49f, 0.32f,
            // 6 Jungla
            0.07f, 0.72f, 0.22f,  0.00f, 0.58f, 0.17f,  0.03f, 0.49f, 0.41f,  0.04f, 0.62f, 0.27f,  0.09f, 0.62f, 0.28f,
            0.05f, 0.46f, 0.33f,  0.04f, 0.62f, 0.24f,  0.04f, 0.61f, 0.29f,  0.05f, 0.42f, 0.27f,  0.04f, 0.39f, 0.24f,
            // 7 Fondo del mar
            0.10f, 0.48f, 0.34f,  0.04f, 0.52f, 0.06f,  0.18f, 0.53f, 0.40f,  0.08f, 0.53f, 0.24f,  0.34f, 0.47f, 0.34f,
            0.11f, 0.53f, 0.38f,  0.06f, 0.43f, 0.25f,  0.18f, 0.54f, 0.40f,  0.18f, 0.50f, 0.44f,  0.04f, 0.48f, 0.28f,
            // 8 Egipto
            0.06f, 0.49f, 0.30f,  0.09f, 0.30f, 0.23f,  0.19f, 0.55f, 0.38f,  0.02f, 0.52f, 0.31f,  0.03f, 0.14f, 0.07f,
            0.04f, 0.56f, 0.34f,  0.00f, 0.47f, 0.30f,  0.01f, 0.51f, 0.20f,  0.03f, 0.50f, 0.25f,  0.06f, 0.50f, 0.41f,
            // 9 Ruinas
            0.10f, 0.51f, 0.26f,  0.01f, 0.59f, 0.17f,  0.00f, 0.44f, 0.22f,  0.06f, 0.50f, 0.24f,  0.07f, 0.50f, 0.43f,
            0.05f, 0.51f, 0.14f,  0.02f, 0.49f, 0.28f,  0.07f, 0.53f, 0.26f,  0.11f, 0.48f, 0.35f,  0.10f, 0.55f, 0.29f,
        };

        /// <summary>True si la torre tiene una base con dibujo propio. En casi todas "_base_0" es una imagen vacia de 0x0 (o de un
        /// punto, o un disco tapado por la torre): no sirve de referencia ni proyecta nada.</summary>
        internal static bool HasBase(Tower t)
        {
            if (t.towerBase == null || !t.towerBase.visible) return false;
            t.towerBase.pcVisibleRect(out float x0, out float y0, out float x1, out float y1);
            return x1 - x0 > 40f && y1 - y0 > 40f;
        }

        /// <summary>Apoyo de una torre: centro, medio ancho del apoyo, y ancho y alto de lo que se ve.</summary>
        internal static Vector2 Of(Tower t, out float half, out float width, out float height)
        {
            Vector2 center = DynamicLighting.Center(t.sprite);
            if (HasBase(t) || t is TowerWithRotate)
            {
                // Giran: el apoyo es el del circulo en el que giran y no cambia con el arma.
                (HasBase(t) ? t.towerBase : t.sprite).pcVisibleRect(out float a0, out float b0, out float a1, out float b1);
                float d = Math.Min(a1 - a0, b1 - b0);
                width = height = d;
                half = d * 0.42f;
                return new Vector2(center.X, center.Y - d * 0.40f);
            }
            // Cuadro en reposo del nivel actual: al disparar cambia el dibujo, pero no el sitio donde se apoya.
            Vector2 off = Vector2.Zero;
            CCSpriteFrame rest = t.firstFrame;
            if (rest != null)
            {
                CCRect r = rest.RectInPixels; CCPoint o = rest.OffsetInPixels;
                width = r.size.width; height = r.size.height;
                off = new Vector2(o.x, o.y);
            }
            else
            {
                t.sprite.pcVisibleRect(out float x0, out float y0, out float x1, out float y1);
                CCSize size = t.sprite.contentSize;
                width = x1 - x0; height = y1 - y0;
                off = new Vector2((x0 + x1 - size.width) * 0.5f, (y0 + y1 - size.height) * 0.5f);
            }
            width *= Math.Abs(t.sprite.scaleX); height *= Math.Abs(t.sprite.scaleY);
            int n = t.towerID > 0 && t.towerID * 3 < Towers.Length ? t.towerID * 3 : 0;
            return Ground(center + off, width, height, Towers[n], Towers[n + 1], Towers[n + 2], out half);
        }

        /// <summary>Apoyo de un objeto rompible.</summary>
        internal static Vector2 Of(GameMapObject o, out float half, out float width, out float height)
        {
            CCSprite s = o.sprite;
            s.pcVisibleRect(out float x0, out float y0, out float x1, out float y1);
            width = (x1 - x0) * Math.Abs(s.scaleX);
            height = (y1 - y0) * Math.Abs(s.scaleY);
            Vector2 center = Vector2.Transform(new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f), s.nodeToWorldMatrix());
            int n = (BattleScene.currentThemeID * 10 + o.pcObjectId) * 3;
            if (n < 0 || n >= Objects.Length) return Ground(center, width, height, 0.04f, 0.5f, 0.32f, out half);
            // Los margenes son del arte HD; el original llena su recuadro.
            return Ground(center, width, height, DisplayManager.Settings.HdTextures ? Objects[n] : 0.01f, Objects[n + 1], Objects[n + 2], out half);
        }

        private static Vector2 Ground(Vector2 center, float width, float height, float empty, float cx, float hw, out float half)
        {
            half = Math.Max(hw * width, 5f);
            // Un poco por encima del borde inferior: el centro de la planta del objeto, no su canto delantero.
            return new Vector2(center.X + (cx - 0.5f) * width, center.Y - (0.5f - empty) * height + Math.Min(0.09f * height, 0.30f * half));
        }

        /// <summary>Apoyo de un enemigo, de la bruja o de un prop: bajo el centro del sprite, a la altura frac.</summary>
        internal static Vector2 Of(CCSprite s, float frac, out float width, out float height)
        {
            CCSize size = s.contentSize;
            width = size.width * Math.Abs(s.scaleX);
            height = size.height * Math.Abs(s.scaleY);
            Vector2 center = Vector2.Transform(new Vector2(size.width * 0.5f, size.height * 0.5f), s.nodeToWorldMatrix());
            return new Vector2(center.X, center.Y - (0.5f - frac) * height);
        }

        internal static float EnemyFoot(Enemy e) => Math.Min(0.22f, e.sprite.anchorPoint.y);
        internal const float FishFoot = 0.10f;
    }
}

namespace DemonDefence
{
    internal class BattleShadowLayer : CCNode
    {
        // Suavizado: varias copias desplazadas con poca opacidad dan bordes difuminados. Se multiplican por Blur.
        private static readonly Vector2[] SoftOffsets =
        {
            new Vector2(0f, 0f), new Vector2(0.89f, 0.45f), new Vector2(-0.89f, -0.45f), new Vector2(0.45f, -0.89f), new Vector2(-0.45f, 0.89f)
        };
        private static bool s_hardOnly;

        public static bool Enabled => DisplayManager.Settings.Shadows;

        public override void draw()
        {
            if (!Enabled || parent == null || parent.children == null) return;

            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            Matrix savedWorld = fx.World;
            float savedOpacity = Camera25D.ShadowOpacity;
            Camera25D.BeginShadowPass();
            try
            {
                foreach (CCNode node in parent.children)
                {
                    if (node == null || !node.visible) continue;
                    switch (node)
                    {
                        case Tower t:
                            CastTower(t);
                            break;
                        case Enemy e:
                            if (e.sprite != null && e.sprite.visible)
                                Cast(e.sprite, ShadowAnchor.Of(e.sprite, ShadowAnchor.EnemyFoot(e), out _, out _), null);
                            break;
                        // Rocas, calabazas, ataudes... Al romperse salen del tablero en ese instante, y su sombra con ellos.
                        case GameMapObject o:
                            if (o.sprite != null && o.sprite.visible && o.currentHealth > 0f)
                                Cast(o.sprite, ShadowAnchor.Of(o, out _, out _, out _), null);
                            break;
                        case Bullet b:
                            if (b.sprite != null && b.sprite.visible)
                                Blob(b);
                            break;
                        case CCSprite s when s.tag == BattleScene.fishTag: // el personaje que se defiende
                            Cast(s, ShadowAnchor.Of(s, ShadowAnchor.FishFoot, out _, out _), null);
                            break;
                    }
                }
            }
            finally
            {
                Camera25D.ShadowOpacity = savedOpacity;
                Camera25D.EndShadowPass();
                fx.World = savedWorld;
            }
        }

        /// <summary>Sombras 2.5D de los props cercanos del escenario de los bordes.</summary>
        internal static void CastProps(System.Collections.Generic.List<CCSprite> props)
        {
            if (!Enabled || props == null || props.Count == 0) return;
            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            Matrix savedWorld = fx.World;
            float savedOpacity = Camera25D.ShadowOpacity;
            Camera25D.BeginShadowPass();
            // Props de fondo (desenfocados por la profundidad de campo): una sola pasada de sombra en vez de 5.
            s_hardOnly = true;
            try
            {
                foreach (CCSprite s in props)
                    if (s != null && s.visible) Cast(s, ShadowAnchor.Of(s, 0.1f, out _, out _), null);
            }
            finally
            {
                s_hardOnly = false;
                Camera25D.ShadowOpacity = savedOpacity;
                Camera25D.EndShadowPass();
                fx.World = savedWorld;
            }
        }

        private static void CastTower(Tower t)
        {
            if (t.sprite == null || !t.sprite.visible) return;
            Vector2 foot = ShadowAnchor.Of(t, out _, out _, out _);
            // La base (si la hay) y el arma comparten pie y sombra.
            ShadowSample shadow = WorldShadows.Resolve(t.sprite, foot, t);
            if (ShadowAnchor.HasBase(t)) Cast(t.towerBase, foot, shadow);
            Cast(t.sprite, foot, shadow);
        }

        private static void Cast(CCSprite s, Vector2 foot, CCNode owner) => Cast(s, foot, WorldShadows.Resolve(s, foot, owner));

        /// <summary>Silueta del sprite tumbada sobre el suelo: lo que esta en el pie no se mueve, y cada unidad de altura se desplaza
        /// segun el vector de la sombra.</summary>
        private static void Cast(CCSprite s, Vector2 foot, in ShadowSample shadow)
        {
            Matrix shear = new Matrix(
                1f, 0f, 0f, 0f,
                shadow.Vector.X, shadow.Vector.Y, 0f, 0f,
                0f, 0f, 1f, 0f,
                0f, 0f, 0f, 1f);
            Matrix m = s.nodeToWorldMatrix() * Matrix.CreateTranslation(-foot.X, -foot.Y, 0f) * shear * Matrix.CreateTranslation(foot.X, foot.Y, 0f);
            if (s_hardOnly)
            {
                Camera25D.ShadowOpacity = shadow.Opacity * 0.8f;
                CCApplication.sharedApplication().basicEffect.World = m;
                s.draw();
            }
            else DrawSoft(s, m, shadow.Opacity, shadow.Blur);
        }

        /// <summary>Proyectiles en vuelo: mancha aplastada en el suelo, desplazada segun la luz.</summary>
        private static void Blob(Bullet b)
        {
            const float altitude = 16f;
            Vector2 c = DynamicLighting.Center(b.sprite);
            Vector2 ground = new Vector2(c.X, c.Y - altitude);
            ShadowSample shadow = WorldShadows.Resolve(b.sprite, ground, b);
            ground += shadow.Vector * altitude;
            Matrix m = b.sprite.nodeToWorldMatrix() * Matrix.CreateTranslation(-c.X, -c.Y, 0f) * Matrix.CreateScale(0.8f, 0.4f, 1f) *
                       Matrix.CreateTranslation(ground.X, ground.Y, 0f);
            DrawSoft(b.sprite, m, shadow.Opacity * 0.7f, shadow.Blur);
        }

        private static void DrawSoft(CCSprite s, Matrix world, float opacity, float blur)
        {
            if (opacity <= 0.01f) return;
            // Opacidad de cada copia para que las cinco juntas sumen la pedida.
            Camera25D.ShadowOpacity = 1f - (float)Math.Pow(1f - opacity, 1.0 / SoftOffsets.Length);
            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            foreach (Vector2 o in SoftOffsets)
            {
                fx.World = world * Matrix.CreateTranslation(o.X * blur, o.Y * blur, 0f);
                s.draw();
            }
        }
    }
}
