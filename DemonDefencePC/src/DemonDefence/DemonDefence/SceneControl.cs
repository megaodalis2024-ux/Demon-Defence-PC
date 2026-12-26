using cocos2d;

namespace DemonDefence;

internal class SceneControl
{
	public static int ID_SCENE_MAIN = 0;

	public static int ID_SCENE_THEME = 1;

	public static int ID_SCENE_LEVEL = 2;

	public static int ID_SCENE_STORE = 3;

	public static int ID_SCENE_TOWERCHOOSE = 4;

	public static int ID_SCENE_DIFCHOOSE = 5;

	public static int ID_SCENE_GAME = 6;

	public static int ID_SCENE_SHOP = 7;

	public static int ID_SCENE_HELP = 8;

	public static bool isInBattle = false;

	public static int inSceneId = -1;

	public static void goToThemeChoose()
	{
		CCScene pScene = ThemeChoose.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = false;
	}

	public static void gotoPromo()
	{
	}

	public static void goToLevelChoose()
	{
		CCScene pScene = LevelChoose.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = false;
	}

	public static void goToMain()
	{
		CCScene pScene = MainMenu.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = false;
	}

	public static void goToStore()
	{
		CCScene pScene = Store.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = false;
	}

	public static void goToTowerChoose()
	{
		CCScene pScene = TowerChoose.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = false;
	}

	public static void goToDiffcultChoose()
	{
		CCScene pScene = DiffcultChoose.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = false;
	}

	public static void goToBattle()
	{
		CCScene pScene = BattleScene.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = true;
	}

	public static void goToHelp()
	{
		CCScene pScene = HelpScene.scene();
		CCDirector.sharedDirector().replaceScene(pScene);
		isInBattle = false;
	}
}
