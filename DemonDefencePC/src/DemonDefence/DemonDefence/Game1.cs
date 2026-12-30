using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Phone.Info;
using Microsoft.Phone.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using OpenXLive;
using OpenXLive.Features;
using OpenXLive.Form;
using OpenXLive.Payment;
using cocos2d;

namespace DemonDefence;

public class Game1 : Game
{
	private GraphicsDeviceManager graphics;

	private SpriteBatch spriteBatch;

	private CCApplication application;

	private bool payBeing;

	internal Texture2D PromotionBack;

	internal Texture2D BtnDownload;

	internal Texture2D BtnDownloaded;

	internal Texture2D ItemBack;

	internal Texture2D PromotionTitle;

	private Rectangle promotionButtonRectangle;

	public static bool promoFlag;

	public static bool exchangeBox;

	private bool backWasDown;

	public Game1()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		graphics = new GraphicsDeviceManager((Game)(object)this);
		base.Content.RootDirectory = "Content";
		base.InactiveSleepTime = TimeSpan.FromSeconds(1.0);
		CCApplication item = new AppDelegate((Game)(object)this, graphics);
		((Collection<IGameComponent>)(object)base.Components).Add((IGameComponent)(object)item);
		// PC: OpenXLive (servicio online de pagos/promociones) ya no existe; se omite.
		// Resolucion, modo de pantalla, FPS y VSync salen de settings.json (DemonDefencePC.DisplayManager).
		// El original iba a 30 FPS fijos en un movil 800x480; cocos2d sigue trabajando en 800x480 logicos.
		DemonDefencePC.DisplayManager.Configure(this, graphics);
		IsMouseVisible = true;
		// El raton funciona como el dedo: lo gestiona CCApplication.ProcessMouseAsTouch.
		Window.Title = "Demon Defence";
		DemonDefencePC.OptionsMenu.ContextProvider = GetOptionsContext;
		DemonDefencePC.OptionsMenu.PlayClick = () => M3AudioManager.shareInstance().playSound(2);
		// 2.5D: solo se inclina el tablero de batalla; HUD, menus y dialogos (zOrder alto) quedan planos.
		DemonDefencePC.Camera25D.BoardRoot = () => BattleScene.current;
		DemonDefencePC.Camera25D.HudMinZOrder = BattleScene.zorderMax - 2;
		// Lo que esta por encima del selector de torres (selector y HUD) no recibe profundidad de campo.
		DemonDefencePC.Camera25D.WorldFxMaxZOrder = BattleScene.zorderTowerSelecter;
		DemonDefencePC.Camera25D.LightLayerZOrder = BattleScene.zOrderPath + 1;
		DemonDefencePC.Camera25D.Backdrop = () => BattleScene.current?.pcBackdrop;
		// Profundidad de campo: se aplica al RenderTarget del mundo antes del selector, el HUD y los menus.
		// El resplandor (bloom) tambien va aqui: asi nunca se suma encima del HUD, los botones ni los textos.
		DemonDefencePC.Camera25D.WorldFinished = () =>
		{
			DemonDefencePC.LoadGovernor.Split();
			DemonDefencePC.DepthOfField.Apply();
			DemonDefencePC.PostProcess.ApplyWorldBloom();
		};
		DemonDefencePC.PcInput.TogglePause = PcTogglePause;
		DemonDefencePC.PcInput.SetSpeed = PcSetSpeed;
		DemonDefencePC.PcInput.RightClick = PcRightClick;
		DemonDefencePC.PcInput.Wheel = PcWheel;
	}

	protected override void Initialize()
	{
		base.Initialize();
		// Ya existe la ventana: aplicar modo sin bordes / centrado / etc.
		DemonDefencePC.DisplayManager.Apply(save: false);
	}

	/// <summary>Donde se muestra el boton de engranaje de Opciones Graficas: menu principal y barra superior de la partida.</summary>
	private static DemonDefencePC.OptionsContext GetOptionsContext()
	{
		if (SceneControl.inSceneId == SceneControl.ID_SCENE_MAIN && !exchangeBox)
		{
			return DemonDefencePC.OptionsContext.MainMenu;
		}
		if (SceneControl.inSceneId == SceneControl.ID_SCENE_GAME)
		{
			BattleScene battle = BattleScene.instance();
			// Jugando y con el menu de pausa abierto (no en la pantalla de victoria/derrota).
			if (!battle.isEnd)
			{
				return DemonDefencePC.OptionsContext.BattleHud;
			}
		}
		return DemonDefencePC.OptionsContext.None;
	}

	public void gameSession_CreateSessionCompleted(object sender, AsyncEventArgs e)
	{
		try
		{
			if (e.Result.ReturnValue && !XLivePayment.IsInitialized)
			{
				if (Constants.isChinese)
				{
					XLivePayment.Initialize("100024", "wuL9is6k9h06/9A5wynIJujsKfbZtb+f", InitializedCompleted);
				}
				else
				{
					XLivePayment.Initialize("100025", "bRWa/irsh2vYXCQsAoKSlejsKfbZtb+f", InitializedCompleted);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void InitializedCompleted(object sender, AsyncEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (e.Result.ReturnValue)
			{
				UseAsset();
			}
			promotionButtonRectangle = new Rectangle(250, 100, 320, 46);
		}
		catch (Exception)
		{
		}
	}

	private void timer_Tick(object sender, EventArgs e)
	{
		_ = (long)DeviceExtendedProperties.GetValue("DeviceTotalMemory");
		_ = (long)DeviceExtendedProperties.GetValue("ApplicationCurrentMemoryUsage");
		_ = (long)DeviceExtendedProperties.GetValue("ApplicationPeakMemoryUsage");
	}

	private void UseAsset()
	{
		try
		{
			Asset item;
			foreach (Asset asset in XLivePayment.CurrentService.Customer.Assets)
			{
				item = asset;
				item.Use((object s, AsyncEventArgs e) =>
				{
					if (e.Result.ReturnValue)
					{
						string[] array = item.ProductInfo.Tag.Split('.');
						int num = Convert.ToInt32(array[1]);
						DataTools.saveDataByKeyValue(2, DataTools.loadDataByKey(2) + num * Convert.ToInt32(e.Result.Tag));
					}
				});
			}
		}
		catch (Exception)
		{
		}
	}

	protected override void OnActivated(object sender, EventArgs args)
	{
		try
		{
			if (XLivePayment.IsValid && !payBeing)
			{
				payBeing = true;
				XLivePayment.CurrentService.GetCustomerInfo((object s, AsyncEventArgs e) =>
				{
					payBeing = false;
					if (e.Result.ReturnValue)
					{
						UseAsset();
					}
				});
			}
		}
		catch (Exception)
		{
		}
		base.OnActivated(sender, args);
	}

	protected override void LoadContent()
	{
		PromotionBack = base.Content.Load<Texture2D>("PromotionImages/back");
		BtnDownload = base.Content.Load<Texture2D>("PromotionImages/btnDownload");
		BtnDownloaded = base.Content.Load<Texture2D>("PromotionImages/btnDownloaded");
		ItemBack = base.Content.Load<Texture2D>("PromotionImages/itemBack");
		PromotionTitle = base.Content.Load<Texture2D>("PromotionImages/title");
		DemonDefencePC.OptionsMenu.Init(this);
		DemonDefencePC.UpdateChecker.StartBackgroundCheck(); // una sola peticion a GitHub, en segundo plano
		System.Threading.Tasks.Task.Run(DemonDefencePC.AppUpdater.CleanUpInstalled); // restos de la actualizacion anterior
		DemonDefencePC.PcInput.Init(this);
		DemonDefencePC.PcToast.Init(this);
		DemonDefencePC.WorldAtmosphere.LoadContent(GraphicsDevice);
		DemonDefencePC.ContactAoAndReflections.LoadContent(GraphicsDevice);
		// "DemonDefence.exe --export-textures": vuelca las texturas originales a PNG para reescalarlas.
		if (Array.Exists(Environment.GetCommandLineArgs(), a => a.Equals("--export-textures", StringComparison.OrdinalIgnoreCase)))
		{
			DemonDefencePC.HdTextures.ExportOriginals(this);
			Exit();
		}
		// "--export-sprites" / "--pack-sprites": reescalado por sprites sueltos, sin sangrado entre vecinos.
		if (Array.Exists(Environment.GetCommandLineArgs(), a => a.Equals("--export-sprites", StringComparison.OrdinalIgnoreCase)))
		{
			DemonDefencePC.SpriteTools.ExportSprites(this);
			Exit();
		}
		if (Array.Exists(Environment.GetCommandLineArgs(), a => a.Equals("--pack-sprites", StringComparison.OrdinalIgnoreCase)))
		{
			DemonDefencePC.SpriteTools.PackSprites(this);
			Exit();
		}
		// Paquete HD 4x con IA: "--hd-prepare", (realesrgan), "--hd-assemble", "--hd-verify".
		if (Array.Exists(Environment.GetCommandLineArgs(), a => a.Equals("--hd-prepare", StringComparison.OrdinalIgnoreCase)))
		{
			DemonDefencePC.SpriteTools.HdPrepare(this);
			Exit();
		}
		if (Array.Exists(Environment.GetCommandLineArgs(), a => a.Equals("--hd-assemble", StringComparison.OrdinalIgnoreCase)))
		{
			DemonDefencePC.SpriteTools.HdAssemble(this);
			Exit();
		}
		if (Array.Exists(Environment.GetCommandLineArgs(), a => a.Equals("--hd-verify", StringComparison.OrdinalIgnoreCase)))
		{
			DemonDefencePC.SpriteTools.HdVerify(this);
			Exit();
		}
		base.LoadContent();
	}

	/// <summary>PC: libera las texturas y RenderTargets propios al cerrar.</summary>
	protected override void UnloadContent()
	{
		DemonDefencePC.GpuResources.ReleaseAll();
		base.UnloadContent();
	}

	protected override void Draw(GameTime gameTime)
	{
		// Precarga asincrona en menus: sube 1 textura decodificada por frame manteniendo 60 FPS.
		DemonDefencePC.LoadGovernor.BeginFrame(); // no deja acumular fotogramas en la grafica
		DemonDefencePC.GpuResources.BeforeFrame(); // antes de nada: por si Android perdio el contexto grafico
		DemonDefencePC.BattlePreloader.PumpOneUpload(GraphicsDevice);
		// PC: telemetria F3 (CPU de Draw, draw calls y cambios de RenderTarget antes de Present).
		DemonDefencePC.Perf.BeginDraw();
		base.Draw(gameTime);
		DemonDefencePC.LoadGovernor.EndFrame();
		DemonDefencePC.Perf.EndDraw(GraphicsDevice);
	}

	protected override void Update(GameTime gameTime)
	{
		DemonDefencePC.Perf.BeginUpdate();
		DemonDefencePC.CrashLog.Tick();
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		// PC: la tecla Esc hace de boton "Atras" del telefono.
		// Menu de opciones graficas (F2): si esta abierto se queda con Esc.
		DemonDefencePC.TouchFrame.NewFrame(); // los toques se leen una sola vez por frame (ver TouchFrame)
		bool optionsUsedEsc = DemonDefencePC.OptionsMenu.Update();
		GamePadState state = GamePad.GetState((PlayerIndex)0);
		KeyboardState kb = Keyboard.GetState();
		bool backNow = !optionsUsedEsc && !DemonDefencePC.OptionsMenu.IsOpen
			&& (state.Buttons.Back == ButtonState.Pressed || kb.IsKeyDown(Keys.Escape));
		bool backPressed = backNow && !backWasDown;
		backWasDown = backNow;
		// PC: Espacio, 1/2, F11/Alt+Enter, clic derecho y rueda.
		DemonDefencePC.PcInput.Update();
		if (backPressed)
		{
			DoBack();
		}
		base.Update(gameTime);
		DemonDefencePC.Perf.EndUpdate();
	}

	/// <summary>Boton "Atras" del telefono (Esc en PC): vuelve a la pantalla anterior.</summary>
	private void DoBack()
	{
		{
			if (SceneControl.inSceneId == SceneControl.ID_SCENE_MAIN)
			{
				if (exchangeBox)
				{
					exchangeBox = false;
					SceneControl.goToMain();
				}
				else
				{
					List<string> list = new List<string>();
					list.Add("OK");
					list.Add("Cancel");
					Guide.BeginShowMessageBox("Want to quit?", "Click OK to quit", (IEnumerable<string>)list, 0, (MessageBoxIcon)0, (AsyncCallback)BackKeyExitGame, (object)null);
				}
			}
			else if (SceneControl.inSceneId == SceneControl.ID_SCENE_THEME)
			{
				SceneControl.goToMain();
			}
			else if (SceneControl.inSceneId == SceneControl.ID_SCENE_LEVEL)
			{
				SceneControl.goToThemeChoose();
			}
			else if (SceneControl.inSceneId == SceneControl.ID_SCENE_STORE)
			{
				SceneControl.goToLevelChoose();
			}
			else if (SceneControl.inSceneId == SceneControl.ID_SCENE_TOWERCHOOSE)
			{
				SceneControl.goToStore();
			}
			else if (SceneControl.inSceneId == SceneControl.ID_SCENE_DIFCHOOSE)
			{
				SceneControl.goToTowerChoose();
			}
			else if (SceneControl.inSceneId == SceneControl.ID_SCENE_HELP)
			{
				SceneControl.goToMain();
			}
			else if (SceneControl.inSceneId == SceneControl.ID_SCENE_GAME)
			{
				if (BattleScene.instance().isMenu)
				{
					if (BattleScene.instance().isEnd)
					{
						BattleScene.instance().pauseGameBackLevelCallBack(null);
					}
					else
					{
						BattleScene.instance().pauseGameContinueCallBack(null);
					}
				}
				else if (BattleScene.instance().isEnd)
				{
					BattleScene.instance().pauseGameBackLevelCallBack(null);
				}
				else
				{
					BattleScene.instance().menuShowClickCallBack(null);
				}
			}
			else
			{
				SceneControl.goToMain();
			}
		}
	}

	// ---------- PC: atajos de teclado y raton ----------

	private static void PcTogglePause()
	{
		if (SceneControl.inSceneId == SceneControl.ID_SCENE_GAME)
		{
			BattleScene.current?.pcTogglePause();
		}
	}

	private static void PcSetSpeed(int speed)
	{
		if (SceneControl.inSceneId == SceneControl.ID_SCENE_GAME)
		{
			BattleScene.current?.pcSetSpeed(speed);
		}
	}

	/// <summary>Clic derecho: cancela la seleccion de torre; si no hay, hace de "Atras".</summary>
	private void PcRightClick()
	{
		if (SceneControl.inSceneId == SceneControl.ID_SCENE_GAME)
		{
			BattleScene battle = BattleScene.current;
			if (battle == null || battle.pcCancelSelection())
			{
				return;
			}
			// En plena partida no abre el menu de pausa: solo cierra el menu o la pantalla final si estan abiertos.
			if (battle.isMenu || battle.isEnd)
			{
				DoBack();
			}
			return;
		}
		if (SceneControl.inSceneId == SceneControl.ID_SCENE_MAIN && !exchangeBox)
		{
			return; // en el menu principal no ofrece salir del juego con el clic derecho
		}
		DoBack();
	}

	private static void PcWheel(int notches)
	{
		CCScene scene = CCDirector.sharedDirector().runningScene;
		if (scene?.children == null)
		{
			return;
		}
		foreach (CCNode child in scene.children)
		{
			if (child is Store store)
			{
				store.pcScroll(notches);
				return;
			}
			if (child is TowerChoose towerChoose)
			{
				towerChoose.pcScroll(notches);
				return;
			}
		}
	}

	public void BackKeyExitGame(IAsyncResult ar)
	{
		int? num = Guide.EndShowMessageBox(ar);
		if (num.HasValue && num == 0)
		{
			base.Exit();
		}
	}

	public static void showRatingMessage()
	{
		if (Constants.isChinese)
		{
			List<string> list = new List<string>();
			list.Add("我去打分");
			list.Add("残忍的拒绝");
		}
		else
		{
			List<string> list2 = new List<string>();
			list2.Add("OK");
			list2.Add("Cancel");
		}
	}

	public static void gotoReview(IAsyncResult ar)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		int? num = Guide.EndShowMessageBox(ar);
		if (num.HasValue && num == 0)
		{
			Constants.ratingGame();
			MarketplaceReviewTask val = new MarketplaceReviewTask();
			val.Show();
		}
	}
}
