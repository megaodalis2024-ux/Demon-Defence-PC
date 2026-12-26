namespace cocos2d;

public class CCEaseElastic : CCActionEase
{
	protected float m_fPeriod;

	public float Period
	{
		get
		{
			return m_fPeriod;
		}
		set
		{
			m_fPeriod = value;
		}
	}

	public bool initWithAction(CCActionInterval pAction, float fPeriod)
	{
		if (base.initWithAction(pAction))
		{
			m_fPeriod = fPeriod;
			return true;
		}
		return false;
	}

	public new bool initWithAction(CCActionInterval pAction)
	{
		return initWithAction(pAction, 0.3f);
	}

	public override CCFiniteTimeAction reverse()
	{
		return null;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseElastic cCEaseElastic = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseElastic = pZone.m_pCopyObject as CCEaseElastic;
		}
		else
		{
			cCEaseElastic = new CCEaseElastic();
			pZone = new CCZone(cCEaseElastic);
		}
		cCEaseElastic.initWithAction((CCActionInterval)m_pOther.copy(), m_fPeriod);
		return cCEaseElastic;
	}

	public new static CCEaseElastic actionWithAction(CCActionInterval pAction)
	{
		CCEaseElastic cCEaseElastic = new CCEaseElastic();
		cCEaseElastic?.initWithAction(pAction);
		return cCEaseElastic;
	}

	public static CCEaseElastic actionWithAction(CCActionInterval pAction, float fPeriod)
	{
		CCEaseElastic cCEaseElastic = new CCEaseElastic();
		cCEaseElastic?.initWithAction(pAction, fPeriod);
		return cCEaseElastic;
	}
}
