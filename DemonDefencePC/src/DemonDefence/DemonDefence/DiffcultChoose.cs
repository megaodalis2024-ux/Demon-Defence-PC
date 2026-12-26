using cocos2d;

namespace DemonDefence;

internal class DiffcultChoose : CCLayer
{
	private const int hard_menu_tag = 997;

	private const int normal_menu_tag = 998;

	private const int easy_menu_tag = 999;

	private const int easy_item_tag = 1000;

	private const int normal_item_tag = 1001;

	private const int hard_item_tag = 1002;

	private CCSize screenSize;

	private int diffcult;

	public static CCScene scene()
	{
		CCScene cCScene = CCScene.node();
		CCLayer child = instance();
		cCScene.addChild(child);
		return cCScene;
	}

	public static CCLayer instance()
	{
		DiffcultChoose diffcultChoose = new DiffcultChoose();
		diffcultChoose.init();
		return diffcultChoose;
	}

	public override bool init()
	{
		SceneControl.inSceneId = SceneControl.ID_SCENE_DIFCHOOSE;
		screenSize = CCDirector.sharedDirector().getWinSize();
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/ui_bg", "GameImages/images/ui_bg");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/diffultChoose", "GameImages/images/diffultChoose");
		DemonDefencePC.BattlePreloader.WarmBattleAsync(DataTools.loadDataByKey(1), TowerChoose.selectedTowerToBattle);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("ui_bg.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.anchorPoint = new CCPoint(0f, 0f);
		addChild(cCSprite, 0);
		string text = null;
		text = ((!Constants.isChinese) ? "dfch_title_en.png" : "dfch_title_zh.png");
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite2.anchorPoint = new CCPoint(0.5f, 1f);
		cCSprite2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.995f);
		addChild(cCSprite2, 5);
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string text6 = null;
		if (Constants.isChinese)
		{
			text2 = "button_back_zh.png";
			text3 = "button_next_zh.png";
			text4 = "dfch_simple_zh.png";
			text5 = "dfch_normal_zh.png";
			text6 = "dfch_hard_zh.png";
		}
		else
		{
			text2 = "button_back_en.png";
			text3 = "button_next_en.png";
			text4 = "dfch_simple_en.png";
			text5 = "dfch_normal_en.png";
			text6 = "dfch_hard_en.png";
		}
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text2), null, this, backButtonCallBack);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text3), null, this, nextButtonCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite, cCMenuItemSprite2);
		cCMenu.alignItemsHorizontallyWithPadding(screenSize.width * 0.5f);
		cCMenu.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.07f);
		addChild(cCMenu, 5);
		CCMenuItemSprite cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text4), null, this, easyModeCallBack);
		CCMenuItemSprite cCMenuItemSprite4 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text5), null, this, normalModeCallBack);
		CCMenuItemSprite cCMenuItemSprite5 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text6), null, this, hardModeCallback);
		CCMenu cCMenu2 = CCMenu.node();
		CCMenu cCMenu3 = CCMenu.node();
		CCMenu cCMenu4 = CCMenu.node();
		cCMenuItemSprite3.userData = 0;
		cCMenuItemSprite4.userData = 0;
		cCMenuItemSprite5.userData = 0;
		cCMenu2.addChild(cCMenuItemSprite3, 0, 1000);
		cCMenu3.addChild(cCMenuItemSprite4, 0, 1001);
		cCMenu4.addChild(cCMenuItemSprite5, 0, 1002);
		cCMenu2.position = new CCPoint(screenSize.width * 0.2f, screenSize.height * 0.58f);
		cCMenu3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.58f);
		cCMenu4.position = new CCPoint(screenSize.width * 0.8f, screenSize.height * 0.58f);
		addChild(cCMenu2, 1, 999);
		addChild(cCMenu3, 1, 998);
		addChild(cCMenu4, 1, 997);
		easyClick();
		return true;
	}

	private void easyModeCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(2);
		easyClick();
	}

	private void normalModeCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(2);
		normalClick();
	}

	private void hardModeCallback(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(2);
		hardClick();
	}

	private void easyClick()
	{
		CCMenu cCMenu = (CCMenu)getChildByTag(999);
		CCMenu cCMenu2 = (CCMenu)getChildByTag(998);
		CCMenu cCMenu3 = (CCMenu)getChildByTag(997);
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)cCMenu.getChildByTag(1000);
		CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu2.getChildByTag(1001);
		CCMenuItemSprite cCMenuItemSprite3 = (CCMenuItemSprite)cCMenu3.getChildByTag(1002);
		if ((int)cCMenuItemSprite.userData == 0)
		{
			diffcult = 0;
			cCMenuItemSprite.scale = 1.25f;
			reorderChild(cCMenu, 3);
			reorderChild(cCMenu2, 1);
			reorderChild(cCMenu3, 1);
			cCMenuItemSprite2.scale = 1f;
			cCMenuItemSprite3.scale = 1f;
			cCMenuItemSprite2.userData = 0;
			cCMenuItemSprite3.userData = 0;
			cCMenuItemSprite.userData = 1;
		}
	}

	private void normalClick()
	{
		CCMenu cCMenu = (CCMenu)getChildByTag(999);
		CCMenu cCMenu2 = (CCMenu)getChildByTag(998);
		CCMenu cCMenu3 = (CCMenu)getChildByTag(997);
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)cCMenu.getChildByTag(1000);
		CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu2.getChildByTag(1001);
		CCMenuItemSprite cCMenuItemSprite3 = (CCMenuItemSprite)cCMenu3.getChildByTag(1002);
		if ((int)cCMenuItemSprite2.userData == 0)
		{
			diffcult = 1;
			cCMenuItemSprite2.scale = 1.25f;
			reorderChild(cCMenu2, 3);
			reorderChild(cCMenu, 1);
			reorderChild(cCMenu3, 1);
			cCMenuItemSprite.scale = 1f;
			cCMenuItemSprite3.scale = 1f;
			cCMenuItemSprite.userData = 0;
			cCMenuItemSprite3.userData = 0;
			cCMenuItemSprite2.userData = 1;
		}
	}

	private void hardClick()
	{
		CCMenu cCMenu = (CCMenu)getChildByTag(999);
		CCMenu cCMenu2 = (CCMenu)getChildByTag(998);
		CCMenu cCMenu3 = (CCMenu)getChildByTag(997);
		CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)cCMenu.getChildByTag(1000);
		CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu2.getChildByTag(1001);
		CCMenuItemSprite cCMenuItemSprite3 = (CCMenuItemSprite)cCMenu3.getChildByTag(1002);
		if ((int)cCMenuItemSprite3.userData == 0)
		{
			diffcult = 2;
			cCMenuItemSprite3.scale = 1.25f;
			reorderChild(cCMenu3, 3);
			reorderChild(cCMenu2, 1);
			reorderChild(cCMenu, 1);
			cCMenuItemSprite.scale = 1f;
			cCMenuItemSprite2.scale = 1f;
			cCMenuItemSprite2.userData = 0;
			cCMenuItemSprite.userData = 0;
			cCMenuItemSprite3.userData = 1;
		}
	}

	private void backButtonCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToTowerChoose();
	}

	private void nextButtonCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		DataTools.saveDataByKeyValue(4, diffcult);
		DemonDefencePC.BattlePreloader.FlushReadyUploads(CCApplication.sharedApplication().GraphicsDevice);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToBattle();
	}
}
