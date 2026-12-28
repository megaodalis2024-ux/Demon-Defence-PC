// Desenfoque de movimiento por objeto (opcion "Motion blur por objeto"): solo lo que se mueve en el tablero
// (proyectiles, monedas y diamantes en vuelo, enemigos avanzando, torretas que giran). El terreno, las torres
// quietas, los obstaculos y el HUD no pagan nada y quedan 100 % nitidos.
//
//  - Velocidad real independiente de los Hz, en pixeles logicos por segundo: (pos - prevPos) / dt, con un
//    suavizado exponencial corto (30 ms) para que no tiemble entre frames. Si el sprite aparece, salta (> 60 px
//    en un frame) o cambia la camara, se reinicia.
//  - Se activa a partir de 20 px/s. Longitud de la estela = velocidad x obturador:
//      Ligero: 0,045 s (3..14 px logicos)   Alto: 0,085 s (4..26 px logicos)  (como la build de las 6:53 p. m.)
//    -> un enemigo a 60 px/s deja 3-5 px, una bala a 300 px/s 14-26 px.
//  - Estela: 4..18 copias separadas como mucho 1,5 px del propio sprite desplazadas hacia -velocidad con caida exponencial de opacidad, y el
//    sprite nitido encima. Al dibujar el sprite entero (no muestrear UVs) no sangra a sprites vecinos del atlas
//    ni se recorta en el borde del recuadro, y se ve incluso en capturas estaticas.
//  - Giro (torretas que cambian de objetivo): velocidad angular medida igual; la estela son copias giradas
//    hacia la orientacion anterior alrededor del centro del sprite.
using System;
using cocos2d;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class MotionBlur
    {
        /// <summary>Velocidad minima (px logicos / s) para que un objeto reciba estela.</summary>
        public const float MinSpeed = 20f;

        /// <summary>Desplazamiento maximo por frame: mas es un salto (aparicion, cambio de camara), no movimiento.</summary>
        public const float TeleportPx = 60f;

        /// <summary>Constante de tiempo del suavizado de la velocidad.</summary>
        private const float SmoothSeconds = 0.03f;

        public static int Frame { get; private set; }
        public static float FrameDt { get; private set; }

        /// <summary>Sprites con estela en el ultimo frame (panel F3).</summary>
        public static int LastCount { get; private set; }
        private static int s_count;

        private static readonly System.Diagnostics.Stopwatch s_clock = System.Diagnostics.Stopwatch.StartNew();
        private static double s_last;
        private static CameraMode s_lastCamera;
        private static MotionBlurMode s_lastMode;

        public static MotionBlurMode Mode => LoadGovernor.SkipBlur ? MotionBlurMode.Off : DisplayManager.Settings.MotionBlur;

        public static float Shutter => Mode == MotionBlurMode.High ? 0.085f : 0.045f;
        // Valores de la build de las 6:53 p. m. (estelas que se veian bien). La escalera de entonces se evita con
        // copias cada 1,5 px como mucho (SampleSpacing), no acortando la estela.
        private static float MaxBlurPx => Mode == MotionBlurMode.High ? 26f : 14f;
        private static float MinBlurPx => Mode == MotionBlurMode.High ? 4f : 3f;
        private static float Strength => Mode == MotionBlurMode.High ? 0.72f : 0.58f;

        /// <summary>Separacion maxima entre copias (px logicos): por debajo de ~1,5 px se funden en un desenfoque continuo.</summary>
        private const float SampleSpacing = 1.5f;

        // Vertices de todas las copias de una estela (como mucho 18 copias x 4 vertices) e indices fijos.
        private static readonly VertexPositionColorTexture[] s_trail = new VertexPositionColorTexture[18 * 4];
        private static readonly short[] s_trailIdx = BuildTrailIndices();

        private static short[] BuildTrailIndices()
        {
            var idx = new short[18 * 6];
            for (int q = 0; q < 18; q++)
            {
                int b = q * 4;
                idx[q * 6] = (short)b; idx[q * 6 + 1] = (short)(b + 1); idx[q * 6 + 2] = (short)(b + 2);
                idx[q * 6 + 3] = (short)(b + 2); idx[q * 6 + 4] = (short)(b + 1); idx[q * 6 + 5] = (short)(b + 3);
            }
            return idx;
        }

        /// <summary>Se llama al principio de cada frame de dibujo.</summary>
        public static void BeginFrame()
        {
            double now = s_clock.Elapsed.TotalSeconds;
            FrameDt = (float)Math.Min(0.1, now - s_last);
            s_last = now;
            Frame++;
            LastCount = s_count;
            s_count = 0;
            VfxParticleSystem.RollFrameCounters();
            // Si cambia la camara o la opcion, la View de todos los sprites salta: se olvida el frame anterior.
            if (DisplayManager.Settings.CameraMode != s_lastCamera || Mode != s_lastMode)
            {
                s_lastCamera = DisplayManager.Settings.CameraMode;
                s_lastMode = Mode;
                Frame += 2;
            }
        }

        /// <summary>Estado por sprite (campo del propio CCSprite).</summary>
        public struct State
        {
            public Matrix PrevView;  // World del frame anterior
            public int PrevFrame;
            public Vector3 Vel;      // px logicos / s (espacio de la vista), suavizada
            public float AngVel;     // rad / s, suavizada
            public bool Valid;
        }

        /// <summary>
        /// Lo llama CCSprite.draw antes de dibujar el sprite: si se mueve, dibuja la estela detras.
        /// </summary>
        public static void DrawTrail(CCSprite sprite, BasicEffect fx, GraphicsDevice gd,
            VertexPositionColorTexture[] verts, short[] indexes, ref State st)
        {
            // En pausa nada se mueve: sin estelas, y al seguir cada sprite empieza de cero (sin "salto" de velocidad).
            if (Mode == MotionBlurMode.Off || !Camera25D.InBoard || Camera25D.ShadowPass || CCDirector.sharedDirector().isPaused)
            {
                if (!Camera25D.ShadowPass) st.PrevFrame = int.MinValue;
                return;
            }
            // cocos2d-xna pone la transformacion de cada nodo en World (View es la camara, igual para todos):
            // la velocidad se mide en World, es decir, en pixeles logicos del tablero.
            Matrix view = fx.World;
            if (st.PrevFrame == Frame) return; // ya dibujado este frame (p. ej. dos pasadas)
            float dt = Math.Max(FrameDt, 0.0001f);
            bool continuous = st.PrevFrame == Frame - 1;
            st.PrevFrame = Frame;
            Matrix prevView = st.PrevView;
            st.PrevView = view;
            if (!continuous)
            {
                st.Vel = Vector3.Zero; st.AngVel = 0f; st.Valid = false; // recien aparecido: aun no hay velocidad
                return;
            }

            Vector3 centerLocal = (verts[0].Position + verts[3].Position) * 0.5f;
            Vector3 now = Vector3.Transform(centerLocal, view);
            Vector3 before = Vector3.Transform(centerLocal, prevView);
            Vector3 moved = now - before;
            if (moved.Length() > TeleportPx)
            {
                st.Vel = Vector3.Zero; st.AngVel = 0f; st.Valid = false; // teletransporte: reinicia
                return;
            }

            // Giro: transformacion local que lleva la orientacion actual a la anterior.
            float dAngle = 0f;
            if (Matrix.Invert(view) is Matrix inv && !float.IsNaN(inv.M11))
            {
                Matrix d = prevView * inv;
                dAngle = (float)Math.Atan2(d.M12, d.M11);
            }

            float k = st.Valid ? 1f - (float)Math.Exp(-dt / SmoothSeconds) : 1f;
            st.Vel = Vector3.Lerp(st.Vel, moved / dt, k);
            st.AngVel = MathHelper.Lerp(st.AngVel, dAngle / dt, k);
            st.Valid = true;

            float speed = st.Vel.Length();
            // Velocidad del borde del sprite por el giro (px/s): radio x velocidad angular.
            Vector3 cornerNow = Vector3.Transform(verts[0].Position, view);
            float radius = Vector3.Distance(cornerNow, now);
            float spin = Math.Abs(st.AngVel) * radius;
            bool translate = speed > MinSpeed;
            bool rotate = !translate && spin > MinSpeed * 3f; // giros lentos de apuntado no
            if (!translate && !rotate) return;

            float len = MathHelper.Clamp((translate ? speed : spin) * Shutter, MinBlurPx, MaxBlurPx);
            int n = (int)MathHelper.Clamp((float)Math.Ceiling(len / SampleSpacing), 4f, 18f);
            // Mas copias que antes (cada 1,5 px en vez de 2,4 px): se reparte la opacidad para que la estela acumulada
            // tenga la misma intensidad que en la build anterior, solo que continua.
            int nOld = (int)MathHelper.Clamp((float)Math.Round(len / 2.4f), 4f, 9f);
            float spread = n > nOld ? (float)nOld / n : 1f;
            Vector3 dir = translate ? st.Vel / speed : Vector3.Zero;
            // AngVel mide el giro que lleva de la orientacion actual a la anterior: la estela va en ese sentido.
            float totalAngle = rotate ? Math.Sign(st.AngVel) * len / Math.Max(1f, radius) : 0f;
            Matrix toCenter = Matrix.CreateTranslation(-centerLocal), fromCenter = Matrix.CreateTranslation(centerLocal);

            float s = Strength;
            // De la copia mas lejana a la mas cercana (la mas opaca queda encima, pegada al sprite nitido), todas en
            // UNA draw call: cada copia lleva ya su transformacion en los vertices y su opacidad en el color del
            // vertice (premultiplicado, igual que hacia BasicEffect.Alpha copia a copia).
            int v = 0;
            for (int g = n; g >= 1; g--)
            {
                float t = (float)g / n;
                Matrix w = translate
                    ? view * Matrix.CreateTranslation(-dir * (len * t))
                    : toCenter * Matrix.CreateRotationZ(totalAngle * t) * fromCenter * view;
                // Misma caida que la build anterior (exp(-1,9 t)), repartida entre las copias.
                float a = s * (float)Math.Exp(-1.9f * t);
                float copyAlpha = 1f - (float)Math.Pow(1f - a, spread);
                for (int i = 0; i < 4; i++)
                {
                    VertexPositionColorTexture src = verts[i];
                    Vector4 c = src.Color.ToVector4() * copyAlpha;
                    s_trail[v++] = new VertexPositionColorTexture(Vector3.Transform(src.Position, w), new Color(c), src.TextureCoordinate);
                }
            }
            fx.World = Matrix.Identity;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_trail, 0, n * 4, s_trailIdx, 0, n * 2);
            }
            fx.World = view;
            s_count++;
        }
    }
}
