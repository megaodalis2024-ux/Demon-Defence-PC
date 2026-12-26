namespace cocos2d;

public class CCReverseTime : CCActionInterval
{
	protected CCFiniteTimeAction m_pOther;

	public bool initWithAction(CCFiniteTimeAction action)
	{
		if (initWithDuration(action.duration))
		{
			m_pOther = action;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCReverseTime cCReverseTime = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCReverseTime = cCZone.m_pCopyObject as CCReverseTime;
			if (cCReverseTime == null)
			{
				return null;
			}
		}
		else
		{
			cCReverseTime = new CCReverseTime();
			cCZone = new CCZone(cCReverseTime);
		}
		base.copyWithZone(cCZone);
		cCReverseTime.initWithAction(m_pOther.copy() as CCFiniteTimeAction);
		return cCReverseTime;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_pOther.startWithTarget(target);
	}

	public override void stop()
	{
		m_pOther.stop();
		base.stop();
	}

	public override void update(float dt)
	{
		if (m_pOther != null)
		{
			m_pOther.update(1f - dt);
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return m_pOther.copy() as CCFiniteTimeAction;
	}

	public static CCReverseTime actionWithAction(CCFiniteTimeAction action)
	{
		CCReverseTime cCReverseTime = new CCReverseTime();
		cCReverseTime.initWithAction(action);
		return cCReverseTime;
	}
}
