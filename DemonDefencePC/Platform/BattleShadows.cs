// Sombras proyectadas de la BattleScene (opcion "Sombras"): torres, enemigos, objetos rompibles y proyectiles.
//
//  - WorldShadows decide como es la sombra en cada punto del suelo, igual para todos:
//      DIRECCION: opuesta a la entrada del haz de luna o sol del mundo (WorldAtmosphere), nunca un angulo fijo.
//      NITIDEZ:   dentro de la mancha de luz es larga, oscura y de borde fino; en penumbra, corta, tenue y difusa.
//      LAVADO:    una explosion o un proyectil brillante cerca la aclara y la inclina un poco hacia el lado contrario.
//        Se calcula en una rejilla del tablero suavizada en el tiempo, asi que un destello de 60 ms no la hace vibrar.
//  - BattleShadowLayer, justo encima del mapa, dibuja la silueta oscura de cada sprite tumbada sobre el suelo desde su
//    pie. La parte difusa y la sombra de contacto van en ContactAoAndReflections (una sola draw call para todas).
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
        /// <summary>Lo que queda de la sombra tras el lavado de las explosiones (1 = intacta).</summary>
        public float Keep;
    }

    internal static class WorldShadows
    {
        // ---- ajustes de aspecto: en penumbra / dentro de la mancha de luz ----
        private const float DimLength = 0.52f, LitLength = 0.86f;
        private const float DimOpacity = 0.42f, LitOpacity = 0.66f;
        private const float DimSoft = 0.76f, LitSoft = 0.40f;
        private const float DimBlur = 2.2f, LitBlur = 0.6f;
        /// <summary>Parte de la sombra que puede borrar una explosion encima.</summary>
        private const float MaxWash = 0.62f;
        /// <summary>Cuanto se inclina la sombra para alejarse del foco (por unidad de altura).</summary>
        private const float MaxLean = 0.16f;
        /// <summary>Segundos que tarda en notarse un destello y en recuperarse la sombra.</summary>
        private const float WashIn = 0.07f, WashOut = 0.42f, LeanTime = 0.30f;
        /// <summary>Las luces mas flojas que esto no afectan a las sombras.</summary>
        private const float MinLight = 0.35f;

        // ---- rejilla de luz dinamica (nodos cada 40 px, con margen alrededor del tablero) ----
        private const int NX = 27, NY = 17;
        private const float GX = -120f, GY = -80f, Step = 40f;
        private static readonly Vector3[] s_target = new Vector3[NX * NY]; // X, Y = empuje; Z = luz acumulada
        private static readonly Vector3[] s_wash = new Vector3[NX * NY];
        private static double s_clock;
        private static bool s_quiet = true;

        /// <summary>Al entrar en una partida: nada de la anterior.</summary>
        internal static void Reset()
        {
            Array.Clear(s_wash, 0, s_wash.Length);
            s_quiet = true;
            s_clock = PcTime.Seconds;
        }

        /// <summary>Una vez por fotograma, con las luces ya recogidas y antes de dibujar ninguna sombra.</summary>
        internal static void Advance()
        {
            double now = PcTime.Seconds;
            float dt = (float)Math.Clamp(now - s_clock, 0.0, 0.1);
            s_clock = now;

            Array.Clear(s_target, 0, s_target.Length);
            bool any = false;
            foreach (PointLight2D l in DynamicLighting.Lights)
            {
                if (!l.Dynamic || !(l.Intensity >= MinLight)) continue;
                any = true;
                float reach = l.Radius * 0.95f;
                int x0 = Math.Max(0, (int)Math.Ceiling((l.Position.X - reach - GX) / Step)), x1 = Math.Min(NX - 1, (int)Math.Floor((l.Position.X + reach - GX) / Step));
                int y0 = Math.Max(0, (int)Math.Ceiling((l.Position.Y - reach - GY) / Step)), y1 = Math.Min(NY - 1, (int)Math.Floor((l.Position.Y + reach - GY) / Step));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = GX + x * Step - l.Position.X, dy = GY + y * Step - l.Position.Y;
                        float d = (float)Math.Sqrt(dx * dx + dy * dy);
                        if (d >= reach) continue;
                        float w = (1f - d / reach) * (1f - d / reach) * l.Intensity;
                        // Justo debajo del foco no hay lado: el empuje nace de cero y crece al separarse.
                        float push = w / Math.Max(d, 24f);
                        s_target[y * NX + x] += new Vector3(dx * push, dy * push, w);
                    }
            }
            if (!any && s_quiet) return;

            float rise = 1f - (float)Math.Exp(-dt / WashIn), fall = 1f - (float)Math.Exp(-dt / WashOut), lean = 1f - (float)Math.Exp(-dt / LeanTime);
            float rest = 0f;
            for (int n = 0; n < s_wash.Length; n++)
            {
                ref Vector3 s = ref s_wash[n];
                Vector3 t = s_target[n];
                float amount = 1f - (float)Math.Exp(-1.3f * t.Z), soft = 1f / (1f + (float)Math.Sqrt(t.X * t.X + t.Y * t.Y));
                s.X += (t.X * soft - s.X) * lean;
                s.Y += (t.Y * soft - s.Y) * lean;
                s.Z += (amount - s.Z) * (amount > s.Z ? rise : fall);
                rest = Math.Max(rest, Math.Max(s.Z, Math.Abs(s.X) + Math.Abs(s.Y)));
            }
            s_quiet = !any && rest < 0.003f;
        }

        /// <summary>Luz dinamica suavizada en un punto: empuje (X, Y) y lavado (Z, 0..1).</summary>
        private static Vector3 WashAt(Vector2 p)
        {
            float gx = (p.X - GX) / Step, gy = (p.Y - GY) / Step;
            if (s_quiet || !DynamicLighting.Enabled || !(gx >= 0f && gy >= 0f && gx < NX - 1 && gy < NY - 1)) return Vector3.Zero;
            int x = (int)gx, y = (int)gy, n = y * NX + x;
            gx -= x; gy -= y;
            return Vector3.Lerp(Vector3.Lerp(s_wash[n], s_wash[n + 1], gx), Vector3.Lerp(s_wash[n + NX], s_wash[n + NX + 1], gx), gy);
        }

        /// <summary>Lo que queda de una sombra en p tras el lavado de las luces cercanas (1 = intacta).</summary>
        internal static float KeepAt(Vector2 p) => 1f - MaxWash * WashAt(p).Z;

        /// <summary>Sombra de algo apoyado en foot (coordenadas del tablero).</summary>
        internal static ShadowSample At(Vector2 foot)
        {
            float lit = WorldAtmosphere.ShadowPool(foot);
            Vector3 wash = WashAt(foot);
            float keep = 1f - MaxWash * wash.Z;
            return new ShadowSample
            {
                Vector = WorldAtmosphere.TowardsLight(foot) * -MathHelper.Lerp(DimLength, LitLength, lit) + new Vector2(wash.X, wash.Y) * MaxLean,
                Opacity = MathHelper.Lerp(DimOpacity, LitOpacity, lit) * keep,
                SoftOpacity = MathHelper.Lerp(DimSoft, LitSoft, lit) * keep,
                Blur = MathHelper.Lerp(DimBlur, LitBlur, lit) + 1.2f * wash.Z,
                Keep = keep
            };
        }

        /// <summary>Pie del sprite en el suelo, ancho y alto REALES: del recorte visible del atlas, sin el margen
        /// transparente, con la escala aplicada. footFrac = altura del apoyo dentro de lo visible.</summary>
        internal static Vector2 VisibleFoot(CCSprite s, float footFrac, out float width, out float height)
        {
            s.pcVisibleRect(out float x0, out float y0, out float x1, out float y1);
            width = (x1 - x0) * Math.Abs(s.scaleX);
            height = (y1 - y0) * Math.Abs(s.scaleY);
            Vector2 center = Vector2.Transform(new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f), s.nodeToWorldMatrix());
            // En lo alto y estrecho (una columna, un arbol) el apoyo no sube con la altura: manda el ancho.
            return new Vector2(center.X, center.Y - 0.5f * height + Math.Min(footFrac * height, 0.13f * width));
        }

        /// <summary>Altura del apoyo de torres y de objetos rompibles dentro de su parte visible.</summary>
        internal const float TowerFoot = 0.12f, ObjectFoot = 0.10f;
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
                                Cast(e.sprite, Foot(e.sprite, e.sprite.anchorPoint.y));
                            break;
                        // Rocas, calabazas, ataudes... Al romperse salen del tablero en ese instante, y su sombra con ellos.
                        case GameMapObject o:
                            if (o.sprite != null && o.sprite.visible && o.currentHealth > 0f)
                                Cast(o.sprite, WorldShadows.VisibleFoot(o.sprite, WorldShadows.ObjectFoot, out _, out _));
                            break;
                        case Bullet b:
                            if (b.sprite != null && b.sprite.visible)
                                Blob(b.sprite);
                            break;
                        case CCSprite s when s.tag == BattleScene.fishTag: // el personaje que se defiende
                            Cast(s, Foot(s, WorldShadows.ObjectFoot));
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
                    if (s != null && s.visible) Cast(s, Foot(s, 0.1f));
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
            CCSprite reference = t.towerBase ?? t.sprite;
            if (reference == null) return;
            // La base y el arma comparten pie: una sola sombra para toda la torre.
            Vector2 foot = WorldShadows.VisibleFoot(reference, WorldShadows.TowerFoot, out _, out _);
            if (t.towerBase != null && t.towerBase.visible) Cast(t.towerBase, foot);
            if (t.sprite != null && t.sprite.visible) Cast(t.sprite, foot);
        }

        private static Matrix ToWorld(CCNode node) => node.nodeToWorldMatrix(); // sin asignaciones

        /// <summary>Punto de apoyo en el suelo (coordenadas del tablero): bajo el centro del sprite,
        /// a la altura footFrac del sprite, sin depender de su rotacion.</summary>
        private static Vector2 Foot(CCSprite s, float footFrac)
        {
            CCSize size = s.contentSize;
            Vector2 center = Vector2.Transform(new Vector2(size.width * 0.5f, size.height * 0.5f), ToWorld(s));
            return new Vector2(center.X, center.Y - (0.5f - footFrac) * size.height * Math.Abs(s.scaleY));
        }

        private static void Cast(CCSprite s, Vector2 foot)
        {
            ShadowSample shadow = WorldShadows.At(foot);
            Matrix shear = new Matrix(
                1f, 0f, 0f, 0f,
                shadow.Vector.X, shadow.Vector.Y, 0f, 0f,
                0f, 0f, 1f, 0f,
                0f, 0f, 0f, 1f);
            Matrix m = ToWorld(s) * Matrix.CreateTranslation(-foot.X, -foot.Y, 0f) * shear * Matrix.CreateTranslation(foot.X, foot.Y, 0f);
            if (s_hardOnly)
            {
                Camera25D.ShadowOpacity = shadow.Opacity * 0.8f;
                CCApplication.sharedApplication().basicEffect.World = m;
                s.draw();
            }
            else DrawSoft(s, m, shadow.Opacity, shadow.Blur);
        }

        /// <summary>Proyectiles en vuelo: mancha aplastada en el suelo, desplazada segun la luz.</summary>
        private static void Blob(CCSprite s)
        {
            const float altitude = 16f;
            CCSize size = s.contentSize;
            Vector2 c = Vector2.Transform(new Vector2(size.width * 0.5f, size.height * 0.5f), ToWorld(s));
            Vector2 ground = new Vector2(c.X, c.Y - altitude);
            ShadowSample shadow = WorldShadows.At(ground);
            ground += shadow.Vector * altitude;
            Matrix m = ToWorld(s) * Matrix.CreateTranslation(-c.X, -c.Y, 0f) * Matrix.CreateScale(0.8f, 0.4f, 1f) *
                       Matrix.CreateTranslation(ground.X, ground.Y, 0f);
            DrawSoft(s, m, shadow.Opacity * 0.8f, shadow.Blur);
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
