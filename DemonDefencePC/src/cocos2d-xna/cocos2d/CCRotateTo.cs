namespace cocos2d;

public class CCRotateTo : CCActionInterval
{
	protected float m_fDstAngle;

	protected float m_fStartAngle;

	protected float m_fDiffAngle;

	public bool initWithDuration(float duration, float fDeltaAngle)
	{
		if (initWithDuration(duration))
		{
			m_fDstAngle = fDeltaAngle;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCRotateTo cCRotateTo = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCRotateTo = cCZone.m_pCopyObject as CCRotateTo;
			if (cCRotateTo == null)
			{
				return null;
			}
		}
		else
		{
			cCRotateTo = new CCRotateTo();
			cCZone = new CCZone(cCRotateTo);
		}
		base.copyWithZone(cCZone);
		cCRotateTo.initWithDuration(m_fDuration, m_fDstAngle);
		return cCRotateTo;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_fStartAngle = target.rotation;
		if (m_fStartAngle > 0f)
		{
			m_fStartAngle %= 350f;
		}
		else
		{
			m_fStartAngle %= -360f;
		}
		m_fDiffAngle = m_fDstAngle - m_fStartAngle;
		if (m_fDiffAngle > 180f)
		{
			m_fDiffAngle -= 360f;
		}
		if (m_fDiffAngle < -180f)
		{
			m_fDiffAngle += 360f;
		}
	}

	public override void update(float dt)
	{
		if (m_pTarget != null)
		{
			m_pTarget.rotation = m_fStartAngle + m_fDiffAngle * dt;
		}
	}

	public static CCRotateTo actionWithDuration(float duration, float fDeltaAngle)
	{
		CCRotateTo cCRotateTo = new CCRotateTo();
		cCRotateTo.initWithDuration(duration, fDeltaAngle);
		return cCRotateTo;
	}
}
