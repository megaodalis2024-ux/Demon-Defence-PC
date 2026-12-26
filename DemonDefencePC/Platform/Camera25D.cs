// Camara 2.5D opcional: inclina el tablero de batalla (~14 grados en perspectiva) usando las
// matrices View/Projection de BasicEffect, deja el HUD plano y convierte los clics con
// Viewport.Unproject contra el plano Z=0 para que sigan siendo exactos.
using System;
using cocos2d;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class Camera25D
    {
        /// <summary>Inclinacion del tablero, en grados.</summary>
        public const float TiltDegrees = 14f;

        /// <summary>Campo de vision vertical de la camara inclinada. Mas estrecho que el de cocos (60)
        /// para que la perspectiva sea sutil y se recorte poco tablero.</summary>
        public const float FieldOfViewDegrees = 34f;

        private const float W = DisplayManager.LogicalWidth;
        private const float H = DisplayManager.LogicalHeight;

        // --- Ganchos que rellena el codigo del juego (Battle25D) ---

        /// <summary>Nodo raiz del tablero que se inclina (la BattleScene en curso) o null.</summary>
        public static Func<CCNode> BoardRoot = () => null;

        /// <summary>Hijos directos del tablero con zOrder igual o mayor que esto son HUD y se dibujan planos.</summary>
        public static int HudMinZOrder = int.MaxValue;

        // --- Estado durante el dibujo ---

        /// <summary>True mientras se dibuja contenido del tablero con la camara inclinada.</summary>
        public static bool CurrentlyTilted { get; private set; }

        /// <summary>True durante el pase de sombras (los sprites se dibujan como siluetas oscuras).</summary>
        public static bool ShadowPass { get; private set; }

        /// <summary>Opacidad de cada capa de sombra.</summary>
        public static float ShadowOpacity = 0.30f;

        private static bool s_matricesReady;
        private static Matrix s_tiltView;
        private static Matrix s_tiltProjection;
        private static Matrix s_flatView;
        private static Matrix s_flatProjection;

        public static bool Enabled => DisplayManager.Settings.CameraMode == CameraMode.Tilted25D;

        private static bool TiltActive(out CCNode root)
        {
            root = null;
            if (!Enabled) return false;
            root = BoardRoot();
            return root != null && root.isRunning;
        }

        /// <summary>Hijos directos del tablero con zOrder igual o mayor que esto quedan fuera de los efectos del
        /// "mundo" (profundidad de campo): el selector de torres y el HUD se ven siempre nitidos.</summary>
        public static int WorldFxMaxZOrder = int.MaxValue;

        /// <summary>True mientras se dibuja el contenido del tablero (torres, enemigos, proyectiles...), con camara
        /// inclinada o plana. Lo usa el desenfoque de movimiento por objeto.</summary>
        public static bool InBoard { get; private set; }

        /// <summary>Se llama una vez por frame cuando termina el mundo y antes del selector/HUD (DoF).</summary>
        public static Action WorldFinished = () => { };

        private static bool s_worldFinished;

        /// <summary>Estado guardado al entrar en un nodo, para restaurarlo al salir.</summary>
        public struct NodeState
        {
            public bool Changed;
            public bool CameraChanged;
            public bool PrevTilted;
            public bool PrevInBoard;
            public bool IsRoot;
            public Matrix PrevProjection;
            public bool AmbientTint;
            public Vector3 PrevDiffuse;
        }

        /// <summary>zOrder de la capa de luz del tablero (lo que va por debajo recibe el pase de ambiente).</summary>
        public static int LightLayerZOrder = int.MinValue;

        /// <summary>Lo llama CCNode.visit al entrar en cada nodo (despues de guardar la View).</summary>
        public static NodeState EnterNode(CCNode node)
        {
            var state = new NodeState();
            if (s_drawingBackdrop) return state;
            CCNode root = BoardRoot();
            if (root == null || !root.isRunning) return state;

            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            if (StaticMapBake.AmbientFolded && node.parent == root && node.zOrder < LightLayerZOrder && !node.pcBaked)
            {
                // Props, camino y demas capas bajo la luz: el factor de ambiente que ya lleva el fondo horneado.
                state.Changed = true;
                state.AmbientTint = true;
                state.PrevDiffuse = fx.DiffuseColor;
                state.PrevTilted = CurrentlyTilted;
                state.PrevInBoard = InBoard;
                fx.DiffuseColor = DynamicLighting.GroundAmbient;
                return state;
            }
            if (node == root)
            {
                state.Changed = true;
                state.IsRoot = true;
                state.PrevInBoard = InBoard;
                state.PrevTilted = CurrentlyTilted;
                if (Enabled)
                {
                    EnsureMatrices();
                    // Escenario estatico horneado (telon + suelo + fondo + vineta) en una sola copia; si no se puede,
                    // se dibuja como siempre.
                    if (!StaticMapBake.TryDraw(root, s_tiltView, s_tiltProjection * DisplayManager.OverscanProjection)) DrawBackdrop();
                    state.CameraChanged = true;
                    state.PrevProjection = fx.Projection;
                    fx.View = s_tiltView;
                    fx.Projection = s_tiltProjection * DisplayManager.OverscanProjection;
                    CurrentlyTilted = true;
                }
                InBoard = true;
            }
            else if (InBoard && node.parent == root && node.zOrder >= WorldFxMaxZOrder)
            {
                state.Changed = true;
                state.PrevInBoard = true;
                state.PrevTilted = CurrentlyTilted;
                FinishWorld();
                InBoard = false;
                if (CurrentlyTilted && node.zOrder >= HudMinZOrder)
                {
                    // HUD (barra superior, menus, dialogos): vuelve a la camara plana original.
                    state.CameraChanged = true;
                    state.PrevProjection = fx.Projection;
                    fx.View = s_flatView;
                    fx.Projection = s_flatProjection;
                    CurrentlyTilted = false;
                }
            }
            else if (!InBoard && CurrentlyTilted && node.parent == root && node.zOrder >= HudMinZOrder)
            {
                state.Changed = true;
                state.PrevTilted = true;
                state.CameraChanged = true;
                state.PrevProjection = fx.Projection;
                fx.View = s_flatView;
                fx.Projection = s_flatProjection;
                CurrentlyTilted = false;
            }
            return state;
        }

        /// <summary>Lo llama CCNode.visit al salir del nodo (la View ya la restaura visit).</summary>
        public static void ExitNode(NodeState state)
        {
            if (!state.Changed) return;
            if (state.AmbientTint) CCApplication.sharedApplication().basicEffect.DiffuseColor = state.PrevDiffuse;
            if (state.IsRoot) FinishWorld(); // por si no hubo selector ni HUD
            if (state.CameraChanged) CCApplication.sharedApplication().basicEffect.Projection = state.PrevProjection;
            CurrentlyTilted = state.PrevTilted;
            InBoard = state.PrevInBoard;
        }

        private static void FinishWorld()
        {
            if (s_worldFinished) return;
            s_worldFinished = true;
            WorldFinished();
        }

        /// <summary>Se llama al principio de cada frame para tomar las matrices planas de cocos2d.</summary>
        public static void BeginFrame()
        {
            CCApplication app = CCApplication.sharedApplication();
            s_flatView = app.viewMatrix;
            s_flatProjection = app.projectionMatrix * DisplayManager.OverscanProjection;
            CurrentlyTilted = false;
            ShadowPass = false;
            InBoard = false;
            s_worldFinished = false;
            StaticMapBake.EndFrame();
        }

        internal static void DrawBackdropForBake() => DrawBackdrop();

        private static bool s_bakePrevTilted, s_bakePrevInBoard;

        /// <summary>Mientras se hornea el escenario, el estado es el mismo que al dibujar el tablero.</summary>
        internal static void BeginBake()
        {
            s_bakePrevTilted = CurrentlyTilted; s_bakePrevInBoard = InBoard;
            CurrentlyTilted = true; InBoard = true;
        }

        internal static void EndBake()
        {
            CurrentlyTilted = s_bakePrevTilted; InBoard = s_bakePrevInBoard;
        }

        /// <summary>True si ahora mismo hay que aplicar la profundidad de campo (camara 2.5D en batalla).</summary>
        public static bool TiltedThisFrame => Enabled && BoardRoot() is CCNode r && r.isRunning;

        private static void EnsureMatrices()
        {
            if (s_matricesReady) return;
            float fov = MathHelper.ToRadians(FieldOfViewDegrees);
            float dist = (H / 2f) / (float)Math.Tan(fov / 2f);
            Matrix cam = Matrix.CreateLookAt(new Vector3(W / 2f, H / 2f, dist), new Vector3(W / 2f, H / 2f, 0f), Vector3.Up);
            s_tiltProjection = Matrix.CreatePerspectiveFieldOfView(fov, W / H, 1f, dist * 4f);

            // Inclinacion alrededor del eje X que pasa por el centro: la parte de arriba se aleja.
            Vector3 pivot = new Vector3(W / 2f, H / 2f, 0f);
            Matrix Adjust(float s, float ty) =>
                Matrix.CreateTranslation(-pivot) *
                Matrix.CreateRotationX(MathHelper.ToRadians(-TiltDegrees)) *
                Matrix.CreateScale(s) *
                Matrix.CreateTranslation(pivot + new Vector3(0f, ty, 0f));

            // Encuadre: la escala MAS GRANDE (camara lo mas cerca posible) con la que las 4 esquinas del tablero
            // 800x480 quedan dentro de la pantalla. El borde inferior (el mas ancho por la perspectiva) se ajusta
            // al ancho con un pequeno margen y queda clavado abajo; el borde superior (el lejano) tiene que caer
            // por debajo de la barra superior del HUD. Los huecos laterales que deja el trapecio los rellena
            // el telon de fondo (DrawBackdrop).
            float bottomEdge = -1f + EdgeMarginNdc;
            float topLimit = 1f - 2f * HudTopMargin / H;
            float bestS = 0.5f, bestTy = 0f;
            for (float s = 1.6f; s >= 0.5f; s -= 0.001f)
            {
                float lo = -400f, hi = 400f;
                for (int i = 0; i < 40; i++)
                {
                    float mid = (lo + hi) / 2f;
                    float bottomY = Ndc(new Vector3(W / 2f, 0f, 0f), Adjust(s, mid) * cam * s_tiltProjection).Y;
                    if (bottomY > bottomEdge) hi = mid; else lo = mid;
                }
                float ty = (lo + hi) / 2f;
                Matrix m = Adjust(s, ty) * cam * s_tiltProjection;
                Vector3 bl = Ndc(new Vector3(0f, 0f, 0f), m), br = Ndc(new Vector3(W, 0f, 0f), m);
                Vector3 tl = Ndc(new Vector3(0f, H, 0f), m), tr = Ndc(new Vector3(W, H, 0f), m);
                bool fits = bl.X >= -1f + EdgeMarginNdc && br.X <= 1f - EdgeMarginNdc
                    && tl.X >= -1f && tr.X <= 1f && tl.Y <= topLimit && tr.Y <= topLimit;
                if (fits)
                {
                    bestS = s;
                    bestTy = ty;
                    break;
                }
            }
            s_tiltView = Adjust(bestS, bestTy) * cam;
            BoardScale = bestS;
            s_matricesReady = true;
        }

        /// <summary>Margen de seguridad en los lados y abajo (en NDC: 0,006 = 2,4 px logicos de cada lado).</summary>
        private const float EdgeMarginNdc = 0.006f;

        /// <summary>Alto (px logicos) de la barra superior del HUD: el borde lejano del tablero cae justo debajo.</summary>
        public const float HudTopMargin = 40f;

        /// <summary>Escala final del tablero inclinado (menos de 1 = camara mas atras que la vista plana).</summary>
        public static float BoardScale { get; private set; } = 1f;

        /// <summary>Telon detras del tablero inclinado (el fondo del nivel, plano y oscurecido) para que los
        /// huecos que deja la perspectiva no queden negros.</summary>
        public static Func<CCNode> Backdrop = () => null;

        private static void DrawBackdrop()
        {
            CCNode bg = Backdrop();
            if (bg == null || !bg.visible) return;
            BasicEffect fx = CCApplication.sharedApplication().basicEffect;
            Vector3 diffuse = fx.DiffuseColor;
            fx.DiffuseColor = new Vector3(0.42f, 0.44f, 0.52f);
            s_drawingBackdrop = true;
            bg.visit();
            s_drawingBackdrop = false;
            fx.DiffuseColor = diffuse;
        }

        private static bool s_drawingBackdrop;

        private static Vector3 Ndc(Vector3 p, Matrix m)
        {
            Vector4 v = Vector4.Transform(new Vector4(p, 1f), m);
            return new Vector3(v.X / v.W, v.Y / v.W, v.Z / v.W);
        }

        // ---------- Clics ----------

        /// <summary>
        /// Convierte un punto de pantalla logico (800x480, origen arriba a la izquierda) en el punto del
        /// tablero que hay debajo, intersectando el rayo del raton con el plano Z=0 (Viewport.Unproject).
        /// </summary>
        public static Vector2 ScreenToBoard(Vector2 screenUi)
        {
            EnsureMatrices();
            var vp = new Viewport(0, 0, (int)W, (int)H) { MinDepth = 0f, MaxDepth = 1f };
            Vector3 near = vp.Unproject(new Vector3(screenUi.X, screenUi.Y, 0f), s_tiltProjection, s_tiltView, Matrix.Identity);
            Vector3 far = vp.Unproject(new Vector3(screenUi.X, screenUi.Y, 1f), s_tiltProjection, s_tiltView, Matrix.Identity);
            Vector3 dir = far - near;
            float t = Math.Abs(dir.Z) < 1e-6f ? 0f : -near.Z / dir.Z;
            Vector3 hit = near + dir * t; // coordenadas GL del tablero (y hacia arriba)
            return new Vector2(hit.X, H - hit.Y);
        }

        /// <summary>Proyecta un punto GL del tablero a pantalla logica (origen arriba a la izquierda).</summary>
        public static Vector2 BoardToScreen(Vector2 boardGl)
        {
            EnsureMatrices();
            var vp = new Viewport(0, 0, (int)W, (int)H) { MinDepth = 0f, MaxDepth = 1f };
            Vector3 p = vp.Project(new Vector3(boardGl, 0f), s_tiltProjection, s_tiltView, Matrix.Identity);
            return new Vector2(p.X, p.Y);
        }

        /// <summary>
        /// Lo usa CCTouch: segun que nodo atiende el toque, devuelve el punto plano (HUD, otras escenas)
        /// o el punto del tablero inclinado.
        /// </summary>
        public static CCPoint MapTouch(CCPoint screenUi, object handler)
        {
            if (!TiltActive(out CCNode root) || !(handler is CCNode node)) return screenUi;
            if (!IsBoardNode(node, root)) return screenUi;
            Vector2 b = ScreenToBoard(new Vector2(screenUi.x, screenUi.y));
            return new CCPoint(b.X, b.Y);
        }

        private static bool IsBoardNode(CCNode node, CCNode root)
        {
            if (node == root) return true;
            CCNode n = node;
            while (n != null && n.parent != root) n = n.parent;
            return n != null && n.zOrder < HudMinZOrder;
        }

        // ---------- Sombras ----------

        public static void BeginShadowPass()
        {
            ShadowPass = true;
            CCApplication.sharedApplication().basicEffect.DiffuseColor = Vector3.Zero;
        }

        public static void EndShadowPass()
        {
            ShadowPass = false;
            CCApplication.sharedApplication().basicEffect.DiffuseColor = Vector3.One;
        }
    }
}
