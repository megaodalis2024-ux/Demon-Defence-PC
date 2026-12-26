namespace cocos2d;

public class CCActionEase : CCActionInterval
{
	protected CCActionInterval m_pOther;

	public bool initWithAction(CCActionInterval pAction)
	{
		if (initWithDuration(pAction.duration))
		{
			m_pOther = pAction;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCActionEase cCActionEase = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCActionEase = pZone.m_pCopyObject as CCActionEase;
		}
		else
		{
			cCActionEase = new CCActionEase();
			pZone = new CCZone(cCActionEase);
		}
		base.copyWithZone(pZone);
		cCActionEase.initWithAction((CCActionInterval)m_pOther.copy());
		return cCActionEase;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_pOther.startWithTarget(m_pTarget);
	}

	public override void stop()
	{
		m_pOther.stop();
		base.stop();
	}

	public override void update(float time)
	{
		m_pOther.update(time);
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public static CCActionEase actionWithAction(CCActionInterval pAction)
	{
		CCActionEase cCActionEase = new CCActionEase();
		cCActionEase?.initWithAction(pAction);
		return cCActionEase;
	}
}
