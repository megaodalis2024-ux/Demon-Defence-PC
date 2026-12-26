namespace cocos2d;

public class CCJumpTo : CCJumpBy
{
	public new static CCJumpTo actionWithDuration(float duration, CCPoint position, float height, uint jumps)
	{
		CCJumpTo cCJumpTo = new CCJumpTo();
		cCJumpTo.initWithDuration(duration, position, height, jumps);
		return cCJumpTo;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_delta = CCPointExtension.ccp(m_delta.x - m_startPosition.x, m_delta.y - m_startPosition.y);
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCJumpTo cCJumpTo = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCJumpTo = cCZone.m_pCopyObject as CCJumpTo;
			if (cCJumpTo == null)
			{
				return null;
			}
		}
		else
		{
			cCJumpTo = new CCJumpTo();
			cCZone = new CCZone(cCJumpTo);
		}
		base.copyWithZone(cCZone);
		cCJumpTo.initWithDuration(m_fDuration, m_delta, m_height, m_nJumps);
		return cCJumpTo;
	}
}
