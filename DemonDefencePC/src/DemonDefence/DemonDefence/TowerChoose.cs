using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.GamerServices;
using OpenXLive;
using OpenXLive.Forms;
using OpenXLive.Payment;
using cocos2d;

namespace DemonDefence;

internal class TowerChoose : CCLayer
{
	private const int table_view_tag = 1000;

	private const int slider_tag = 1001;

	private const int table_view_cell_pic_tag = 1002;

	private const int total_account_diamond_tag = 1003;

	private const int layer_switch_menu_tag = 1005;

	private const int shop_menu_Tag = 1006;

	private const int shop_mask_tag = 1007;

	private const int shop_bg_tag = 1008;

	private const int shop_close = 1010;

	private const int shop_net_loading = 1011;

	private const int shop_whole_menu_a = 1012;

	private const int shop_whole_menu_b = 1013;

	private const int tower_pic_choose_aready_word_tag = 2000;

	private const int fight_cell_base_tag = 3000;

	private const int fight_cell_tower_tag = 4000;

	private const int info_bg_tag = 5000;

	private const int info_close = 5001;

	private const int info_icon_tag = 5002;

	private const int info_intro_tag = 5003;

	private const int info_attack_tag = 5004;

	private const int info_range_tag = 5005;

	private const int info_speed_tag = 5006;

	private const int info_pross_attack_base_tag = 5007;

	private const int info_pross_range_base_tag = 5008;

	private const int info_pross_speed_base_tag = 5009;

	private const int info_pross_attack = 5010;

	private const int info_pross_range = 5011;

	private const int info_pross_speed = 5012;

	private const int info_menu_tag = 5013;

	private const int info_mask_tag = 5014;

	private const int layer_noTouch_tag = 5015;

	private const int kc_cell_tag = 5050;

	private const int kc_lock = 5100;

	private const int fightTowerNumMax = 7;

	private const int fightTowerRow = 2;

	private const int fightTowerCol = 5;

	public static List<int> selectedTowerToBattle;

	public static List<int> lastBattleTowerChoose;

	private List<int> unBuyTowerList;

	private string tower_choose_pic_name = "twch_tower_pic_";

	private float cell_startX;

	private float totalSlideWidth;

	private float slideOrgX;

	private List<CCTableViewCell> list;

	private List<int> towerChoosed;

	private List<int> availableTower;

	private CCSize screenSize;

	private CCSize tableViewCellSize;

	private bool isTouchScroll;

	private CCPoint lastPoint;

	private CCPoint startTouchPoint;

	private float lastChoosePostion;

	private int fightTowerOwern;

	private Currency currentcy;

	private IList<PaymentProvider> providers;

	private IList<Product> products => XLivePayment.CurrentService.Market.ActiveProducts;

	public static CCScene scene()
	{
		CCScene cCScene = CCScene.node();
		CCLayer child = instance();
		cCScene.addChild(child);
		return cCScene;
	}

	public static CCLayer instance()
	{
		TowerChoose towerChoose = new TowerChoose();
		towerChoose.init();
		return towerChoose;
	}

	public override bool init()
	{
		try
		{
			if (XLivePayment.IsValid)
			{
				currentcy = XLivePayment.CurrentService.Currencies.FirstOrDefault((Currency c) => c.Name == "CNY");
				if (!Constants.isChinese)
				{
					currentcy = XLivePayment.CurrentService.Currencies.FirstOrDefault((Currency c) => c.Name == "USD");
				}
				if (XLivePayment.CurrentService.Market.ActiveProducts.Count == 0)
				{
					XLivePayment.CurrentService.Market.GetAcitveProducts((object obj, AsyncEventArgs e) =>
					{
						if (e.Result.ReturnValue)
						{
							for (int i = 0; i < products.Count; i++)
							{
								_ = products[i];
							}
						}
					});
				}
			}
		}
		catch (Exception)
		{
		}
		SceneControl.inSceneId = SceneControl.ID_SCENE_TOWERCHOOSE;
		isTouchEnabled = true;
		CCTouchDispatcher.sharedDispatcher().addTargetedDelegate(this, 0, bSwallowsTouches: true);
		screenSize = CCDirector.sharedDirector().getWinSize();
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/ui_bg", "GameImages/images/ui_bg");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/towerChoose", "GameImages/images/towerChoose");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/shopList", "GameImages/images/shopList");
		DemonDefencePC.BattlePreloader.WarmBattleAndMenuAsync(
			DataTools.loadDataByKey(1),
			selectedTowerToBattle,
			"GameImages/images/ui_bg",
			"GameImages/images/diffultChoose");
		if (Constants.isChinese)
		{
			CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/store_info_zh", "GameImages/images/store_info_zh");
		}
		else
		{
			CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/store_info_en", "GameImages/images/store_info_en");
		}
		list = new List<CCTableViewCell>();
		cell_startX = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("twch_wd_bg.png").Rect.size.width;
		float height = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("twch_tower_pic_0.png").Rect.size.height;
		tableViewCellSize = new CCSize((screenSize.width - cell_startX) / 5f, height);
		if (lastBattleTowerChoose == null)
		{
			lastBattleTowerChoose = new List<int>();
			string text = DataTools.loadLastTowerChoose();
			for (int num = 0; num < text.Length; num += 2)
			{
				string s = text.Substring(num, 2);
				int item = short.Parse(s);
				lastBattleTowerChoose.Add(item);
			}
		}
		towerChoosed = new List<int>();
		for (int num2 = 0; num2 < 7; num2++)
		{
			towerChoosed.Add(-1);
		}
		fightTowerOwern = DataTools.loadDataByKey(50);
		selectedTowerToBattle = new List<int>();
		unBuyTowerList = new List<int>();
		availableTower = new List<int>();
		for (int num3 = 0; num3 < Constants.totalTowerCount; num3++)
		{
			int num4 = DataTools.loadDataByKey(300 + num3 + 1);
			if (num4 == 1)
			{
				availableTower.Add(num3 + 1);
			}
			else
			{
				unBuyTowerList.Add(num3 + 1);
			}
		}
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("ui_bg.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.anchorPoint = new CCPoint(0f, 0f);
		addChild(cCSprite, 0);
		string text2 = null;
		text2 = ((!Constants.isChinese) ? "twch_title_en.png" : "twch_title_zh.png");
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(text2);
		cCSprite2.anchorPoint = new CCPoint(0.5f, 1f);
		cCSprite2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.995f);
		addChild(cCSprite2, 1);
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName("twch_diamond.png");
		cCSprite3.position = new CCPoint(screenSize.width * 0.875f, screenSize.height * 0.96f);
		addChild(cCSprite3, 2);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString(DataTools.loadDataByKey(2).ToString(), "GameImages/store_diamond_text", 15, 29, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas.position = new CCPoint(cCSprite3.position.x + cCSprite3.contentSize.width * 0.65f, cCSprite3.position.y);
		addChild(cCLabelAtlas, 2, 1003);
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName("twch_wd_bg.png");
		cCSprite4.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite4.position = new CCPoint(0f, screenSize.height * 0.7f);
		addChild(cCSprite4, 2);
		string text3 = null;
		text3 = ((!Constants.isChinese) ? "twch_wd_bx_en.png" : "twch_wd_bx_zh.png");
		CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName(text3);
		cCSprite5.position = new CCPoint(cCSprite4.position.x + cCSprite4.contentSize.width * 0.45f, cCSprite4.position.y);
		addChild(cCSprite5, 2);
		CCSprite cCSprite6 = CCSprite.spriteWithSpriteFrameName("twch_wd_bg.png");
		cCSprite6.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite6.position = new CCPoint(0f, screenSize.height * 0.35f);
		addChild(cCSprite6, 2);
		string text4 = null;
		text4 = ((!Constants.isChinese) ? "twch_wd_cz_en.png" : "twch_wd_cz_zh.png");
		CCSprite cCSprite7 = CCSprite.spriteWithSpriteFrameName(text4);
		cCSprite7.position = new CCPoint(cCSprite6.position.x + cCSprite6.contentSize.width * 0.45f, cCSprite6.position.y);
		addChild(cCSprite7, 3);
		float num5 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("twch_cell_null.png").Rect.size.width * 0.75f;
		float num6 = (screenSize.width - cell_startX - num5 * 5f) / 6f;
		float num7 = num5 * 0.75f * 0.05f;
		float num8 = cCSprite6.position.y + (num7 * 0.5f + num5 / 2f);
		for (int num9 = 0; num9 < 2; num9++)
		{
			for (int num10 = 0; num10 < 5 && num9 * 5 + num10 < 7; num10++)
			{
				if (num9 * 5 + num10 >= fightTowerOwern)
				{
					string text5 = null;
					string text6 = null;
					if (Constants.isChinese)
					{
						text5 = "kc_" + (num9 * 5 + num10) + "_zh_normal.png";
						text6 = "kc_" + (num9 * 5 + num10) + "_zh_sel.png";
					}
					else
					{
						text5 = "kc_" + (num9 * 5 + num10) + "_en_normal.png";
						text6 = "kc_" + (num9 * 5 + num10) + "_en_sel.png";
					}
					CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text5), CCSprite.spriteWithSpriteFrameName(text6), this, cellButtonClick);
					cCMenuItemSprite.anchorPoint = new CCPoint(0f, 0.5f);
					CCMenu cCMenu = CCMenu.node();
					cCMenu.addChild(cCMenuItemSprite, 0, 5050);
					cCMenu.position = new CCPoint(cell_startX + (float)num10 * num5 + (float)num10 * num6, num8 - (float)num9 * (num7 + num5));
					addChild(cCMenu, 4, 5050 + (num9 * 5 + num10));
					cCMenuItemSprite.userData = num9 * 5 + num10;
					if (fightTowerOwern == 5 && num9 * 5 + num10 == 6)
					{
						CCSprite cCSprite8 = CCSprite.spriteWithSpriteFrameName("twch_lock.png");
						cCSprite8.position = new CCPoint(cell_startX + (float)num10 * num5 + (float)num10 * num6 + num5 / 2f, num8 - (float)num9 * (num7 + num5));
						addChild(cCSprite8, 5, 5100);
						cCMenuItemSprite.Enabled = false;
					}
				}
				CCSprite cCSprite9 = CCSprite.spriteWithSpriteFrameName("twch_cell_null.png");
				cCSprite9.scale = 0.75f;
				cCSprite9.anchorPoint = new CCPoint(0f, 0.5f);
				cCSprite9.position = new CCPoint(cell_startX + (float)num10 * num5 + (float)num10 * num6, num8 - (float)num9 * (num7 + num5));
				addChild(cCSprite9, 3, 3000 + (num9 * 5 + num10));
			}
		}
		string text7 = null;
		string text8 = null;
		if (Constants.isChinese)
		{
			text7 = "twch_button_back_zh.png";
			text8 = "twch_button_next_zh.png";
		}
		else
		{
			text7 = "twch_button_back_en.png";
			text8 = "twch_button_next_en.png";
		}
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text7), CCSprite.spriteWithSpriteFrameName(text7), this, backButtonCallBack);
		CCMenuItemSprite cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text8), CCSprite.spriteWithSpriteFrameName(text8), this, nextButtonCallBack);
		CCMenu cCMenu2 = CCMenu.menuWithItems(cCMenuItemSprite2, cCMenuItemSprite3);
		cCMenu2.alignItemsHorizontallyWithPadding(screenSize.width * 0.5f);
		cCMenu2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.07f);
		addChild(cCMenu2, 1, 1005);
		createTableView();
		CCMenuItemSprite cCMenuItemSprite4 = null;
		cCMenuItemSprite4 = ((!Constants.isChinese) ? CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("button_buy_en.png"), null, this, showShop) : CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("button_buy_zh.png"), null, this, showShop));
		CCMenu cCMenu3 = CCMenu.menuWithItems(cCMenuItemSprite4);
		cCMenu3.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu3.position = new CCPoint(screenSize.width / 2f, screenSize.height * 0.07f);
		addChild(cCMenu3, 1, 1006);
		// PC: sin tienda de pago real. El boton "Buy Gems" se oculta (un menu oculto no recibe toques).
		cCMenu3.visible = false;
		CCSprite cCSprite10 = CCSprite.spriteWithSpriteFrameName("twch_scrollBar_out.png");
		cCSprite10.position = new CCPoint(screenSize.width * 0.52f, screenSize.height * 0.6f);
		addChild(cCSprite10, 2);
		CCSprite cCSprite11 = CCSprite.spriteWithSpriteFrameName("twch_scrollBar_inner.png");
		cCSprite11.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite11.position = new CCPoint(cCSprite10.position.x - cCSprite10.contentSize.width / 2f, cCSprite10.position.y);
		addChild(cCSprite11, 2, 1001);
		slideOrgX = cCSprite11.position.x;
		totalSlideWidth = cCSprite10.contentSize.width - cCSprite11.contentSize.width;
		if (availableTower.Count <= fightTowerOwern)
		{
			for (int num11 = 0; num11 < availableTower.Count; num11++)
			{
				int num12 = availableTower.ElementAt(num11);
				int num13 = DataTools.loadDataByKey(300 + num12);
				if (num13 == 1)
				{
					pickTheTower(num11);
				}
			}
		}
		else if (lastBattleTowerChoose.Count == 0)
		{
			pickTheTower(0);
		}
		else
		{
			for (int num14 = 0; num14 < lastBattleTowerChoose.Count; num14++)
			{
				int num15 = lastBattleTowerChoose.ElementAt(num14);
				for (int num16 = 0; num16 < availableTower.Count; num16++)
				{
					int num17 = availableTower.ElementAt(num16);
					if (num17 == num15)
					{
						pickTheTower(num16);
						break;
					}
				}
			}
		}
		schedule(updataGems, 1f);
		return true;
	}

	public void updataGems(float f)
	{
		CCLabelAtlas cCLabelAtlas = (CCLabelAtlas)getChildByTag(1003);
		cCLabelAtlas.setString(DataTools.loadDataByKey(2).ToString());
	}

	private void cellButtonClick(CCObject obj)
	{
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)obj;
		int num = (int)cCMenuItemSprite.userData;
		int num2 = DataTools.loadDataByKey(2);
		int num3 = 0;
		num3 = ((num != 5) ? 2000 : 1000);
		if (DataTools.loadDataByKey(50) == num && num2 >= num3)
		{
			num2 -= num3;
			DataTools.saveDataByKeyValue(2, num2);
			CCLabelAtlas cCLabelAtlas = (CCLabelAtlas)getChildByTag(1003);
			cCLabelAtlas.setString(DataTools.loadDataByKey(2).ToString());
			CCMenu cCMenu = (CCMenu)getChildByTag(5050 + num);
			cCMenu.removeFromParentAndCleanup(cleanup: true);
			fightTowerOwern++;
			DataTools.saveDataByKeyValue(50, fightTowerOwern);
			if (num == 5)
			{
				CCSprite cCSprite = (CCSprite)getChildByTag(5100);
				cCSprite.removeFromParentAndCleanup(cleanup: true);
				CCMenu cCMenu2 = (CCMenu)getChildByTag(5050 + num + 1);
				CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu2.getChildByTag(5050);
				cCMenuItemSprite2.Enabled = true;
			}
		}
	}

	private void createTableView()
	{
		for (int i = 0; i < Constants.totalTowerCount; i++)
		{
			if (i >= availableTower.Count)
			{
				int index = i - availableTower.Count;
				int num = unBuyTowerList.ElementAt(index);
				CCTableViewCell cCTableViewCell = new CCTableViewCell();
				cCTableViewCell.setSize(new CCSize(tableViewCellSize.width, tableViewCellSize.height));
				CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("twch_tower_pic_" + (num - 1) + "_dk.png");
				cCSprite.anchorPoint = new CCPoint(0.5f, 0.5f);
				cCSprite.position = new CCPoint(cCTableViewCell.contentSize.width / 2f, cCTableViewCell.contentSize.height / 2f);
				cCTableViewCell.addChild(cCSprite);
				cCTableViewCell.anchorPoint = new CCPoint(0.5f, 0.5f);
				cCTableViewCell.position = new CCPoint(cell_startX * 0.8f + cCTableViewCell.contentSize.width * (float)i + cCTableViewCell.contentSize.width / 2f, screenSize.height * 0.75f);
				addChild(cCTableViewCell, 1);
				list.Add(cCTableViewCell);
			}
			else
			{
				int num2 = availableTower.ElementAt(i);
				CCTableViewCell cCTableViewCell2 = new CCTableViewCell();
				cCTableViewCell2.setSize(new CCSize(tableViewCellSize.width, tableViewCellSize.height));
				CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(tower_choose_pic_name + (num2 - 1) + ".png");
				cCSprite2.anchorPoint = new CCPoint(0.5f, 0.5f);
				cCSprite2.position = new CCPoint(cCTableViewCell2.contentSize.width / 2f, cCTableViewCell2.contentSize.height / 2f);
				cCTableViewCell2.addChild(cCSprite2);
				cCTableViewCell2.anchorPoint = new CCPoint(0.5f, 0.5f);
				cCTableViewCell2.position = new CCPoint(cell_startX * 0.8f + cCTableViewCell2.contentSize.width * (float)i + cCTableViewCell2.contentSize.width / 2f, screenSize.height * 0.75f);
				addChild(cCTableViewCell2, 1);
				string text = null;
				text = ((!Constants.isChinese) ? "twch_pic_already_en.png" : "twch_pic_already_zh.png");
				CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(text);
				cCSprite3.anchorPoint = new CCPoint(0.5f, 0.5f);
				cCSprite3.position = new CCPoint(cCSprite2.position.x, cCSprite2.position.y);
				cCSprite3.Opacity = 230;
				cCTableViewCell2.addChild(cCSprite3, 1, 2000);
				cCSprite3.visible = false;
				cCTableViewCell2.userData = false;
				list.Add(cCTableViewCell2);
			}
		}
		lastChoosePostion = screenSize.width - tableViewCellSize.width / 2f;
	}

	/// <summary>PC: rueda del raton sobre la lista de torres. notches &gt; 0 = hacia el principio.</summary>
	public void pcScroll(int notches)
	{
		if (list == null || list.Count == 0 || isTouchScroll || getChildByTag(5015) != null)
		{
			return;
		}
		float range = tableViewCellSize.width * (float)(Constants.totalTowerCount - 5);
		if (range <= 0f)
		{
			return;
		}
		CCTableViewCell first = list.ElementAt(0);
		CCTableViewCell last = list.ElementAt(list.Count - 1);
		float leftLimit = cell_startX * 0.8f + first.contentSize.width / 2f;
		float dx = notches * tableViewCellSize.width;
		if (last.position.x + dx < lastChoosePostion)
		{
			dx = lastChoosePostion - last.position.x;
		}
		if (first.position.x + dx > leftLimit)
		{
			dx = leftLimit - first.position.x;
		}
		for (int i = 0; i < list.Count; i++)
		{
			CCTableViewCell cell = list.ElementAt(i);
			cell.stopAllActions();
			cell.position = new CCPoint(cell.position.x + dx, cell.position.y);
		}
		float scrolled = Math.Clamp(0f - (first.position.x - tableViewCellSize.width), 0f, range);
		CCNode slider = getChildByTag(1001);
		slider.position = new CCPoint(slideOrgX + scrolled * totalSlideWidth / range, slider.position.y);
	}

	public override bool ccTouchBegan(CCTouch touch, CCEvent event_)
	{
		CCPoint cCPoint = CCDirector.sharedDirector().convertToGL(touch.locationInView(touch.view()));
		startTouchPoint = new CCPoint(cCPoint.x, cCPoint.y);
		if (!isTouchScroll && cCPoint.y <= screenSize.height * 0.75f + tableViewCellSize.height / 2f && cCPoint.y >= screenSize.height * 0.7f - tableViewCellSize.height / 2f)
		{
			isTouchScroll = true;
			lastPoint = new CCPoint(cCPoint.x, cCPoint.y);
		}
		return base.ccTouchBegan(touch, event_);
	}

	public override void ccTouchMoved(CCTouch touch, CCEvent event_)
	{
		CCPoint cCPoint = CCDirector.sharedDirector().convertToGL(touch.locationInView(touch.view()));
		float num = tableViewCellSize.width * (float)(Constants.totalTowerCount - 5);
		if (num > 0f)
		{
			float num2 = 0f - (list.ElementAt(0).position.x - tableViewCellSize.width);
			if (num2 >= num)
			{
				num2 = num;
			}
			else if (0f - num2 >= 0f)
			{
				num2 = 0f;
			}
			float num3 = num2 * totalSlideWidth / num;
			CCNode childByTag = getChildByTag(1001);
			childByTag.position = new CCPoint(slideOrgX + num3, childByTag.position.y);
		}
		if (isTouchScroll)
		{
			for (int i = 0; i < list.Count; i++)
			{
				CCTableViewCell cCTableViewCell = list.ElementAt(i);
				cCTableViewCell.position = new CCPoint(cCTableViewCell.position.x + (cCPoint.x - lastPoint.x), cCTableViewCell.position.y);
			}
			lastPoint = new CCPoint(cCPoint.x, cCPoint.y);
		}
		base.ccTouchMoved(touch, event_);
	}

	public override void ccTouchEnded(CCTouch touch, CCEvent event_)
	{
		CCPoint cCPoint = CCDirector.sharedDirector().convertToGL(touch.locationInView(touch.view()));
		isTouchScroll = false;
		CCTableViewCell cCTableViewCell = list.ElementAt(0);
		CCTableViewCell cCTableViewCell2 = list.ElementAt(list.Count - 1);
		if (cCTableViewCell.position.x > cell_startX * 0.8f + cCTableViewCell.contentSize.width / 2f)
		{
			CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.25f, new CCPoint(cell_startX * 0.8f + cCTableViewCell.contentSize.width / 2f - cCTableViewCell.position.x, 0f));
			for (int i = 0; i < list.Count; i++)
			{
				CCTableViewCell cCTableViewCell3 = list.ElementAt(i);
				cCTableViewCell3.runAction((CCAction)cCMoveBy.copy());
			}
		}
		else if (cCTableViewCell2.position.x < lastChoosePostion)
		{
			CCMoveBy cCMoveBy2 = CCMoveBy.actionWithDuration(0.25f, new CCPoint(lastChoosePostion - cCTableViewCell2.position.x, 0f));
			for (int j = 0; j < list.Count; j++)
			{
				CCTableViewCell cCTableViewCell4 = list.ElementAt(j);
				cCTableViewCell4.runAction((CCAction)cCMoveBy2.copy());
			}
		}
		if (Math.Abs(startTouchPoint.x - cCPoint.x) <= 10f && Math.Abs(startTouchPoint.y - cCPoint.y) <= 10f)
		{
			for (int k = 0; k < list.Count; k++)
			{
				CCTableViewCell cCTableViewCell5 = list.ElementAt(k);
				CCRect rect = new CCRect(cCTableViewCell5.position.x - cCTableViewCell5.contentSize.width / 2f, cCTableViewCell5.position.y - cCTableViewCell5.contentSize.height / 2f, cCTableViewCell5.contentSize.width, cCTableViewCell5.contentSize.height);
				if (!CCRect.CCRectContainsPoint(rect, cCPoint))
				{
					continue;
				}
				if (k < availableTower.Count)
				{
					if (!checkTowerAlreadyChoose(k))
					{
						pickTheTower(k);
					}
				}
				else
				{
					showBuyInfo(k - availableTower.Count);
				}
				break;
			}
		}
		base.ccTouchEnded(touch, event_);
	}

	private void showBuyInfo(int touchIndex)
	{
		int num = unBuyTowerList.ElementAt(touchIndex);
		NoTouchLayer child = NoTouchLayer.create();
		addChild(child, 1000, 5015);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("shop_mask.png");
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite.scaleX = screenSize.width;
		cCSprite.scaleY = screenSize.height;
		addChild(cCSprite, 4, 5014);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("info_bg.png");
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite2.scale = 1.15f;
		addChild(cCSprite2, 5, 5000);
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shopClose_a.png"), CCSprite.spriteWithSpriteFrameName("shopClose_b.png"), this, buyInfoCloseCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.48f, cCSprite2.position.y + cCSprite2.contentSize.height * 0.48f);
		cCMenu.kCCMenuTouchPriority = -200000;
		addChild(cCMenu, 5, 5001);
		string pszSpriteFrameName = "twch_tower_pic_" + (num - 1) + ".png";
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		cCSprite3.scale = 0.7f;
		cCSprite3.position = new CCPoint(cCSprite2.position.x - cCSprite2.contentSize.width * 0.38f, cCSprite2.position.y + cCSprite2.contentSize.height * 0.3f);
		addChild(cCSprite3, 5, 5002);
		string pszSpriteFrameName2 = "info_tower_" + (num - 1) + "_mess.png";
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName2);
		cCSprite4.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.15f, cCSprite3.position.y);
		addChild(cCSprite4, 5, 5003);
		CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName("info_attack.png");
		cCSprite5.position = new CCPoint(cCSprite3.position.x + cCSprite3.contentSize.width * 0.4f, cCSprite3.position.y - cCSprite3.contentSize.height * 0.58f);
		cCSprite5.scale = 1.5f;
		addChild(cCSprite5, 5, 5004);
		CCSprite cCSprite6 = CCSprite.spriteWithSpriteFrameName("info_range.png");
		cCSprite6.position = new CCPoint(cCSprite5.position.x, cCSprite5.position.y - cCSprite5.contentSize.height * 2.3f);
		cCSprite6.scale = 1.5f;
		addChild(cCSprite6, 5, 5005);
		CCSprite cCSprite7 = CCSprite.spriteWithSpriteFrameName("info_speed.png");
		cCSprite7.position = new CCPoint(cCSprite6.position.x, cCSprite6.position.y - cCSprite6.contentSize.height * 2.3f);
		cCSprite7.scale = 1.5f;
		addChild(cCSprite7, 5, 5006);
		CCSprite cCSprite8 = CCSprite.spriteWithSpriteFrameName("info_outer.png");
		cCSprite8.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.1f, cCSprite5.position.y);
		addChild(cCSprite8, 5, 5007);
		CCSprite cCSprite9 = CCSprite.spriteWithSpriteFrameName("info_outer.png");
		cCSprite9.position = new CCPoint(cCSprite8.position.x, cCSprite6.position.y);
		addChild(cCSprite9, 5, 5008);
		CCSprite cCSprite10 = CCSprite.spriteWithSpriteFrameName("info_outer.png");
		cCSprite10.position = new CCPoint(cCSprite8.position.x, cCSprite7.position.y);
		addChild(cCSprite10, 5, 5009);
		CCSprite cCSprite11 = CCSprite.spriteWithSpriteFrameName("info_inner.png");
		CCSprite cCSprite12 = CCSprite.spriteWithFile("GameImages/info_inner", new CCRect(0f, 0f, cCSprite11.contentSize.width * Constants.info_attack_percent[num - 1], cCSprite11.contentSize.height));
		cCSprite12.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite12.position = new CCPoint(cCSprite8.position.x - cCSprite8.contentSize.width * 0.5f, cCSprite8.position.y);
		addChild(cCSprite12, 5, 5010);
		CCSprite cCSprite13 = CCSprite.spriteWithFile("GameImages/info_inner", new CCRect(0f, 0f, cCSprite11.contentSize.width * Constants.info_range_percent[num - 1], cCSprite11.contentSize.height));
		cCSprite13.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite13.position = new CCPoint(cCSprite9.position.x - cCSprite9.contentSize.width * 0.5f, cCSprite9.position.y);
		addChild(cCSprite13, 5, 5011);
		CCSprite cCSprite14 = CCSprite.spriteWithFile("GameImages/info_inner", new CCRect(0f, 0f, cCSprite11.contentSize.width * Constants.info_speed_percent[num - 1], cCSprite11.contentSize.height));
		cCSprite14.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite14.position = new CCPoint(cCSprite10.position.x - cCSprite10.contentSize.width * 0.5f, cCSprite10.position.y);
		addChild(cCSprite14, 5, 5012);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("info_button_buy.png"), CCSprite.spriteWithSpriteFrameName("info_button_buy_b.png"), this, buyButtonClickCallBack);
		cCMenuItemSprite2.userData = num;
		CCMenu cCMenu2 = CCMenu.node();
		cCMenu2.addChild(cCMenuItemSprite2);
		cCMenu2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu2.position = new CCPoint(cCSprite2.position.x, cCSprite2.position.y - cCSprite2.contentSize.height * 0.4f);
		cCMenu2.kCCMenuTouchPriority = -200000;
		addChild(cCMenu2, 5, 5013);
	}

	public void buyButtonClickCallBack(CCObject obj)
	{
		unscheduleAllSelectors();
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)obj;
		int num = (int)cCMenuItemSprite.userData;
		int num2 = Constants.towerSalePrice[num - 1];
		int num3 = DataTools.loadDataByKey(2);
		if (num3 >= num2)
		{
			NoTouchLayer noTouchLayer = (NoTouchLayer)getChildByTag(5015);
			if (noTouchLayer != null)
			{
				noTouchLayer.removeNoTouch();
				removeChildByTag(5015, cleanup: true);
			}
			lastBattleTowerChoose.Clear();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < towerChoosed.Count; i++)
			{
				int num4 = towerChoosed.ElementAt(i);
				if (num4 != -1)
				{
					int num5 = availableTower.ElementAt(num4);
					selectedTowerToBattle.Add(num5);
					lastBattleTowerChoose.Add(num5);
					if (num < 10)
					{
						stringBuilder.Append("0" + num5);
					}
					else
					{
						stringBuilder.Append(num5);
					}
				}
			}
			DataTools.saveLastTowerChoose(stringBuilder.ToString());
			M3AudioManager.shareInstance().playSound(1);
			DataTools.saveDataByKeyValue(2, num3 - num2);
			DataTools.saveDataByKeyValue(300 + num, 1);
			removeAllChildrenWithCleanup(cleanup: true);
			m_bIsTouchEnabled = false;
			CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
			CCSpriteFrameCache.purgeSharedSpriteFrameCache();
			CCDirector.sharedDirector().purgeCachedData();
			SceneControl.goToTowerChoose();
		}
		else
		{
			buyInfoCloseCallBack(null);
			showShop(null);
		}
	}

	/// <summary>PC: en lugar de la tienda de diamantes con dinero real, explica como conseguirlos jugando.</summary>
	private void showShop(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(2);
		DemonDefencePC.PcToast.Show(DemonDefencePC.OfflineEconomy.NotEnoughDiamondsMessage, 5.0);
	}

	/// <summary>Tienda de pago original (OpenXLive), ya no se usa.</summary>
	private void showShopPaidOriginal(CCObject obj)
	{
		NoTouchLayer child = NoTouchLayer.create();
		addChild(child, 1000, 5015);
		CCMenu cCMenu = (CCMenu)getChildByTag(1005);
		cCMenu.isTouchEnabled = false;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(1006);
		cCMenu2.isTouchEnabled = false;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("shop_mask.png");
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite.scaleX = screenSize.width;
		cCSprite.scaleY = screenSize.height;
		addChild(cCSprite, 4, 1007);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("shop_bg.png");
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		addChild(cCSprite2, 4, 1008);
		CCMenuItemSprite cCMenuItemSprite = null;
		CCMenuItemSprite cCMenuItemSprite2 = null;
		CCMenuItemSprite cCMenuItemSprite3 = null;
		CCMenuItemSprite cCMenuItemSprite4 = null;
		CCMenuItemSprite cCMenuItemSprite5 = null;
		CCMenuItemSprite cCMenuItemSprite6 = null;
		if (Constants.isChinese)
		{
			cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_zh_0.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_zh_1.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_zh_2.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite4 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_zh_3.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite5 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_zh_4.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite6 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_zh_5.png"), null, this, shopItemClickCallBack);
		}
		else
		{
			cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_en_0.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_en_1.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_en_2.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite4 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_en_3.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite5 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_en_4.png"), null, this, shopItemClickCallBack);
			cCMenuItemSprite6 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shop_en_5.png"), null, this, shopItemClickCallBack);
		}
		cCMenuItemSprite.userData = 0;
		cCMenuItemSprite2.userData = 1;
		cCMenuItemSprite3.userData = 2;
		cCMenuItemSprite4.userData = 3;
		cCMenuItemSprite5.userData = 4;
		cCMenuItemSprite6.userData = 5;
		CCMenu cCMenu3 = CCMenu.menuWithItems(cCMenuItemSprite, cCMenuItemSprite2, cCMenuItemSprite3);
		cCMenu3.alignItemsHorizontallyWithPadding((cCSprite2.contentSize.width - cCMenuItemSprite.contentSize.width * 3f) / 4f);
		cCMenu3.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu3.position = new CCPoint(screenSize.width / 2f, screenSize.height * 0.68f);
		cCMenu3.kCCMenuTouchPriority = -200000;
		addChild(cCMenu3, 5, 1012);
		CCMenu cCMenu4 = CCMenu.menuWithItems(cCMenuItemSprite4, cCMenuItemSprite5, cCMenuItemSprite6);
		cCMenu4.alignItemsHorizontallyWithPadding((cCSprite2.contentSize.width - cCMenuItemSprite.contentSize.width * 3f) / 4f);
		cCMenu4.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu4.position = new CCPoint(screenSize.width / 2f, screenSize.height * 0.32f);
		cCMenu4.kCCMenuTouchPriority = -200000;
		addChild(cCMenu4, 5, 1013);
		CCMenuItemSprite cCMenuItemSprite7 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shopClose_a.png"), CCSprite.spriteWithSpriteFrameName("shopClose_b.png"), this, shopClose);
		CCMenu cCMenu5 = CCMenu.menuWithItems(cCMenuItemSprite7);
		cCMenu5.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu5.position = new CCPoint(screenSize.width / 2f + cCSprite2.contentSize.width * 0.48f, screenSize.height / 2f + cCSprite2.contentSize.height * 0.48f);
		cCMenu5.kCCMenuTouchPriority = -200000;
		addChild(cCMenu5, 5, 1010);
	}

	private void buyInfoCloseCallBack(CCObject obj)
	{
		NoTouchLayer noTouchLayer = (NoTouchLayer)getChildByTag(5015);
		if (noTouchLayer != null)
		{
			noTouchLayer.removeNoTouch();
			removeChildByTag(5015, cleanup: true);
		}
		for (int i = 0; i < 16; i++)
		{
			getChildByTag(5000 + i)?.removeFromParentAndCleanup(cleanup: true);
		}
	}

	private bool checkTowerAlreadyChoose(int index)
	{
		bool result = false;
		for (int i = 0; i < towerChoosed.Count; i++)
		{
			int num = towerChoosed.ElementAt(i);
			if (num == index)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool pickTheTower(int index)
	{
		bool result = false;
		for (int i = 0; i < fightTowerOwern; i++)
		{
			int num = towerChoosed.ElementAt(i);
			if (num == -1)
			{
				towerChoosed.RemoveAt(i);
				towerChoosed.Insert(i, index);
				result = true;
				CCTableViewCell cCTableViewCell = list.ElementAt(index);
				CCNode childByTag = cCTableViewCell.getChildByTag(2000);
				childByTag.visible = true;
				cCTableViewCell.userData = true;
				int num2 = availableTower.ElementAt(index);
				CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("twch_t" + (num2 - 1) + ".png");
				cCSprite.scale = 0.75f;
				addChild(cCSprite, 4, 4000 + i);
				CCNode childByTag2 = getChildByTag(3000 + i);
				cCSprite.position = new CCPoint(childByTag2.position.x + childByTag2.contentSize.width * 0.75f * 0.5f, childByTag2.position.y);
				CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("twch_close_icon.png"), CCSprite.spriteWithSpriteFrameName("twch_close_icon_b.png"), this, closeClick);
				cCMenuItemSprite.scale = 0.8f;
				cCMenuItemSprite.userData = i;
				CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
				cCMenu.position = new CCPoint(cCSprite.position.x + cCSprite.contentSize.width * 0.4f, cCSprite.position.y + cCSprite.contentSize.height * 0.32f);
				addChild(cCMenu, 4);
				break;
			}
		}
		return result;
	}

	private void closeClick(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(2);
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)obj;
		int num = (int)cCMenuItemSprite.userData;
		removeChild(cCMenuItemSprite.parent, cleanup: true);
		removeChildByTag(4000 + num, cleanup: true);
		int index = towerChoosed.ElementAt(num);
		CCTableViewCell cCTableViewCell = list.ElementAt(index);
		if (cCTableViewCell != null)
		{
			CCNode childByTag = cCTableViewCell.getChildByTag(2000);
			childByTag.visible = false;
		}
		towerChoosed.RemoveAt(num);
		towerChoosed.Insert(num, -1);
	}

	private void backButtonCallBack(CCObject obj)
	{
		unscheduleAllSelectors();
		M3AudioManager.shareInstance().playSound(0);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		m_bIsTouchEnabled = false;
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToStore();
	}

	private void nextButtonCallBack(CCObject obj)
	{
		unscheduleAllSelectors();
		M3AudioManager.shareInstance().playSound(0);
		bool flag = true;
		for (int i = 0; i < towerChoosed.Count; i++)
		{
			int num = towerChoosed.ElementAt(i);
			if (num != -1)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		lastBattleTowerChoose.Clear();
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 0; j < towerChoosed.Count; j++)
		{
			int num2 = towerChoosed.ElementAt(j);
			if (num2 != -1)
			{
				int num3 = availableTower.ElementAt(num2);
				selectedTowerToBattle.Add(num3);
				lastBattleTowerChoose.Add(num3);
				if (num3 < 10)
				{
					stringBuilder.Append("0" + num3);
				}
				else
				{
					stringBuilder.Append(num3);
				}
			}
		}
		DataTools.saveLastTowerChoose(stringBuilder.ToString());
		DemonDefencePC.BattlePreloader.WarmBattleAndMenuAsync(
			DataTools.loadDataByKey(1),
			selectedTowerToBattle,
			"GameImages/images/ui_bg",
			"GameImages/images/diffultChoose");
		DemonDefencePC.BattlePreloader.FlushReadyUploads(CCApplication.sharedApplication().GraphicsDevice);
		removeAllChildrenWithCleanup(cleanup: true);
		m_bIsTouchEnabled = false;
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToDiffcultChoose();
	}

	private void shopItemClickCallBack(CCObject obj)
	{
		int index = (int)((CCMenuItemSprite)obj).userData;
		buy(index);
	}

	private void shopClose(CCObject obj)
	{
		NoTouchLayer noTouchLayer = (NoTouchLayer)getChildByTag(5015);
		if (noTouchLayer != null)
		{
			noTouchLayer.removeNoTouch();
			removeChildByTag(5015, cleanup: true);
		}
		CCMenu cCMenu = (CCMenu)getChildByTag(1005);
		cCMenu.isTouchEnabled = true;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(1006);
		cCMenu2.isTouchEnabled = true;
		CCSprite cCSprite = (CCSprite)getChildByTag(1007);
		cCSprite.removeFromParentAndCleanup(cleanup: true);
		CCSprite cCSprite2 = (CCSprite)getChildByTag(1008);
		cCSprite2.removeFromParentAndCleanup(cleanup: true);
		CCMenu cCMenu3 = (CCMenu)getChildByTag(1012);
		cCMenu3.removeFromParentAndCleanup(cleanup: true);
		CCMenu cCMenu4 = (CCMenu)getChildByTag(1013);
		cCMenu4.removeFromParentAndCleanup(cleanup: true);
		CCMenu cCMenu5 = (CCMenu)getChildByTag(1010);
		cCMenu5.removeFromParentAndCleanup(cleanup: true);
		try
		{
			if (!XLivePayment.IsValid)
			{
				return;
			}
			XLivePayment.CurrentService.GetCustomerInfo((object s, AsyncEventArgs e) =>
			{
				if (e.Result.ReturnValue)
				{
					UseAsset();
				}
			});
		}
		catch (Exception)
		{
		}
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

	private void buy(int index)
	{
		providers = XLivePayment.CurrentService.PaymentProviders;
		string value = "Y10000153";
		switch (index)
		{
		case 0:
			value = ((!Constants.isChinese) ? "Y10000159" : "Y10000153");
			break;
		case 1:
			value = ((!Constants.isChinese) ? "Y10000160" : "Y10000154");
			break;
		case 2:
			value = ((!Constants.isChinese) ? "Y10000161" : "Y10000155");
			break;
		case 3:
			value = ((!Constants.isChinese) ? "Y10000162" : "Y10000156");
			break;
		case 4:
			value = ((!Constants.isChinese) ? "Y10000163" : "Y10000157");
			break;
		case 5:
			value = ((!Constants.isChinese) ? "Y10000164" : "Y10000158");
			break;
		}
		try
		{
			for (int i = 0; i < products.Count; i++)
			{
				Product product = products[i];
				if (product.ProductId.Equals(value))
				{
					Constants.chooseProduct = product;
					break;
				}
			}
			int idx = 0;
			if (Constants.isChinese)
			{
				for (int j = 0; j < providers.Count; j++)
				{
					PaymentProvider paymentProvider = providers[j];
					if (paymentProvider.Name.Equals("Alipay"))
					{
						idx = j;
						break;
					}
				}
			}
			else
			{
				for (int k = 0; k < providers.Count; k++)
				{
					PaymentProvider paymentProvider2 = providers[k];
					if (paymentProvider2.Name.Equals("PayPal"))
					{
						idx = k;
						break;
					}
				}
			}
			buyGold(idx);
		}
		catch (Exception)
		{
		}
	}

	public void buyComplete(float time)
	{
		NoTouchLayer noTouchLayer = (NoTouchLayer)getChildByTag(5015);
		if (noTouchLayer != null)
		{
			noTouchLayer.removeNoTouch();
			removeChildByTag(5015, cleanup: true);
		}
		unscheduleAllSelectors();
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		m_bIsTouchEnabled = false;
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		CCDirector.sharedDirector().purgeCachedData();
		removeFromParentAndCleanup(cleanup: true);
		SceneControl.goToTowerChoose();
	}

	public void addGems(int buyValue)
	{
		DataTools.saveDataByKeyValue(2, DataTools.loadDataByKey(2) + buyValue);
		buyComplete(0f);
	}

	private bool IsMatchLevel(PaymentProvider provider, int amount)
	{
		return provider.SupportedDepositLevels.Any((DepositLevel l) => amount >= l.From && amount <= l.To);
	}

	public void buyGold(int idx)
	{
		try
		{
			PaymentProvider p = providers[idx];
			if (p.IsNeedPhoneNumber)
			{
				Guide.BeginShowKeyboardInput((PlayerIndex)0, "Phone Number", "Phone Number", "", (AsyncCallback)((IAsyncResult e) =>
				{
					string phoneNumber = Guide.EndShowKeyboardInput(e);
					InstantPay(phoneNumber, p);
				}), (object)null);
			}
			else
			{
				InstantPay(null, p);
			}
		}
		catch (Exception)
		{
		}
	}

	private void InstantPay(string phoneNumber, PaymentProvider provider)
	{
		try
		{
			if (XLivePayment.CurrentService.Type == PaymentType.RegistedUser && (XLiveGameManager.CurrentSession == null || XLiveGameManager.CurrentSession.CurrentPlayer == null || XLiveGameManager.CurrentSession.CurrentPlayer.IsAnonymous))
			{
				MessageBox.Show("Haven't sign in！ Now sign in to OpenXLive.", "Please sign in", MessageBoxButtons.OKCancel, (DialogResult e) =>
				{
					if (e == DialogResult.OK)
					{
						XLiveFormFactory.Factory.ShowLoginPage();
					}
				});
				return;
			}
			BasketItem item = new BasketItem(Constants.chooseProduct, 1);
			MiniBasket basket = new MiniBasket(item);
			InstantPayment instantPayment = new InstantPayment(basket, provider);
			if (string.IsNullOrEmpty(phoneNumber))
			{
				instantPayment.PlaceOrder(InstantPayemntCallback);
			}
			else
			{
				instantPayment.PlaceOrder(phoneNumber, InstantPayemntCallback);
			}
		}
		catch (Exception)
		{
		}
	}

	private void InstantPayemntCallback(object sender, AsyncEventArgs e)
	{
		try
		{
			InstantPayment instantPayment = sender as InstantPayment;
			if (e.Result.ReturnValue)
			{
				Behavior onlyOneBehavior = GetOnlyOneBehavior(instantPayment.Manifest);
				if (onlyOneBehavior != null)
				{
					ExecuteBehavior(onlyOneBehavior);
				}
			}
			else
			{
				MessageBox.Show($"{e.Result.ErrorMessage} ({e.Result.ErrorCode})", "Error");
			}
		}
		catch (Exception)
		{
		}
	}

	private void ExecuteBehavior(Behavior behavior)
	{
		try
		{
			if (behavior != null)
			{
				if (behavior is VerifyCodeBehavior behavior2)
				{
					ShowVerifyCodePanel(behavior2);
				}
				else
				{
					behavior.Execute();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void ShowVerifyCodePanel(VerifyCodeBehavior behavior)
	{
	}

	private void clickVerifyCodeBtn()
	{
		string.IsNullOrEmpty("");
	}

	private void VerifyCode(string code, VerifyCodeBehavior vcBehavior)
	{
		vcBehavior.Execute(code, (object s, AsyncEventArgs e) =>
		{
			if (!e.Result.ReturnValue)
			{
				MessageBox.Show($"{e.Result.ErrorMessage} ({e.Result.ErrorCode})", "Error");
			}
		});
	}

	private Behavior GetOnlyOneBehavior(Manifest manifest)
	{
		Behavior result = null;
		try
		{
			if (manifest.RedirectBehavior != null)
			{
				result = manifest.RedirectBehavior;
			}
			else if (manifest.SmsComposeBehavior != null)
			{
				result = manifest.SmsComposeBehavior;
			}
			else if (manifest.PhoneCallBehavior != null)
			{
				result = manifest.PhoneCallBehavior;
			}
			else if (manifest.VerifyCodeBehavior != null)
			{
				result = manifest.VerifyCodeBehavior;
			}
		}
		catch (Exception)
		{
		}
		return result;
	}
}
