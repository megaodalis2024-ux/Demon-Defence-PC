using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class TowerSelecter : CCNode
{
	public int showType;

	public static int createShow = 0;

	public static int updateShow = 1;

	public static int specialShow = 2;

	private Tower selectedTower;

	private CCSprite update_a_base;

	private CCSprite update_b_base;

	private CCSprite sellBase;

	private List<CCSprite> towerForBuildingArray;

	private static int tag_update_price = 1000;

	private static int tag_sell_price = 1001;

	private static int currentTowerUpdatePrice = 0;

	private static int currentTowerSellPrice = 0;

	public static TowerSelecter create()
	{
		TowerSelecter towerSelecter = new TowerSelecter();
		towerSelecter.init();
		return towerSelecter;
	}

	public bool init()
	{
		towerForBuildingArray = new List<CCSprite>();
		showType = -1;
		update_a_base = null;
		update_b_base = null;
		sellBase = null;
		selectedTower = null;
		return true;
	}

	public void createSpriteNullCell(int site)
	{
		M3AudioManager.shareInstance().playSound(7);
		showType = createShow;
		float num = 0f;
		int count = TowerChoose.selectedTowerToBattle.Count;
		for (int i = 0; i < count; i++)
		{
			int num2 = TowerChoose.selectedTowerToBattle.ElementAt(i);
			string pszSpriteFrameName = Constants.getTowerNameById(num2) + "_icon_1.png";
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
			cCSprite.userData = num2;
			towerForBuildingArray.Add(cCSprite);
			string pszSpriteFrameName2 = Constants.getTowerNameById(num2) + "_icon_0.png";
			CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName2);
			cCSprite2.userData = num2;
			towerForBuildingArray.Add(cCSprite2);
			if (i == 0)
			{
				num = cCSprite2.contentSize.width;
			}
		}
		float num3 = BattleScene.CELL_WIDTH / 4;
		float num4 = (float)count * num + (float)(count - 1) * num3;
		float num5 = site % 12 * BattleScene.CELL_WIDTH;
		float num6 = (float)(BattleScene.CELL_WIDTH * 12) - num5;
		float num7 = 0f;
		if (num4 / 2f > num5)
		{
			num7 = 0f;
		}
		else
		{
			num7 = ((!(num4 / 2f > num6)) ? ((0f - num4) / 2f) : (0f - num4));
		}
		for (int j = 0; j < towerForBuildingArray.Count; j += 2)
		{
			int num8 = (int)(num7 + (float)(j / 2 % count) * num3 + (float)(j / 2 % count) * num);
			int num9 = 0;
			CCSprite cCSprite3 = towerForBuildingArray.ElementAt(j);
			cCSprite3.position = new CCPoint(num8, num9);
			CCSprite cCSprite4 = towerForBuildingArray.ElementAt(j + 1);
			cCSprite4.position = new CCPoint(num8, num9);
			int num10 = (int)cCSprite3.userData;
			int num11 = Constants.towerPrice[num10 - 1][0];
			if (BattleScene.currentCash >= num11)
			{
				cCSprite3.visible = true;
				cCSprite4.visible = false;
			}
			else
			{
				cCSprite3.visible = false;
				cCSprite4.visible = true;
			}
			addChild(cCSprite3);
			addChild(cCSprite4);
		}
		scheduleUpdate();
	}

	public void createSpriteByTower(int site, Tower tower)
	{
		M3AudioManager.shareInstance().playSound(7);
		showType = updateShow;
		selectedTower = tower;
		bool flag = selectedTower.towerLevel == 3;
		string text = null;
		string text2 = null;
		text2 = ((!Constants.isChinese) ? "upgrade_max_en.png" : "upgrade_max_zh.png");
		text = ((!flag) ? "update_a_base.png" : text2);
		string text3 = null;
		text3 = ((!flag) ? "update_b_base.png" : text2);
		update_a_base = CCSprite.spriteWithSpriteFrameName(text);
		update_b_base = CCSprite.spriteWithSpriteFrameName(text3);
		sellBase = CCSprite.spriteWithSpriteFrameName("sell_base.png");
		float width = update_a_base.contentSize.width;
		float num = width * 0.75f;
		update_a_base.position = new CCPoint(0f, num);
		update_b_base.position = new CCPoint(0f, num);
		sellBase.position = new CCPoint(0f, 0f - num);
		if (site < 23)
		{
			update_a_base.position = new CCPoint(num, 0f);
			update_b_base.position = new CCPoint(num, 0f);
		}
		else
		{
			switch (site)
			{
			case 84:
				sellBase.position = new CCPoint(num, 0f);
				break;
			case 23:
				update_a_base.position = new CCPoint(0f - num, 0f);
				update_b_base.position = new CCPoint(0f - num, 0f);
				break;
			case 95:
				sellBase.position = new CCPoint(0f - num, 0f);
				break;
			default:
				if (site / 12 == 7)
				{
					sellBase.position = new CCPoint(num, 0f);
				}
				break;
			}
		}
		currentTowerSellPrice = selectedTower.getSellPrice();
		if (!flag)
		{
			currentTowerUpdatePrice = selectedTower.getUpdatePrice();
			CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("", "GameImages/price_number", 10, 15, '0');
			cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
			cCLabelAtlas.position = new CCPoint(update_a_base.position.x - update_a_base.contentSize.width * 0.1f, update_a_base.position.y - update_a_base.contentSize.height * 0.25f);
			cCLabelAtlas.setString(currentTowerUpdatePrice.ToString());
			addChild(cCLabelAtlas, 1, tag_update_price);
		}
		CCLabelAtlas cCLabelAtlas2 = CCLabelAtlas.labelWithString("", "GameImages/price_number", 10, 15, '0');
		cCLabelAtlas2.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas2.position = new CCPoint(sellBase.position.x - sellBase.contentSize.width * 0.1f, sellBase.position.y - sellBase.contentSize.height * 0.25f);
		cCLabelAtlas2.setString(currentTowerSellPrice.ToString());
		addChild(cCLabelAtlas2, 1, tag_update_price);
		if (BattleScene.currentCash >= currentTowerUpdatePrice || flag)
		{
			update_a_base.visible = true;
			update_b_base.visible = false;
		}
		else
		{
			update_a_base.visible = false;
			update_b_base.visible = true;
		}
		addChild(update_a_base);
		addChild(update_b_base);
		addChild(sellBase);
		scheduleUpdate();
	}

	public void createSpriteBySpicialTower(int site, Tower tower)
	{
		M3AudioManager.shareInstance().playSound(7);
		showType = specialShow;
		selectedTower = tower;
		sellBase = CCSprite.spriteWithSpriteFrameName("sell_base.png");
		int sellPrice = selectedTower.getSellPrice();
		float width = sellBase.contentSize.width;
		float num = width * 0.75f;
		sellBase.position = new CCPoint(0f, 0f - num);
		switch (site)
		{
		case 84:
			sellBase.position = new CCPoint(num, 0f);
			break;
		case 95:
			sellBase.position = new CCPoint(0f - num, 0f);
			break;
		default:
			if (site / 12 == 7)
			{
				sellBase.position = new CCPoint(num, 0f);
			}
			break;
		}
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("", "GameImages/price_number", 10, 15, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas.position = new CCPoint(sellBase.position.x - sellBase.contentSize.width * 0.1f, sellBase.position.y - sellBase.contentSize.height * 0.25f);
		cCLabelAtlas.setString(sellPrice.ToString());
		addChild(cCLabelAtlas, 1, tag_sell_price);
		addChild(sellBase);
		scheduleUpdate();
	}

	public int towerSelecterTouchnullCell(CCPoint point)
	{
		CCPoint point2 = convertToNodeSpace(point);
		for (int i = 0; i < towerForBuildingArray.Count; i++)
		{
			CCSprite cCSprite = towerForBuildingArray.ElementAt(i);
			if (cCSprite.visible && Constants.checkSpriteContainPoint(cCSprite, point2) && i % 2 == 0)
			{
				return (int)cCSprite.userData;
			}
		}
		return 0;
	}

	public int towerSelecterTouchTower(CCPoint point)
	{
		CCPoint point2 = convertToNodeSpace(point);
		if (update_a_base.visible && Constants.checkSpriteContainPoint(update_a_base, point2))
		{
			selectedTower = null;
			return 1;
		}
		if (sellBase.visible && Constants.checkSpriteContainPoint(sellBase, point2))
		{
			selectedTower = null;
			return 4;
		}
		return 0;
	}

	public int towerSelecterTouchSpicial(CCPoint point)
	{
		CCPoint point2 = convertToNodeSpace(point);
		if (sellBase.visible && Constants.checkSpriteContainPoint(sellBase, point2))
		{
			selectedTower = null;
			return 4;
		}
		return 0;
	}

	public override void update(float dt)
	{
		if (showType == createShow)
		{
			for (int i = 0; i < towerForBuildingArray.Count; i += 2)
			{
				CCSprite cCSprite = towerForBuildingArray.ElementAt(i);
				CCSprite cCSprite2 = towerForBuildingArray.ElementAt(i + 1);
				int num = (int)cCSprite.userData;
				int num2 = Constants.towerPrice[num - 1][0];
				if (BattleScene.currentCash >= num2)
				{
					cCSprite.visible = true;
					cCSprite2.visible = false;
				}
				else
				{
					cCSprite.visible = false;
					cCSprite2.visible = true;
				}
			}
		}
		else if (showType == updateShow && update_a_base != null && update_b_base != null)
		{
			if (BattleScene.currentCash >= currentTowerUpdatePrice)
			{
				update_a_base.visible = true;
				update_b_base.visible = false;
			}
			else
			{
				update_a_base.visible = false;
				update_b_base.visible = true;
			}
		}
		else if (selectedTower != null && selectedTower.towerID == 9)
		{
			int sellPrice = selectedTower.getSellPrice();
			if (sellPrice != currentTowerSellPrice)
			{
				currentTowerSellPrice = sellPrice;
				CCLabelAtlas cCLabelAtlas = (CCLabelAtlas)getChildByTag(tag_sell_price);
				cCLabelAtlas.setString(currentTowerSellPrice.ToString());
			}
		}
	}
}
