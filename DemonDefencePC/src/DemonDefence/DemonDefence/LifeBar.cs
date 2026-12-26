using cocos2d;

namespace DemonDefence;

internal class LifeBar : CCNode
{
	private CCSprite baseBar;

	private CCProgressTimer green;

	private CCProgressTimer red;

	private int currentPercent;

	public void init()
	{
		currentPercent = 100;
	}

	public static LifeBar create()
	{
		LifeBar lifeBar = new LifeBar();
		lifeBar.init();
		return lifeBar;
	}

	public void createSpirte()
	{
		baseBar = CCSprite.spriteWithFile("GameImages/lifebar_grey1");
		addChild(baseBar, 0);
		green = CCProgressTimer.progressWithFile("GameImages/lifebar_green");
		green.Type = CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR;
		green.Percentage = currentPercent;
		addChild(green, 2);
		red = CCProgressTimer.progressWithFile("GameImages/lifebar_red");
		red.Type = CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR;
		red.Percentage = currentPercent;
		addChild(red, 1);
	}

	public void runProgress(int percent)
	{
		CCProgressFromTo cCProgressFromTo = CCProgressFromTo.actionWithDuration(0.1f, currentPercent, percent);
		CCCallFuncND cCCallFuncND = CCCallFuncND.actionWithTarget(this, redProgress, percent);
		CCSequence action = (CCSequence)CCSequence.actions(cCProgressFromTo, cCCallFuncND);
		green.runAction(action);
	}

	public void redProgress(CCNode node, object per)
	{
		int num = (int)per;
		CCProgressFromTo action = CCProgressFromTo.actionWithDuration(0.5f, currentPercent, num);
		red.runAction(action);
		currentPercent = num;
	}

	public void hide()
	{
		visible = false;
	}

	public void scaleHide(float dt)
	{
		unschedule(scaleHide);
		CCScaleTo cCScaleTo = CCScaleTo.actionWithDuration(0.2f, 0.5f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, hide);
		CCSequence action = (CCSequence)CCSequence.actions(cCScaleTo, cCCallFunc);
		runAction(action);
	}

	public void show()
	{
		unschedule(scaleHide);
		scale = 1f;
		stopAllActions();
		visible = true;
		schedule(scaleHide, 3f);
	}
}
