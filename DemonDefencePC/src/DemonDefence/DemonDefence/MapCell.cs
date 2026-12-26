using cocos2d;

namespace DemonDefence;

internal class MapCell : CCNode
{
	public static int TYPE_NULL = 0;

	public static int TYPE_BLOCK = 1;

	public static int TYPE_TOWER = 2;

	public static int TYPE_ROAD = 3;

	public static int TYPE_SPECIAL_TOWER = 4;

	public int type;

	public CCSprite posSelector;

	public virtual bool init()
	{
		posSelector = null;
		type = TYPE_NULL;
		return true;
	}

	public static MapCell create()
	{
		MapCell mapCell = new MapCell();
		mapCell.init();
		return mapCell;
	}

	public virtual void createSprite()
	{
		posSelector = CCSprite.spriteWithSpriteFrameName("select0.png");
		posSelector.visible = false;
		addChild(posSelector, 10);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 2; i++)
		{
			string pszName = "select" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.2f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		posSelector.runAction(action2);
	}

	public virtual void showWhatToDo()
	{
		posSelector.visible = true;
	}

	public virtual void hideWhatToDo()
	{
		posSelector.visible = false;
	}

	public void gameStartShowCouldBuiding()
	{
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("game_start_7.png");
		CCFadeOut cCFadeOut = CCFadeOut.actionWithDuration(1f);
		CCFadeIn cCFadeIn = CCFadeIn.actionWithDuration(1f);
		CCSequence action = (CCSequence)CCSequence.actions(cCFadeOut, cCFadeIn);
		CCRepeat cCRepeat = CCRepeat.actionWithAction(action, 3u);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, gameStartRemoveBase);
		CCSequence action2 = (CCSequence)CCSequence.actions(cCRepeat, cCCallFuncN);
		cCSprite.runAction(action2);
		addChild(cCSprite);
	}

	public void gameStartRemoveBase(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
