using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace cocos2d;

public abstract class CCApplication : DrawableGameComponent
{
	private Game game;

	internal GraphicsDeviceManager graphics;

	protected Rectangle m_rcViewPort;

	protected IEGLTouchDelegate m_pDelegate;

	protected bool m_bCaptured;

	protected float m_fScreenScaleFactor;

	private readonly LinkedList<CCTouch> m_pTouches;

	private readonly Dictionary<int, LinkedListNode<CCTouch>> m_pTouchMap;

	protected static CCApplication sm_pSharedApplication;

	internal Matrix worldMatrix;

	internal Matrix viewMatrix;

	internal Matrix projectionMatrix;

	private bool m_bOrientationReverted;

	private Point m_tSizeInPoints;

	private CCSize _size = new CCSize(800f, 480f);

	public IEGLTouchDelegate TouchDelegate
	{
		set
		{
			m_pDelegate = value;
		}
	}

	public double animationInterval
	{
		set
		{
			// PC/Android: el ritmo del bucle lo controla DisplayManager (limite de FPS de las opciones).
			// cocos2d bajaba el juego a 4 FPS al pausar (CCDirector.pause pone 0,25 s): el boton Pausar/Seguir
			// respondia tarde o perdia toques, el desenfoque de movimiento leia saltos de 0,25 s y al seguir se
			// forzaba 60 FPS pisando el limite elegido. La pausa ya congela la logica sin tocar el ritmo.
		}
	}

	public ContentManager content { get; private set; }

	internal SpriteBatch spriteBatch { get; private set; }

	internal BasicEffect basicEffect { get; private set; }

	public bool canSetContentScaleFactor => true;

	public CCApplication(Game game, GraphicsDeviceManager graphics)
		: base(game)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		this.game = game;
		this.graphics = graphics;
		content = game.Content;
		game.Window.OrientationChanged += Window_OrientationChanged;
		TouchPanel.EnabledGestures = (GestureType)1;
		m_pTouches = new LinkedList<CCTouch>();
		m_pTouchMap = new Dictionary<int, LinkedListNode<CCTouch>>();
		m_fScreenScaleFactor = 1f;
		m_rcViewPort = new Rectangle(0, 0, 800, 480);
		_size = new CCSize(800f, 480f);
	}

	private void graphics_DeviceCreated(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Viewport viewport = graphics.GraphicsDevice.Viewport;
		int width = viewport.Width;
		Viewport viewport2 = graphics.GraphicsDevice.Viewport;
		m_rcViewPort = new Rectangle(0, 0, width, viewport2.Height);
		Viewport viewport3 = graphics.GraphicsDevice.Viewport;
		float width2 = viewport3.Width;
		Viewport viewport4 = graphics.GraphicsDevice.Viewport;
		_size = new CCSize(width2, viewport4.Height);
	}

	public void ClearTouches()
	{
		m_pTouches.Clear();
		m_pTouchMap.Clear();
	}

	public override void Initialize()
	{
		sm_pSharedApplication = this;
		PVRFrameEnableControlWindow(bEnable: false);
		initInstance();
		base.Initialize();
	}

	public override void Update(GameTime gameTime)
	{
		// PC: con el menu de opciones abierto el juego queda congelado y no recibe clics.
		if (DemonDefencePC.OptionsMenu.IsOpen)
		{
			CancelActiveTouches();
			base.Update(gameTime);
			return;
		}
		ProcessTouch();
		if (!CCDirector.sharedDirector().isPaused)
		{
			// Todo el movimiento de cocos2d (acciones y temporizadores) usa este delta,
			// asi que el juego va a la misma velocidad a 60, 144 FPS o sin limite.
			// Se limita a 0,1 s para que un tiron (mover la ventana) no haga saltar a los enemigos.
			float dt = Math.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.1f);
			CCScheduler.sharedScheduler().tick(dt);
		}
		base.Update(gameTime);
	}

	public override void Draw(GameTime gameTime)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		// PC: cocos2d dibuja en un RenderTarget del tamano del area de juego en pantalla.
		// Sus matrices trabajan en 800x480 logicos, asi que el resultado sale a alta resolucion sin tocar la logica.
		// El mapa de luz de las particulas se pinta antes, en su propio RenderTarget.
		DemonDefencePC.ParticleLighting.BuildMap(base.GraphicsDevice);
		DemonDefencePC.DisplayManager.BeginScene(base.GraphicsDevice);
		basicEffect.View = viewMatrix;
		basicEffect.World = worldMatrix;
		// Overscan 2.5D: la proyeccion se encoge para que 0..800 x 0..480 caiga en el centro de la pantalla completa.
		basicEffect.Projection = projectionMatrix * DemonDefencePC.DisplayManager.OverscanProjection;
		DemonDefencePC.Camera25D.BeginFrame();
		DemonDefencePC.DynamicLighting.BeginFrame();
		DemonDefencePC.MotionBlur.BeginFrame();
		CCDirector.sharedDirector().mainLoop(gameTime);
		DemonDefencePC.DisplayManager.EndScene(base.GraphicsDevice, spriteBatch);
		DemonDefencePC.OptionsMenu.Draw(spriteBatch);
		DemonDefencePC.PcToast.Draw(spriteBatch);
		DemonDefencePC.DebugOverlay.Draw(spriteBatch);
		DemonDefencePC.FpsCounter.Draw(spriteBatch);
		base.Draw(gameTime);
	}

	protected override void LoadContent()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		spriteBatch = new SpriteBatch(base.GraphicsDevice);
		basicEffect = new BasicEffect(base.GraphicsDevice);
		base.GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
		base.LoadContent();
		applicationDidFinishLaunching();
	}

	private void ProcessTouch()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected I4, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		if (m_pDelegate == null)
		{
			return;
		}
		TouchCollection state = DemonDefencePC.TouchFrame.Get();
		List<CCTouch> list = new List<CCTouch>();
		List<CCTouch> list2 = new List<CCTouch>();
		List<CCTouch> list3 = new List<CCTouch>();
		TouchCollection.Enumerator enumerator = state.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				TouchLocation rawTouch = enumerator.Current;
				// PC: pantalla tactil real -> coordenadas logicas 800x480 (respeta bandas y escalado).
				DemonDefencePC.DisplayManager.WindowToLogical(rawTouch.Position, out Vector2 touchLogical);
				TouchLocation current = new TouchLocation(rawTouch.Id, rawTouch.State, touchLogical);
				TouchLocationState state2 = current.State;				switch (state2)
				{
				case TouchLocationState.Pressed:
					// Un toque sobre el boton "Opciones" superpuesto no debe llegar al juego (igual que el raton en PC):
					// si no, el menu de cocos que hay al lado (Pausar/Seguir) recibe el inicio y nunca el final.
					if (!DemonDefencePC.OptionsMenu.CapturesMouse && m_rcViewPort.Contains((int)current.Position.X, (int)current.Position.Y))
					{
						m_pTouches.AddLast(new CCTouch(current.Id, current.Position.X - (float)m_rcViewPort.Left / m_fScreenScaleFactor, current.Position.Y - (float)m_rcViewPort.Top / m_fScreenScaleFactor));
						m_pTouchMap[current.Id] = m_pTouches.Last;
						list.Add(m_pTouches.Last.Value);
					}
					break;
				case TouchLocationState.Moved:
					if (m_pTouchMap.ContainsKey(current.Id))
					{
						list2.Add(m_pTouchMap[current.Id].Value);
						m_pTouchMap[current.Id].Value.SetTouchInfo(current.Id, current.Position.X - (float)m_rcViewPort.Left / m_fScreenScaleFactor, current.Position.Y - (float)m_rcViewPort.Top / m_fScreenScaleFactor);
					}
					break;
				case TouchLocationState.Released:
					if (m_pTouchMap.ContainsKey(current.Id))
					{
						list3.Add(m_pTouchMap[current.Id].Value);
						m_pTouches.Remove(m_pTouchMap[current.Id]);
						m_pTouchMap.Remove(current.Id);
					}
					break;
				default:
					break;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		ProcessMouseAsTouch(list, list2, list3);
		if (list.Count > 0)
		{
			m_pDelegate.touchesBegan(list, null);
		}
		if (list2.Count > 0)
		{
			m_pDelegate.touchesMoved(list2, null);
		}
		if (list3.Count > 0)
		{
			m_pDelegate.touchesEnded(list3, null);
		}
	}

	// Al abrirse el menu de opciones el juego deja de recibir toques: los que estaban a medias se cancelan.
	// Si no, el CCMenu que recibio el inicio (p. ej. Pausar/Seguir) se queda "siguiendo" ese toque para siempre
	// e ignora todos los siguientes. Cancelar no activa el boton.
	private readonly List<CCTouch> m_cancelList = new List<CCTouch>();

	private void CancelActiveTouches()
	{
		if (m_pTouches.Count == 0)
		{
			return;
		}
		m_cancelList.Clear();
		m_cancelList.AddRange(m_pTouches);
		m_pTouches.Clear();
		m_pTouchMap.Clear();
		m_bMouseDown = false;
		m_pDelegate?.touchesCancelled(m_cancelList, null);
	}

	// PC: el boton izquierdo del raton se comporta como un dedo (id fijo).
	private const int MouseTouchId = 1000;
	private bool m_bMouseDown;
	private Vector2 m_vLastMouse;

	private void ProcessMouseAsTouch(List<CCTouch> began, List<CCTouch> moved, List<CCTouch> ended)
	{
		if (!game.IsActive)
		{
			return;
		}
		Microsoft.Xna.Framework.Input.MouseState ms = Microsoft.Xna.Framework.Input.Mouse.GetState();
		// Pixeles de ventana -> coordenadas logicas 800x480, en cualquier resolucion, modo de pantalla o bandas.
		bool inside = DemonDefencePC.DisplayManager.WindowToLogical(new Vector2(ms.X, ms.Y), out Vector2 pos);
		bool down = ms.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed;
		if (down && !m_bMouseDown)
		{
			// Un clic sobre el boton "Opciones" superpuesto no debe llegar al juego.
			if (inside && !DemonDefencePC.OptionsMenu.CapturesMouse && m_rcViewPort.Contains((int)pos.X, (int)pos.Y))
			{
				m_pTouches.AddLast(new CCTouch(MouseTouchId, pos.X - (float)m_rcViewPort.Left / m_fScreenScaleFactor, pos.Y - (float)m_rcViewPort.Top / m_fScreenScaleFactor));
				m_pTouchMap[MouseTouchId] = m_pTouches.Last;
				began.Add(m_pTouches.Last.Value);
				m_bMouseDown = true;
			}
		}
		else if (down && m_bMouseDown)
		{
			if (pos != m_vLastMouse && m_pTouchMap.ContainsKey(MouseTouchId))
			{
				moved.Add(m_pTouchMap[MouseTouchId].Value);
				m_pTouchMap[MouseTouchId].Value.SetTouchInfo(MouseTouchId, pos.X - (float)m_rcViewPort.Left / m_fScreenScaleFactor, pos.Y - (float)m_rcViewPort.Top / m_fScreenScaleFactor);
			}
		}
		else if (!down && m_bMouseDown)
		{
			m_bMouseDown = false;
			if (m_pTouchMap.ContainsKey(MouseTouchId))
			{
				m_pTouchMap[MouseTouchId].Value.SetTouchInfo(MouseTouchId, pos.X - (float)m_rcViewPort.Left / m_fScreenScaleFactor, pos.Y - (float)m_rcViewPort.Top / m_fScreenScaleFactor);
				ended.Add(m_pTouchMap[MouseTouchId].Value);
				m_pTouches.Remove(m_pTouchMap[MouseTouchId]);
				m_pTouchMap.Remove(MouseTouchId);
			}
		}
		m_vLastMouse = pos;
	}

	private CCTouch getTouchBasedOnID(int nID)
	{
		if (m_pTouchMap.ContainsKey(nID))
		{
			LinkedListNode<CCTouch> linkedListNode = m_pTouchMap[nID];
			if (linkedListNode.Value.view() == nID)
			{
				return linkedListNode.Value;
			}
		}
		return null;
	}

	private static void PVRFrameEnableControlWindow(bool bEnable)
	{
	}

	public static CCApplication sharedApplication()
	{
		return sm_pSharedApplication;
	}

	public virtual bool initInstance()
	{
		return true;
	}

	public virtual bool applicationDidFinishLaunching()
	{
		return false;
	}

	public virtual void applicationDidEnterBackground()
	{
	}

	public virtual void applicationWillEnterForeground()
	{
	}

	public Orientation setOrientation(Orientation orientation)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		int num = 480;
		int num2 = 800;
		switch (orientation)
		{
		// PC: el tamano logico de cocos se mantiene; la ventana real la controla DisplayManager.
		// (En el movil esto cambiaba el backbuffer a 800x480 en cada escena.)
		case Orientation.kOrientationLandscapeLeft:
			_size = new CCSize(num2, num);
			m_rcViewPort = new Rectangle(0, 0, num2, num);
			return Orientation.kOrientationLandscapeLeft;
		case Orientation.kOrientationLandscapeRight:
			_size = new CCSize(num2, num);
			m_rcViewPort = new Rectangle(0, 0, num2, num);
			return Orientation.kOrientationLandscapeRight;
		default:
			_size = new CCSize(num, num2);
			m_rcViewPort = new Rectangle(0, 0, num, num2);
			return Orientation.kOrientationPortrait;
		}
	}

	private void Window_OrientationChanged(object sender, EventArgs e)
	{
	}

	public void statusBarFrame(out CCRect rect)
	{
		rect = new CCRect(0f, 0f, 0f, 0f);
	}

	public CCSize getSize()
	{
		return new CCSize(_size.width, _size.height);
	}

	public void setContentScaleFactor(float contentScaleFactor)
	{
		m_fScreenScaleFactor = contentScaleFactor;
		_ = m_bOrientationReverted;
		centerWindow();
	}

	private void resize(int width, int height)
	{
	}

	private void centerWindow()
	{
	}
}
