// Sombra suave de los contadores de la batalla (diamantes, monedas y oleadas). La franja azul que llevaban detras
// ya no se dibuja, asi que el mapa llega hasta arriba y esto los mantiene legibles sobre fondos claros (nieve, arena).
// No pinta ningun panel: solo copias oscuras y translucidas de los propios iconos y numeros, algo desplazadas.
using cocos2d;
using DemonDefencePC;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefence
{
    internal class HudShadowLayer : CCNode
    {
        private static readonly Vector2[] SoftOffsets = { new Vector2(1.4f, -1.4f), new Vector2(-0.8f, -1.0f), new Vector2(0.4f, -2.8f) };
        private const float PassOpacity = 0.34f;

        private readonly CCNode[] m_targets;

        public HudShadowLayer(params CCNode[] targets) { m_targets = targets; }

        public override void draw()
        {
            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            Matrix savedWorld = fx.World;
            float savedAlpha = fx.Alpha, savedOpacity = Camera25D.ShadowOpacity;
            Camera25D.BeginShadowPass();
            Camera25D.ShadowOpacity = PassOpacity;
            try
            {
                foreach (Vector2 o in SoftOffsets)
                    foreach (CCNode n in m_targets)
                    {
                        if (n == null || !n.visible || n.parent == null) continue;
                        fx.World = savedWorld * Matrix.CreateTranslation(o.X, o.Y, 0f);
                        fx.Alpha = PassOpacity; // los numeros (CCLabelAtlas) usan el alfa del efecto
                        n.visit();
                    }
            }
            finally
            {
                Camera25D.ShadowOpacity = savedOpacity;
                Camera25D.EndShadowPass();
                fx.Alpha = savedAlpha;
                fx.World = savedWorld;
            }
        }
    }
}
