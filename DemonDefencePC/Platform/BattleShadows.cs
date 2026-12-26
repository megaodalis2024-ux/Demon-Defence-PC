// Sombras proyectadas suaves para la BattleScene (opcion "Sombras").
// Una capa colocada justo encima del mapa dibuja, para cada torre, enemigo y proyectil, una copia
// oscura, semitransparente y sesgada de su sprite apoyada en su base. Como la capa es hija del tablero,
// en modo 2.5D las sombras se inclinan junto con el suelo.
using cocos2d;
using DemonDefencePC;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefence
{
    internal class BattleShadowLayer : CCNode
    {
        // Direccion de la luz: sombra hacia atras y a la derecha, aplastada sobre el suelo.
        private const float Skew = 0.55f;
        private const float Squash = 0.32f;

        // Suavizado: varias copias desplazadas con poca opacidad dan bordes difuminados.
        private static readonly Vector2[] SoftOffsets =
        {
            new Vector2(0f, 0f), new Vector2(1.2f, 0.6f), new Vector2(-1.2f, -0.6f), new Vector2(0.6f, -1.2f), new Vector2(-0.6f, 1.2f)
        };
        private const float TotalOpacity = 0.42f;
        private static bool s_hardOnly;

        public static bool Enabled => DisplayManager.Settings.Shadows;

        public override void draw()
        {
            if (!Enabled || parent == null || parent.children == null) return;

            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            Matrix savedWorld = fx.World;
            float savedOpacity = Camera25D.ShadowOpacity;
            Camera25D.BeginShadowPass();
            Camera25D.ShadowOpacity = TotalOpacity / SoftOffsets.Length * 1.6f;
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
                        case Bullet b:
                            if (b.sprite != null && b.sprite.visible)
                                Blob(b.sprite);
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
            Camera25D.ShadowOpacity = TotalOpacity * 0.9f;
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
            Vector2 foot = Foot(reference, 0.12f);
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
            return new Vector2(center.X, center.Y - (0.5f - footFrac) * size.height * System.Math.Abs(s.scaleY));
        }

        private static void Cast(CCSprite s, Vector2 foot)
        {
            // Con la iluminacion dinamica activada, la sombra se aleja de las luces cercanas (torres, diamantes)
            // en vez de ir siempre en la misma direccion.
            Vector2 v = DynamicLighting.ShadowVector(foot, new Vector2(Skew, Squash), out float opacityScale);
            Matrix shear = new Matrix(
                1f, 0f, 0f, 0f,
                v.X, v.Y, 0f, 0f,
                0f, 0f, 1f, 0f,
                0f, 0f, 0f, 1f);
            Matrix m = ToWorld(s) * Matrix.CreateTranslation(-foot.X, -foot.Y, 0f) * shear * Matrix.CreateTranslation(foot.X, foot.Y, 0f);
            float saved = Camera25D.ShadowOpacity;
            Camera25D.ShadowOpacity = saved * opacityScale;
            if (s_hardOnly)
            {
                CCApplication.sharedApplication().basicEffect.World = m;
                s.draw();
            }
            else DrawSoft(s, m);
            Camera25D.ShadowOpacity = saved;
        }

        /// <summary>Proyectiles en vuelo: mancha aplastada un poco por debajo.</summary>
        private static void Blob(CCSprite s)
        {
            CCSize size = s.contentSize;
            Vector2 c = Vector2.Transform(new Vector2(size.width * 0.5f, size.height * 0.5f), ToWorld(s));
            Matrix m = ToWorld(s) * Matrix.CreateTranslation(-c.X, -c.Y, 0f) * Matrix.CreateScale(0.8f, 0.4f, 1f) *
                       Matrix.CreateTranslation(c.X + 5f, c.Y - 16f, 0f);
            DrawSoft(s, m);
        }

        private static void DrawSoft(CCSprite s, Matrix world)
        {
            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            foreach (Vector2 o in SoftOffsets)
            {
                fx.World = world * Matrix.CreateTranslation(o.X, o.Y, 0f);
                s.draw();
            }
        }
    }
}
