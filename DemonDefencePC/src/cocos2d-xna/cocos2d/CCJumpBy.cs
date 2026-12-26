namespace cocos2d;

public class CCJumpBy : CCActionInterval
{
	protected CCPoint m_startPosition;

	protected CCPoint m_delta;

	protected float m_height;

	protected uint m_nJumps;

	public bool initWithDuration(float duration, CCPoint position, float height, uint jumps)
	{
		if (initWithDuration(duration))
		{
			m_delta = position;
			m_height = height;
			m_nJumps = jumps;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCJumpBy cCJumpBy = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCJumpBy = cCZone.m_pCopyObject as CCJumpBy;
			if (cCJumpBy == null)
			{
				return null;
			}
		}
		else
		{
			cCJumpBy = new CCJumpBy();
			cCZone = new CCZone(cCJumpBy);
		}
		base.copyWithZone(cCZone);
		cCJumpBy.initWithDuration(m_fDuration, m_delta, m_height, m_nJumps);
		return cCJumpBy;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_startPosition = target.position;
	}

	public override void update(float dt)
	{
		if (m_pTarget != null)
		{
			float num = dt * (float)m_nJumps % 1f;
			float num2 = m_height * 4f * num * (1f - num);
			num2 += m_delta.y * dt;
			float num3 = m_delta.x * dt;
			m_pTarget.position = CCPointExtension.ccp(m_startPosition.x + num3, m_startPosition.y + num2);
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, CCPointExtension.ccp(0f - m_delta.x, 0f - m_delta.y), m_height, m_nJumps);
	}

	public static CCJumpBy actionWithDuration(float duration, CCPoint position, float height, uint jumps)
	{
		CCJumpBy cCJumpBy = new CCJumpBy();
		cCJumpBy.initWithDuration(duration, position, height, jumps);
		return cCJumpBy;
	}
}
