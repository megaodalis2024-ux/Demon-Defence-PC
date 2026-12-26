using cocos2d;

namespace DemonDefence;

internal class NoTouchLayer : CCLayer
{
	public static NoTouchLayer create()
	{
		NoTouchLayer noTouchLayer = new NoTouchLayer();
		noTouchLayer.init();
		return noTouchLayer;
	}

	public new bool init()
	{
		isTouchEnabled = false;
		registerWithTouchDispatcher();
		return true;
	}

	public override void registerWithTouchDispatcher()
	{
		CCTouchDispatcher.sharedDispatcher().addTargetedDelegate(this, -100000, bSwallowsTouches: true);
		base.registerWithTouchDispatcher();
	}

	public override bool ccTouchBegan(CCTouch pTouch, CCEvent pEvent)
	{
		return true;
	}

	public override void ccTouchMoved(CCTouch pTouch, CCEvent pEvent)
	{
	}

	public override void ccTouchEnded(CCTouch pTouch, CCEvent pEvent)
	{
	}

	public void removeNoTouch()
	{
		CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
	}
}
