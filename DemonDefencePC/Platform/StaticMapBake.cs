// Escenario estatico horneado (batalla 2.5D).
// Lo que hay debajo de todo en el tablero no cambia mientras se juega: el telon plano oscurecido, el suelo
// extendido de los bordes, el fondo del nivel inclinado y la vineta/costura del entorno. Antes se dibujaban cada
// frame (varias capas a pantalla completa con MSAA); ahora se dibujan UNA vez en un RenderTarget del mismo tamano
// y MSAA que la escena, y cada frame se copia con una sola draw call opaca (pixel a pixel, sin filtrado).
// Encima siguen en vivo, en el mismo orden: sombras de los props (dependen de las luces), props, camino, torres,
// enemigos, proyectiles, luces, niebla, VFX...
// Se vuelve a hornear solo si cambia algo que lo afecte: nivel, tamano/MSAA de la escena, camara, filtro,
// entorno de bordes, recolocacion del escenario o el estado del fondo (huella comprobada cada frame, sin GC).
using System;
using System.Runtime.CompilerServices;
using cocos2d;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class StaticMapBake
    {
        private static RenderTarget2D s_target;
        private static SpriteBatch s_sb;
        private static bool s_valid;
        private static int s_key;

        /// <summary>True durante el frame en que se usa la textura horneada (los nodos horneados no se visitan).</summary>
        public static bool Active { get; private set; }

        /// <summary>True si la textura horneada ya lleva el pase "suelo x ambiente" de la iluminacion dinamica: lo que
        /// se dibuje entre el horneado y la capa de luz (props, camino) se tine con GroundAmbient.</summary>
        public static bool AmbientFolded => Active && s_ambientBaked;

        private static bool s_ambientBaked;

        /// <summary>Veces que se ha horneado (panel F3).</summary>
        public static int Rebuilds { get; private set; }

        /// <summary>Lo consulta CCNode.visit: true si el nodo ya esta dentro de la textura horneada.</summary>
        public static bool SkipNode(CCNode node) => Active && node.pcBaked;

        public static void Invalidate() => s_valid = false;

        /// <summary>Contexto grafico perdido (Android): suelta los recursos; se crean de nuevo al usarlos.</summary>
        internal static void ReleaseGpu()
        {
            s_valid = false;
            GpuResources.Drop(ref s_target);
        }

        public static void EndFrame() => Active = false;

        /// <summary>Lo llama Camera25D al entrar en el tablero inclinado, en lugar de dibujar el telon.
        /// Devuelve false si no se puede usar (y entonces todo se dibuja como siempre).</summary>
        internal static bool TryDraw(CCNode root, Matrix tiltView, Matrix tiltProjection)
        {
            Active = false;
            RenderTarget2D scene = DisplayManager.CurrentSceneTarget;
            CCNode bg = Camera25D.Backdrop();
            if (scene == null || bg == null || root.children == null) return false;

            // Lo que hacia el suelo de los bordes al dibujarse (visibilidad de los props, motas, recolocacion).
            ThemeSceneryBorder.PreFrame();

            int key = Fingerprint(root, scene, bg);
            if (!s_valid || key != s_key || s_target == null || s_target.IsDisposed || s_target.IsContentLost
                || s_target.Width != scene.Width || s_target.Height != scene.Height || s_target.MultiSampleCount != scene.MultiSampleCount)
            {
                Bake(root, scene, tiltView, tiltProjection);
                s_key = key;
                s_valid = true;
                Rebuilds++;
            }

            GraphicsDevice gd = CCApplication.sharedApplication().GraphicsDevice;
            s_sb ??= new SpriteBatch(gd);
            s_sb.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
            s_sb.Draw(s_target, new Rectangle(0, 0, scene.Width, scene.Height), Color.White);
            s_sb.End();
            RestoreSceneStates(gd);
            Active = true;
            return true;
        }

        private static void Bake(CCNode root, RenderTarget2D scene, Matrix tiltView, Matrix tiltProjection)
        {
            CCApplication app = CCApplication.sharedApplication();
            GraphicsDevice gd = app.GraphicsDevice;
            BasicEffect fx = app.basicEffect;
            if (s_target == null || s_target.IsDisposed || s_target.Width != scene.Width || s_target.Height != scene.Height
                || s_target.MultiSampleCount != scene.MultiSampleCount)
            {
                s_target?.Dispose();
                // Mismo tamano y MSAA que la escena (los bordes inclinados quedan igual de suaves). Sin mipmaps ni
                // profundidad: se copia 1:1.
                s_target = new RenderTarget2D(gd, scene.Width, scene.Height, false, SurfaceFormat.Color, DepthFormat.None,
                    scene.MultiSampleCount, RenderTargetUsage.PreserveContents);
            }

            Matrix world = fx.World, view = fx.View, projection = fx.Projection;
            gd.SetRenderTarget(s_target);
            gd.Clear(Color.Black);
            RestoreSceneStates(gd);

            // 1) Telon plano oscurecido (camara plana, como al entrar en el tablero).
            Camera25D.DrawBackdropForBake();

            // 2) Capas horneadas del tablero con la camara inclinada, en el mismo orden que en CCNode.visit.
            fx.View = tiltView;
            fx.Projection = tiltProjection;
            Camera25D.BeginBake();
            root.transform();
            foreach (CCNode child in root.children)
            {
                if (child == null || !child.pcBaked) continue;
                Matrix w = fx.World;
                child.visit();
                fx.World = w;
            }
            // 3) Costura del suelo + vineta exterior (la parte estatica del nodo de vineta).
            ThemeSceneryBorder.DrawVignetteBase();
            // 4) Pase "suelo x ambiente" de la iluminacion (es lineal: multiplicar ahora el fondo y luego tenir lo que
            //    va encima da exactamente el mismo resultado que multiplicarlo todo despues).
            s_ambientBaked = DynamicLighting.Enabled;
            if (s_ambientBaked) DynamicLighting.DrawAmbientForBake();
            Camera25D.EndBake();

            fx.World = world; fx.View = view; fx.Projection = projection;
            gd.SetRenderTarget(scene); // PreserveContents: lo ya dibujado en la escena se conserva
            RestoreSceneStates(gd);
        }

        private static void RestoreSceneStates(GraphicsDevice gd)
        {
            gd.BlendState = BlendState.AlphaBlend;
            gd.DepthStencilState = DepthStencilState.None;
            gd.RasterizerState = RasterizerState.CullNone;
            gd.SamplerStates[0] = DisplayManager.SceneSampler;
        }

        /// <summary>Huella de todo lo que cambia la imagen horneada (sin asignar memoria).</summary>
        private static int Fingerprint(CCNode root, RenderTarget2D scene, CCNode bg)
        {
            var h = new HashCode();
            h.Add(RuntimeHelpers.GetHashCode(root));
            h.Add(scene.Width); h.Add(scene.Height); h.Add(scene.MultiSampleCount);
            h.Add(DisplayManager.OverscanProjection);
            h.Add(RuntimeHelpers.GetHashCode(DisplayManager.SceneSampler));
            GraphicsSettings s = DisplayManager.Settings;
            h.Add((int)s.CameraMode); h.Add((int)s.BorderScenery); h.Add((int)s.TextureFilter); h.Add(s.HdTextures);
            h.Add(ThemeSceneryBorder.BakeVersion);
            h.Add(DynamicLighting.Enabled); h.Add(DynamicLighting.GroundAmbient);
            foreach (CCNode child in root.children)
            {
                if (child == null || !child.pcBaked) continue;
                h.Add(RuntimeHelpers.GetHashCode(child));
                h.Add(child.visible); h.Add(child.zOrder);
                h.Add(child.position.x); h.Add(child.position.y);
                h.Add(child.scaleX); h.Add(child.scaleY); h.Add(child.rotation);
                if (child is CCSprite sp)
                {
                    h.Add(sp.Opacity); h.Add(sp.Color.r); h.Add(sp.Color.g); h.Add(sp.Color.b);
                    h.Add(sp.Texture == null ? 0 : RuntimeHelpers.GetHashCode(sp.Texture.getTexture2D()));
                    ccV3F_C4B_T2F_Quad q = sp.quad;
                    h.Add(q.bl.texCoords.u); h.Add(q.bl.texCoords.v); h.Add(q.tr.texCoords.u); h.Add(q.tr.texCoords.v);
                    h.Add(q.tr.vertices.x); h.Add(q.tr.vertices.y);
                }
                h.Add(child.children == null ? 0 : child.children.Count);
            }
            return h.ToHashCode();
        }
    }
}
