using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.GamerServices;
using OpenXLive;
using OpenXLive.Forms;
using OpenXLive.Payment;
using cocos2d;

namespace DemonDefence;

internal class Store : CCLayer
{
	private const int table_view_tag = 1000;

	private const int slider_tag = 1001;

	private const int total_account_diamond_tag = 1003;

	private const int layer_switch_menu_tag = 1004;

	private const int layer_noTouch_tag = 1005;

	private const int table_view_cell_button_tag = 2000;

	private const int table_view_cell_word_tag = 2001;

	private const int table_view_cell_price_tag = 2002;

	private const int table_view_cell_pic_tag = 2003;

	private const int table_view_cell_menu_item = 2005;

	private const int table_view_cell_diamond_tag = 2006;

	private const int table_view_cell_star_tag = 2010;

	private const int info_bg_tag = 4000;

	private const int info_close = 4001;

	private const int info_icon_tag = 4002;

	private const int info_intro_tag = 4003;

	private const int info_attack_tag = 4004;

	private const int info_range_tag = 4005;

	private const int info_speed_tag = 4006;

	private const int info_pross_attack_base_tag = 4007;

	private const int info_pross_range_base_tag = 4008;

	private const int info_pross_speed_base_tag = 4009;

	private const int info_pross_attack = 4010;

	private const int info_pross_range = 4011;

	private const int info_pross_speed = 4012;

	private const int info_menu_tag = 4013;

	private const int info_mask_tag = 4014;

	private const int info_star_start_tag = 4015;

	private const int info_ud_arrow_tag = 4020;

	private const int info_ud_intro_tag = 4021;

	private const int info_ud_next_tag = 4022;

	private const int info_ud_current_jia_tag = 4023;

	private const int info_ud_current_bai_tag = 4024;

	private const int info_ud_current_value_tag = 4025;

	private const int info_ud_next_jia_tag = 4026;

	private const int info_ud_next_bai_tag = 4027;

	private const int info_ud_next_value_tag = 4028;

	private const int info_ud_max_gold_tag = 4029;

	private const int info_ud_max_title_tag = 4030;

	private const int info_ud_max_type_tag = 4031;

	private const int info_ud_max_jia_tag = 4032;

	private const int info_ud_max_vaule_tag = 4033;

	private const int info_ud_max_bai_tag = 4034;

	private const int shop_mask_tag = 3050;

	private const int shop_menu_Tag = 3051;

	private const int shop_bg_tag = 3052;

	private const int shop_whole_menu = 3053;

	private const int shop_close = 3054;

	private const int shop_net_loading = 3055;

	private const int shop_whole_menu2 = 3056;

	private int[] towerLevelUpdate = new int[3] { 10, 40, 80 };

	private float totalSlideWidth;

	private float slideOrgX;

	private CCSize screenSize;

	private CCSize tableViewCellSize;

	private List<CCTableViewCell> list;

	private float cellHeight;

	private bool isTouchScroll;

	private CCPoint startTouchPoint;

	private CCPoint lastPoint;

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
					XLivePayment.CurrentService.Market.GetAcitveProducts((object s, AsyncEventArgs e) =>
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
		SceneControl.inSceneId = SceneControl.ID_SCENE_STORE;
		m_bIsTouchEnabled = true;
		CCTouchDispatcher.sharedDispatcher().addTargetedDelegate(this, 0, bSwallowsTouches: true);
		screenSize = CCDirector.sharedDirector().getWinSize();
		list = new List<CCTableViewCell>();
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/ui_bg", "GameImages/images/ui_bg");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_store", "GameImages/images/res_store");
		DemonDefencePC.BattlePreloader.WarmMenuAsync(
			"GameImages/images/ui_bg",
			"GameImages/images/shopList",
			"GameImages/images/store_info_en",
			"GameImages/store_diamond_text",
			"GameImages/images/towerChoose");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/shopList", "GameImages/images/shopList");
		if (Constants.isChinese)
		{
			CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/store_info_zh", "GameImages/images/store_info_zh");
		}
		else
		{
			CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/store_info_en", "GameImages/images/store_info_en");
		}
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("ui_bg.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.anchorPoint = new CCPoint(0f, 0f);
		addChild(cCSprite, 0);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("store_diamond.png");
		cCSprite2.position = new CCPoint(screenSize.width * 0.875f, screenSize.height * 0.96f);
		addChild(cCSprite2, 2);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString(DataTools.loadDataByKey(2).ToString(), "GameImages/store_diamond_text", 15, 29, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.65f, cCSprite2.position.y);
		addChild(cCLabelAtlas, 2, 1003);
		string text = null;
		text = ((!Constants.isChinese) ? "store_title_en.png" : "store_title_zh.png");
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite3.anchorPoint = new CCPoint(0.5f, 1f);
		cCSprite3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height);
		addChild(cCSprite3, 1);
		string text2 = null;
		string text3 = null;
		if (Constants.isChinese)
		{
			text2 = "store_button_back_zh.png";
			text3 = "store_button_next_zh.png";
		}
		else
		{
			text2 = "store_button_back_en.png";
			text3 = "store_button_next_en.png";
		}
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text2), CCSprite.spriteWithSpriteFrameName(text2), this, backButtonCallBack);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text3), CCSprite.spriteWithSpriteFrameName(text3), this, nextButtonCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite, cCMenuItemSprite2);
		cCMenu.alignItemsHorizontallyWithPadding(screenSize.width * 0.5f);
		cCMenu.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.09f);
		addChild(cCMenu, 1, 1004);
		CCMenuItemSprite cCMenuItemSprite3 = null;
		cCMenuItemSprite3 = ((!Constants.isChinese) ? CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("button_buy_en.png"), null, this, showShop) : CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("button_buy_zh.png"), null, this, showShop));
		CCMenu cCMenu2 = CCMenu.menuWithItems(cCMenuItemSprite3);
		cCMenu2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu2.position = new CCPoint(screenSize.width / 2f, screenSize.height * 0.09f);
		addChild(cCMenu2, 1, 3051);
		// PC: sin tienda de pago real. El boton "Buy Gems" se oculta (un menu oculto no recibe toques).
		cCMenu2.visible = false;
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName("store_scrollBar_out.png");
		cCSprite4.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.18f);
		cCSprite4.Opacity = 150;
		addChild(cCSprite4, 1);
		CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName("store_scrollBar_inner.png");
		cCSprite5.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite5.position = new CCPoint(cCSprite4.position.x - cCSprite4.contentSize.width / 2f, cCSprite4.position.y);
		addChild(cCSprite5, 1, 1001);
		createTableView();
		slideOrgX = cCSprite5.position.x;
		totalSlideWidth = cCSprite4.contentSize.width - cCSprite5.contentSize.width;
		Constants.enterStoreCount++;
		if (!CCUserDefault.sharedUserDefault().getBoolForKey("is_rating", defaultValue: false))
		{
			_ = Constants.enterStoreCount;
			_ = 3;
		}
		schedule(updataGems, 1f);
		return true;
	}

	public void updataGems(float f)
	{
		CCLabelAtlas cCLabelAtlas = (CCLabelAtlas)getChildByTag(1003);
		cCLabelAtlas.setString(DataTools.loadDataByKey(2).ToString());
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

	private void createTableView()
	{
		cellHeight = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("store_tower_pic_0a.png").Texture.getContentSize().height;
		tableViewCellSize = new CCSize(screenSize.width * 0.3f, cellHeight * 2f);
		for (int i = 0; i < Constants.totalTowerCount; i++)
		{
			CCTableViewCell cCTableViewCell = new CCTableViewCell();
			cCTableViewCell.setSize(new CCSize(screenSize.width * 0.3f, cellHeight * 2f));
			bool flag = DataTools.loadDataByKey(300 + i + 1) == 1;
			CCSprite cCSprite = null;
			cCSprite = ((!flag) ? CCSprite.spriteWithSpriteFrameName("store_tower_pic_" + i + "a.png") : CCSprite.spriteWithSpriteFrameName("store_tower_pic_" + i + "b.png"));
			cCSprite.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCSprite.position = new CCPoint(cCTableViewCell.contentSize.width / 2f, cCTableViewCell.contentSize.height / 2f);
			cCTableViewCell.addChild(cCSprite, 1, 2003);
			cCTableViewCell.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCTableViewCell.position = new CCPoint(cCTableViewCell.contentSize.width * (float)i + cCTableViewCell.contentSize.width / 2f, screenSize.height * 0.65f);
			addChild(cCTableViewCell, 1);
			for (int j = 0; j < 3; j++)
			{
				CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("star_a.png");
				cCSprite2.anchorPoint = new CCPoint(1f, 0f);
				cCSprite2.position = new CCPoint(cCSprite.contentSize.width * 1.175f, cCSprite.position.y - cCSprite.contentSize.height * 0.45f + cCSprite2.contentSize.height * (float)j);
				cCTableViewCell.addChild(cCSprite2, 2, 2010 + j);
			}
			int num = DataTools.loadDataByKey(400 + i + 1);
			for (int k = 0; k < num; k++)
			{
				CCSpriteFrame displayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("star_b.png");
				CCSprite cCSprite3 = (CCSprite)cCTableViewCell.getChildByTag(2010 + k);
				cCSprite3.DisplayFrame = displayFrame;
			}
			string text = null;
			CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(disabledSprite: CCSprite.spriteWithSpriteFrameName((!Constants.isChinese) ? "store_button_c_en.png" : "store_button_c_zh.png"), normalSprite: CCSprite.spriteWithSpriteFrameName("store_button_a.png"), selectedSprite: CCSprite.spriteWithSpriteFrameName("store_button_b.png"), target: this, selector: cellButtonClick);
			CCMenu cCMenu = CCMenu.node();
			cCMenu.addChild(cCMenuItemSprite, 0, 2005);
			cCMenu.anchorPoint = new CCPoint(0.5f, 1f);
			cCMenu.position = new CCPoint(cCSprite.position.x, cCSprite.position.y - cCSprite.contentSize.height * 0.8f);
			cCTableViewCell.addChild(cCMenu, 1, 2000);
			if (num >= 3)
			{
				cCMenuItemSprite.Enabled = false;
				list.Add(cCTableViewCell);
				continue;
			}
			CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName("store_diamond.png");
			cCSprite4.position = new CCPoint(cCMenu.position.x - cCSprite4.contentSize.width * 1.55f, cCMenu.position.y);
			cCTableViewCell.addChild(cCSprite4, 2, 2006);
			string text2 = null;
			string text3 = null;
			if (Constants.isChinese)
			{
				text2 = "store_buy_zh.png";
				text3 = "store_update_zh.png";
			}
			else
			{
				text2 = "store_buy_en.png";
				text3 = "store_update_en.png";
			}
			CCSprite cCSprite5 = null;
			cCSprite5 = ((!flag) ? CCSprite.spriteWithSpriteFrameName(text2) : CCSprite.spriteWithSpriteFrameName(text3));
			cCSprite5.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite5.position = new CCPoint(cCMenu.position.x, cCMenu.position.y);
			cCTableViewCell.addChild(cCSprite5, 2, 2001);
			int num2 = 0;
			CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("0", "GameImages/store_diamond_text", 15, 29, '0');
			cCLabelAtlas.setString(((!flag) ? Constants.towerSalePrice[i] : towerLevelUpdate[num]).ToString());
			cCLabelAtlas.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCLabelAtlas.position = new CCPoint(cCSprite4.position.x + cCSprite4.contentSize.width * 0.9f, cCSprite4.position.y);
			cCTableViewCell.addChild(cCLabelAtlas, 2, 2002);
			cCMenuItemSprite.userData = i;
			list.Add(cCTableViewCell);
		}
	}

	public static CCLayer instance()
	{
		Store store = new Store();
		store.init();
		return store;
	}

	/// <summary>PC: rueda del raton. notches &gt; 0 = hacia el principio de la lista.</summary>
	public void pcScroll(int notches)
	{
		if (list == null || list.Count == 0 || isTouchScroll || getChildByTag(1005) != null)
		{
			return;
		}
		CCTableViewCell first = list.ElementAt(0);
		CCTableViewCell last = list.ElementAt(list.Count - 1);
		float halfW = first.contentSize.width / 2f;
		float dx = notches * tableViewCellSize.width;
		if (last.position.x + dx < screenSize.width - halfW)
		{
			dx = screenSize.width - halfW - last.position.x;
		}
		if (first.position.x + dx > halfW)
		{
			dx = halfW - first.position.x;
		}
		for (int i = 0; i < list.Count; i++)
		{
			CCTableViewCell cell = list.ElementAt(i);
			cell.stopAllActions();
			cell.position = new CCPoint(cell.position.x + dx, cell.position.y);
		}
		float range = tableViewCellSize.width * (float)(Constants.totalTowerCount - 3);
		float scrolled = Math.Clamp(0f - (first.position.x - tableViewCellSize.width), 0f, range);
		CCNode slider = getChildByTag(1001);
		slider.position = new CCPoint(slideOrgX + scrolled * totalSlideWidth / range, slider.position.y);
	}

	public override bool ccTouchBegan(CCTouch touch, CCEvent event_)
	{
		CCPoint cCPoint = CCDirector.sharedDirector().convertToGL(touch.locationInView(touch.view()));
		startTouchPoint = new CCPoint(cCPoint.x, cCPoint.y);
		if (!isTouchScroll && cCPoint.y <= screenSize.height / 2f + cellHeight && cCPoint.y >= screenSize.height / 2f - cellHeight)
		{
			isTouchScroll = true;
			lastPoint = new CCPoint(cCPoint.x, cCPoint.y);
		}
		return base.ccTouchBegan(touch, event_);
	}

	public override void ccTouchMoved(CCTouch touch, CCEvent event_)
	{
		CCPoint cCPoint = CCDirector.sharedDirector().convertToGL(touch.locationInView(touch.view()));
		float num = tableViewCellSize.width * (float)(Constants.totalTowerCount - 3);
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
		if (cCTableViewCell.position.x > cCTableViewCell.contentSize.width / 2f)
		{
			CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.25f, new CCPoint(cCTableViewCell.contentSize.width / 2f - cCTableViewCell.position.x, 0f));
			for (int i = 0; i < list.Count; i++)
			{
				CCTableViewCell cCTableViewCell3 = list.ElementAt(i);
				cCTableViewCell3.runAction((CCAction)cCMoveBy.copy());
			}
		}
		else if (cCTableViewCell2.position.x < screenSize.width - cCTableViewCell.contentSize.width / 2f)
		{
			CCMoveBy cCMoveBy2 = CCMoveBy.actionWithDuration(0.25f, new CCPoint(screenSize.width - cCTableViewCell.contentSize.width / 2f - cCTableViewCell2.position.x, 0f));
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
				if (CCRect.CCRectContainsPoint(rect, cCPoint))
				{
					if (!loadTowerIfAlreadyBuy(k + 1))
					{
						showBuyInfo(k + 1);
					}
					else
					{
						showUpgradeInfo(k + 1);
					}
					break;
				}
			}
		}
		base.ccTouchEnded(touch, event_);
	}

	private void showBuyInfo(int towerId)
	{
		NoTouchLayer child = NoTouchLayer.create();
		addChild(child, 1000, 1005);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("shop_mask.png");
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite.scaleX = screenSize.width;
		cCSprite.scaleY = screenSize.height;
		addChild(cCSprite, 4, 4014);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("info_bg.png");
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite2.scale = 1.15f;
		addChild(cCSprite2, 5, 4000);
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shopClose_a.png"), CCSprite.spriteWithSpriteFrameName("shopClose_b.png"), this, buyInfoCloseCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.48f, cCSprite2.position.y + cCSprite2.contentSize.height * 0.48f);
		cCMenu.kCCMenuTouchPriority = -200000;
		addChild(cCMenu, 5, 4001);
		cCMenuItemSprite.userData = towerId;
		string pszSpriteFrameName = "store_tower_pic_" + (towerId - 1) + "b.png";
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		cCSprite3.scale = 0.7f;
		cCSprite3.position = new CCPoint(cCSprite2.position.x - cCSprite2.contentSize.width * 0.38f, cCSprite2.position.y + cCSprite2.contentSize.height * 0.3f);
		addChild(cCSprite3, 5, 4002);
		string pszSpriteFrameName2 = "info_tower_" + (towerId - 1) + "_mess.png";
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName2);
		cCSprite4.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.15f, cCSprite3.position.y);
		addChild(cCSprite4, 5, 4003);
		CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName("info_attack.png");
		cCSprite5.position = new CCPoint(cCSprite3.position.x + cCSprite3.contentSize.width * 0.4f, cCSprite3.position.y - cCSprite3.contentSize.height * 0.58f);
		cCSprite5.scale = 1.5f;
		addChild(cCSprite5, 5, 4004);
		CCSprite cCSprite6 = CCSprite.spriteWithSpriteFrameName("info_range.png");
		cCSprite6.position = new CCPoint(cCSprite5.position.x, cCSprite5.position.y - cCSprite5.contentSize.height * 2.3f);
		cCSprite6.scale = 1.5f;
		addChild(cCSprite6, 5, 4005);
		CCSprite cCSprite7 = CCSprite.spriteWithSpriteFrameName("info_speed.png");
		cCSprite7.position = new CCPoint(cCSprite6.position.x, cCSprite6.position.y - cCSprite6.contentSize.height * 2.3f);
		cCSprite7.scale = 1.5f;
		addChild(cCSprite7, 5, 4006);
		CCSprite cCSprite8 = CCSprite.spriteWithSpriteFrameName("info_outer.png");
		cCSprite8.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.1f, cCSprite5.position.y);
		addChild(cCSprite8, 5, 4007);
		CCSprite cCSprite9 = CCSprite.spriteWithSpriteFrameName("info_outer.png");
		cCSprite9.position = new CCPoint(cCSprite8.position.x, cCSprite6.position.y);
		addChild(cCSprite9, 5, 4008);
		CCSprite cCSprite10 = CCSprite.spriteWithSpriteFrameName("info_outer.png");
		cCSprite10.position = new CCPoint(cCSprite8.position.x, cCSprite7.position.y);
		addChild(cCSprite10, 5, 4009);
		CCSprite cCSprite11 = CCSprite.spriteWithSpriteFrameName("info_inner.png");
		CCSprite cCSprite12 = CCSprite.spriteWithFile("GameImages/info_inner", new CCRect(0f, 0f, cCSprite11.contentSize.width * Constants.info_attack_percent[towerId - 1], cCSprite11.contentSize.height));
		cCSprite12.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite12.position = new CCPoint(cCSprite8.position.x - cCSprite8.contentSize.width * 0.5f, cCSprite8.position.y);
		addChild(cCSprite12, 5, 4010);
		CCSprite cCSprite13 = CCSprite.spriteWithFile("GameImages/info_inner", new CCRect(0f, 0f, cCSprite11.contentSize.width * Constants.info_range_percent[towerId - 1], cCSprite11.contentSize.height));
		cCSprite13.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite13.position = new CCPoint(cCSprite9.position.x - cCSprite9.contentSize.width * 0.5f, cCSprite9.position.y);
		addChild(cCSprite13, 5, 4011);
		CCSprite cCSprite14 = CCSprite.spriteWithFile("GameImages/info_inner", new CCRect(0f, 0f, cCSprite11.contentSize.width * Constants.info_speed_percent[towerId - 1], cCSprite11.contentSize.height));
		cCSprite14.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite14.position = new CCPoint(cCSprite10.position.x - cCSprite10.contentSize.width * 0.5f, cCSprite10.position.y);
		addChild(cCSprite14, 5, 4012);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("info_button_buy.png"), CCSprite.spriteWithSpriteFrameName("info_button_buy_b.png"), this, cellButtonClick);
		cCMenuItemSprite2.userData = 100 + towerId;
		CCMenu cCMenu2 = CCMenu.node();
		cCMenu2.addChild(cCMenuItemSprite2);
		cCMenu2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu2.position = new CCPoint(cCSprite2.position.x, cCSprite2.position.y - cCSprite2.contentSize.height * 0.4f);
		cCMenu2.kCCMenuTouchPriority = -200000;
		addChild(cCMenu2, 5, 4013);
	}

	private void showUpgradeInfo(int towerId)
	{
		NoTouchLayer child = NoTouchLayer.create();
		addChild(child, 1000, 1005);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("shop_mask.png");
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite.scaleX = screenSize.width;
		cCSprite.scaleY = screenSize.height;
		addChild(cCSprite, 4, 4014);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("info_bg.png");
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite2.scale = 1.15f;
		addChild(cCSprite2, 5, 4000);
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shopClose_a.png"), CCSprite.spriteWithSpriteFrameName("shopClose_b.png"), this, buyInfoCloseCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.48f, cCSprite2.position.y + cCSprite2.contentSize.height * 0.48f);
		cCMenu.kCCMenuTouchPriority = -200000;
		addChild(cCMenu, 5, 4001);
		cCMenuItemSprite.userData = towerId;
		string pszSpriteFrameName = "store_tower_pic_" + (towerId - 1) + "b.png";
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		cCSprite3.scale = 0.7f;
		cCSprite3.position = new CCPoint(cCSprite2.position.x - cCSprite2.contentSize.width * 0.38f, cCSprite2.position.y + cCSprite2.contentSize.height * 0.3f);
		addChild(cCSprite3, 5, 4002);
		string pszSpriteFrameName2 = "info_tower_" + (towerId - 1) + "_mess.png";
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName2);
		cCSprite4.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width * 0.15f, cCSprite3.position.y);
		addChild(cCSprite4, 5, 4003);
		for (int i = 0; i < 3; i++)
		{
			CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName("star_a.png");
			cCSprite5.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite5.scale = 0.75f;
			cCSprite5.position = new CCPoint(cCSprite3.position.x - cCSprite3.contentSize.width * 0.3f + cCSprite5.contentSize.width * 0.8f * (float)i, cCSprite3.position.y - cCSprite3.contentSize.height * 0.45f);
			addChild(cCSprite5, 5, 4015 + i);
		}
		int num = DataTools.loadDataByKey(400 + towerId);
		for (int j = 0; j < num; j++)
		{
			CCSpriteFrame displayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("star_b.png");
			CCSprite cCSprite6 = (CCSprite)getChildByTag(4015 + j);
			cCSprite6.DisplayFrame = displayFrame;
		}
		if (num >= Constants.TOWER_MAXLEVEL)
		{
			CCSprite cCSprite7 = CCSprite.spriteWithSpriteFrameName("ud_max_gold.png");
			cCSprite7.position = new CCPoint(screenSize.width * 0.5f - cCSprite7.contentSize.width * 1.25f, screenSize.height * 0.4f);
			addChild(cCSprite7, 5, 4029);
			CCSprite cCSprite8 = CCSprite.spriteWithSpriteFrameName("ud_max.png");
			cCSprite8.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.45f);
			addChild(cCSprite8, 5, 4030);
			CCSprite cCSprite9 = CCSprite.spriteWithSpriteFrameName(getJXAddSpriteName(towerId));
			cCSprite9.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite9.position = new CCPoint(cCSprite8.position.x - cCSprite8.contentSize.width * 0.5f, cCSprite8.position.y - cCSprite8.contentSize.height * 1.25f);
			addChild(cCSprite9, 5, 4031);
			CCSprite cCSprite10 = CCSprite.spriteWithSpriteFrameName("ud_jia.png");
			if (towerId == 12 || towerId == 13)
			{
				cCSprite10 = CCSprite.spriteWithSpriteFrameName("ud_jian.png");
			}
			cCSprite10.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite10.position = new CCPoint(cCSprite9.position.x + cCSprite9.contentSize.width, cCSprite9.position.y);
			addChild(cCSprite10, 5, 4032);
			CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString(getJXAddValue(towerId).ToString(), "GameImages/info_ud_nunber", 20, 30, '0');
			cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
			cCLabelAtlas.position = new CCPoint(cCSprite10.position.x + cCSprite10.contentSize.width, cCSprite10.position.y);
			addChild(cCLabelAtlas, 5, 4033);
			CCSprite cCSprite11 = CCSprite.spriteWithSpriteFrameName("ud_bai.png");
			cCSprite11.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite11.position = new CCPoint(cCLabelAtlas.position.x + cCLabelAtlas.contentSize.width, cCLabelAtlas.position.y);
			addChild(cCSprite11, 5, 4034);
			return;
		}
		CCSprite cCSprite12 = CCSprite.spriteWithSpriteFrameName("ud_arrow.png");
		cCSprite12.scale = 1.25f;
		cCSprite12.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.4f);
		addChild(cCSprite12, 5, 4020);
		CCSprite cCSprite13 = CCSprite.spriteWithSpriteFrameName(getJXAddSpriteName(towerId));
		cCSprite13.position = new CCPoint(screenSize.width * 0.25f, screenSize.height * 0.45f);
		addChild(cCSprite13, 5, 4021);
		CCSprite cCSprite14 = CCSprite.spriteWithSpriteFrameName("ud_next.png");
		cCSprite14.position = new CCPoint(screenSize.width * 0.75f, cCSprite13.position.y);
		addChild(cCSprite14, 5, 4022);
		CCSprite cCSprite15 = CCSprite.spriteWithSpriteFrameName("ud_jia.png");
		if (towerId == 12 || towerId == 13)
		{
			cCSprite15 = CCSprite.spriteWithSpriteFrameName("ud_jian.png");
		}
		cCSprite15.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite15.position = new CCPoint(screenSize.width * 0.2f, screenSize.height * 0.375f);
		addChild(cCSprite15, 5, 4023);
		CCLabelAtlas cCLabelAtlas2 = CCLabelAtlas.labelWithString(getJXAddValue(towerId).ToString(), "GameImages/info_ud_nunber", 20, 30, '0');
		cCLabelAtlas2.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas2.position = new CCPoint(cCSprite15.position.x + cCSprite15.contentSize.width, cCSprite15.position.y);
		addChild(cCLabelAtlas2, 5, 4025);
		CCSprite cCSprite16 = CCSprite.spriteWithSpriteFrameName("ud_bai.png");
		cCSprite16.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite16.position = new CCPoint(cCLabelAtlas2.position.x + cCLabelAtlas2.contentSize.width, cCSprite15.position.y);
		addChild(cCSprite16, 5, 4024);
		CCSprite cCSprite17 = CCSprite.spriteWithSpriteFrameName("ud_jia.png");
		if (towerId == 12 || towerId == 13)
		{
			cCSprite17 = CCSprite.spriteWithSpriteFrameName("ud_jian.png");
		}
		cCSprite17.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite17.position = new CCPoint(screenSize.width * 0.7f, screenSize.height * 0.375f);
		addChild(cCSprite17, 5, 4026);
		CCLabelAtlas cCLabelAtlas3 = CCLabelAtlas.labelWithString(getJXNextValue(towerId).ToString(), "GameImages/info_ud_nunber", 20, 30, '0');
		cCLabelAtlas3.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelAtlas3.position = new CCPoint(cCSprite17.position.x + cCSprite17.contentSize.width, cCSprite17.position.y);
		addChild(cCLabelAtlas3, 5, 4028);
		CCSprite cCSprite18 = CCSprite.spriteWithSpriteFrameName("ud_bai.png");
		cCSprite18.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite18.position = new CCPoint(cCLabelAtlas3.position.x + cCLabelAtlas3.contentSize.width, cCSprite17.position.y);
		addChild(cCSprite18, 5, 4027);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("info_button_upgrade.png"), CCSprite.spriteWithSpriteFrameName("info_button_upgrade_b.png"), this, buttonInfoUpgradeClickCallBack);
		cCMenuItemSprite2.userData = towerId;
		CCMenu cCMenu2 = CCMenu.node();
		cCMenu2.addChild(cCMenuItemSprite2);
		cCMenu2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu2.position = new CCPoint(cCSprite2.position.x, cCSprite2.position.y - cCSprite2.contentSize.height * 0.4f);
		cCMenu2.kCCMenuTouchPriority = -200000;
		addChild(cCMenu2, 5, 4013);
	}

	private void buttonInfoUpgradeClickCallBack(CCObject obj)
	{
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)obj;
		int num = (int)cCMenuItemSprite.userData;
		int num2 = DataTools.loadDataByKey(400 + num);
		int num3 = towerLevelUpdate[num2];
		int num4 = DataTools.loadDataByKey(2);
		if (num4 >= num3)
		{
			M3AudioManager.shareInstance().playSound(1);
			DataTools.saveDataByKeyValue(2, num4 - num3);
			CCLabelAtlas cCLabelAtlas = (CCLabelAtlas)getChildByTag(1003);
			cCLabelAtlas.setString(DataTools.loadDataByKey(2).ToString());
			DataTools.saveDataByKeyValue(400 + num, num2 + 1);
			CCSprite cCSprite = (CCSprite)getChildByTag(4015 + num2);
			CCSpriteFrame displayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("star_b.png");
			cCSprite.DisplayFrame = displayFrame;
			CCTableViewCell cCTableViewCell = list.ElementAt(num - 1);
			if (cCTableViewCell != null)
			{
				CCSprite cCSprite2 = (CCSprite)cCTableViewCell.getChildByTag(2010 + num2);
				cCSprite2.DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("star_b.png");
			}
			if (num2 + 1 < 3)
			{
				CCLabelAtlas cCLabelAtlas2 = (CCLabelAtlas)getChildByTag(4025);
				cCLabelAtlas2.setString(getJXAddValue(num).ToString());
				CCSprite cCSprite3 = (CCSprite)getChildByTag(4024);
				cCSprite3.position = new CCPoint(cCLabelAtlas2.position.x + cCLabelAtlas2.contentSize.width, cCLabelAtlas2.position.y);
				CCLabelAtlas cCLabelAtlas3 = (CCLabelAtlas)getChildByTag(4028);
				cCLabelAtlas3.setString(getJXNextValue(num).ToString());
				CCSprite cCSprite4 = (CCSprite)getChildByTag(4027);
				cCSprite4.position = new CCPoint(cCLabelAtlas3.position.x + cCLabelAtlas3.contentSize.width, cCLabelAtlas3.position.y);
				CCLabelAtlas cCLabelAtlas4 = (CCLabelAtlas)cCTableViewCell.getChildByTag(2002);
				cCLabelAtlas4.setString(towerLevelUpdate[num2 + 1].ToString());
				return;
			}
			CCMenu cCMenu = (CCMenu)cCTableViewCell.getChildByTag(2000);
			CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu.getChildByTag(2005);
			cCMenuItemSprite2.Enabled = false;
			cCTableViewCell.getChildByTag(2006).visible = false;
			cCTableViewCell.getChildByTag(2002).visible = false;
			cCTableViewCell.getChildByTag(2001).visible = false;
			removeChildByTag(4023, cleanup: true);
			removeChildByTag(4024, cleanup: true);
			removeChildByTag(4025, cleanup: true);
			removeChildByTag(4026, cleanup: true);
			removeChildByTag(4027, cleanup: true);
			removeChildByTag(4028, cleanup: true);
			removeChildByTag(4020, cleanup: true);
			removeChildByTag(4021, cleanup: true);
			removeChildByTag(4022, cleanup: true);
			removeChildByTag(4013, cleanup: true);
			CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName("ud_max_gold.png");
			cCSprite5.position = new CCPoint(screenSize.width * 0.5f - cCSprite5.contentSize.width * 1.25f, screenSize.height * 0.4f);
			addChild(cCSprite5, 5, 4029);
			CCSprite cCSprite6 = CCSprite.spriteWithSpriteFrameName("ud_max.png");
			cCSprite6.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.45f);
			addChild(cCSprite6, 5, 4030);
			CCSprite cCSprite7 = CCSprite.spriteWithSpriteFrameName(getJXAddSpriteName(num));
			cCSprite7.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite7.position = new CCPoint(cCSprite6.position.x - cCSprite6.contentSize.width * 0.5f, cCSprite6.position.y - cCSprite6.contentSize.height * 1.25f);
			addChild(cCSprite7, 5, 4031);
			CCSprite cCSprite8 = CCSprite.spriteWithSpriteFrameName("ud_jia.png");
			if (num == 12 || num == 13)
			{
				cCSprite8 = CCSprite.spriteWithSpriteFrameName("ud_jian.png");
			}
			cCSprite8.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite8.position = new CCPoint(cCSprite7.position.x + cCSprite7.contentSize.width, cCSprite7.position.y);
			addChild(cCSprite8, 5, 4032);
			CCLabelAtlas cCLabelAtlas5 = CCLabelAtlas.labelWithString(getJXAddValue(num).ToString(), "GameImages/info_ud_nunber", 20, 30, '0');
			cCLabelAtlas5.anchorPoint = new CCPoint(0f, 0.5f);
			cCLabelAtlas5.position = new CCPoint(cCSprite8.position.x + cCSprite8.contentSize.width, cCSprite8.position.y);
			addChild(cCLabelAtlas5, 5, 4033);
			CCSprite cCSprite9 = CCSprite.spriteWithSpriteFrameName("ud_bai.png");
			cCSprite9.anchorPoint = new CCPoint(0f, 0.5f);
			cCSprite9.position = new CCPoint(cCLabelAtlas5.position.x + cCLabelAtlas5.contentSize.width, cCLabelAtlas5.position.y);
			addChild(cCSprite9, 5, 4034);
		}
		else
		{
			buyInfoCloseCallBack(null);
			showShop(null);
		}
	}

	private string getJXAddSpriteName(int towerID)
	{
		string result = "";
		switch (towerID)
		{
		case 1:
		case 15:
		case 17:
		case 20:
			result = "ud_attack.png";
			break;
		case 2:
		case 7:
			result = "ud_slow_effect.png";
			break;
		case 3:
		case 6:
		case 19:
			result = "ud_speed.png";
			break;
		case 4:
		case 10:
		case 18:
			result = "ud_range.png";
			break;
		case 5:
			result = "ud_add_attack.png";
			break;
		case 8:
			result = "ud_dizzy.png";
			break;
		case 9:
			result = "ud_max_hold.png";
			break;
		case 11:
			result = "ud_lucky.png";
			break;
		case 12:
		case 13:
			result = "ud_reduce_cd.png";
			break;
		case 14:
		case 21:
			result = "ud_growth.png";
			break;
		case 16:
			result = "ud_weak.png";
			break;
		}
		return result;
	}

	private int getJXAddValue(int towerID)
	{
		int result = 0;
		int num = loadTowerLevelStatus(towerID);
		switch (towerID)
		{
		case 1:
		case 9:
		case 11:
		case 16:
			result = 20 * num;
			break;
		case 2:
			result = 5 * num;
			break;
		case 3:
		case 6:
		case 10:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
			result = 10 * num;
			break;
		case 4:
			result = 20 * num;
			break;
		case 5:
			result = 10 * num;
			break;
		case 7:
		case 14:
			result = 5 * num;
			break;
		case 8:
			result = 25 * num;
			break;
		case 12:
		case 13:
		case 15:
			result = 15 * num;
			break;
		}
		return result;
	}

	private int getJXNextValue(int towerID)
	{
		int result = 0;
		int num = loadTowerLevelStatus(towerID);
		switch (towerID)
		{
		case 1:
		case 9:
		case 11:
		case 16:
			result = 20 * (num + 1);
			break;
		case 2:
			result = 5 * (num + 1);
			break;
		case 3:
		case 6:
		case 10:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
			result = 10 * (num + 1);
			break;
		case 4:
			result = 20 * (num + 1);
			break;
		case 5:
			result = 10 * (num + 1);
			break;
		case 7:
		case 14:
			result = 5 * (num + 1);
			break;
		case 8:
			result = 25 * (num + 1);
			break;
		case 12:
		case 13:
		case 15:
			result = 15 * (num + 1);
			break;
		}
		return result;
	}

	private bool loadTowerIfAlreadyBuy(int towerID)
	{
		if (DataTools.loadDataByKey(300 + towerID) != 1)
		{
			return false;
		}
		return true;
	}

	private int loadTowerLevelStatus(int towerID)
	{
		return DataTools.loadDataByKey(400 + towerID);
	}

	private void cellButtonClick(CCObject obj)
	{
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)obj;
		int num = (int)cCMenuItemSprite.userData;
		int num2 = num + 1;
		if (num >= 100)
		{
			num2 = num - 100;
			buyInfoCloseCallBack(null);
		}
		bool flag = loadTowerIfAlreadyBuy(num2);
		int num3 = 0;
		int num4 = 0;
		if (flag)
		{
			num4 = DataTools.loadDataByKey(400 + num2);
			num3 = towerLevelUpdate[num4];
		}
		else
		{
			num3 = Constants.towerSalePrice[num2 - 1];
		}
		int num5 = DataTools.loadDataByKey(2);
		if (num5 >= num3)
		{
			M3AudioManager.shareInstance().playSound(1);
			DataTools.saveDataByKeyValue(2, num5 - num3);
			CCLabelAtlas cCLabelAtlas = (CCLabelAtlas)getChildByTag(1003);
			cCLabelAtlas.setString(DataTools.loadDataByKey(2).ToString());
			CCTableViewCell cCTableViewCell = list.ElementAt(num2 - 1);
			if (flag)
			{
				if (num4 < 3)
				{
					DataTools.saveDataByKeyValue(400 + num2, num4 + 1);
					CCSprite cCSprite = (CCSprite)cCTableViewCell.getChildByTag(2010 + num4);
					CCSpriteFrame displayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("star_b.png");
					cCSprite.DisplayFrame = displayFrame;
					if (num4 + 1 < 3)
					{
						CCLabelAtlas cCLabelAtlas2 = (CCLabelAtlas)cCTableViewCell.getChildByTag(2002);
						cCLabelAtlas2.setString(towerLevelUpdate[num4 + 1].ToString());
						return;
					}
					CCMenu cCMenu = (CCMenu)cCTableViewCell.getChildByTag(2000);
					CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu.getChildByTag(2005);
					cCMenuItemSprite2.Enabled = false;
					cCTableViewCell.getChildByTag(2006).visible = false;
					cCTableViewCell.getChildByTag(2002).visible = false;
					cCTableViewCell.getChildByTag(2001).visible = false;
				}
			}
			else
			{
				CCSpriteFrame displayFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("store_tower_pic_" + (num2 - 1) + "b.png");
				CCSprite cCSprite2 = (CCSprite)cCTableViewCell.getChildByTag(2003);
				cCSprite2.DisplayFrame = displayFrame2;
				string text = null;
				text = ((!Constants.isChinese) ? "store_update_en.png" : "store_update_zh.png");
				CCSpriteFrame displayFrame3 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(text);
				CCSprite cCSprite3 = (CCSprite)cCTableViewCell.getChildByTag(2001);
				cCSprite3.DisplayFrame = displayFrame3;
				CCLabelAtlas cCLabelAtlas3 = (CCLabelAtlas)cCTableViewCell.getChildByTag(2002);
				cCLabelAtlas3.setString(towerLevelUpdate[num4].ToString());
				DataTools.saveDataByKeyValue(300 + num2, 1);
			}
		}
		else
		{
			buyInfoCloseCallBack(null);
			showShop(null);
		}
	}

	private void backButtonCallBack(CCObject obj)
	{
		unscheduleAllSelectors();
		M3AudioManager.shareInstance().playSound(0);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		m_bIsTouchEnabled = false;
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		removeFromParentAndCleanup(cleanup: true);
		SceneControl.goToLevelChoose();
	}

	private void nextButtonCallBack(CCObject obj)
	{
		unscheduleAllSelectors();
		M3AudioManager.shareInstance().playSound(0);
		DemonDefencePC.BattlePreloader.FlushReadyUploads(CCApplication.sharedApplication().GraphicsDevice);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		m_bIsTouchEnabled = false;
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		removeFromParentAndCleanup(cleanup: true);
		SceneControl.goToTowerChoose();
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
		addChild(child, 1000, 1005);
		CCMenu cCMenu = (CCMenu)getChildByTag(1004);
		cCMenu.isTouchEnabled = false;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(3051);
		cCMenu2.isTouchEnabled = false;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("shop_mask.png");
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		cCSprite.scaleX = screenSize.width;
		cCSprite.scaleY = screenSize.height;
		addChild(cCSprite, 4, 3050);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("shop_bg.png");
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		addChild(cCSprite2, 4, 3052);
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
		addChild(cCMenu3, 5, 3053);
		CCMenu cCMenu4 = CCMenu.menuWithItems(cCMenuItemSprite4, cCMenuItemSprite5, cCMenuItemSprite6);
		cCMenu4.alignItemsHorizontallyWithPadding((cCSprite2.contentSize.width - cCMenuItemSprite.contentSize.width * 3f) / 4f);
		cCMenu4.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu4.position = new CCPoint(screenSize.width / 2f, screenSize.height * 0.32f);
		cCMenu4.kCCMenuTouchPriority = -200000;
		addChild(cCMenu4, 5, 3056);
		CCMenuItemSprite cCMenuItemSprite7 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("shopClose_a.png"), CCSprite.spriteWithSpriteFrameName("shopClose_b.png"), this, shopClose);
		CCMenu cCMenu5 = CCMenu.menuWithItems(cCMenuItemSprite7);
		cCMenu5.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu5.position = new CCPoint(screenSize.width / 2f + cCSprite2.contentSize.width * 0.48f, screenSize.height / 2f + cCSprite2.contentSize.height * 0.48f);
		cCMenu5.kCCMenuTouchPriority = -200000;
		addChild(cCMenu5, 5, 3054);
	}

	private void shopItemClickCallBack(CCObject obj)
	{
		int index = (int)((CCMenuItemSprite)obj).userData;
		buy(index);
	}

	private void shopClose(CCObject obj)
	{
		NoTouchLayer noTouchLayer = (NoTouchLayer)getChildByTag(1005);
		if (noTouchLayer != null)
		{
			noTouchLayer.removeNoTouch();
			removeChildByTag(1005, cleanup: true);
		}
		CCMenu cCMenu = (CCMenu)getChildByTag(1004);
		cCMenu.isTouchEnabled = true;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(3051);
		cCMenu2.isTouchEnabled = true;
		CCSprite cCSprite = (CCSprite)getChildByTag(3050);
		cCSprite.removeFromParentAndCleanup(cleanup: true);
		CCSprite cCSprite2 = (CCSprite)getChildByTag(3052);
		cCSprite2.removeFromParentAndCleanup(cleanup: true);
		CCMenu cCMenu3 = (CCMenu)getChildByTag(3053);
		cCMenu3.removeFromParentAndCleanup(cleanup: true);
		CCMenu cCMenu4 = (CCMenu)getChildByTag(3056);
		cCMenu4.removeFromParentAndCleanup(cleanup: true);
		CCMenu cCMenu5 = (CCMenu)getChildByTag(3054);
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
		NoTouchLayer noTouchLayer = (NoTouchLayer)getChildByTag(1005);
		if (noTouchLayer != null)
		{
			noTouchLayer.removeNoTouch();
			removeChildByTag(1005, cleanup: true);
		}
		unscheduleAllSelectors();
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		m_bIsTouchEnabled = false;
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		CCDirector.sharedDirector().purgeCachedData();
		removeFromParentAndCleanup(cleanup: true);
		SceneControl.goToStore();
	}

	public void addGems(int buyValue)
	{
		DataTools.saveDataByKeyValue(2, DataTools.loadDataByKey(2) + buyValue);
		buyComplete(0f);
	}

	public void buyInfoCloseCallBack(CCObject obj)
	{
		NoTouchLayer noTouchLayer = (NoTouchLayer)getChildByTag(1005);
		if (noTouchLayer != null)
		{
			noTouchLayer.removeNoTouch();
			removeChildByTag(1005, cleanup: true);
		}
		if (obj != null)
		{
			CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)obj;
			_ = (int)cCMenuItemSprite.userData;
		}
		for (int i = 0; i < 35; i++)
		{
			getChildByTag(4000 + i)?.removeFromParentAndCleanup(cleanup: true);
		}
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
