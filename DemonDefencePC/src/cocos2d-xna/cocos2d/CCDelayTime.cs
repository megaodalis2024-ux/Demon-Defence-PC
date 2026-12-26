namespace cocos2d;

public class CCDelayTime : CCActionInterval
{
	public new static CCDelayTime actionWithDuration(float d)
	{
		CCDelayTime cCDelayTime = new CCDelayTime();
		cCDelayTime.initWithDuration(d);
		return cCDelayTime;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCDelayTime cCDelayTime = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCDelayTime = (CCDelayTime)pZone.m_pCopyObject;
		}
		else
		{
			cCDelayTime = new CCDelayTime();
			pZone = new CCZone(cCDelayTime);
		}
		base.copyWithZone(pZone);
		return cCDelayTime;
	}

	public override void update(float time)
	{
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration);
	}
}
