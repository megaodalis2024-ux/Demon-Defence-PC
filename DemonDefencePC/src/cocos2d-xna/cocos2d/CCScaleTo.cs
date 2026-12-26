namespace cocos2d;

public class CCScaleTo : CCActionInterval
{
	protected float m_fScaleX;

	protected float m_fScaleY;

	protected float m_fStartScaleX;

	protected float m_fStartScaleY;

	protected float m_fEndScaleX;

	protected float m_fEndScaleY;

	protected float m_fDeltaX;

	protected float m_fDeltaY;

	public bool initWithDuration(float duration, float s)
	{
		if (initWithDuration(duration))
		{
			m_fEndScaleX = s;
			m_fEndScaleY = s;
			return true;
		}
		return false;
	}

	public bool initWithDuration(float duration, float sx, float sy)
	{
		if (initWithDuration(duration))
		{
			m_fEndScaleX = sx;
			m_fEndScaleY = sy;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCScaleTo cCScaleTo = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCScaleTo = (CCScaleTo)pZone.m_pCopyObject;
		}
		else
		{
			cCScaleTo = new CCScaleTo();
			pZone = new CCZone(cCScaleTo);
		}
		base.copyWithZone(pZone);
		cCScaleTo.initWithDuration(m_fDuration, m_fEndScaleX, m_fEndScaleY);
		return cCScaleTo;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_fStartScaleX = pTarget.scaleX;
		m_fStartScaleY = pTarget.scaleY;
		m_fDeltaX = m_fEndScaleX - m_fStartScaleX;
		m_fDeltaY = m_fEndScaleY - m_fStartScaleY;
	}

	public override void update(float time)
	{
		if (m_pTarget != null)
		{
			m_pTarget.scaleX = m_fStartScaleX + m_fDeltaX * time;
			m_pTarget.scaleY = m_fStartScaleY + m_fDeltaY * time;
		}
	}

	public static CCScaleTo actionWithDuration(float duration, float s)
	{
		CCScaleTo cCScaleTo = new CCScaleTo();
		cCScaleTo.initWithDuration(duration, s);
		return cCScaleTo;
	}

	public static CCScaleTo actionWithDuration(float duration, float sx, float sy)
	{
		CCScaleTo cCScaleTo = new CCScaleTo();
		cCScaleTo.initWithDuration(duration, sx, sy);
		return cCScaleTo;
	}
}
