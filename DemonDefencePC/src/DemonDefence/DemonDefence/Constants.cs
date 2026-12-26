using System;
using OpenXLive.Payment;
using cocos2d;

namespace DemonDefence;

internal class Constants
{
	public static bool isChinese = false;

	public static int TOWER_MAXLEVEL = 3;

	public static int totalTowerCount = 21;

	public static int totalLevelsInOneTheme = 9;

	public static int totalTheme = 10;

	public static Product chooseProduct;

	public static int enterStoreCount = 0;

	public static int[] towerSalePrice = new int[22]
	{
		0, 0, 10, 20, 50, 100, 100, 100, 120, 150,
		150, 200, 250, 300, 400, 500, 500, 500, 500, 800,
		1000, 1000
	};

	public static float[] info_attack_percent = new float[21]
	{
		0.33f, 0.16f, 0.7f, 0.52f, 0.02f, 0.47f, 0.25f, 0.35f, 0.02f, 0.62f,
		0.42f, 0.02f, 0.75f, 0.68f, 0.57f, 0.25f, 0.62f, 0.65f, 0.85f, 0.8f,
		0.34f
	};

	public static float[] info_speed_percent = new float[21]
	{
		0.83f, 0.62f, 0.11f, 0.31f, 0.02f, 0.36f, 0.36f, 1f, 0.02f, 0.28f,
		0.5f, 0.02f, 0.2f, 0.5f, 0.28f, 0.25f, 0.28f, 0.21f, 0.05f, 0.31f,
		0.31f
	};

	public static float[] info_range_percent = new float[21]
	{
		0.48f, 0.34f, 0.65f, 0.28f, 0.02f, 0.5f, 0.35f, 0.35f, 0.02f, 0.4f,
		0.32f, 0.02f, 0.67f, 0.58f, 0.87f, 0.27f, 1f, 0.38f, 1f, 0.34f,
		0.28f
	};

	public static int[] tower_bullet_speed = new int[21]
	{
		800, 600, 1200, 300, 0, 400, 600, 100, 0, 350,
		350, 0, 240, 600, 600, 700, 400, 100, 100, 1200,
		1200
	};

	public static int[] tower_bullet_frames = new int[21]
	{
		1, 1, 1, 2, 0, 1, 1, 4, 0, 1,
		1, 0, 4, 1, 1, 1, 3, 4, 4, 1,
		1
	};

	public static int[] tower_bullet_effect_frames = new int[21]
	{
		2, 2, 2, 2, 0, 2, 2, 2, 0, 2,
		2, 0, 2, 2, 2, 4, 2, 2, 2, 2,
		2
	};

	public static int enemyDataParam = 9;

	public static int[][] towerPrice = new int[21][]
	{
		new int[8] { 100, 80, 160, 208, 220, 384, 300, 624 },
		new int[8] { 150, 120, 180, 264, 220, 440, 270, 656 },
		new int[8] { 150, 120, 200, 280, 250, 480, 300, 720 },
		new int[8] { 200, 160, 250, 360, 300, 600, 350, 880 },
		new int[2] { 800, 480 },
		new int[8] { 250, 200, 300, 440, 400, 760, 500, 1160 },
		new int[8] { 200, 160, 250, 360, 300, 600, 350, 880 },
		new int[8] { 200, 160, 250, 360, 300, 600, 350, 880 },
		new int[2] { 800, 0 },
		new int[8] { 300, 200, 450, 460, 650, 780, 900, 1200 },
		new int[2] { 900, 300 },
		new int[2] { 1000, 500 },
		new int[8] { 800, 640, 1000, 1440, 1200, 2400, 1500, 3600 },
		new int[8] { 300, 240, 500, 640, 800, 1280, 1000, 2080 },
		new int[8] { 500, 400, 700, 960, 1000, 1760, 1200, 2720 },
		new int[8] { 500, 400, 500, 800, 500, 1200, 500, 1600 },
		new int[8] { 500, 400, 600, 880, 800, 1520, 1000, 2320 },
		new int[8] { 800, 400, 1000, 880, 1500, 2640, 2000, 4240 },
		new int[2] { 3000, 2400 },
		new int[8] { 1000, 800, 1000, 1600, 1500, 2800, 1500, 4000 },
		new int[2] { 500, 400 }
	};

	public static float effect_value_range = 1.2f;

	public static float effect_value_speed = 1.2f;

	public static int[][] towerBaseAttack;

	public static float[][] towerBaseSpeed;

	public static float[][] towerBaseRange;

	public static float[] towerAttackFramesCount;

	public static string getTowerNameById(int id)
	{
		string result = null;
		switch (id)
		{
		case 1:
			result = "tower_bottle";
			break;
		case 2:
			result = "tower_shit";
			break;
		case 3:
			result = "tower_snipe";
			break;
		case 4:
			result = "tower_lz";
			break;
		case 5:
			result = "TAA_0";
			break;
		case 6:
			result = "tower_arrow";
			break;
		case 7:
			result = "tower_iceStar";
			break;
		case 8:
			result = "tower_ball";
			break;
		case 9:
			result = "tower_piggy";
			break;
		case 10:
			result = "tower_star";
			break;
		case 11:
			result = "tower_dice";
			break;
		case 12:
			result = "tower_ufo";
			break;
		case 13:
			result = "tower_roket";
			break;
		case 14:
			result = "tower_mushroom";
			break;
		case 15:
			result = "tower_mortar";
			break;
		case 16:
			result = "tower_hippocampus";
			break;
		case 17:
			result = "tower_lantern";
			break;
		case 18:
			result = "tower_bigball";
			break;
		case 19:
			result = "tower_evil";
			break;
		case 20:
			result = "tower_cuttle";
			break;
		case 21:
			result = "tower_skeleton";
			break;
		}
		return result;
	}

	public static int ParmValue(string key)
	{
		if (key.Equals("emVerySlow"))
		{
			return 50;
		}
		if (key.Equals("emSlow"))
		{
			return 65;
		}
		if (key.Equals("emNormal"))
		{
			return 85;
		}
		if (key.Equals("emFast"))
		{
			return 110;
		}
		if (key.Equals("emSuper"))
		{
			return 135;
		}
		if (key.Equals("DC_EN"))
		{
			return 16;
		}
		if (key.Equals("DC_ES"))
		{
			return 25;
		}
		if (key.Equals("DC_SN"))
		{
			return 50;
		}
		if (key.Equals("DC_SS"))
		{
			return 100;
		}
		if (key.Equals("DC_BD"))
		{
			return 80;
		}
		if (key.Equals("DC_BC"))
		{
			return 120;
		}
		if (key.Equals("DC_BB"))
		{
			return 160;
		}
		if (key.Equals("DC_BA"))
		{
			return 200;
		}
		if (key.Equals("DC_BS"))
		{
			return 250;
		}
		if (key.Equals("etVerySlow"))
		{
			return 32;
		}
		if (key.Equals("etSlow"))
		{
			return 16;
		}
		if (key.Equals("etNormal"))
		{
			return 8;
		}
		if (key.Equals("etFast"))
		{
			return 4;
		}
		if (key.Equals("etVeryFast"))
		{
			return 2;
		}
		if (key.Equals("etWave"))
		{
			return 2;
		}
		if (key.Equals("etBWave"))
		{
			return 1;
		}
		if (key.Equals("etBWaveBoss"))
		{
			return 2;
		}
		if (key.Equals("etWaveSpecal"))
		{
			return 3;
		}
		return 0;
	}

	public static bool isLucky(float probability)
	{
		if (probability <= 0f || probability > 100f)
		{
			return false;
		}
		Random random = new Random(Guid.NewGuid().GetHashCode());
		int num = random.Next(0, 100);
		if ((float)num < probability)
		{
			return true;
		}
		return false;
	}

	public static bool isLuckyEx(int pro, int baseValue)
	{
		int seed = (int)DateTime.Now.Ticks;
		int num = new Random(seed).Next() % baseValue;
		if (num < pro)
		{
			return true;
		}
		return false;
	}

	public static bool checkSpriteContainPoint(CCSprite sprite, CCPoint point)
	{
		CCSize contentSize = sprite.contentSize;
		CCPoint anchorPoint = sprite.anchorPoint;
		CCPoint cCPoint = new CCPoint(sprite.position.x - anchorPoint.x * contentSize.width, sprite.position.y - anchorPoint.y * contentSize.height);
		CCRect rect = new CCRect(cCPoint.x, cCPoint.y, contentSize.width, contentSize.height);
		return CCRect.CCRectContainsPoint(rect, point);
	}

	public static CCRect getSpriteRectBySizePosition(CCPoint point, CCSize size)
	{
		CCPoint cCPoint = new CCPoint(point.x - size.width / 2f, point.y - size.height / 2f);
		return new CCRect(cCPoint.x, cCPoint.y, size.width, size.height);
	}

	public static CCRect getSpriteTextureRect(CCSprite sprite)
	{
		CCSize contentSize = sprite.contentSize;
		CCPoint anchorPoint = sprite.anchorPoint;
		CCPoint cCPoint = new CCPoint(sprite.position.x - anchorPoint.x * contentSize.width, sprite.position.y - anchorPoint.y * contentSize.height);
		return new CCRect(cCPoint.x, cCPoint.y, contentSize.width, contentSize.height);
	}

	public static CCRect getSpriteRect(CCSprite sprite)
	{
		CCSize contentSize = sprite.contentSize;
		CCPoint anchorPoint = sprite.anchorPoint;
		CCPoint cCPoint = new CCPoint(sprite.position.x - anchorPoint.x * contentSize.width, sprite.position.y - anchorPoint.y * contentSize.height);
		return new CCRect(cCPoint.x, cCPoint.y, contentSize.width, contentSize.height);
	}

	public static int getAngle(CCPoint p1, CCPoint p2)
	{
		return (int)(Math.Atan2(p1.y - p2.y, p2.x - p1.x) / Math.PI * 180.0);
	}

	public static int getAngle2(CCPoint p1, CCPoint p2)
	{
		int num = (int)(Math.Atan2(p1.y - p2.y, p2.x - p1.x) / Math.PI * 180.0);
		if (num >= 0)
		{
			return num;
		}
		return 360 + num;
	}

	public static int getRandomInlimit(int maxlimit)
	{
		int seed = (int)DateTime.Now.Ticks;
		return new Random(seed).Next() % maxlimit;
	}

	public static void ratingGame()
	{
		if (!CCUserDefault.sharedUserDefault().getBoolForKey("is_rating", defaultValue: false))
		{
			DataTools.saveDataByKeyValue(2, DataTools.loadDataByKey(2) + 10);
		}
		CCUserDefault.sharedUserDefault().setBoolForKey("is_rating", value: true);
		CCUserDefault.sharedUserDefault().flush();
	}

	static Constants()
	{
		int[][] array = new int[21][]
		{
			new int[4] { 10, 18, 27, 38 },
			new int[4] { 2, 4, 6, 8 },
			new int[4] { 30, 90, 180, 300 },
			new int[4] { 13, 30, 50, 100 },
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		int[] array2 = new int[1];
		array[4] = array2;
		array[5] = new int[4] { 30, 45, 60, 80 };
		array[6] = new int[4] { 5, 10, 15, 20 };
		array[7] = new int[4] { 4, 12, 20, 30 };
		int[] array3 = new int[1];
		array[8] = array3;
		array[9] = new int[4] { 35, 65, 110, 180 };
		array[10] = new int[1] { 60 };
		int[] array4 = new int[1];
		array[11] = array4;
		array[12] = new int[4] { 36, 110, 220, 420 };
		array[13] = new int[4] { 30, 80, 200, 320 };
		array[14] = new int[4] { 20, 50, 90, 140 };
		array[15] = new int[4] { 5, 10, 15, 20 };
		array[16] = new int[4] { 25, 55, 100, 180 };
		array[17] = new int[4] { 50, 100, 170, 250 };
		array[18] = new int[1] { 300 };
		array[19] = new int[4] { 50, 190, 280, 560 };
		array[20] = new int[1] { 50 };
		towerBaseAttack = array;
		float[][] array5 = new float[21][]
		{
			new float[4] { 0.7f, 0.5f, 0.3f, 0.3f },
			new float[4] { 0.7f, 0.6f, 0.5f, 0.4f },
			new float[4] { 2.3f, 2.3f, 2.3f, 2.3f },
			new float[4] { 1.2f, 1.1f, 0.9f, 0.8f },
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		float[] array6 = new float[1];
		array5[4] = array6;
		array5[5] = new float[4] { 1f, 0.9f, 0.8f, 0.7f };
		array5[6] = new float[4] { 1f, 0.9f, 0.8f, 0.7f };
		array5[7] = new float[4] { 0.25f, 0.25f, 0.25f, 0.25f };
		float[] array7 = new float[1];
		array5[8] = array7;
		array5[9] = new float[4] { 1.5f, 1.3f, 1.1f, 0.9f };
		array5[10] = new float[1] { 0.5f };
		float[] array8 = new float[1];
		array5[11] = array8;
		array5[12] = new float[4] { 1.6f, 1.5f, 1.4f, 1.3f };
		array5[13] = new float[4] { 0.5f, 0.5f, 0.5f, 0.5f };
		array5[14] = new float[4] { 1.3f, 1.2f, 1f, 0.9f };
		array5[15] = new float[4] { 1f, 1f, 1f, 1f };
		array5[16] = new float[4] { 1.3f, 1.2f, 1f, 0.9f };
		array5[17] = new float[4] { 1.2f, 1.2f, 1.2f, 1.2f };
		array5[18] = new float[1] { 4f };
		array5[19] = new float[4] { 1.5f, 1.3f, 1f, 0.8f };
		array5[20] = new float[1] { 0.8f };
		towerBaseSpeed = array5;
		float[][] array9 = new float[21][]
		{
			new float[4] { 2.1f, 2.5f, 2.5f, 2.9f },
			new float[4] { 2f, 2f, 2f, 2f },
			new float[4] { 2.9f, 2.9f, 3.5f, 3.9f },
			new float[4] { 1.7f, 1.7f, 1.7f, 1.7f },
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		float[] array10 = new float[1];
		array9[4] = array10;
		array9[5] = new float[4] { 2f, 2.3f, 2.6f, 3f };
		array9[6] = new float[4] { 1.5f, 1.7f, 1.9f, 2.1f };
		array9[7] = new float[4] { 1.5f, 1.7f, 1.9f, 2.1f };
		float[] array11 = new float[1];
		array9[8] = array11;
		array9[9] = new float[4] { 1.5f, 1.8f, 2.1f, 2.4f };
		array9[10] = new float[1] { 2f };
		array9[11] = new float[1] { 1f };
		array9[12] = new float[4] { 4f, 4f, 4f, 4f };
		array9[13] = new float[4] { 2f, 2.5f, 3f, 3.5f };
		array9[14] = new float[4] { 5.2f, 5.2f, 5.2f, 5.2f };
		array9[15] = new float[4] { 1.6f, 1.6f, 1.6f, 1.6f };
		array9[16] = new float[4] { 16f, 16f, 16f, 16f };
		array9[17] = new float[4] { 1.4f, 1.7f, 2f, 2.3f };
		array9[18] = new float[1] { 10f };
		array9[19] = new float[4] { 1.5f, 1.5f, 2f, 2f };
		array9[20] = new float[1] { 1.7f };
		towerBaseRange = array9;
		towerAttackFramesCount = new float[21]
		{
			4f, 4f, 3f, 4f, 0f, 3f, 4f, 4f, 0f, 4f,
			3f, 4f, 2f, 2f, 4f, 4f, 4f, 3f, 5f, 6f,
			3f
		};
	}
}
