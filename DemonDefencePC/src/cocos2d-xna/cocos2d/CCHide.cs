namespace cocos2d;

public class CCHide : CCActionInstant
{
	~CCHide()
	{
	}

	public new static CCHide action()
	{
		return new CCHide();
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		pTarget.visible = false;
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCShow.action();
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCHide cCHide = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCHide = (CCHide)pZone.m_pCopyObject;
		}
		else
		{
			cCHide = new CCHide();
			pZone = new CCZone(cCHide);
		}
		base.copyWithZone(pZone);
		return cCHide;
	}
}
