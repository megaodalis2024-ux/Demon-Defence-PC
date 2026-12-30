using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BattleScene : CCLayer
{
	private const float countDonwTime = 1f;

	private const int LEVLE_START_CASH = 300;

	public static int zOrderBack = 0;

	public static int zOrderPath = 1;

	public static int zOrderObject = 5000;

	public static int zOrderTowerAdjust = 9000;

	public static int zOrderEnemyAdjust = 10000;

	public static int zorderTowerSelecter = 20000;

	public static int zorderMax = 50000;

	public static int fishTag = 1001;

	public static int fishLifeTag = 1002;

	public static int TAG_PAUSE_MENU = 1003;

	public static int TAG_PAUSE_ITEM_IN_MENU = 1004;

	public static int TAG_MENU_SHOW = 1005;

	public static int TAG_MENU_BACK = 1006;

	public static int TAG_MENU_TITLE = 1007;

	public static int TAG_MENU_INGAME_MENU = 1008;

	public static int TAG_MENU_SHOW_MASK = 1009;

	public static int TAG_DIAMOND_TOTAL = 1010;

	public static int TAG_DIAMOND_COUNT = 1012;

	public static int TAG_MONSTER_HINT = 1013;

	public static int TAG_MONSTER_HINT_BG = 1014;

	public static int TAG_HINT_BUTTON = 1015;

	public static int fishPos = 0;

	public static int fishBeAttack = 0;

	public static int currentThemeID = 0;

	public static int currentLevelID = 0;

	public static int currentLevelDiffcult = 0;

	public static bool isCouldTouch = false;

	public static int CELL_WIDTH = 0;

	public static int CELL_HEIGHT = 0;

	public static int CELL_ROW = 8;

	public static int CELL_COL = 12;

	public CCSize screenSize;

	public static int currentCash = 300;

	public List<MapCell> tileStus;

	public List<Enemy> enemyArray;

	public List<List<CCPoint>> currentLevelPathArray;

	public List<BaseSite> currentLevelBaseSite;

	public List<GameMapObject> currentLevelObject;

	public List<int> directionArray;

	public int currentWaveID;

	public int totalWaveCount;

	public int topBarShowCurrentWaveID;

	public int currentWaveEnemyID;

	public int currentWaveEnemyCount;

	public int childWave;

	public int childWaveAlready;

	public int selectedCellnullIndex;

	public int currentWaveCreateAlready;

	public bool showNextWaveInfo;

	public int childHealth;

	public int childMoveSpeed;

	public float childBetweenTime;

	public float childNextWaveTime;

	public int currentWavePathId;

	public int enemyDeadCash;

	public int WavePathMax;

	public int WavePathPre;

	public int isPathIdRandom;

	public int fishHasBeenEat;

	public ToBeatObject shootTarget;

	private TopBar topbar;

	public TowerSelecter towerSelecter;

	/// <summary>PC: casilla para la que se abrio el menu de torres.</summary>
	private MapCell pcSelectedCell;

	private static BattleScene ins = null;

	/// <summary>PC: escena de batalla en curso sin crearla (para la camara 2.5D).</summary>
	public static BattleScene current => ins;

	/// <summary>PC: con sombras activas, enemigos y torres comparten banda de orden para ordenarse por Y.</summary>
	public static int enemyZOrder(Enemy enemy)
	{
		int band = DemonDefencePC.DisplayManager.Settings.Shadows ? zOrderTowerAdjust : zOrderEnemyAdjust;
		return (int)((float)band - enemy.position.y);
	}

	private int oneWaveTotalEnemy;

	private int alreadyCreateTimes;

	public bool isMenu;

	public bool isEnd;

	public static CCScene scene()
	{
		CCScene cCScene = CCScene.node();
		CCLayer child = instance();
		cCScene.addChild(child);
		return cCScene;
	}

	public static BattleScene instance()
	{
		if (ins == null)
		{
			ins = new BattleScene();
			ins.init();
		}
		return ins;
	}

	private HashSet<int> loadedTowerAtlases;

	public void initData()
	{
		isEnd = false;
		loadedTowerAtlases = new HashSet<int>();
		currentCash = 300;
		SceneControl.inSceneId = SceneControl.ID_SCENE_GAME;
		screenSize = CCDirector.sharedDirector().getWinSize();
		CELL_WIDTH = (int)(80f * (screenSize.width / 960f));
		CELL_HEIGHT = (int)(80f * (screenSize.height / 640f));
		selectedCellnullIndex = -1;
		totalWaveCount = -1;
		currentWaveID = -1;
		topBarShowCurrentWaveID = 0;
		currentWaveEnemyID = 0;
		currentWaveEnemyCount = 0;
		currentWaveCreateAlready = 0;
		childWave = 0;
		childWaveAlready = 0;
		showNextWaveInfo = true;
		fishHasBeenEat = 0;
		fishPos = 0;
		fishBeAttack = 0;
		currentThemeID = 0;
		currentLevelID = 0;
		currentLevelDiffcult = 0;
		WavePathPre = -1;
		isCouldTouch = false;
		tileStus = new List<MapCell>();
		enemyArray = new List<Enemy>();
		currentLevelPathArray = new List<List<CCPoint>>();
		currentLevelBaseSite = new List<BaseSite>();
		currentLevelObject = new List<GameMapObject>();
		directionArray = new List<int>();
		towerSelecter = null;
		topbar = null;
		shootTarget = null;
		schedule(gameLogic, 0.05f);
	}

	private void EnsureTowerAtlasLoaded(int id)
	{
		if (id < 1 || id > Constants.totalTowerCount) return;
		if (loadedTowerAtlases == null) loadedTowerAtlases = new HashSet<int>();
		if (!loadedTowerAtlases.Add(id)) return;
		string name = Constants.getTowerNameById(id);
		if (!string.IsNullOrEmpty(name))
		{
			CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/" + name, "GameImages/images/" + name);
		}
	}

	private void initResurce()
	{
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_item", "GameImages/images/res_item");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_theme_" + currentThemeID + "_object", "GameImages/images/res_theme_" + currentThemeID + "_object");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_gameStart", "GameImages/images/res_gameStart");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/enemy", "GameImages/images/enemy");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_lb", "GameImages/images/res_lb");
		// Cargar solo los atlas de las torres seleccionadas para esta batalla (el resto se carga bajo demanda si el mapa las precoloca).
		if (TowerChoose.selectedTowerToBattle != null && TowerChoose.selectedTowerToBattle.Count > 0)
		{
			foreach (int id in TowerChoose.selectedTowerToBattle)
			{
				EnsureTowerAtlasLoaded(id);
			}
		}
		else
		{
			EnsureTowerAtlasLoaded(1);
		}
	}

	public override bool init()
	{
		initData();
		currentThemeID = DataTools.loadDataByKey(1);
		currentLevelID = DataTools.loadDataByKey(200 + currentThemeID);
		currentLevelDiffcult = DataTools.loadDataByKey(4);
		if (currentLevelDiffcult == 0)
		{
			currentCash = 800;
		}
		else if (currentLevelDiffcult == 1)
		{
			currentCash = 600;
		}
		ReadFile.clean();
		ReadFile.shareReadFile().getFileByName(currentThemeID, currentLevelDiffcult, currentLevelID);
		createMap();
		initResurce();
		// PC 2.5D: escenario tematico en los margenes (suelo extendido, props del tema, niebla y ambiente).
		DemonDefencePC.DynamicLighting.ConfigureTheme(currentThemeID);
		DemonDefencePC.ThemeSceneryBorder.Build(this, pcBackdrop, currentThemeID, currentLevelID);
		DemonDefencePC.AmbientVfxSystem.Configure(currentThemeID);
		DemonDefencePC.ContactAoAndReflections.ConfigureTheme(currentThemeID);
		loadMapData();
		loadEnemyData();
		// PC: orden del suelo (mismo zOrder: se dibujan en el orden en que se anaden).
		DemonDefencePC.WorldShadows.Reset();
		addChild(new BattleLightLayer(), zOrderPath + 1);        // tono del cielo y luz de las torres
		addChild(new BattleShadowLayer(), zOrderPath + 1);       // sombras de torres, enemigos y rompibles
		addChild(new BattleContactAoLayer(), zOrderPath + 1);    // sombra difusa y de contacto
		addChild(new VfxShadowLayer(), zOrderPath + 1);          // sombras de escombros y chispas
		addChild(new BattleDynamicLightLayer(), zOrderPath + 1); // rebote en el suelo de proyectiles y explosiones, y reflejos
		// Torres, enemigos, rompibles y proyectiles van aqui, ordenados por Y (zOrderTowerAdjust).
		addChild(new BattleCloudLayer(), zorderTowerSelecter - 101); // nubes: sombra sobre suelo y unidades
		addChild(new BattleUnitLightLayer(), zorderTowerSelecter - 3); // luz de proyectiles, rayos y explosiones, sobre las nubes
		addChild(new VfxLayer(), zorderTowerSelecter - 2);
		addChild(new BattleGlowLayer(), zorderTowerSelecter - 1);
		createTopBar();
		createPauseIcon();
		createFish();
		if (currentThemeID == 3 && currentThemeID == 4 && currentLevelID == 0 && DataTools.loadDataByKey(500 + currentThemeID) == 0)
		{
			creatHint();
		}
		else
		{
			showGameStartCountDown();
			showGameStartCountDown1();
			for (int i = 0; i < directionArray.Count; i++)
			{
				showGameStartCountDown2(i);
			}
			showGameStartCountDown3();
		}
		M3AudioManager.shareInstance().stopBackground();
		return true;
	}

	private void createPauseIcon()
	{
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("besc_pause.png"), CCSprite.spriteWithSpriteFrameName("besc_pause.png"), this, pauseMenuCallBack);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("besc_continue.png"), CCSprite.spriteWithSpriteFrameName("besc_continue.png"), this, pauseMenuCallBack);
		CCMenuItemToggle cCMenuItemToggle = CCMenuItemToggle.itemWithTarget(this, pauseMenuCallBack, cCMenuItemSprite, cCMenuItemSprite2);
		cCMenuItemToggle.SelectedIndex = 0;
		cCMenuItemToggle.position = new CCPoint(0f, 0f);
		CCMenu cCMenu = CCMenu.node();
		cCMenu.addChild(cCMenuItemToggle, 0, TAG_PAUSE_ITEM_IN_MENU);
		cCMenu.position = new CCPoint(screenSize.width * 0.95f, screenSize.height - topbar.getHeight() * 0.5f);
		addChild(cCMenu, zorderMax, TAG_PAUSE_MENU);
		CCMenuItemSprite cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("besc_menu.png"), null, this, menuShowClickCallBack);
		CCMenu cCMenu2 = CCMenu.menuWithItems(cCMenuItemSprite3);
		cCMenu2.position = new CCPoint(screenSize.width * 0.85f, cCMenu.position.y);
		addChild(cCMenu2, zorderMax, TAG_MENU_SHOW);
		cCMenu2.isTouchEnabled = false;
	}

	public void pauseHomeBack()
	{
		CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(0.5f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, menuShow);
		CCSequence action = (CCSequence)CCSequence.actions(cCDelayTime, cCCallFunc);
		runAction(action);
	}

	public void menuShow()
	{
		menuShowClickCallBack(null);
	}

	public void menuShowClickCallBack(CCObject obj)
	{
		if (!CCDirector.sharedDirector().isPaused)
		{
			CCDirector.sharedDirector().pause();
		}
		M3AudioManager.shareInstance().playSound(2);
		isCouldTouch = false;
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MENU_SHOW);
		cCMenu.isTouchEnabled = false;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_PAUSE_MENU);
		cCMenu2.isTouchEnabled = false;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("besc_mask.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCSprite, zorderMax + 1, TAG_MENU_SHOW_MASK);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("besc_menu_back.png");
		cCSprite2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		cCSprite2.scaleX = screenSize.width / cCSprite2.contentSize.width;
		cCSprite2.scaleY = screenSize.height / cCSprite2.contentSize.height;
		cCSprite2.Opacity = 175;
		addChild(cCSprite2, zorderMax + 1, TAG_MENU_BACK);
		string text = null;
		text = ((!Constants.isChinese) ? "besc_menu_title_en.png" : "besc_menu_title_zh.png");
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite3.anchorPoint = new CCPoint(0.5f, 1f);
		cCSprite3.position = new CCPoint(cCSprite2.position.x, cCSprite2.position.y + cCSprite2.contentSize.height * 0.5f - cCSprite3.contentSize.height * 0.5f);
		addChild(cCSprite3, zorderMax + 2, TAG_MENU_TITLE);
		string text2 = null;
		string text3 = null;
		string text4 = null;
		if (Constants.isChinese)
		{
			text2 = "besc_menu_continue_zh_a.png";
			text3 = "besc_menu_retry_zh_a.png";
			text4 = "besc_menu_back_level_zh_a.png";
		}
		else
		{
			text2 = "besc_menu_continue_en_a.png";
			text3 = "besc_menu_retry_en_a.png";
			text4 = "besc_menu_back_level_en_a.png";
		}
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text2), CCSprite.spriteWithSpriteFrameName(text2), this, pauseGameContinueCallBack);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text3), CCSprite.spriteWithSpriteFrameName(text3), this, pauseGameRetryCallBack);
		CCMenuItemSprite cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text4), CCSprite.spriteWithSpriteFrameName(text4), this, pauseGameBackLevelCallBack);
		CCMenu cCMenu3 = CCMenu.menuWithItems(cCMenuItemSprite, cCMenuItemSprite2, cCMenuItemSprite3);
		cCMenu3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.425f);
		cCMenu3.alignItemsVerticallyWithPadding(cCSprite3.contentSize.height * 0.5f);
		addChild(cCMenu3, zorderMax + 2, TAG_MENU_INGAME_MENU);
		isMenu = true;
	}

	public void pauseMenuCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(2);
		CCMenuItemToggle cCMenuItemToggle = (CCMenuItemToggle)obj;
		if (CCDirector.sharedDirector().isPaused)
		{
			CCDirector.sharedDirector().resume();
			cCMenuItemToggle.SelectedIndex = 0;
		}
		else if (!CCDirector.sharedDirector().isPaused)
		{
			CCDirector.sharedDirector().pause();
			cCMenuItemToggle.SelectedIndex = 1;
		}
	}

	public void pauseGameContinueCallBack(CCObject node)
	{
		isMenu = false;
		M3AudioManager.shareInstance().playSound(2);
		CCDirector.sharedDirector().resume();
		isCouldTouch = true;
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MENU_SHOW);
		cCMenu.isTouchEnabled = true;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_PAUSE_MENU);
		CCMenuItemToggle cCMenuItemToggle = (CCMenuItemToggle)cCMenu2.getChildByTag(TAG_PAUSE_ITEM_IN_MENU);
		cCMenuItemToggle.SelectedIndex = 0;
		cCMenu2.isTouchEnabled = true;
		removeChildByTag(TAG_MENU_SHOW_MASK, cleanup: true);
		removeChildByTag(TAG_MENU_BACK, cleanup: true);
		removeChildByTag(TAG_MENU_TITLE, cleanup: true);
		removeChildByTag(TAG_MENU_INGAME_MENU, cleanup: true);
	}

	public void pauseGameBackLevelCallBack(CCObject node)
	{
		isMenu = false;
		M3AudioManager.shareInstance().playSound(2);
		releaseData();
		removeAllChildrenWithCleanup(cleanup: true);
		m_bIsTouchEnabled = false;
		ins = null;
		CCTouchDispatcher.sharedDispatcher().removeAllDelegates();
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToLevelChoose();
	}

	private void pauseGameRetryCallBack(CCObject obj)
	{
		isMenu = false;
		M3AudioManager.shareInstance().playSound(2);
		releaseData();
		init();
	}

	private void releaseData()
	{
		m_bIsTouchEnabled = false;
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		dealSpeedX1();
		currentCash = 300;
		tileStus.Clear();
		enemyArray.Clear();
		unscheduleAllSelectors();
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		if (CCDirector.sharedDirector().isPaused)
		{
			CCDirector.sharedDirector().resume();
		}
	}

	/// <summary>PC: fondo del nivel, que la camara 2.5D reutiliza como telon.</summary>
	public CCSprite pcBackdrop;

	public void createMap()
	{
		string text = "res_theme_" + currentThemeID + "_bg";
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/" + text, "GameImages/images/" + text);
		string pszSpriteFrameName = "theme_" + currentThemeID + "_bg.png";
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.anchorPoint = new CCPoint(0.5f, 0f);
		cCSprite.position = new CCPoint(screenSize.width / 2f, 0f);
		addChild(cCSprite, zOrderBack);
		pcBackdrop = cCSprite; // PC 2.5D: telon detras del tablero inclinado
		cCSprite.pcBaked = true; // PC: parte del escenario estatico horneado
	}

	private void loadMapData()
	{
		string tmxFile = "MapData/map_theme_" + currentThemeID + "_level_" + currentLevelID;
		CCTMXTiledMap cCTMXTiledMap = CCTMXTiledMap.tiledMapWithTMXFile(tmxFile);
		cCTMXTiledMap.scaleX = screenSize.width / 960f;
		cCTMXTiledMap.scaleY = screenSize.height / 640f;
		addChild(cCTMXTiledMap, zOrderPath);
		CCTMXObjectGroup cCTMXObjectGroup = cCTMXTiledMap.objectGroupNamed("path");
		string value = "";
		int num = 0;
		if (cCTMXObjectGroup.Properties.TryGetValue("pathNumber", out value))
		{
			num = int.Parse(value);
		}
		string value2 = "";
		int num2 = 0;
		if (cCTMXObjectGroup.Properties.TryGetValue("siteNumber", out value2))
		{
			num2 = int.Parse(value2);
		}
		string value3 = "";
		int num3 = 0;
		if (cCTMXObjectGroup.Properties.TryGetValue("towerNumber", out value3))
		{
			num3 = int.Parse(value3);
		}
		string value4 = "";
		int num4 = 0;
		if (cCTMXObjectGroup.Properties.TryGetValue("objectNumber", out value4))
		{
			num4 = int.Parse(value4);
		}
		for (int i = 0; i < num; i++)
		{
			string objectName = "path" + i;
			int item = int.Parse(cCTMXObjectGroup.objectNamed(objectName)["direction"]);
			directionArray.Add(item);
			int num5 = int.Parse(cCTMXObjectGroup.objectNamed(objectName)["pn"]);
			string text = cCTMXObjectGroup.objectNamed(objectName)["pv"];
			List<CCPoint> list = new List<CCPoint>();
			for (int j = 0; j < num5; j++)
			{
				string s = text.Substring(j * 2, 2);
				int num6 = int.Parse(s);
				float x = num6 % 12 * CELL_WIDTH + CELL_WIDTH / 2;
				float y = (float)((CELL_ROW - num6 / 12) * CELL_HEIGHT) - (float)CELL_HEIGHT * 0.75f;
				if (num6 == 99)
				{
					list.Add(new CCPoint(-1f, -1f));
				}
				else
				{
					list.Add(new CCPoint(x, y));
				}
				if (j == num5 - 1)
				{
					fishPos = num6;
				}
			}
			currentLevelPathArray.Add(list);
		}
		for (int k = 0; k < num2; k++)
		{
			string objectName2 = "site" + k;
			float num7 = float.Parse(cCTMXObjectGroup.objectNamed(objectName2)["x"]);
			float num8 = float.Parse(cCTMXObjectGroup.objectNamed(objectName2)["y"]);
			num7 *= screenSize.width / 960f;
			num8 *= screenSize.height / 640f;
			float num9 = float.Parse(cCTMXObjectGroup.objectNamed(objectName2)["width"]);
			float num10 = float.Parse(cCTMXObjectGroup.objectNamed(objectName2)["height"]);
			num9 *= screenSize.width / 960f;
			num10 *= screenSize.height / 640f;
			currentLevelBaseSite.Add(new BaseSite(num7, num8, num9, num10));
		}
		for (int l = 0; l < num4; l++)
		{
			string objectName3 = "object" + l;
			int id = int.Parse(cCTMXObjectGroup.objectNamed(objectName3)["objectId"]);
			int cash = int.Parse(cCTMXObjectGroup.objectNamed(objectName3)["objectCash"]);
			int life = int.Parse(cCTMXObjectGroup.objectNamed(objectName3)["objectLife"]);
			float num11 = float.Parse(cCTMXObjectGroup.objectNamed(objectName3)["x"]);
			float num12 = float.Parse(cCTMXObjectGroup.objectNamed(objectName3)["y"]);
			num11 *= screenSize.width / 960f;
			num12 *= screenSize.height / 640f;
			float num13 = float.Parse(cCTMXObjectGroup.objectNamed(objectName3)["width"]);
			float num14 = float.Parse(cCTMXObjectGroup.objectNamed(objectName3)["height"]);
			num13 *= screenSize.width / 960f;
			num14 *= screenSize.height / 640f;
			string value5 = "";
			int drop = 0;
			if (cCTMXObjectGroup.objectNamed(objectName3).TryGetValue("towerDrop", out value5))
			{
				drop = int.Parse(value5);
			}
			string value6 = "";
			int type = 0;
			if (cCTMXObjectGroup.objectNamed(objectName3).TryGetValue("towerType", out value6))
			{
				type = int.Parse(value6);
			}
			string value7 = "";
			int level = 0;
			if (cCTMXObjectGroup.objectNamed(objectName3).TryGetValue("towerLevel", out value7))
			{
				level = int.Parse(value7);
			}
			string value8 = "";
			cCTMXObjectGroup.objectNamed(objectName3).TryGetValue("towerId", out value8);
			GameMapObject gameMapObject = GameMapObject.create();
			gameMapObject.createSprite(num11, num12, num13, num14, id, cash, life);
			gameMapObject.position = new CCPoint(num11 + num13 / 2f, num12 + num14 / 2f);
			gameMapObject.setTowerDropInfo(drop, type, level, value8);
			addChild(gameMapObject, (int)((float)zOrderObject - gameMapObject.position.y));
			currentLevelObject.Add(gameMapObject);
		}
		for (int m = 0; m < 96; m++)
		{
			float x2 = (float)(m % CELL_COL * CELL_WIDTH) + (float)CELL_WIDTH * 0.5f;
			float y2 = (float)((CELL_ROW - m / CELL_COL) * CELL_HEIGHT) - (float)CELL_HEIGHT * 0.5f;
			bool flag = false;
			for (int n = 0; n < currentLevelBaseSite.Count; n++)
			{
				BaseSite baseSite = currentLevelBaseSite.ElementAt(n);
				if (baseSite.checkIsInSite(x2, y2))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				MapCell mapCell = MapCell.create();
				mapCell.createSprite();
				mapCell.position = new CCPoint(CELL_WIDTH / 2 + m % CELL_COL * CELL_WIDTH, (CELL_ROW - m / CELL_COL) * CELL_HEIGHT - CELL_HEIGHT / 2);
				addChild(mapCell, (int)((float)zOrderTowerAdjust - mapCell.position.y));
				tileStus.Add(mapCell);
			}
			else
			{
				MapCellBlock mapCellBlock = MapCellBlock.create();
				mapCellBlock.position = new CCPoint(CELL_WIDTH / 2 + m % CELL_COL * CELL_WIDTH, (CELL_ROW - m / CELL_COL) * CELL_HEIGHT - CELL_HEIGHT / 2);
				addChild(mapCellBlock, (int)((float)zOrderTowerAdjust - mapCellBlock.position.y));
				tileStus.Add(mapCellBlock);
			}
		}
		for (int num15 = 0; num15 < num3; num15++)
		{
			string objectName4 = "tower" + num15;
			int id2 = int.Parse(cCTMXObjectGroup.objectNamed(objectName4)["towerId"]);
			int towerLevel = int.Parse(cCTMXObjectGroup.objectNamed(objectName4)["towerLevel"]);
			float num16 = float.Parse(cCTMXObjectGroup.objectNamed(objectName4)["x"]);
			float num17 = float.Parse(cCTMXObjectGroup.objectNamed(objectName4)["y"]);
			num16 *= screenSize.width / 960f;
			num17 *= screenSize.height / 640f;
			int num18 = (int)(num16 / (float)CELL_WIDTH);
			int num19 = (int)(num17 / (float)CELL_HEIGHT);
			int towerPos = (7 - num19) * 12 + num18;
			createTowerById(id2, towerPos, towerLevel);
		}
	}

	public bool createTowerById(int id, int towerPos, int towerLevel)
	{
		EnsureTowerAtlasLoaded(id);
		bool flag = false;
		MapCell mapCell = tileStus.ElementAt(towerPos);
		switch (id)
		{
		case 1:
		{
			TowerBottle towerBottle = TowerBottle.create();
			towerBottle.createSprite(id);
			towerBottle.checkAroundEffectTower(towerPos);
			towerBottle.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerBottle);
			addChild(towerBottle, (int)((float)zOrderTowerAdjust - towerBottle.position.y));
			towerBottle.initTowerLevel(towerLevel);
			towerBottle.checkAttackStart();
			towerBottle.schedule(towerBottle.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 2:
		{
			TowerShit towerShit = TowerShit.create();
			towerShit.createSprite(id);
			towerShit.checkAroundEffectTower(towerPos);
			towerShit.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerShit);
			addChild(towerShit, (int)((float)zOrderTowerAdjust - towerShit.position.y));
			towerShit.initTowerLevel(towerLevel);
			towerShit.checkAttackStart();
			towerShit.schedule(towerShit.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 3:
		{
			TowerSnipe towerSnipe = TowerSnipe.create();
			towerSnipe.createSprite(id);
			towerSnipe.checkAroundEffectTower(towerPos);
			towerSnipe.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerSnipe);
			addChild(towerSnipe, (int)((float)zOrderTowerAdjust - towerSnipe.position.y));
			towerSnipe.initTowerLevel(towerLevel);
			towerSnipe.checkAttackStart();
			towerSnipe.schedule(towerSnipe.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 4:
		{
			TowerLz towerLz = TowerLz.create();
			towerLz.createSprite(id);
			towerLz.checkAroundEffectTower(towerPos);
			towerLz.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerLz);
			addChild(towerLz, (int)((float)zOrderTowerAdjust - towerLz.position.y));
			towerLz.initTowerLevel(towerLevel);
			towerLz.checkAttackStart();
			towerLz.schedule(towerLz.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 5:
		{
			TowerAddAttack towerAddAttack = TowerAddAttack.create();
			towerAddAttack.createSprite(Tower.effect_addAttack);
			towerAddAttack.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerAddAttack);
			addChild(towerAddAttack, (int)((float)zOrderTowerAdjust - towerAddAttack.position.y));
			towerAddAttack.makeEffect(towerPos);
			flag = true;
			break;
		}
		case 6:
		{
			TowerArrow towerArrow = TowerArrow.create();
			towerArrow.createSprite(id);
			towerArrow.checkAroundEffectTower(towerPos);
			towerArrow.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerArrow);
			addChild(towerArrow, (int)((float)zOrderTowerAdjust - towerArrow.position.y));
			towerArrow.initTowerLevel(towerLevel);
			towerArrow.checkAttackStart();
			towerArrow.schedule(towerArrow.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 7:
		{
			TowerIceStar towerIceStar = TowerIceStar.create();
			towerIceStar.createSprite(id);
			towerIceStar.checkAroundEffectTower(towerPos);
			towerIceStar.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerIceStar);
			addChild(towerIceStar, (int)((float)zOrderTowerAdjust - towerIceStar.position.y));
			towerIceStar.initTowerLevel(towerLevel);
			towerIceStar.checkAttackStart();
			towerIceStar.schedule(towerIceStar.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 8:
		{
			TowerBall towerBall = TowerBall.create();
			towerBall.createSprite(id);
			towerBall.checkAroundEffectTower(towerPos);
			towerBall.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerBall);
			addChild(towerBall, (int)((float)zOrderTowerAdjust - towerBall.position.y));
			towerBall.initTowerLevel(towerLevel);
			towerBall.checkAttackStart();
			towerBall.schedule(towerBall.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 9:
		{
			TowerPiggy towerPiggy = TowerPiggy.create();
			towerPiggy.createSprite();
			towerPiggy.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerPiggy);
			addChild(towerPiggy, (int)((float)zOrderTowerAdjust - towerPiggy.position.y));
			flag = true;
			break;
		}
		case 10:
		{
			TowerStar towerStar = TowerStar.create();
			towerStar.createSprite(id);
			towerStar.checkAroundEffectTower(towerPos);
			towerStar.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerStar);
			addChild(towerStar, (int)((float)zOrderTowerAdjust - towerStar.position.y));
			towerStar.initTowerLevel(towerLevel);
			towerStar.checkAttackStart();
			towerStar.schedule(towerStar.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 11:
		{
			TowerDice towerDice = TowerDice.create();
			towerDice.createSprite();
			towerDice.checkAroundEffectTower(towerPos);
			towerDice.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerDice);
			addChild(towerDice, (int)((float)zOrderTowerAdjust - towerDice.position.y));
			towerDice.checkAttackStart();
			flag = true;
			break;
		}
		case 12:
		{
			TowerUfo towerUfo = TowerUfo.create();
			towerUfo.createSprite();
			towerUfo.checkAroundEffectTower(towerPos);
			towerUfo.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerUfo);
			addChild(towerUfo, (int)((float)zOrderTowerAdjust - towerUfo.position.y));
			towerUfo.checkAttackStart();
			towerUfo.fullLevelAction();
			flag = true;
			break;
		}
		case 13:
		{
			TowerRocket towerRocket = TowerRocket.create();
			towerRocket.createSprite(id);
			towerRocket.checkAroundEffectTower(towerPos);
			towerRocket.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerRocket);
			addChild(towerRocket, (int)((float)zOrderTowerAdjust - towerRocket.position.y));
			towerRocket.initTowerLevel(towerLevel);
			towerRocket.checkAttackStart();
			towerRocket.schedule(towerRocket.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 14:
		{
			TowerMushRoom towerMushRoom = TowerMushRoom.create();
			towerMushRoom.createSprite(id);
			towerMushRoom.checkAroundEffectTower(towerPos);
			towerMushRoom.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerMushRoom);
			addChild(towerMushRoom, (int)((float)zOrderTowerAdjust - towerMushRoom.position.y));
			towerMushRoom.initTowerLevel(towerLevel);
			towerMushRoom.checkAttackStart();
			towerMushRoom.schedule(towerMushRoom.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 15:
		{
			TowerMortar towerMortar = TowerMortar.create();
			towerMortar.createSprite(id);
			towerMortar.checkAroundEffectTower(towerPos);
			towerMortar.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerMortar);
			addChild(towerMortar, (int)((float)zOrderTowerAdjust - towerMortar.position.y));
			towerMortar.initTowerLevel(towerLevel);
			towerMortar.checkAttackStart();
			towerMortar.schedule(towerMortar.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 16:
		{
			TowerHip towerHip = TowerHip.create();
			towerHip.createSprite(id);
			towerHip.checkAroundEffectTower(towerPos);
			towerHip.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerHip);
			addChild(towerHip, (int)((float)zOrderTowerAdjust - towerHip.position.y));
			towerHip.initTowerLevel(towerLevel);
			towerHip.checkAttackStart();
			towerHip.schedule(towerHip.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 17:
		{
			TowerLantern towerLantern = TowerLantern.create();
			towerLantern.createSprite(id);
			towerLantern.checkAroundEffectTower(towerPos);
			towerLantern.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerLantern);
			addChild(towerLantern, (int)((float)zOrderTowerAdjust - towerLantern.position.y));
			towerLantern.initTowerLevel(towerLevel);
			towerLantern.checkAttackStart();
			towerLantern.schedule(towerLantern.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 18:
		{
			TowerBigBall towerBigBall = TowerBigBall.create();
			towerBigBall.createSprite(id);
			towerBigBall.checkAroundEffectTower(towerPos);
			towerBigBall.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerBigBall);
			addChild(towerBigBall, (int)((float)zOrderTowerAdjust - towerBigBall.position.y));
			towerBigBall.initTowerLevel(towerLevel);
			towerBigBall.checkAttackStart();
			towerBigBall.schedule(towerBigBall.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 19:
		{
			TowerEvil towerEvil = TowerEvil.create();
			towerEvil.createSprite(id);
			towerEvil.checkAroundEffectTower(towerPos);
			towerEvil.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerEvil);
			addChild(towerEvil, (int)((float)zOrderTowerAdjust - towerEvil.position.y));
			towerEvil.checkAttackStart();
			flag = true;
			break;
		}
		case 20:
		{
			TowerCuttle towerCuttle = TowerCuttle.create();
			towerCuttle.createSprite(id);
			towerCuttle.checkAroundEffectTower(towerPos);
			towerCuttle.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerCuttle);
			addChild(towerCuttle, (int)((float)zOrderTowerAdjust - towerCuttle.position.y));
			towerCuttle.initTowerLevel(towerLevel);
			towerCuttle.checkAttackStart();
			towerCuttle.schedule(towerCuttle.checkUpdateAble, 0.1f);
			flag = true;
			break;
		}
		case 21:
		{
			TowerSkeletonHead towerSkeletonHead = TowerSkeletonHead.create();
			towerSkeletonHead.createSprite(id);
			towerSkeletonHead.checkAroundEffectTower(towerPos);
			towerSkeletonHead.position = new CCPoint(mapCell.position.x, mapCell.position.y);
			tileStus.RemoveAt(towerPos);
			mapCell.removeFromParentAndCleanup(cleanup: true);
			tileStus.Insert(towerPos, towerSkeletonHead);
			addChild(towerSkeletonHead, (int)((float)zOrderTowerAdjust - towerSkeletonHead.position.y));
			towerSkeletonHead.checkAttackStart();
			flag = true;
			break;
		}
		}
		if (flag)
		{
			M3AudioManager.shareInstance().playSound(5);
		}
		return flag;
	}

	public void loadEnemyData()
	{
		totalWaveCount = getGameDataValue(0);
	}

	private void createTopBar()
	{
		topbar = TopBar.create();
		topbar.createTopBar();
		topbar.anchorPoint = new CCPoint(0.5f, 1f);
		topbar.position = new CCPoint(screenSize.width / 2f, screenSize.height);
		addChild(topbar, zorderMax);
		CCMenuItemToggle cCMenuItemToggle = CCMenuItemToggle.itemWithTarget(this, speedAdjustCallBack, CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("x1.png"), null, null, null), CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("x2.png"), null, null, null));
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemToggle);
		cCMenu.position = new CCPoint(screenSize.width * 0.72f, screenSize.height - topbar.getHeight() * 0.5f);
		addChild(cCMenu, zorderMax, TAG_PC_SPEED_MENU);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("diamond.png");
		cCSprite.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite.position = new CCPoint(screenSize.width * 0.01f, cCMenu.position.y);
		addChild(cCSprite, zorderMax, TAG_DIAMOND_TOTAL);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("", "GameImages/store_diamond_text", 15, 29, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas.position = new CCPoint(cCSprite.position.x + cCSprite.contentSize.width * 1.2f, cCSprite.position.y);
		addChild(cCLabelAtlas, zorderMax, TAG_DIAMOND_COUNT);
		cCLabelAtlas.setString(DataTools.loadDataByKey(2).ToString());
		addChild(new HudShadowLayer(topbar, cCSprite, cCLabelAtlas), zorderMax - 1);
	}

	public void diamondMoveOver(CCNode dia)
	{
		dia.removeFromParentAndCleanup(cleanup: true);
		int num = DataTools.loadDataByKey(2);
		CCLabelAtlas cCLabelAtlas = (CCLabelAtlas)getChildByTag(TAG_DIAMOND_COUNT);
		cCLabelAtlas.setString((num + 1).ToString());
		DataTools.saveDataByKeyValue(2, num + 1);
	}

	public void speedAdjustCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(2);
		int selectedIndex = ((CCMenuItemToggle)obj).SelectedIndex;
		if (selectedIndex == 1)
		{
			dealSpeedX2();
		}
		else
		{
			dealSpeedX1();
		}
	}

	// ---------- PC: atajos de teclado y raton ----------

	private const int TAG_PC_SPEED_MENU = 987654;

	/// <summary>PC (Espacio): equivale a pulsar el boton de pausa II / continuar de la barra superior.</summary>
	public void pcTogglePause()
	{
		if (isMenu || isEnd)
		{
			return;
		}
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_PAUSE_MENU);
		if (cCMenu == null || !cCMenu.isTouchEnabled)
		{
			return;
		}
		pauseMenuCallBack(cCMenu.getChildByTag(TAG_PAUSE_ITEM_IN_MENU));
	}

	/// <summary>PC (teclas 1 / 2): velocidad x1 o x2, actualizando el boton de la barra superior.</summary>
	public void pcSetSpeed(int speed)
	{
		if (isMenu || isEnd)
		{
			return;
		}
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_PC_SPEED_MENU);
		if (cCMenu == null || cCMenu.children == null || cCMenu.children.Count == 0)
		{
			return;
		}
		CCMenuItemToggle cCMenuItemToggle = (CCMenuItemToggle)cCMenu.children[0];
		int index = speed >= 2 ? 1 : 0;
		if (cCMenuItemToggle.SelectedIndex == index)
		{
			return;
		}
		cCMenuItemToggle.SelectedIndex = index;
		speedAdjustCallBack(cCMenuItemToggle);
	}

	/// <summary>PC (clic derecho): cierra el selector de torre abierto. Devuelve false si no habia ninguno.</summary>
	public bool pcCancelSelection()
	{
		if (selectedCellnullIndex == -1 || towerSelecter == null || !isCouldTouch)
		{
			return false;
		}
		tileStus.ElementAt(selectedCellnullIndex).hideWhatToDo();
		towerSelecter.removeFromParentAndCleanup(cleanup: true);
		towerSelecter = null;
		selectedCellnullIndex = -1;
		M3AudioManager.shareInstance().playSound(2);
		return true;
	}

	public void dealSpeedX1()
	{
		CCScheduler.sharedScheduler().timeScale = 1f;
	}

	public void dealSpeedX2()
	{
		CCScheduler.sharedScheduler().timeScale = 2f;
	}

	public void updateCashInfo()
	{
		topbar.updateCashInfo();
	}

	public void loadCurrentWave(float dt)
	{
		currentWaveID++;
		childWave = getGameDataValue(currentWaveID * Constants.enemyDataParam + 1);
		currentWaveEnemyCount = getGameDataValue(currentWaveID * Constants.enemyDataParam + 2);
		currentWaveEnemyID = getGameDataValue(currentWaveID * Constants.enemyDataParam + 3);
		childHealth = getGameDataValue(currentWaveID * Constants.enemyDataParam + 4);
		if (currentThemeID >= 2)
		{
			if (currentLevelDiffcult == 0)
			{
				childHealth = (int)((float)childHealth * 0.7f);
			}
			else if (currentLevelDiffcult == 1)
			{
				childHealth = (int)((float)childHealth * 0.85f);
			}
		}
		if (currentLevelDiffcult == 0)
		{
			childHealth = (int)((float)childHealth * 0.7f);
		}
		else if (currentLevelDiffcult == 1)
		{
			childHealth = (int)((float)childHealth * 0.85f);
		}
		// PC: +20 % / +30 % / +40 % segun la dificultad, una sola vez sobre la vida final de la oleada
		// (childHealth se vuelve a leer de los datos en cada oleada, asi que nunca se acumula).
		childHealth = DemonDefencePC.EnemyHealthScaling.Apply(childHealth, currentLevelDiffcult);
		childMoveSpeed = getGameDataValue(currentWaveID * Constants.enemyDataParam + 5);
		childBetweenTime = (float)getGameDataValue(currentWaveID * Constants.enemyDataParam + 6) / 10f;
		childNextWaveTime = getGameDataValue(currentWaveID * Constants.enemyDataParam + 7);
		currentWavePathId = getGameDataValue(currentWaveID * Constants.enemyDataParam + 8);
		if (currentWavePathId > 10 && currentWavePathId < 100)
		{
			WavePathMax = currentWavePathId - 10;
			isPathIdRandom = 1;
		}
		else if (currentWavePathId > 100)
		{
			WavePathMax = currentWavePathId - 100;
			isPathIdRandom = 2;
		}
		else
		{
			isPathIdRandom = 0;
			WavePathPre = -1;
			WavePathMax = 0;
		}
		enemyDeadCash = getGameDataValue(currentWaveID * Constants.enemyDataParam + 9);
		unschedule(createEnemys);
		oneWaveTotalEnemy = currentWaveEnemyCount;
		alreadyCreateTimes = 0;
		schedule(createEnemys, childBetweenTime);
		currentWaveCreateAlready = 0;
		childWaveAlready++;
		if (childWave == -1 && getGameDataValue((currentWaveID + 1) * Constants.enemyDataParam + 1) != -1)
		{
			childWave = childWaveAlready;
		}
	}

	private void loadWaveEx(float dt)
	{
		unschedule(loadWaveEx);
		loadCurrentWave(0f);
	}

	public void createEnemys(float dt)
	{
		alreadyCreateTimes++;
		if (alreadyCreateTimes == oneWaveTotalEnemy)
		{
			unschedule(createEnemys);
		}
		if (showNextWaveInfo)
		{
			showNextWaveInfo = false;
			if (topbar != null && topbar.isRunning)
			{
				topBarShowCurrentWaveID++;
				topbar.updateWaveInfo();
			}
		}
		if (isPathIdRandom == 1)
		{
			if (WavePathPre == -1)
			{
				currentWavePathId = (WavePathPre = Constants.getRandomInlimit(WavePathMax));
			}
			else if (WavePathPre < WavePathMax - 1)
			{
				currentWavePathId = WavePathPre + 1;
				WavePathPre = currentWavePathId;
			}
			else
			{
				currentWavePathId = 0;
				WavePathPre = currentWavePathId;
			}
		}
		else if (isPathIdRandom == 2)
		{
			currentWavePathId = (WavePathPre = Constants.getRandomInlimit(WavePathMax));
		}
		float x = currentLevelPathArray.ElementAt(currentWavePathId).ElementAt(0).x;
		float y = currentLevelPathArray.ElementAt(currentWavePathId).ElementAt(0).y;
		Enemy enemy = Enemy.create();
		enemy.createEnemy(currentWaveEnemyID, childHealth, childMoveSpeed, enemyDeadCash);
		enemy.position = new CCPoint(x, y);
		enemy.runInRoad();
		enemy.startPointX = x;
		enemy.startPointY = y;
		addChild(enemy, enemyZOrder(enemy));
		enemyArray.Add(enemy);
		currentWaveCreateAlready++;
		if (childWave != 1 && currentWaveCreateAlready == currentWaveEnemyCount && getGameDataValue((currentWaveID + 1) * Constants.enemyDataParam + 1) == -1)
		{
			schedule(loadWaveEx, 0f);
		}
	}

	public override bool ccTouchBegan(CCTouch pTouch, CCEvent pEvent)
	{
		return true;
	}

	public override void ccTouchEnded(CCTouch pTouch, CCEvent pEvent)
	{
		if (!isCouldTouch)
		{
			return;
		}
		CCPoint cCPoint = CCDirector.sharedDirector().convertToGL(pTouch.locationInView(pTouch.view()));
		if (selectedCellnullIndex == -1)
		{
			for (int i = 0; i < enemyArray.Count; i++)
			{
				Enemy enemy = enemyArray.ElementAt(i);
				if (CCRect.CCRectContainsPoint(enemy.getSpriteRect(), cCPoint))
				{
					if (enemy.isShowPointing)
					{
						enemy.removePoint();
						clearTarget();
					}
					else if (setShootTarget(enemy))
					{
						enemy.showPoint();
					}
					return;
				}
			}
			for (int j = 0; j < currentLevelObject.Count; j++)
			{
				GameMapObject gameMapObject = currentLevelObject.ElementAt(j);
				if (gameMapObject.checkIsInObject(cCPoint.x, cCPoint.y))
				{
					if (gameMapObject.isShowPointing)
					{
						gameMapObject.removePoint();
						clearTarget();
					}
					else if (setShootTarget(gameMapObject))
					{
						gameMapObject.showPoint();
					}
					return;
				}
			}
			int num = (int)(cCPoint.x / (float)CELL_WIDTH);
			int num2 = (int)(cCPoint.y / (float)CELL_HEIGHT);
			int index = (7 - num2) * 12 + num;
			// PC: con la camara 2.5D y el overscan se puede pulsar fuera de la rejilla 12x8 (barra superior, margenes):
			// antes eso hacia ElementAt fuera de rango y cerraba el juego.
			if (cCPoint.x < 0f || cCPoint.y < 0f || num < 0 || num >= 12 || num2 < 0 || num2 > 7 || index < 0 || index >= tileStus.Count)
			{
				return;
			}
			MapCell mapCell = tileStus.ElementAt(index);
			pcSelectedCell = mapCell;
			mapCell.showWhatToDo();
			if (mapCell.type == MapCell.TYPE_NULL)
			{
				selectedCellnullIndex = index;
				towerSelecter = TowerSelecter.create();
				towerSelecter.createSpriteNullCell(selectedCellnullIndex);
				towerSelecter.position = new CCPoint(mapCell.position.x, mapCell.position.y);
				addChild(towerSelecter, zorderTowerSelecter);
			}
			else if (mapCell.type == MapCell.TYPE_TOWER)
			{
				Tower tower = (Tower)mapCell;
				selectedCellnullIndex = index;
				towerSelecter = TowerSelecter.create();
				towerSelecter.createSpriteByTower(selectedCellnullIndex, tower);
				towerSelecter.position = new CCPoint(mapCell.position.x, mapCell.position.y);
				addChild(towerSelecter, zorderTowerSelecter);
			}
			else if (mapCell.type == MapCell.TYPE_SPECIAL_TOWER)
			{
				Tower tower2 = (Tower)mapCell;
				selectedCellnullIndex = index;
				towerSelecter = TowerSelecter.create();
				towerSelecter.createSpriteBySpicialTower(selectedCellnullIndex, tower2);
				towerSelecter.position = new CCPoint(mapCell.position.x, mapCell.position.y);
				addChild(towerSelecter, zorderTowerSelecter);
			}
			return;
		}
		MapCell mapCell2 = tileStus.ElementAt(selectedCellnullIndex);
		// PC: la casilla cambio con el menu abierto (una roca destruida solto una torre, por ejemplo). El menu ya no vale
		// para lo que hay ahora: usarlo cerraba el juego. Se cierra el menu y listo.
		if (towerSelecter == null || mapCell2 != pcSelectedCell)
		{
			pcSelectedCell?.hideWhatToDo();
			towerSelecter?.removeFromParentAndCleanup(cleanup: true);
			towerSelecter = null;
			pcSelectedCell = null;
			selectedCellnullIndex = -1;
			return;
		}
		if (mapCell2.type == MapCell.TYPE_NULL)
		{
			mapCell2.hideWhatToDo();
			int num3 = towerSelecter.towerSelecterTouchnullCell(cCPoint);
			towerSelecter.removeFromParentAndCleanup(cleanup: true);
			if (createTowerById(num3, selectedCellnullIndex, 0))
			{
				currentCash -= Constants.towerPrice[num3 - 1][0];
				updateCashInfo();
			}
		}
		else if (mapCell2.type == MapCell.TYPE_TOWER)
		{
			mapCell2.hideWhatToDo();
			int num4 = towerSelecter.towerSelecterTouchTower(cCPoint);
			towerSelecter.removeFromParentAndCleanup(cleanup: true);
			Tower tower3 = (Tower)mapCell2;
			switch (num4)
			{
			case 4:
			{
				M3AudioManager.shareInstance().playSound(8);
				tower3.sell();
				float num5 = tower3.getSellPrice();
				currentCash += (int)num5;
				updateCashInfo();
				MapCell mapCell3 = MapCell.create();
				mapCell3.createSprite();
				mapCell3.position = new CCPoint(mapCell2.position.x, mapCell2.position.y);
				tower3.removeFromParentAndCleanup(cleanup: true);
				tileStus.RemoveAt(selectedCellnullIndex);
				tileStus.Insert(selectedCellnullIndex, mapCell3);
				addChild(mapCell3);
				break;
			}
			case 1:
				tower3.towerUpdate();
				break;
			}
		}
		else if (mapCell2.type == MapCell.TYPE_SPECIAL_TOWER)
		{
			mapCell2.hideWhatToDo();
			int num6 = towerSelecter.towerSelecterTouchSpicial(cCPoint);
			towerSelecter.removeFromParentAndCleanup(cleanup: true);
			Tower tower4 = (Tower)mapCell2;
			if (tower4.towerID == 5)
			{
				TowerAddAttack towerAddAttack = (TowerAddAttack)mapCell2;
				if (num6 == 4)
				{
					int sellPrice = towerAddAttack.getSellPrice();
					currentCash += sellPrice;
					updateCashInfo();
					MapCell mapCell4 = MapCell.create();
					mapCell4.createSprite();
					mapCell4.position = new CCPoint(mapCell2.position.x, mapCell2.position.y);
					towerAddAttack.sell();
					towerAddAttack.deleteEffect();
					towerAddAttack.removeFromParentAndCleanup(cleanup: true);
					tileStus.RemoveAt(selectedCellnullIndex);
					tileStus.Insert(selectedCellnullIndex, mapCell4);
					addChild(mapCell4);
				}
			}
			else if (tower4.towerID == 9)
			{
				if (num6 == 4)
				{
					int sellPrice2 = tower4.getSellPrice();
					currentCash += sellPrice2;
					updateCashInfo();
					tower4.sell();
					MapCell mapCell5 = MapCell.create();
					mapCell5.createSprite();
					mapCell5.position = new CCPoint(mapCell2.position.x, mapCell2.position.y);
					tower4.removeFromParentAndCleanup(cleanup: true);
					tileStus.RemoveAt(selectedCellnullIndex);
					tileStus.Insert(selectedCellnullIndex, mapCell5);
					addChild(mapCell5);
				}
			}
			else if ((tower4.towerID == 11 || tower4.towerID == 12 || tower4.towerID == 19 || tower4.towerID == 21) && num6 == 4)
			{
				int sellPrice3 = tower4.getSellPrice();
				currentCash += sellPrice3;
				updateCashInfo();
				MapCell mapCell6 = MapCell.create();
				mapCell6.createSprite();
				mapCell6.position = new CCPoint(mapCell2.position.x, mapCell2.position.y);
				tower4.removeFromParentAndCleanup(cleanup: true);
				tileStus.RemoveAt(selectedCellnullIndex);
				tileStus.Insert(selectedCellnullIndex, mapCell6);
				addChild(mapCell6);
			}
		}
		selectedCellnullIndex = -1;
	}

	public void insertNewMapCellInMap(int index)
	{
		MapCell mapCell = MapCell.create();
		mapCell.createSprite();
		mapCell.position = new CCPoint(CELL_WIDTH / 2 + index % CELL_COL * CELL_WIDTH, (CELL_ROW - index / CELL_COL) * CELL_HEIGHT - CELL_HEIGHT / 2);
		tileStus.RemoveAt(index);
		tileStus.Insert(index, mapCell);
		addChild(mapCell);
	}

	public void gameLogic(float dt)
	{
		adjustZorder();
	}

	public void adjustZorder()
	{
		if (enemyArray == null)
		{
			return;
		}
		for (int i = 0; i < enemyArray.Count; i++)
		{
			Enemy enemy = enemyArray.ElementAt(i);
			if (enemy != null)
			{
				reorderChild(enemy, enemyZOrder(enemy));
			}
		}
	}

	public void removeEnemy(CCNode node)
	{
		Enemy item = (Enemy)node;
		if (enemyArray != null && enemyArray.Contains(item))
		{
			enemyArray.Remove(item);
		}
		removeChild(node, cleanup: true);
	}

	public void checkLoadNextWave()
	{
		if (currentWaveCreateAlready == currentWaveEnemyCount)
		{
			unschedule(createEnemys);
			if (childWave == childWaveAlready && enemyArray.Count == 0 && topBarShowCurrentWaveID != totalWaveCount)
			{
				childWaveAlready = 0;
				showNextWaveInfo = true;
				loadCurrentWave(0f);
			}
			else if (childWave == childWaveAlready && enemyArray.Count == 0 && topBarShowCurrentWaveID == totalWaveCount)
			{
				showLevelSuccessed();
			}
		}
	}

	public void showLevelSuccessed()
	{
		isEnd = true;
		isCouldTouch = false;
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MENU_SHOW);
		cCMenu.isTouchEnabled = false;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_PAUSE_MENU);
		cCMenu2.isTouchEnabled = false;
		M3AudioManager.shareInstance().playSound(13);
		CCDirector.sharedDirector().pause();
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("besc_level_end_bg.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCSprite, zorderMax + 10);
		string text = null;
		text = ((!Constants.isChinese) ? "besc_level_ss_title_en.png" : "besc_level_ss_title_zh.png");
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.9f);
		addChild(cCSprite2, zorderMax + 10);
		string text2 = null;
		text2 = ((!Constants.isChinese) ? "besc_reward_en.png" : "besc_reward_zh.png");
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(text2);
		cCSprite3.position = new CCPoint(screenSize.width * 0.4f, cCSprite2.position.y - cCSprite2.contentSize.height * 2f);
		addChild(cCSprite3, zorderMax + 10);
		int num = 0;
		bool flag = false;
		string text3 = null;
		text3 = ((!Constants.isChinese) ? "besc_moster_clear_en.png" : "besc_moster_clear_zh.png");
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName(text3);
		cCSprite4.position = new CCPoint(screenSize.width * 0.5f, cCSprite3.position.y - cCSprite3.contentSize.height);
		addChild(cCSprite4, zorderMax + 10);
		CCSprite cCSprite5 = null;
		if (fishBeAttack == 0)
		{
			flag = true;
			if (DataTools.getMonsterClearData(currentThemeID, currentLevelDiffcult, currentLevelID) == 0)
			{
				cCSprite5 = CCSprite.spriteWithSpriteFrameName("besc_level_ss_reward_icon_yes.png");
				DataTools.saveMonsterClearData(currentThemeID, currentLevelDiffcult, currentLevelID);
				num++;
			}
			else
			{
				string text4 = null;
				text4 = ((!Constants.isChinese) ? "besc_level_ss_already_get_en.png" : "besc_level_ss_already_get_zh.png");
				cCSprite5 = CCSprite.spriteWithSpriteFrameName(text4);
			}
		}
		else
		{
			cCSprite5 = CCSprite.spriteWithSpriteFrameName("besc_level_ss_reward_icon_no.png");
		}
		cCSprite5.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite5.position = new CCPoint(cCSprite4.position.x + cCSprite4.contentSize.width * 0.6f, cCSprite4.position.y);
		addChild(cCSprite5, zorderMax + 10);
		string text5 = null;
		text5 = ((!Constants.isChinese) ? "besc_pass_en.png" : "besc_pass_zh.png");
		CCSprite cCSprite6 = CCSprite.spriteWithSpriteFrameName(text5);
		cCSprite6.position = new CCPoint(screenSize.width * 0.5f, cCSprite4.position.y - cCSprite4.contentSize.height);
		addChild(cCSprite6, zorderMax + 10);
		CCSprite cCSprite7 = null;
		if (DataTools.getLevelPassData(currentThemeID, currentLevelDiffcult, currentLevelID) == 0)
		{
			cCSprite7 = CCSprite.spriteWithSpriteFrameName("besc_level_ss_reward_icon_yes.png");
			DataTools.saveLevelPassData(currentThemeID, currentLevelDiffcult, currentLevelID);
			num++;
		}
		else
		{
			string text6 = null;
			text6 = ((!Constants.isChinese) ? "besc_level_ss_already_get_en.png" : "besc_level_ss_already_get_zh.png");
			cCSprite7 = CCSprite.spriteWithSpriteFrameName(text6);
		}
		cCSprite7.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite7.position = new CCPoint(cCSprite6.position.x + cCSprite6.contentSize.width * 0.6f, cCSprite6.position.y);
		addChild(cCSprite7, zorderMax + 10);
		bool flag2 = false;
		string text7 = null;
		text7 = ((!Constants.isChinese) ? "besc_object_clear_en.png" : "besc_object_clear_zh.png");
		CCSprite cCSprite8 = CCSprite.spriteWithSpriteFrameName(text7);
		cCSprite8.position = new CCPoint(screenSize.width * 0.5f, cCSprite6.position.y - cCSprite6.contentSize.height);
		addChild(cCSprite8, zorderMax + 10);
		CCSprite cCSprite9 = null;
		if (currentLevelObject.Count == 0)
		{
			flag2 = true;
			if (DataTools.getObjectClearData(currentThemeID, currentLevelDiffcult, currentLevelID) == 0)
			{
				cCSprite9 = CCSprite.spriteWithSpriteFrameName("besc_level_ss_reward_icon_yes.png");
				DataTools.saveObjectClearData(currentThemeID, currentLevelDiffcult, currentLevelID);
				num++;
			}
			else
			{
				string text8 = null;
				text8 = ((!Constants.isChinese) ? "besc_level_ss_already_get_en.png" : "besc_level_ss_already_get_zh.png");
				cCSprite9 = CCSprite.spriteWithSpriteFrameName(text8);
			}
		}
		else
		{
			cCSprite9 = CCSprite.spriteWithSpriteFrameName("besc_level_ss_reward_icon_no.png");
		}
		cCSprite9.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite9.position = new CCPoint(cCSprite8.position.x + cCSprite8.contentSize.width * 0.6f, cCSprite8.position.y);
		addChild(cCSprite9, zorderMax + 10);
		string text9 = null;
		text9 = ((!Constants.isChinese) ? "besc_pass_good_en.png" : "besc_pass_good_zh.png");
		CCSprite cCSprite10 = CCSprite.spriteWithSpriteFrameName(text9);
		cCSprite10.position = new CCPoint(screenSize.width * 0.5f, cCSprite8.position.y - cCSprite8.contentSize.height);
		addChild(cCSprite10, zorderMax + 10);
		CCSprite cCSprite11 = null;
		if (flag && flag2)
		{
			if (DataTools.getPerfectData(currentThemeID, currentLevelDiffcult, currentLevelID) == 0)
			{
				cCSprite11 = CCSprite.spriteWithSpriteFrameName("besc_level_ss_reward_icon_yes.png");
				DataTools.savePerfectData(currentThemeID, currentLevelDiffcult, currentLevelID);
				if (currentLevelDiffcult != 0)
				{
					num = ((currentLevelDiffcult != 1) ? (num + 6) : (num + 4));
				}
				else
				{
					num += 2;
				}
			}
			else
			{
				string text10 = null;
				text10 = ((!Constants.isChinese) ? "besc_level_ss_already_get_en.png" : "besc_level_ss_already_get_zh.png");
				cCSprite11 = CCSprite.spriteWithSpriteFrameName(text10);
			}
		}
		else
		{
			cCSprite11 = CCSprite.spriteWithSpriteFrameName("besc_level_ss_reward_icon_no.png");
		}
		cCSprite11.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite11.position = new CCPoint(cCSprite10.position.x + cCSprite10.contentSize.width * 0.6f, cCSprite10.position.y);
		addChild(cCSprite11, zorderMax + 10);
		string text11 = null;
		text11 = ((!Constants.isChinese) ? "besc_level_ss_total_en.png" : "besc_level_ss_total_zh.png");
		CCSprite cCSprite12 = CCSprite.spriteWithSpriteFrameName(text11);
		cCSprite12.position = new CCPoint(cCSprite3.position.x, cCSprite10.position.y - cCSprite12.contentSize.height);
		addChild(cCSprite12, zorderMax + 10);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("", "GameImages/besc_level_ss_number", 18, 25, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas.position = new CCPoint(cCSprite12.position.x + cCSprite12.contentSize.width * 0.6f, cCSprite12.position.y);
		addChild(cCLabelAtlas, zorderMax + 10);
		// PC: economia offline: recompensas de primera vez x3 + premio por cada victoria.
		num = DemonDefencePC.OfflineEconomy.LevelReward(num, currentLevelDiffcult);
		cCLabelAtlas.setString(num.ToString());
		CCSprite cCSprite13 = CCSprite.spriteWithSpriteFrameName("besc_diamond.png");
		cCSprite13.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite13.position = new CCPoint(cCLabelAtlas.position.x + cCLabelAtlas.contentSize.width * 1.5f, cCLabelAtlas.position.y);
		addChild(cCSprite13, zorderMax + 10);
		DataTools.saveDataByKeyValue(2, DataTools.loadDataByKey(2) + num);
		int num2 = DataTools.loadDataByKey(100 + currentThemeID);
		if (num2 == currentLevelID)
		{
			if (currentLevelID == Constants.totalLevelsInOneTheme)
			{
				if (currentThemeID != Constants.totalTheme - 1)
				{
					int num3 = DataTools.loadDataByKey(0);
					if (currentThemeID == num3)
					{
						DataTools.saveDataByKeyValue(0, num3 + 1);
						DataTools.saveDataByKeyValue(1, DataTools.loadDataByKey(1) + 1);
					}
				}
			}
			else
			{
				DataTools.saveDataByKeyValue(100 + currentThemeID, currentLevelID + 1);
			}
		}
		string text12 = null;
		string text13 = null;
		string text14 = null;
		if (Constants.isChinese)
		{
			text12 = "besc_end_b_retry_zh_a.png";
			text13 = "besc_end_b_retry_zh_b.png";
			text14 = "besc_end_b_back_level_zh_a.png";
		}
		else
		{
			text12 = "besc_end_b_retry_en_a.png";
			text13 = "besc_end_b_retry_en_b.png";
			text14 = "besc_end_b_back_level_en_a.png";
		}
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text12), CCSprite.spriteWithSpriteFrameName(text13), this, pauseGameRetryCallBack);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text14), CCSprite.spriteWithSpriteFrameName(text14), this, pauseGameBackLevelCallBack);
		CCMenu cCMenu3 = CCMenu.menuWithItems(cCMenuItemSprite, cCMenuItemSprite2);
		cCMenu3.alignItemsHorizontally();
		cCMenu3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.15f);
		addChild(cCMenu3, zorderMax + 15);
	}

	public void showGameStartCountDown()
	{
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("game_start_2.png");
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(4f);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeCountDown);
		CCSequence action = (CCSequence)CCSequence.actions(cCDelayTime, cCCallFuncN);
		cCSprite.runAction(action);
		addChild(cCSprite, zorderMax - 1);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("game_start_1.png");
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		CCRotateBy action2 = CCRotateBy.actionWithDuration(1f, -360f);
		CCRepeat cCRepeat = CCRepeat.actionWithAction(action2, 3u);
		CCCallFuncN cCCallFuncN2 = CCCallFuncN.actionWithTarget(this, removeFromLayer);
		CCSequence action3 = (CCSequence)CCSequence.actions(cCRepeat, cCCallFuncN2);
		cCSprite2.runAction(action3);
		addChild(cCSprite2, zorderMax);
	}

	private void showGameStartCountDown1()
	{
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("game_start_3.png");
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 3; i++)
		{
			string pszName = "game_start_" + (i + 3) + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(1f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, playCountDownTime);
		CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(1f);
		CCSequence action = (CCSequence)CCSequence.actions(cCCallFunc, cCDelayTime);
		CCRepeat cCRepeat = CCRepeat.actionWithAction(action, 3u);
		CCSpawn cCSpawn = (CCSpawn)CCSpawn.actions(cCAnimate, cCRepeat);
		CCAnimation cCAnimation2 = CCAnimation.animation();
		CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("game_start_6.png");
		cCAnimation2.addFrame(pFrame2);
		cCAnimation2.setDelay(0.35f);
		CCAnimate cCAnimate2 = CCAnimate.actionWithAnimation(cCAnimation2);
		CCCallFunc cCCallFunc2 = CCCallFunc.actionWithTarget(this, playTimeGo);
		CCSpawn cCSpawn2 = (CCSpawn)CCSpawn.actions(cCAnimate2, cCCallFunc2);
		float num = 1f;
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, setGoDisplay);
		CCScaleTo cCScaleTo = CCScaleTo.actionWithDuration(num, 3f);
		CCFadeOut cCFadeOut = CCFadeOut.actionWithDuration(num);
		CCSpawn cCSpawn3 = (CCSpawn)CCSpawn.actions(cCScaleTo, cCFadeOut);
		CCCallFuncN cCCallFuncN2 = CCCallFuncN.actionWithTarget(this, removeFromLayer);
		CCSequence action2 = (CCSequence)CCSequence.actions(cCSpawn, cCSpawn2, cCCallFuncN, cCSpawn3, cCCallFuncN2);
		cCSprite.runAction(action2);
		addChild(cCSprite, zorderMax - 1);
	}

	private void setGoDisplay(CCNode node)
	{
		CCSprite cCSprite = (CCSprite)node;
		cCSprite.DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("game_start_6.png");
	}

	private void playCountDownTime()
	{
		M3AudioManager.shareInstance().playSound(3);
	}

	private void playTimeGo()
	{
		M3AudioManager.shareInstance().playSound(4);
	}

	private void showGameStartCountDown2(int pathId)
	{
		int num = directionArray.ElementAt(pathId);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("start_sign.png");
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("game_start_8.png");
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName("game_start_8.png");
		cCSprite3.visible = false;
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName("game_start_8.png");
		cCSprite4.visible = false;
		float x = currentLevelPathArray.ElementAt(pathId).ElementAt(0).x;
		float num2 = currentLevelPathArray.ElementAt(pathId).ElementAt(0).y + (float)CELL_HEIGHT * 0.25f;
		switch (num)
		{
		case 0:
			cCSprite2.position = new CCPoint(x, num2 + cCSprite2.contentSize.height);
			cCSprite2.rotation = 270f;
			cCSprite3.position = new CCPoint(x, num2 + cCSprite2.contentSize.height * 2f);
			cCSprite3.rotation = 270f;
			cCSprite4.position = new CCPoint(x, num2 + cCSprite2.contentSize.height * 3f);
			cCSprite4.rotation = 270f;
			break;
		case 1:
			cCSprite2.position = new CCPoint(x - cCSprite2.contentSize.width, num2);
			cCSprite2.rotation = 180f;
			cCSprite3.position = new CCPoint(x - cCSprite2.contentSize.width * 2f, num2);
			cCSprite3.rotation = 180f;
			cCSprite4.position = new CCPoint(x - cCSprite2.contentSize.width * 3f, num2);
			cCSprite4.rotation = 180f;
			break;
		case 2:
			cCSprite2.position = new CCPoint(x, num2 - cCSprite2.contentSize.height);
			cCSprite2.rotation = 90f;
			cCSprite3.position = new CCPoint(x, num2 - cCSprite2.contentSize.height * 2f);
			cCSprite3.rotation = 90f;
			cCSprite4.position = new CCPoint(x, num2 - cCSprite2.contentSize.height * 3f);
			cCSprite4.rotation = 90f;
			break;
		case 3:
			cCSprite2.position = new CCPoint(x + cCSprite2.contentSize.width, num2);
			cCSprite3.position = new CCPoint(x + cCSprite2.contentSize.width * 2f, num2);
			cCSprite4.position = new CCPoint(x + cCSprite2.contentSize.width * 3f, num2);
			break;
		}
		cCSprite.position = new CCPoint(x, num2);
		float num3 = 0.125f;
		uint times = 5u;
		CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(num3 * 3f);
		CCHide cCHide = CCHide.action();
		CCShow cCShow = CCShow.action();
		CCSequence action = (CCSequence)CCSequence.actions(cCDelayTime, cCHide, (CCFiniteTimeAction)cCDelayTime.copy(), cCShow);
		CCRepeat cCRepeat = CCRepeat.actionWithAction(action, times);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeFromLayer);
		CCSequence action2 = (CCSequence)CCSequence.actions(cCRepeat, cCCallFuncN);
		cCSprite2.runAction(action2);
		CCDelayTime cCDelayTime2 = CCDelayTime.actionWithDuration(num3);
		CCShow cCShow2 = CCShow.action();
		CCDelayTime cCDelayTime3 = CCDelayTime.actionWithDuration(num3 * 3f);
		CCHide cCHide2 = CCHide.action();
		CCSequence action3 = (CCSequence)CCSequence.actions(cCDelayTime3, cCHide2, (CCFiniteTimeAction)cCDelayTime3.copy(), (CCFiniteTimeAction)cCShow2.copy());
		CCRepeat cCRepeat2 = CCRepeat.actionWithAction(action3, times);
		CCCallFuncN cCCallFuncN2 = CCCallFuncN.actionWithTarget(this, removeFromLayer);
		CCSequence action4 = (CCSequence)CCSequence.actions(cCDelayTime2, cCShow2, cCRepeat2, cCCallFuncN2);
		cCSprite3.runAction(action4);
		CCDelayTime cCDelayTime4 = CCDelayTime.actionWithDuration(num3 * 2f);
		CCShow cCShow3 = CCShow.action();
		CCDelayTime cCDelayTime5 = CCDelayTime.actionWithDuration(num3 * 3f);
		CCHide cCHide3 = CCHide.action();
		CCSequence action5 = (CCSequence)CCSequence.actions(cCDelayTime5, cCHide3, (CCFiniteTimeAction)cCDelayTime5.copy(), (CCFiniteTimeAction)cCShow3.copy());
		CCRepeat cCRepeat3 = CCRepeat.actionWithAction(action5, times);
		CCCallFuncN cCCallFuncN3 = CCCallFuncN.actionWithTarget(this, removeFromLayer);
		CCSequence action6 = (CCSequence)CCSequence.actions(cCDelayTime4, cCShow3, cCRepeat3, cCCallFuncN3);
		cCSprite4.runAction(action6);
		addChild(cCSprite2, zorderMax - 2);
		addChild(cCSprite3, zorderMax - 2);
		addChild(cCSprite4, zorderMax - 2);
		addChild(cCSprite, zorderTowerSelecter - 100);
	}

	public void showGameStartCountDown3()
	{
		if (tileStus == null)
		{
			return;
		}
		for (int i = 0; i < tileStus.Count; i++)
		{
			MapCell mapCell = tileStus.ElementAt(i);
			if (mapCell != null && mapCell.type == MapCell.TYPE_NULL)
			{
				mapCell.gameStartShowCouldBuiding();
			}
		}
	}

	public void removeCountDown(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_PAUSE_MENU);
		cCMenu.isTouchEnabled = true;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_MENU_SHOW);
		cCMenu2.isTouchEnabled = true;
		isCouldTouch = true;
		m_bIsTouchEnabled = true;
		CCTouchDispatcher.sharedDispatcher().addTargetedDelegate(this, 0, bSwallowsTouches: true);
		loadCurrentWave(0f);
	}

	public void removeFromLayer(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}

	public bool setShootTarget(ToBeatObject t)
	{
		if (shootTarget == null)
		{
			shootTarget = t;
			M3AudioManager.shareInstance().playSound(12);
			return true;
		}
		if (!shootTarget.Equals(t))
		{
			shootTarget.removePoint();
			clearTarget();
			shootTarget = t;
			M3AudioManager.shareInstance().playSound(12);
			return true;
		}
		return false;
	}

	public void clearTarget()
	{
		shootTarget = null;
	}

	public void createEnemyCloud(float x, float y, int type)
	{
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("enemy_dead_cloud_0_0.png");
		cCSprite.position = new CCPoint(x, y);
		cCSprite.anchorPoint = new CCPoint(0.5f, 0.25f);
		if (DemonDefencePC.VfxParticleSystem.Enabled)
		{
			// PC: con particulas VFX en Alto/Ultra la nube original queda DEBAJO de la capa de particulas
			// (zorderTowerSelecter - 2) y casi transparente, para que no tape chispas, nucleo ni destello.
			cCSprite.Opacity = DemonDefencePC.VfxParticleSystem.OriginalCloudOpacity;
			addChild(cCSprite, zorderTowerSelecter - 4);
		}
		else
		{
			addChild(cCSprite, zorderMax);
		}
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 5; i++)
		{
			string pszName = "enemy_dead_cloud_0_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.12f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeFromLayer);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
		cCSprite.runAction(action);
	}

	public void createFish()
	{
		float x = fishPos % 12 * CELL_WIDTH + CELL_WIDTH / 2;
		float num = (float)((CELL_ROW - fishPos / 12) * CELL_HEIGHT) - (float)CELL_HEIGHT * 0.8f;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("lb_0.png");
		cCSprite.anchorPoint = new CCPoint(0.5f, 0f);
		cCSprite.position = new CCPoint(x, num);
		addChild(cCSprite, zOrderEnemyAdjust, fishTag);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("lb_0_l.png");
		cCSprite2.anchorPoint = new CCPoint(0.5f, 1f);
		cCSprite2.position = new CCPoint(x, num + cCSprite2.contentSize.height / 2f);
		// PC: el contador de vidas se dibuja por encima de la luz y las particulas (solo cambia el orden de dibujo).
		addChild(cCSprite2, zorderTowerSelecter - 1, fishLifeTag);
		CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(4f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, boyMoveCall);
		CCSequence action = (CCSequence)CCSequence.actions(cCDelayTime, cCCallFunc);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		cCSprite.runAction(action2);
	}

	public void boyMoveCall()
	{
		playBoyEffect();
	}

	public void playBoyEffect()
	{
		CCAnimation cCAnimation = CCAnimation.animation();
		int randomInlimit = Constants.getRandomInlimit(3);
		int num = 0;
		int num2 = 0;
		switch (randomInlimit)
		{
		case 1:
			num = 0;
			num2 = 11;
			break;
		case 2:
			num = 0;
			num2 = 3;
			break;
		default:
			num = 3;
			num2 = 11;
			break;
		}
		for (int i = num; i < num2; i++)
		{
			string pszName = "lb_0_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.12f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		uint times = (uint)(Constants.getRandomInlimit(2) + 1);
		CCRepeat action2 = CCRepeat.actionWithAction(action, times);
		CCSprite cCSprite = (CCSprite)getChildByTag(fishTag);
		cCSprite.runAction(action2);
	}

	public void checkFishCrash(bool isBoss)
	{
		M3AudioManager.shareInstance().playSound(10);
		if (isBoss)
		{
			fishBeAttack += 2;
		}
		else
		{
			fishBeAttack++;
		}
		if (fishBeAttack >= 10)
		{
			fishBeAttack = 10;
		}
		if (fishBeAttack == 10)
		{
			showLevelFailed();
			return;
		}
		CCSprite cCSprite = (CCSprite)getChildByTag(fishTag);
		CCSprite cCSprite2 = (CCSprite)getChildByTag(fishLifeTag);
		string pszName = "lb_" + fishBeAttack + ".png";
		string pszName2 = "lb_" + fishBeAttack + "_l.png";
		if (fishBeAttack == 1)
		{
			cCSprite.stopAllActions();
		}
		cCSprite.DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
		cCSprite2.DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
	}

	public void showLevelFailed()
	{
		isEnd = true;
		M3AudioManager.shareInstance().playSound(14);
		CCDirector.sharedDirector().pause();
		isCouldTouch = false;
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MENU_SHOW);
		cCMenu.isTouchEnabled = false;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_PAUSE_MENU);
		cCMenu2.isTouchEnabled = false;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("besc_level_end_bg.png");
		cCSprite.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		addChild(cCSprite, zorderMax + 10);
		string text = null;
		text = ((!Constants.isChinese) ? "besc_end_title_fail_en.png" : "besc_end_title_fail_zh.png");
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.9f);
		addChild(cCSprite2, zorderMax + 10);
		string text2 = null;
		text2 = ((!Constants.isChinese) ? "besc_end_fail_word_en.png" : "besc_end_fail_word_zh.png");
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(text2);
		cCSprite3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCSprite3, zorderMax + 10);
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string text6 = null;
		if (Constants.isChinese)
		{
			text3 = "besc_end_b_retry_zh_a.png";
			text4 = "besc_end_b_retry_zh_b.png";
			text5 = "besc_end_b_back_level_zh_a.png";
			text6 = "besc_end_b_back_level_zh_b.png";
		}
		else
		{
			text3 = "besc_end_b_retry_en_a.png";
			text4 = "besc_end_b_retry_en_b.png";
			text5 = "besc_end_b_back_level_en_a.png";
			text6 = "besc_end_b_back_level_en_b.png";
		}
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text3), CCSprite.spriteWithSpriteFrameName(text4), this, pauseGameRetryCallBack);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text5), CCSprite.spriteWithSpriteFrameName(text6), this, pauseGameBackLevelCallBack);
		CCMenu cCMenu3 = CCMenu.menuWithItems(cCMenuItemSprite, cCMenuItemSprite2);
		cCMenu3.alignItemsHorizontally();
		cCMenu3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.15f);
		addChild(cCMenu3, zorderMax + 15);
	}

	public int getGameDataValue(int idx)
	{
		if (idx >= ReadFile.shareReadFile().getDataArray().Count)
		{
			return -2;
		}
		return ReadFile.shareReadFile().getDataArray().ElementAt(idx);
	}

	public void checkEnemyDropDiamond(CCPoint pos)
	{
		// PC: economia offline (original: 1 entre 150).
		if (DemonDefencePC.OfflineEconomy.RollEnemyDrop(currentLevelDiffcult))
		{
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("diamond.png");
			cCSprite.position = new CCPoint(pos.x, pos.y);
			addChild(cCSprite, zorderMax);
			DemonDefencePC.DynamicLighting.TrackDiamond(cCSprite);
			CCNode childByTag = getChildByTag(TAG_DIAMOND_TOTAL);
			CCJumpBy cCJumpBy = CCJumpBy.actionWithDuration(1f, new CCPoint(0f, 0f), cCSprite.contentSize.height * 2f, 2u);
			CCMoveTo cCMoveTo = CCMoveTo.actionWithDuration(1.5f, new CCPoint(childByTag.position.x, childByTag.position.y));
			CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, diamondMoveOver);
			CCSequence action = (CCSequence)CCSequence.actions(cCJumpBy, cCMoveTo, cCCallFuncN);
			cCSprite.runAction(action);
		}
	}

	public void showGetCash(float x, float y, int value)
	{
		int num = 1;
		num = ((value < 100) ? 1 : ((value < 100 || value >= 1000) ? 3 : 2));
		string pszSpriteFrameName = "m" + num + ".png";
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		cCSprite.position = new CCPoint(x, y);
		addChild(cCSprite, zorderMax - 1);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("", "GameImages/money_text", 13, 20, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		float x2 = cCSprite.contentSize.height * 0.4f;
		cCLabelAtlas.position = new CCPoint(x2, cCSprite.contentSize.height / 2f);
		cCSprite.addChild(cCLabelAtlas, zorderMax);
		cCLabelAtlas.setString(value.ToString());
		CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(1.2f, new CCPoint(0f, (float)CELL_HEIGHT * 2f));
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeFromLayer);
		CCSequence action = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFuncN);
		cCSprite.runAction(action);
		currentCash += value;
		updateCashInfo();
	}

	public void checkClearAll()
	{
		if (currentLevelObject.Count == 0)
		{
			CCSprite cCSprite = null;
			cCSprite = ((!Constants.isChinese) ? CCSprite.spriteWithSpriteFrameName("clear_en.png") : CCSprite.spriteWithSpriteFrameName("clear_zh.png"));
			cCSprite.position = new CCPoint(screenSize.width / 2f, 0f - cCSprite.contentSize.height / 2f);
			addChild(cCSprite, 1000);
			CCMoveTo cCMoveTo = CCMoveTo.actionWithDuration(1f, new CCPoint(screenSize.width / 2f, cCSprite.contentSize.height));
			CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, showClearAll);
			CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(1f);
			CCSequence action = (CCSequence)CCSequence.actions(cCMoveTo, cCDelayTime, cCCallFuncN);
			cCSprite.runAction(action);
		}
	}

	public void showClearAll(CCNode node)
	{
		CCFadeOut cCFadeOut = CCFadeOut.actionWithDuration(1f);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, fadeOutClearAll);
		CCSequence action = (CCSequence)CCSequence.actions(cCFadeOut, cCCallFuncN);
		node.runAction(action);
	}

	public void fadeOutClearAll(CCNode node)
	{
		removeChild(node, cleanup: true);
	}

	public void creatHint()
	{
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("besc_mask.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width * 1.2f;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height * 1.2f;
		cCSprite.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCSprite, zorderMax + 1, TAG_MONSTER_HINT);
		string pszSpriteFrameName;
		string pszSpriteFrameName2;
		if (Constants.isChinese)
		{
			pszSpriteFrameName = "theme" + currentThemeID + "_hint_zh.png";
			pszSpriteFrameName2 = "hint_btn_zh.png";
		}
		else
		{
			pszSpriteFrameName = "theme" + currentThemeID + "_hint_en.png";
			pszSpriteFrameName2 = "hint_btn_en.png";
		}
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		addChild(cCSprite2, zorderMax + 2, TAG_MONSTER_HINT_BG);
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName2), null, this, hintSureCallback);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f - cCSprite2.contentSize.height / 2f + cCMenuItemSprite.contentSize.height / 2f);
		addChild(cCMenu, zorderMax + 3, TAG_HINT_BUTTON);
	}

	public void hintSureCallback(CCObject pSender)
	{
		DataTools.saveDataByKeyValue(500 + currentThemeID, 1);
		removeChildByTag(TAG_MONSTER_HINT, cleanup: true);
		removeChildByTag(TAG_MONSTER_HINT_BG, cleanup: true);
		removeChildByTag(TAG_HINT_BUTTON, cleanup: true);
		showGameStartCountDown();
		showGameStartCountDown1();
		for (int i = 0; i < directionArray.Count; i++)
		{
			showGameStartCountDown2(i);
		}
		showGameStartCountDown3();
	}
}
