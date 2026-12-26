namespace cocos2d;

public class CCMoveBy : CCMoveTo
{
	public new bool initWithDuration(float duration, CCPoint position)
	{
		if (initWithDuration(duration))
		{
			m_delta = position;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCMoveBy cCMoveBy = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCMoveBy = cCZone.m_pCopyObject as CCMoveBy;
			if (cCMoveBy == null)
			{
				return null;
			}
		}
		else
		{
			cCMoveBy = new CCMoveBy();
			cCZone = new CCZone(cCMoveBy);
		}
		base.copyWithZone(cCZone);
		cCMoveBy.initWithDuration(m_fDuration, m_delta);
		return cCMoveBy;
	}

	public override void startWithTarget(CCNode target)
	{
		CCPoint delta = m_delta;
		base.startWithTarget(target);
		m_delta = delta;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, CCPointExtension.ccp(0f - m_delta.x, 0f - m_delta.y));
	}

	public new static CCMoveBy actionWithDuration(float duration, CCPoint position)
	{
		CCMoveBy cCMoveBy = new CCMoveBy();
		cCMoveBy.initWithDuration(duration, position);
		return cCMoveBy;
	}
}
