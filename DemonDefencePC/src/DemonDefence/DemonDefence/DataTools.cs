using System;
using System.Text;

namespace DemonDefence;

internal class DataTools
{
	public const int DATA_THEME_UNLOCK = 0;

	public const int DATA_THEME_USER_CHOOSED = 1;

	public const int DATA_DIAMOND = 2;

	public const int DATA_DIFFCULT_CHOOSE = 4;

	public const int DATA_INIT_GAME_VALUE = 5;

	public const int DATA_SOUND_ENABEL = 6;

	public const int DATA_RATING_ENABEL = 7;

	public const int DATA_LAST_TOWER_CHOOSE = 8;

	public const int DATA_GAME_DATA_ADJUST_1_0_1 = 10;

	public const int DATA_GAME_DATA_ADJUST_1_2_0 = 11;

	public const int DATA_GAME_DATA_ADJUST_1_3_0 = 12;

	public const int DATA_GAME_DATA_ADJUST_1_4_0 = 13;

	public const int DATA_GAME_DATA_ADJUST_1_5_0 = 14;

	public const int DATA_GAME_DATA_ADJUST_1_6_0 = 15;

	public const int DATA_GAME_DATA_ADJUST_1_7_0 = 16;

	public const int DATA_GAME_DATA_ADJUST_1_8_0 = 17;

	public const int DATA_USER_TOWER_OWERN = 50;

	public const int DATA_LEVEL_UNLOCK = 100;

	public const int DATA_LEVEL_USER_CHOOSED = 200;

	public const int DATA_TOWER_SALE_STATUS = 300;

	public const int DATA_TOWER_LEVEL_STATUS = 400;

	public const int DATA_THEME_HINT_STATUS = 500;

	public const int DATA_THEME_0_EASY_REWARD_MONSTER_CLEAR = 1000100;

	public const int DATA_THEME_0_NORMAL_REWARD_MONSTER_CLEAR = 1000200;

	public const int DATA_THEME_0_HARD_REWARD_MONSTER_CLEAR = 1000300;

	public const int DATA_THEME_0_EASY_LEVEL_PASS = 1000400;

	public const int DATA_THEME_0_NORMAL_LEVEL_PASS = 1000500;

	public const int DATA_THEME_0_HARD_LEVEL_PASS = 1000600;

	public const int DATA_THEME_0_EASY_OBJECT_CLEAR = 1000700;

	public const int DATA_THEME_0_NORMAL_OBJECT_CLEAR = 1000800;

	public const int DATA_THEME_0_HARD_OBJECT_CLEAR = 1000900;

	public const int DATA_THEME_0_EASY_PERFECT = 1001000;

	public const int DATA_THEME_0_NORMAL_PERFECT = 1001100;

	public const int DATA_THEME_0_HARD_PERFECT = 1001200;

	public const int DATA_PROMO_GAME_1 = 5001001;

	public static void saveDataByKeyValue(int iKey, int iValue)
	{
		string pKey = "FireFlyGame" + iKey;
		byte[] bytes = Encoding.Unicode.GetBytes(iValue.ToString());
		string value = Convert.ToBase64String(bytes);
		CCUserDefault.sharedUserDefault().setStringForKey(pKey, value);
		CCUserDefault.sharedUserDefault().flush();
	}

	public static int loadDataByKey(int iKey)
	{
		string pKey = "FireFlyGame" + iKey;
		string stringForKey = CCUserDefault.sharedUserDefault().getStringForKey(pKey, "0");
		if (stringForKey.Length != 1)
		{
			byte[] array = Convert.FromBase64String(stringForKey);
			string s = Encoding.Unicode.GetString(array, 0, array.Length);
			return int.Parse(s);
		}
		return int.Parse(stringForKey);
	}

	public static int getMonsterClearData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		return loadDataByKey(diffcult switch
		{
			0 => 1000100 + 100000 * themeID + levelID, 
			1 => 1000200 + 100000 * themeID + levelID, 
			_ => 1000300 + 100000 * themeID + levelID, 
		});
	}

	public static void saveMonsterClearData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		saveDataByKeyValue(diffcult switch
		{
			0 => 1000100 + 100000 * themeID + levelID, 
			1 => 1000200 + 100000 * themeID + levelID, 
			_ => 1000300 + 100000 * themeID + levelID, 
		}, 1);
	}

	public static int getLevelPassData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		return loadDataByKey(diffcult switch
		{
			0 => 1000400 + 100000 * themeID + levelID, 
			1 => 1000500 + 100000 * themeID + levelID, 
			_ => 1000600 + 100000 * themeID + levelID, 
		});
	}

	public static void saveLevelPassData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		saveDataByKeyValue(diffcult switch
		{
			0 => 1000400 + 100000 * themeID + levelID, 
			1 => 1000500 + 100000 * themeID + levelID, 
			_ => 1000600 + 100000 * themeID + levelID, 
		}, 1);
	}

	public static int getObjectClearData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		return loadDataByKey(diffcult switch
		{
			0 => 1000700 + 100000 * themeID + levelID, 
			1 => 1000800 + 100000 * themeID + levelID, 
			_ => 1000900 + 100000 * themeID + levelID, 
		});
	}

	public static void saveObjectClearData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		saveDataByKeyValue(diffcult switch
		{
			0 => 1000700 + 100000 * themeID + levelID, 
			1 => 1000800 + 100000 * themeID + levelID, 
			_ => 1000900 + 100000 * themeID + levelID, 
		}, 1);
	}

	public static int getPerfectData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		return loadDataByKey(diffcult switch
		{
			0 => 1001000 + 100000 * themeID + levelID, 
			1 => 1001100 + 100000 * themeID + levelID, 
			_ => 1001200 + 100000 * themeID + levelID, 
		});
	}

	public static void savePerfectData(int themeID, int diffcult, int levelID)
	{
		int num = 0;
		saveDataByKeyValue(diffcult switch
		{
			0 => 1001000 + 100000 * themeID + levelID, 
			1 => 1001100 + 100000 * themeID + levelID, 
			_ => 1001200 + 100000 * themeID + levelID, 
		}, 1);
	}

	public static void saveLastTowerChoose(string towerChoose)
	{
		string pKey = "FireFlyGame" + 8;
		byte[] bytes = Encoding.Unicode.GetBytes(towerChoose);
		string value = Convert.ToBase64String(bytes);
		CCUserDefault.sharedUserDefault().setStringForKey(pKey, value);
		CCUserDefault.sharedUserDefault().flush();
	}

	public static string loadLastTowerChoose()
	{
		string pKey = "FireFlyGame" + 8;
		string stringForKey = CCUserDefault.sharedUserDefault().getStringForKey(pKey, "0");
		if (stringForKey.Equals("0"))
		{
			return "01";
		}
		byte[] array = Convert.FromBase64String(stringForKey);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}
}
