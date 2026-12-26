using cocos2d;

namespace DemonDefence;

internal class LevelChoose : CCLayer
{
	private const int totalLevel = 9;

	private const int level_pic_tag = 1000;

	private const int level_pic_menu_botton = 1001;

	private const int level_pic_menu_button_left = 1002;

	private const int level_pic_menu_button_right = 1003;

	private const int level_layer_switch_menu_tag = 1005;

	private const int level_lock_tag = 1009;

	private const int level_behind_tag = 1010;

	private const int level_point_tag = 1020;

	private const int cjTagStart = 2000;

	private int themeChoose;

	private int currentLevelChoose;

	private int level_unlock;

	private bool isCouldTouchArrow;

	private CCSize screenSize;

	public static CCScene scene()
	{
		CCScene cCScene = CCScene.node();
		CCLayer child = instance();
		cCScene.addChild(child);
		return cCScene;
	}

	public static CCLayer instance()
	{
		LevelChoose levelChoose = new LevelChoose();
		levelChoose.init();
		return levelChoose;
	}

	public override bool init()
	{
		SceneControl.inSceneId = SceneControl.ID_SCENE_LEVEL;
		screenSize = CCDirector.sharedDirector().getWinSize();
		themeChoose = DataTools.loadDataByKey(1);
		string text = "theme" + themeChoose + "SmallMap";
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/ui_bg", "GameImages/images/ui_bg");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/lechCommon", "GameImages/images/lechCommon");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/" + text, "GameImages/images/" + text);
		isCouldTouchArrow = true;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("ui_bg.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.anchorPoint = new CCPoint(0f, 0f);
		addChild(cCSprite, 0);
		level_unlock = DataTools.loadDataByKey(100 + themeChoose);
		string text2 = null;
		text2 = ((!Constants.isChinese) ? "lech_title_en.png" : "lech_title_zh.png");
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(text2);
		cCSprite2.anchorPoint = new CCPoint(0.5f, 1f);
		cCSprite2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.99f);
		addChild(cCSprite2, 1);
		currentLevelChoose = DataTools.loadDataByKey(200 + themeChoose);
		string pszSpriteFrameName = "lech_theme_" + themeChoose + "_level_" + currentLevelChoose + ".png";
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName), CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName), this, nextButtonCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCMenu, 2, 1000);
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName("lech_bd_0.png");
		cCSprite3.position = new CCPoint(cCMenu.position.x, cCMenu.position.y);
		addChild(cCSprite3, 1, 1010);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("lech_lt_a.png"), CCSprite.spriteWithSpriteFrameName("lech_lt_b.png"), this, levelLeftButtonCallBack);
		CCMenuItemSprite cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("lech_rt_a.png"), CCSprite.spriteWithSpriteFrameName("lech_rt_b.png"), this, levelRightButtonCallBack);
		CCMenu cCMenu2 = CCMenu.node();
		cCMenu2.addChild(cCMenuItemSprite2, 1, 1002);
		cCMenu2.addChild(cCMenuItemSprite3, 1, 1003);
		cCMenu2.alignItemsHorizontallyWithPadding(screenSize.width * 0.7f);
		cCMenu2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCMenu2, 3, 1001);
		if (currentLevelChoose == 0)
		{
			cCMenuItemSprite2.visible = false;
		}
		else if (currentLevelChoose == 9)
		{
			cCMenuItemSprite3.visible = false;
		}
		float num = screenSize.width * 0.025f;
		float width = CCSprite.spriteWithSpriteFrameName("lech_p_a.png").contentSize.width;
		float num2 = 10f * width + 11f * num;
		float num3 = (screenSize.width - num2) / 2f;
		for (int i = 0; i < 10; i++)
		{
			CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName("lech_p_a.png");
			cCSprite4.position = new CCPoint(num3 + (float)(i + 1) * num + width * (float)i + width * 0.5f, screenSize.height * 0.15f);
			addChild(cCSprite4, 5, 1020 + i);
		}
		((CCSprite)getChildByTag(1020 + currentLevelChoose)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("lech_p_b.png");
		string text3 = null;
		string text4 = null;
		if (Constants.isChinese)
		{
			text3 = "lech_button_back_zh.png";
			text4 = "lech_button_next_zh.png";
		}
		else
		{
			text3 = "lech_button_back_en.png";
			text4 = "lech_button_next_en.png";
		}
		CCMenuItemSprite cCMenuItemSprite4 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text3), CCSprite.spriteWithSpriteFrameName(text3), this, backButtonCallBack);
		CCMenuItemSprite cCMenuItemSprite5 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text4), CCSprite.spriteWithSpriteFrameName(text4), this, nextButtonCallBack);
		CCMenu cCMenu3 = CCMenu.menuWithItems(cCMenuItemSprite4, cCMenuItemSprite5);
		cCMenu3.alignItemsHorizontallyWithPadding(screenSize.width * 0.5f);
		cCMenu3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.09f);
		addChild(cCMenu3, 3, 1005);
		createCJ();
		return true;
	}

	private void createCJ()
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string text6 = null;
		string text7 = null;
		if (Constants.isChinese)
		{
			text = "lech_cj_jd_title_zh.png";
			text2 = "lech_cj_zd_title_zh.png";
			text3 = "lech_cj_kn_title_zh.png";
			text4 = "lech_cj_pass_zh.png";
			text5 = "lech_cj_ob_clear_zh.png";
			text6 = "lech_cj_mt_clear_zh.png";
			text7 = "lech_cj_perfect_zh.png";
		}
		else
		{
			text = "lech_cj_jd_title_en.png";
			text2 = "lech_cj_zd_title_en.png";
			text3 = "lech_cj_kn_title_en.png";
			text4 = "lech_cj_pass_en.png";
			text5 = "lech_cj_ob_clear_en.png";
			text6 = "lech_cj_mt_clear_en.png";
			text7 = "lech_cj_perfect_en.png";
		}
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite.position = new CCPoint(screenSize.width * 0.1f, screenSize.height * 0.82f);
		addChild(cCSprite, 3, 2000);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(text6);
		cCSprite2.position = new CCPoint(screenSize.width * 0.2f, cCSprite.position.y);
		addChild(cCSprite2, 3, 2001);
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName(text5);
		cCSprite3.position = new CCPoint(screenSize.width * 0.77f, cCSprite.position.y);
		addChild(cCSprite3, 3, 2002);
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName(text4);
		cCSprite4.position = new CCPoint(screenSize.width * 0.85f, cCSprite.position.y);
		addChild(cCSprite4, 3, 2003);
		CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName(text7);
		cCSprite5.position = new CCPoint(screenSize.width * 0.93f, cCSprite.position.y);
		addChild(cCSprite5, 3, 2004);
		CCSprite cCSprite6 = CCSprite.spriteWithSpriteFrameName(text2);
		cCSprite6.position = new CCPoint(cCSprite.position.x, cCSprite.position.y - cCSprite6.contentSize.height * 0.6f);
		addChild(cCSprite6, 3, 2005);
		CCSprite cCSprite7 = CCSprite.spriteWithSpriteFrameName(text6);
		cCSprite7.position = new CCPoint(cCSprite2.position.x, cCSprite6.position.y);
		addChild(cCSprite7, 3, 2006);
		CCSprite cCSprite8 = CCSprite.spriteWithSpriteFrameName(text5);
		cCSprite8.position = new CCPoint(cCSprite3.position.x, cCSprite6.position.y);
		addChild(cCSprite8, 3, 2007);
		CCSprite cCSprite9 = CCSprite.spriteWithSpriteFrameName(text4);
		cCSprite9.position = new CCPoint(cCSprite4.position.x, cCSprite6.position.y);
		addChild(cCSprite9, 3, 2008);
		CCSprite cCSprite10 = CCSprite.spriteWithSpriteFrameName(text7);
		cCSprite10.position = new CCPoint(cCSprite5.position.x, cCSprite6.position.y);
		addChild(cCSprite10, 3, 2009);
		CCSprite cCSprite11 = CCSprite.spriteWithSpriteFrameName(text3);
		cCSprite11.position = new CCPoint(cCSprite6.position.x, cCSprite6.position.y - cCSprite11.contentSize.height * 0.6f);
		addChild(cCSprite11, 3, 2010);
		CCSprite cCSprite12 = CCSprite.spriteWithSpriteFrameName(text6);
		cCSprite12.position = new CCPoint(cCSprite2.position.x, cCSprite11.position.y);
		addChild(cCSprite12, 3, 2011);
		CCSprite cCSprite13 = CCSprite.spriteWithSpriteFrameName(text5);
		cCSprite13.position = new CCPoint(cCSprite3.position.x, cCSprite11.position.y);
		addChild(cCSprite13, 3, 2012);
		CCSprite cCSprite14 = CCSprite.spriteWithSpriteFrameName(text4);
		cCSprite14.position = new CCPoint(cCSprite4.position.x, cCSprite11.position.y);
		addChild(cCSprite14, 3, 2013);
		CCSprite cCSprite15 = CCSprite.spriteWithSpriteFrameName(text7);
		cCSprite15.position = new CCPoint(cCSprite5.position.x, cCSprite11.position.y);
		addChild(cCSprite15, 3, 2014);
		int monsterClearData = DataTools.getMonsterClearData(themeChoose, 0, currentLevelChoose);
		int objectClearData = DataTools.getObjectClearData(themeChoose, 0, currentLevelChoose);
		int levelPassData = DataTools.getLevelPassData(themeChoose, 0, currentLevelChoose);
		int perfectData = DataTools.getPerfectData(themeChoose, 0, currentLevelChoose);
		cCSprite2.visible = monsterClearData != 0;
		cCSprite3.visible = objectClearData != 0;
		cCSprite4.visible = levelPassData != 0;
		cCSprite5.visible = perfectData != 0;
		cCSprite.visible = cCSprite4.visible;
		int monsterClearData2 = DataTools.getMonsterClearData(themeChoose, 1, currentLevelChoose);
		int objectClearData2 = DataTools.getObjectClearData(themeChoose, 1, currentLevelChoose);
		int levelPassData2 = DataTools.getLevelPassData(themeChoose, 1, currentLevelChoose);
		int perfectData2 = DataTools.getPerfectData(themeChoose, 1, currentLevelChoose);
		cCSprite7.visible = monsterClearData2 != 0;
		cCSprite8.visible = objectClearData2 != 0;
		cCSprite9.visible = levelPassData2 != 0;
		cCSprite10.visible = perfectData2 != 0;
		cCSprite6.visible = cCSprite9.visible;
		int monsterClearData3 = DataTools.getMonsterClearData(themeChoose, 2, currentLevelChoose);
		int objectClearData3 = DataTools.getObjectClearData(themeChoose, 2, currentLevelChoose);
		int levelPassData3 = DataTools.getLevelPassData(themeChoose, 2, currentLevelChoose);
		int perfectData3 = DataTools.getPerfectData(themeChoose, 2, currentLevelChoose);
		cCSprite12.visible = monsterClearData3 != 0;
		cCSprite13.visible = objectClearData3 != 0;
		cCSprite14.visible = levelPassData3 != 0;
		cCSprite15.visible = perfectData3 != 0;
		cCSprite11.visible = cCSprite14.visible;
	}

	private void deleteCJ()
	{
		for (int i = 0; i < 15; i++)
		{
			getChildByTag(2000 + i)?.removeFromParentAndCleanup(cleanup: true);
		}
	}

	private void levelPicMove(int direct)
	{
		isCouldTouchArrow = false;
		deleteCJ();
		CCNode childByTag = getChildByTag(1000);
		float x = ((direct == 0) ? (0f - screenSize.width) : screenSize.width);
		CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.2f, new CCPoint(x, 0f));
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeSelf);
		CCSequence cCSequence = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFuncN);
		childByTag.runAction(cCSequence);
		getChildByTag(1009)?.runAction((CCActionInterval)cCSequence.copy());
		CCNode childByTag2 = getChildByTag(1010);
		childByTag2.runAction((CCActionInterval)cCSequence.copy());
		int num = 0;
		num = ((direct != 0) ? (currentLevelChoose - 1) : (currentLevelChoose + 1));
		string pszSpriteFrameName = "lech_theme_" + themeChoose + "_level_" + num + ".png";
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName), CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName), this, nextButtonCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		if (direct == 0)
		{
			cCMenu.position = new CCPoint(screenSize.width * 1.5f, screenSize.height * 0.5f);
		}
		else
		{
			cCMenu.position = new CCPoint((0f - screenSize.width) * 0.5f, screenSize.height * 0.5f);
		}
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, moveOverCallBack);
		CCSequence action = (CCSequence)CCSequence.actions((CCActionInterval)cCMoveBy.copy(), cCCallFunc);
		cCMenu.runAction(action);
		addChild(cCMenu, 2, 1000);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("lech_bd_0.png");
		cCSprite.position = new CCPoint(cCMenu.position.x, cCMenu.position.y);
		cCSprite.runAction((CCActionInterval)cCMoveBy.copy());
		addChild(cCSprite, 1, 1010);
		if (num > level_unlock)
		{
			CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("lech_lock.png");
			cCSprite2.position = new CCPoint(cCMenu.position.x, cCMenu.position.y);
			cCSprite2.runAction((CCActionInterval)cCMoveBy.copy());
			addChild(cCSprite2, 4, 1009);
		}
	}

	private void moveOverCallBack()
	{
		isCouldTouchArrow = true;
		CCMenu cCMenu = (CCMenu)getChildByTag(1001);
		if (currentLevelChoose == 0)
		{
			((CCMenuItemSprite)cCMenu.getChildByTag(1002)).visible = false;
		}
		else if (currentLevelChoose == 9)
		{
			((CCMenuItemSprite)cCMenu.getChildByTag(1003)).visible = false;
		}
		else
		{
			((CCMenuItemSprite)cCMenu.getChildByTag(1002)).visible = true;
			((CCMenuItemSprite)cCMenu.getChildByTag(1003)).visible = true;
		}
		createCJ();
	}

	private void levelLeftButtonCallBack(CCObject obj)
	{
		if (isCouldTouchArrow)
		{
			M3AudioManager.shareInstance().playSound(0);
			if (currentLevelChoose > 0)
			{
				levelPicMove(1);
				((CCSprite)getChildByTag(1020 + currentLevelChoose)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("lech_p_a.png");
				currentLevelChoose--;
				((CCSprite)getChildByTag(1020 + currentLevelChoose)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("lech_p_b.png");
			}
		}
	}

	private void levelRightButtonCallBack(CCObject obj)
	{
		if (isCouldTouchArrow)
		{
			M3AudioManager.shareInstance().playSound(0);
			if (currentLevelChoose < 9)
			{
				levelPicMove(0);
				((CCSprite)getChildByTag(1020 + currentLevelChoose)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("lech_p_a.png");
				currentLevelChoose++;
				((CCSprite)getChildByTag(1020 + currentLevelChoose)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("lech_p_b.png");
			}
		}
	}

	private void backButtonCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToThemeChoose();
	}

	private void nextButtonCallBack(CCObject obj)
	{
		if (SceneControl.inSceneId == SceneControl.ID_SCENE_LEVEL)
		{
			M3AudioManager.shareInstance().playSound(0);
			if (currentLevelChoose <= level_unlock)
			{
				((CCMenu)getChildByTag(1000))?.removeFromParentAndCleanup(cleanup: true);
				CCMenu cCMenu = (CCMenu)getChildByTag(1005);
				CCMenu cCMenu2 = (CCMenu)getChildByTag(1001);
				DataTools.saveDataByKeyValue(200 + themeChoose, currentLevelChoose);
				removeAllChildrenWithCleanup(cleanup: true);
				CCSpriteFrameCache.purgeSharedSpriteFrameCache();
				CCDirector.sharedDirector().purgeCachedData();
				SceneControl.goToStore();
			}
		}
	}

	private void removeSelf(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}

	public override void onExit()
	{
		base.onExit();
	}
}
