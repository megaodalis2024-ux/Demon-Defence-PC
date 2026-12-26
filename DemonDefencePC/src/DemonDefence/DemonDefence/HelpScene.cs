using cocos2d;

namespace DemonDefence;

internal class HelpScene : CCLayer
{
	private static int arrowMenuTag = 1000;

	private static int arrowMenuItemPre = 1001;

	private static int arrowMenuItemNext = 1002;

	private static int bgTag = 1003;

	private CCSize screenSize;

	private int currentHelpIndex;

	public override bool init()
	{
		SceneControl.inSceneId = SceneControl.ID_SCENE_HELP;
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_help0", "GameImages/images/res_help0");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_help1", "GameImages/images/res_help1");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_help2", "GameImages/images/res_help2");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_help3", "GameImages/images/res_help3");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/res_help4", "GameImages/images/res_help4");
		screenSize = CCDirector.sharedDirector().getWinSize();
		string text = null;
		string text2 = null;
		if (Constants.isChinese)
		{
			text = "help_0_zh.png";
			text2 = "back_zh.png";
		}
		else
		{
			text = "help_0_en.png";
			text2 = "back_en.png";
		}
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		currentHelpIndex = 0;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName(text);
		cCSprite.position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
		cCSprite.scaleX = winSize.width / cCSprite.contentSize.width;
		cCSprite.scaleY = winSize.height / cCSprite.contentSize.height;
		addChild(cCSprite, 0, bgTag);
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text2), null, this, backClickCallBack);
		CCMenu cCMenu = CCMenu.menuWithItems(cCMenuItemSprite);
		cCMenu.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu.position = new CCPoint(winSize.width * 0.075f, winSize.height * 0.08f);
		addChild(cCMenu, 1);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("pre.png"), null, this, preClickCallBack);
		CCMenuItemSprite child = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("next.png"), null, this, nextClickCallBack);
		CCMenu cCMenu2 = CCMenu.node();
		cCMenuItemSprite2.visible = false;
		cCMenu2.addChild(cCMenuItemSprite2, 0, arrowMenuItemPre);
		cCMenu2.addChild(child, 0, arrowMenuItemNext);
		cCMenu2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu2.position = new CCPoint(winSize.width * 0.8f, winSize.height * 0.08f);
		cCMenu2.alignItemsHorizontallyWithPadding(winSize.width * 0.02f);
		addChild(cCMenu2, 1, arrowMenuTag);
		return true;
	}

	public static CCScene scene()
	{
		CCScene cCScene = CCScene.node();
		HelpScene child = create();
		cCScene.addChild(child);
		return cCScene;
	}

	public static HelpScene create()
	{
		HelpScene helpScene = new HelpScene();
		helpScene.init();
		return helpScene;
	}

	private void backClickCallBack(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToMain();
	}

	private void preClickCallBack(CCObject obj)
	{
		currentHelpIndex--;
		string text = null;
		text = ((!Constants.isChinese) ? ("help_" + currentHelpIndex + "_en.png") : ("help_" + currentHelpIndex + "_zh.png"));
		CCMenu cCMenu = (CCMenu)getChildByTag(arrowMenuTag);
		if (currentHelpIndex == 0)
		{
			CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)cCMenu.getChildByTag(arrowMenuItemPre);
			cCMenuItemSprite.visible = false;
		}
		CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu.getChildByTag(arrowMenuItemNext);
		cCMenuItemSprite2.visible = true;
		CCSpriteFrame displayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(text);
		CCSprite cCSprite = (CCSprite)getChildByTag(bgTag);
		cCSprite.DisplayFrame = displayFrame;
		M3AudioManager.shareInstance().playSound(0);
	}

	private void nextClickCallBack(CCObject obj)
	{
		currentHelpIndex++;
		string text = null;
		text = ((!Constants.isChinese) ? ("help_" + currentHelpIndex + "_en.png") : ("help_" + currentHelpIndex + "_zh.png"));
		CCMenu cCMenu = (CCMenu)getChildByTag(arrowMenuTag);
		if (currentHelpIndex == 4)
		{
			CCMenuItemSprite cCMenuItemSprite = (CCMenuItemSprite)cCMenu.getChildByTag(arrowMenuItemNext);
			cCMenuItemSprite.visible = false;
		}
		CCMenuItemSprite cCMenuItemSprite2 = (CCMenuItemSprite)cCMenu.getChildByTag(arrowMenuItemPre);
		cCMenuItemSprite2.visible = true;
		CCSpriteFrame displayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(text);
		CCSprite cCSprite = (CCSprite)getChildByTag(bgTag);
		cCSprite.DisplayFrame = displayFrame;
		M3AudioManager.shareInstance().playSound(0);
	}
}
