namespace cocos2d;

public class CCShow : CCActionInstant
{
	~CCShow()
	{
	}

	public new static CCShow action()
	{
		return new CCShow();
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		pTarget.visible = true;
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCHide.action();
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCShow cCShow = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCShow = (CCShow)pZone.m_pCopyObject;
		}
		else
		{
			cCShow = new CCShow();
			pZone = new CCZone(cCShow);
		}
		base.copyWithZone(pZone);
		return cCShow;
	}
}
