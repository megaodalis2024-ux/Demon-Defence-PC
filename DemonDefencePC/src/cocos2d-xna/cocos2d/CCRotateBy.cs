namespace cocos2d;

public class CCRotateBy : CCActionInterval
{
	protected float m_fAngle;

	protected float m_fStartAngle;

	public bool initWithDuration(float duration, float fDeltaAngle)
	{
		if (initWithDuration(duration))
		{
			m_fAngle = fDeltaAngle;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCRotateBy cCRotateBy = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCRotateBy = cCZone.m_pCopyObject as CCRotateBy;
			if (cCRotateBy == null)
			{
				return null;
			}
		}
		else
		{
			cCRotateBy = new CCRotateBy();
			cCZone = new CCZone(cCRotateBy);
		}
		base.copyWithZone(cCZone);
		cCRotateBy.initWithDuration(m_fDuration, m_fAngle);
		return cCRotateBy;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_fStartAngle = target.rotation;
	}

	public override void update(float dt)
	{
		if (m_pTarget != null)
		{
			m_pTarget.rotation = m_fStartAngle + m_fAngle * dt;
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, 0f - m_fAngle);
	}

	public static CCRotateBy actionWithDuration(float duration, float fDeltaAngle)
	{
		CCRotateBy cCRotateBy = new CCRotateBy();
		cCRotateBy.initWithDuration(duration, fDeltaAngle);
		return cCRotateBy;
	}
}
