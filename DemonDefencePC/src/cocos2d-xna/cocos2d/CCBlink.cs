namespace cocos2d;

public class CCBlink : CCActionInterval
{
	protected uint m_nTimes;

	public static CCBlink actionWithDuration(float duration, uint uBlinks)
	{
		CCBlink cCBlink = new CCBlink();
		cCBlink.initWithDuration(duration, uBlinks);
		return cCBlink;
	}

	public bool initWithDuration(float duration, uint uBlinks)
	{
		if (initWithDuration(duration))
		{
			m_nTimes = uBlinks;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCBlink cCBlink = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCBlink = (CCBlink)pZone.m_pCopyObject;
		}
		else
		{
			cCBlink = new CCBlink();
			pZone = new CCZone(cCBlink);
		}
		base.copyWithZone(pZone);
		cCBlink.initWithDuration(m_fDuration, m_nTimes);
		return cCBlink;
	}

	public override void update(float time)
	{
		if (m_pTarget != null && !isDone())
		{
			float num = 1f / (float)m_nTimes;
			float num2 = time % num;
			m_pTarget.visible = ((num2 > num / 2f) ? true : false);
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, m_nTimes);
	}
}
