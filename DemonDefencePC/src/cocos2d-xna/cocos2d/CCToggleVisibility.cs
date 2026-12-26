namespace cocos2d;

public class CCToggleVisibility : CCActionInstant
{
	~CCToggleVisibility()
	{
	}

	public new static CCToggleVisibility action()
	{
		return new CCToggleVisibility();
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		pTarget.visible = !pTarget.visible;
	}
}
