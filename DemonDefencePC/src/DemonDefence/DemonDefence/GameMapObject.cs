using System;
using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class GameMapObject : ToBeatObject
{
	public float x;

	public float y;

	public float width;

	public float height;

	public int objectCash;

	public int towerDrop;

	public int towerType;

	public int towerLevel;

	/// <summary>PC: numero de dibujo dentro del mundo (0..9), para saber donde apoya su sombra.</summary>
	internal int pcObjectId = -1;

	private List<int> toweList;

	public override bool init()
	{
		base.init();
		sprite = null;
		type = 2;
		toweList = new List<int>();
		return true;
	}

	public static GameMapObject create()
	{
		GameMapObject gameMapObject = new GameMapObject();
		gameMapObject.init();
		return gameMapObject;
	}

	public void createSprite(float x, float y, float w, float h, int id, int cash, int life)
	{
		this.x = x;
		this.y = y;
		width = w;
		height = h;
		currentHealth = life;
		maxHealth = life;
		objectCash = cash;
		pcObjectId = id;
		string pszSpriteFrameName = "object" + id + ".png";
		sprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		addChild(sprite);
		createLifeBar();
	}

	public override void createLifeBar()
	{
		lifeBar = LifeBar.create();
		lifeBar.createSpirte();
		lifeBar.position = new CCPoint(0f, sprite.contentSize.height * 0.6f);
		lifeBar.visible = false;
		addChild(lifeBar, 1);
	}

	public void addNewCellObjectCell()
	{
		for (int i = 0; (float)i < height / (float)(BattleScene.CELL_HEIGHT + 1); i++)
		{
			for (int j = 0; (float)j < width / (float)(BattleScene.CELL_WIDTH + 1); j++)
			{
				int num = (int)(x / (float)BattleScene.CELL_WIDTH + (float)j);
				int num2 = (int)(y / (float)BattleScene.CELL_HEIGHT + (float)i);
				int num3 = (7 - num2) * 12 + num;
				if (num3 < 0 || num3 >= BattleScene.instance().tileStus.Count)
				{
					continue; // PC: objeto que sobresale del mapa
				}
				if (toweList.Count > 0 && Constants.isLucky(towerDrop))
				{
					int count = toweList.Count;
					int seed = (int)DateTime.Now.Ticks;
					int index = new Random(seed).Next() % count;
					int id = toweList.ElementAt(index);
					BattleScene.instance().createTowerById(id, num3, towerLevel);
				}
				else
				{
					BattleScene.instance().insertNewMapCellInMap(num3);
				}
			}
		}
	}

	public void setTowerDropInfo(int drop, int type, int level, string id)
	{
		towerDrop = drop;
		towerType = type;
		towerLevel = level;
		if (towerDrop != 0)
		{
			for (int i = 0; i < towerType; i++)
			{
				string s = id.Substring(i * 2, 2);
				int item = int.Parse(s);
				toweList.Add(item);
			}
		}
	}

	public bool checkIsInObject(float x, float y)
	{
		if (x > this.x && x < this.x + width && y > this.y && y < this.y + height)
		{
			return true;
		}
		return false;
	}

	public override void hurt(float damage)
	{
		lifeBar.show();
		base.hurt(damage);
		if (currentHealth == 0f)
		{
			addNewCellObjectCell();
			BattleScene.instance().currentLevelObject.Remove(this);
			// PC: explosion de la roca/objeto con chispas fisicas, esquirlas, humo y destello.
			DemonDefencePC.VfxParticleSystem.OnObjectDestroyed(this);
			BattleScene.instance().createEnemyCloud(position.x, position.y, 0);
			BattleScene.instance().showGetCash(position.x, position.y, objectCash);
			M3AudioManager.shareInstance().playSound(9);
			removeAllChildrenWithCleanup(cleanup: true);
			removeFromParentAndCleanup(cleanup: true);
			if (isShowPointing)
			{
				BattleScene.instance().clearTarget();
			}
			BattleScene.instance().checkClearAll();
		}
	}
}
