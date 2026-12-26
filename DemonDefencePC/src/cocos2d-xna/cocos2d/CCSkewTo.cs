namespace cocos2d;

public class CCSkewTo : CCActionInterval
{
	protected float m_fSkewX;

	protected float m_fSkewY;

	protected float m_fStartSkewX;

	protected float m_fStartSkewY;

	protected float m_fEndSkewX;

	protected float m_fEndSkewY;

	protected float m_fDeltaX;

	protected float m_fDeltaY;

	public virtual bool initWithDuration(float t, float sx, float sy)
	{
		bool result = false;
		if (initWithDuration(t))
		{
			m_fEndSkewX = sx;
			m_fEndSkewY = sy;
			result = true;
		}
		return result;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCSkewTo cCSkewTo = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCSkewTo = (CCSkewTo)pZone.m_pCopyObject;
		}
		else
		{
			cCSkewTo = new CCSkewTo();
			pZone = new CCZone(cCSkewTo);
		}
		base.copyWithZone(pZone);
		cCSkewTo.initWithDuration(m_fDuration, m_fEndSkewX, m_fEndSkewY);
		return cCSkewTo;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_fStartSkewX = pTarget.skewX;
		if (m_fStartSkewX > 0f)
		{
			m_fStartSkewX %= 180f;
		}
		else
		{
			m_fStartSkewX %= -180f;
		}
		m_fDeltaX = m_fEndSkewX - m_fStartSkewX;
		if (m_fDeltaX > 180f)
		{
			m_fDeltaX -= 360f;
		}
		if (m_fDeltaX < -180f)
		{
			m_fDeltaX += 360f;
		}
		m_fStartSkewY = pTarget.skewY;
		if (m_fStartSkewY > 0f)
		{
			m_fStartSkewY %= 360f;
		}
		else
		{
			m_fStartSkewY %= -360f;
		}
		m_fDeltaY = m_fEndSkewY - m_fStartSkewY;
		if (m_fDeltaY > 180f)
		{
			m_fDeltaY -= 360f;
		}
		if (m_fDeltaY < -180f)
		{
			m_fDeltaY += 360f;
		}
	}

	public override void update(float time)
	{
		m_pTarget.skewX = m_fStartSkewX + m_fDeltaX * time;
		m_pTarget.skewY = m_fStartSkewY + m_fDeltaY * time;
	}

	public static CCSkewTo actionWithDuration(float t, float sx, float sy)
	{
		CCSkewTo cCSkewTo = new CCSkewTo();
		cCSkewTo?.initWithDuration(t, sx, sy);
		return cCSkewTo;
	}
}
