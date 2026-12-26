namespace cocos2d;

public class CCMoveTo : CCActionInterval
{
	protected CCPoint m_endPosition = new CCPoint(0f, 0f);

	protected CCPoint m_startPosition = new CCPoint(0f, 0f);

	protected CCPoint m_delta = new CCPoint(0f, 0f);

	public bool initWithDuration(float duration, CCPoint position)
	{
		if (initWithDuration(duration))
		{
			m_endPosition = position;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCMoveTo cCMoveTo = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCMoveTo = (CCMoveTo)cCZone.m_pCopyObject;
		}
		else
		{
			cCMoveTo = new CCMoveTo();
			cCZone = new CCZone(cCMoveTo);
		}
		base.copyWithZone(cCZone);
		cCMoveTo.initWithDuration(m_fDuration, m_endPosition);
		return cCMoveTo;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_startPosition = target.position;
		m_delta = CCPointExtension.ccpSub(m_endPosition, m_startPosition);
	}

	public override void update(float dt)
	{
		if (m_pTarget != null)
		{
			m_pTarget.position = CCPointExtension.ccp(m_startPosition.x + m_delta.x * dt, m_startPosition.y + m_delta.y * dt);
		}
	}

	public static CCMoveTo actionWithDuration(float duration, CCPoint position)
	{
		CCMoveTo cCMoveTo = new CCMoveTo();
		cCMoveTo.initWithDuration(duration, position);
		return cCMoveTo;
	}
}
