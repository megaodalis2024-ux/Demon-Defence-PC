using CocosDenshion;
using Microsoft.Xna.Framework.Media;

namespace DemonDefence;

internal class M3AudioManager
{
	public const int SOUND_MAIN_CLICK = 0;

	public const int SOUND_MAIN_UPDATE = 1;

	public const int SOUND_MAIN_CHOOSE = 2;

	public const int SOUND_GAME_COUNT_DOWN = 3;

	public const int SOUND_GAME_TIME_GO = 4;

	public const int SOUND_TOWER_CREATE = 5;

	public const int SOUND_TOWER_UPDATE = 6;

	public const int SOUND_TOWER_SELECT = 7;

	public const int SOUND_TOWER_SELL = 8;

	public const int SOUND_OBJECT_CRASH = 9;

	public const int SOUND_FISH_BE_HIT = 10;

	public const int SOUND_TOUCH_EEROR = 11;

	public const int SOUND_SET_TAGET = 12;

	public const int SOUND_WIN = 13;

	public const int SOUND_LOSE = 14;

	private static M3AudioManager instance;

	public static M3AudioManager shareInstance()
	{
		if (instance == null)
		{
			instance = new M3AudioManager();
			instance.init();
		}
		return instance;
	}

	private bool init()
	{
		SimpleAudioEngine.sharedEngine().preloadBackgroundMusic("Sound/mc_main_bg");
		return true;
	}

	public void playBackground()
	{
		if (MediaPlayer.GameHasControl && DataTools.loadDataByKey(6) == 1 && !SimpleAudioEngine.sharedEngine().isBackgroundMusicPlaying())
		{
			SimpleAudioEngine.sharedEngine().playBackgroundMusic("Sound/mc_main_bg", bLoop: true);
		}
	}

	public void stopBackground()
	{
		if (MediaPlayer.GameHasControl)
		{
			SimpleAudioEngine.sharedEngine().stopBackgroundMusic();
		}
	}

	public void pauseBackground()
	{
		if (MediaPlayer.GameHasControl)
		{
			SimpleAudioEngine.sharedEngine().pauseBackgroundMusic();
		}
	}

	public void resumeBackground()
	{
		if (MediaPlayer.GameHasControl && DataTools.loadDataByKey(6) == 1)
		{
			SimpleAudioEngine.sharedEngine().resumeBackgroundMusic();
		}
	}

	public void playSound(int num)
	{
		string pszFilePath = null;
		switch (num)
		{
		case 0:
			pszFilePath = "Sound/ad_menu";
			break;
		case 1:
			pszFilePath = "Sound/ad_update";
			break;
		case 2:
			pszFilePath = "Sound/mc_main_choose";
			break;
		case 3:
			pszFilePath = "Sound/mc_game_count_down";
			break;
		case 4:
			pszFilePath = "Sound/mc_game_time_go";
			break;
		case 5:
			pszFilePath = "Sound/mc_TowerBulid";
			break;
		case 6:
			pszFilePath = "Sound/ad_update";
			break;
		case 7:
			pszFilePath = "Sound/mc_TowerSelect";
			break;
		case 8:
			pszFilePath = "Sound/mc_TowerSell";
			break;
		case 9:
			pszFilePath = "Sound/mc_object_bomb";
			break;
		case 11:
			pszFilePath = "Sound/mc_select_error";
			break;
		case 12:
			pszFilePath = "Sound/mc_set_taget";
			break;
		case 13:
			pszFilePath = "Sound/ad_success";
			break;
		case 14:
			pszFilePath = "Sound/ad_lose";
			break;
		case 10:
			pszFilePath = "Sound/mc_fish_be_hit";
			break;
		}
		if (DataTools.loadDataByKey(6) == 1)
		{
			SimpleAudioEngine.sharedEngine().playEffect(pszFilePath);
		}
	}

	public void playBigSkill(int mid)
	{
		string pszFilePath = "Sound/big_skill_" + mid;
		if (DataTools.loadDataByKey(6) == 1)
		{
			SimpleAudioEngine.sharedEngine().playEffect(pszFilePath);
		}
	}

	public void playMonsterDeadEffect(int mid)
	{
		string pszFilePath = "Sound/ad_guai_" + mid;
		if (DataTools.loadDataByKey(6) == 1)
		{
			SimpleAudioEngine.sharedEngine().playEffect(pszFilePath);
		}
	}

	public void playTowerEffect(int mid)
	{
		string pszFilePath = "Sound/ad_ta_" + mid;
		if (DataTools.loadDataByKey(6) == 1)
		{
			SimpleAudioEngine.sharedEngine().playEffect(pszFilePath);
		}
	}
}
