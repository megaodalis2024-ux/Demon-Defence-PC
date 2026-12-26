namespace cocos2d;

public class CCEaseRateAction : CCActionEase
{
	protected float m_fRate;

	public float Rate
	{
		get
		{
			return m_fRate;
		}
		set
		{
			m_fRate = value;
		}
	}

	public bool initWithAction(CCActionInterval pAction, float fRate)
	{
		if (initWithAction(pAction))
		{
			m_fRate = fRate;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseRateAction cCEaseRateAction = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseRateAction = (CCEaseRateAction)pZone.m_pCopyObject;
		}
		else
		{
			cCEaseRateAction = new CCEaseRateAction();
			pZone = new CCZone(cCEaseRateAction);
		}
		cCEaseRateAction.initWithAction((CCActionInterval)m_pOther.copy(), m_fRate);
		return cCEaseRateAction;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithAction((CCActionInterval)m_pOther.reverse(), 1f / m_fRate);
	}

	public static CCEaseRateAction actionWithAction(CCActionInterval pAction, float fRate)
	{
		CCEaseRateAction cCEaseRateAction = new CCEaseRateAction();
		cCEaseRateAction?.initWithAction(pAction, fRate);
		return cCEaseRateAction;
	}
}
