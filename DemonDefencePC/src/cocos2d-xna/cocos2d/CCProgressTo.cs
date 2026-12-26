namespace cocos2d;

public class CCProgressTo : CCActionInterval
{
	protected float m_fTo;

	protected float m_fFrom;

	public bool initWithDuration(float duration, float fPercent)
	{
		if (initWithDuration(duration))
		{
			m_fTo = fPercent;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCProgressTo cCProgressTo = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCProgressTo = (CCProgressTo)pZone.m_pCopyObject;
		}
		else
		{
			cCProgressTo = new CCProgressTo();
			pZone = new CCZone(cCProgressTo);
		}
		base.copyWithZone(pZone);
		cCProgressTo.initWithDuration(m_fDuration, m_fTo);
		return cCProgressTo;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_fFrom = ((CCProgressTimer)pTarget).Percentage;
		if (m_fFrom == 100f)
		{
			m_fFrom = 0f;
		}
	}

	public override void update(float time)
	{
		((CCProgressTimer)m_pTarget).Percentage = m_fFrom + (m_fTo - m_fFrom) * time;
	}

	public static CCProgressTo actionWithDuration(float duration, float fPercent)
	{
		CCProgressTo cCProgressTo = new CCProgressTo();
		cCProgressTo.initWithDuration(duration, fPercent);
		return cCProgressTo;
	}
}
