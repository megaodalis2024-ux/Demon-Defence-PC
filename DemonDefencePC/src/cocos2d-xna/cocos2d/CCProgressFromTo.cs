namespace cocos2d;

public class CCProgressFromTo : CCActionInterval
{
	protected float m_fTo;

	protected float m_fFrom;

	public bool initWithDuration(float duration, float fFromPercentage, float fToPercentage)
	{
		if (initWithDuration(duration))
		{
			m_fTo = fToPercentage;
			m_fFrom = fFromPercentage;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCProgressFromTo cCProgressFromTo = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCProgressFromTo = (CCProgressFromTo)pZone.m_pCopyObject;
		}
		else
		{
			cCProgressFromTo = new CCProgressFromTo();
			pZone = new CCZone(cCProgressFromTo);
		}
		copyWithZone(pZone);
		cCProgressFromTo.initWithDuration(m_fDuration, m_fFrom, m_fTo);
		return cCProgressFromTo;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, m_fTo, m_fFrom);
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
	}

	public override void update(float time)
	{
		((CCProgressTimer)m_pTarget).Percentage = m_fFrom + (m_fTo - m_fFrom) * time;
	}

	public static CCProgressFromTo actionWithDuration(float duration, float fFromPercentage, float fToPercentage)
	{
		CCProgressFromTo cCProgressFromTo = new CCProgressFromTo();
		cCProgressFromTo.initWithDuration(duration, fFromPercentage, fToPercentage);
		return cCProgressFromTo;
	}
}
