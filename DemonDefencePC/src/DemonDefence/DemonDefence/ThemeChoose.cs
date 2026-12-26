using cocos2d;

namespace DemonDefence;

internal class ThemeChoose : CCLayer
{
	private const int theme_pic_tag = 1000;

	private const int theme_pic_menu_botton = 1001;

	private const int theme_pic_menu_button_left = 1002;

	private const int theme_pic_menu_button_right = 1003;

	private const int theme_lock_tag = 1006;

	private const int theme_layer_switch_menu_tag = 1007;

	private const int theme_point_tag = 1020;

	private int theme_unclock;

	private int currentThemeID;

	private CCSize themeCellSize;

	private CCSize screenSize;

	private bool isCouldTouch = true;

	public static CCScene scene()
	{
		CCScene cCScene = CCScene.node();
		CCLayer child = instance();
		cCScene.addChild(child);
		return cCScene;
	}

	public static CCLayer instance()
	{
		ThemeChoose themeChoose = new ThemeChoose();
		themeChoose.init();
		return themeChoose;
	}

	public override bool init()
	{
		SceneControl.inSceneId = SceneControl.ID_SCENE_THEME;
		screenSize = CCDirector.sharedDirector().getWinSize();
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/ui_bg", "GameImages/images/ui_bg");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/themeChoose", "GameImages/images/themeChoose");
		theme_unclock = DataTools.loadDataByKey(0);
		currentThemeID = 0;
		themeCellSize = new CCSize(screenSize.width, screenSize.height * 0.75f);
		createLayer();
		return true;
	}

	private void createLayer()
	{
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("ui_bg.png");
		cCSprite.scaleX = screenSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.anchorPoint = new CCPoint(0f, 0f);
		addChild(cCSprite, 0);
		string text = null;
		text = ((!Constants.isChinese) ? "mech_title_en.png" : "mech_title_zh.png");
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite2.anchorPoint = new CCPoint(0.5f, 1f);
		cCSprite2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.99f);
		addChild(cCSprite2, 1);
		string text2 = null;
		text2 = ((!Constants.isChinese) ? ("mech_theme_pic_" + currentThemeID + "_en.png") : ("mech_theme_pic_" + currentThemeID + "_zh.png"));
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text2), CCSprite.spriteWithSpriteFrameName(text2), this, nextButtonCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.58f);
		addChild(cCMenu, 1, 1000);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("mech_theme_lt_a.png"), CCSprite.spriteWithSpriteFrameName("mech_theme_lt_b.png"), this, themeLeftButtonCallBack);
		CCMenuItemSprite child = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("mech_theme_rt_a.png"), CCSprite.spriteWithSpriteFrameName("mech_theme_rt_b.png"), this, themeRightButtonCallBack);
		CCMenu cCMenu2 = CCMenu.node();
		cCMenu2.addChild(cCMenuItemSprite2, 1, 1002);
		cCMenu2.addChild(child, 1, 1003);
		cCMenu2.alignItemsHorizontallyWithPadding(screenSize.width * 0.7f);
		cCMenu2.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCMenu2, 1, 1001);
		cCMenuItemSprite2.visible = false;
		float num = screenSize.width * 0.025f;
		float width = CCSprite.spriteWithSpriteFrameName("mech_p_a.png").contentSize.width;
		float num2 = (float)(Constants.totalTheme + 1) * width + (float)(Constants.totalTheme + 2) * num;
		float num3 = (screenSize.width - num2) / 2f;
		for (int i = 0; i < Constants.totalTheme + 1; i++)
		{
			CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName("mech_p_a.png");
			cCSprite3.position = new CCPoint(num3 + (float)(i + 1) * num + width * (float)i + width * 0.5f, screenSize.height * 0.15f);
			addChild(cCSprite3, 3, 1020 + i);
		}
		((CCSprite)getChildByTag(1020)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("mech_p_b.png");
		string text3 = null;
		string text4 = null;
		if (Constants.isChinese)
		{
			text3 = "mech_button_back_zh.png";
			text4 = "mech_button_next_zh.png";
		}
		else
		{
			text3 = "mech_button_back_en.png";
			text4 = "mech_button_next_en.png";
		}
		CCMenuItemSprite cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text3), CCSprite.spriteWithSpriteFrameName(text3), this, backButtonCallBack);
		CCMenuItemSprite cCMenuItemSprite4 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text4), CCSprite.spriteWithSpriteFrameName(text4), this, nextButtonCallBack);
		CCMenu cCMenu3 = CCMenu.menuWithItems(cCMenuItemSprite3, cCMenuItemSprite4);
		cCMenu3.alignItemsHorizontallyWithPadding(screenSize.width * 0.5f);
		cCMenu3.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.09f);
		addChild(cCMenu3, 1, 1007);
	}

	private void themeLeftButtonCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		if (isCouldTouch)
		{
			isCouldTouch = false;
			if (currentThemeID > 0)
			{
				themePicMove(1);
				((CCSprite)getChildByTag(1020 + currentThemeID)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("mech_p_a.png");
				currentThemeID--;
				((CCSprite)getChildByTag(1020 + currentThemeID)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("mech_p_b.png");
			}
		}
	}

	private void themeRightButtonCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		if (isCouldTouch)
		{
			isCouldTouch = false;
			if (currentThemeID < Constants.totalTheme)
			{
				themePicMove(0);
				((CCSprite)getChildByTag(1020 + currentThemeID)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("mech_p_a.png");
				currentThemeID++;
				((CCSprite)getChildByTag(1020 + currentThemeID)).DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName("mech_p_b.png");
			}
		}
	}

	private void themePicMove(int direct)
	{
		CCNode childByTag = getChildByTag(1000);
		CCNode childByTag2 = getChildByTag(1006);
		float x = ((direct == 0) ? (0f - screenSize.width) : screenSize.width);
		CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.2f, new CCPoint(x, 0f));
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeSelf);
		CCSequence cCSequence = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFuncN);
		childByTag.runAction(cCSequence);
		childByTag2?.runAction((CCActionInterval)cCSequence.copy());
		int num = 0;
		num = ((direct != 0) ? (currentThemeID - 1) : (currentThemeID + 1));
		string text = null;
		text = ((!Constants.isChinese) ? ("mech_theme_pic_" + num + "_en.png") : ("mech_theme_pic_" + num + "_zh.png"));
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text), CCSprite.spriteWithSpriteFrameName(text), this, nextButtonCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		if (direct == 0)
		{
			cCMenu.position = new CCPoint(screenSize.width * 1.5f, screenSize.height * 0.58f);
		}
		else
		{
			cCMenu.position = new CCPoint((0f - screenSize.width) * 0.5f, screenSize.height * 0.58f);
		}
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, moveOverCallBack);
		CCSequence action = (CCSequence)CCSequence.actions((CCActionInterval)cCMoveBy.copy(), cCCallFunc);
		cCMenu.runAction(action);
		addChild(cCMenu, 1, 1000);
		if (num > theme_unclock)
		{
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("mech_lock.png");
			cCSprite.position = new CCPoint(cCMenu.position.x, cCMenu.position.y);
			cCSprite.runAction((CCActionInterval)cCMoveBy.copy());
			addChild(cCSprite, 3, 1006);
		}
	}

	private void moveOverCallBack()
	{
		isCouldTouch = true;
		CCMenu cCMenu = (CCMenu)getChildByTag(1001);
		if (currentThemeID == 0)
		{
			((CCMenuItemSprite)cCMenu.getChildByTag(1002)).visible = false;
			return;
		}
		if (currentThemeID == Constants.totalTheme)
		{
			((CCMenuItemSprite)cCMenu.getChildByTag(1003)).visible = false;
			return;
		}
		((CCMenuItemSprite)cCMenu.getChildByTag(1002)).visible = true;
		((CCMenuItemSprite)cCMenu.getChildByTag(1003)).visible = true;
	}

	private void backButtonCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		removeFromParentAndCleanup(cleanup: true);
		SceneControl.goToMain();
	}

	private void nextButtonCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		if (currentThemeID <= theme_unclock)
		{
			DataTools.saveDataByKeyValue(1, currentThemeID);
			removeAllChildrenWithCleanup(cleanup: true);
			CCSpriteFrameCache.purgeSharedSpriteFrameCache();
			CCDirector.sharedDirector().purgeCachedData();
			SceneControl.goToLevelChoose();
		}
	}

	private void removeSelf(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
