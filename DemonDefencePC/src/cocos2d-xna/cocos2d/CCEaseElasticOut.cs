using System;

namespace cocos2d;

public class CCEaseElasticOut : CCEaseElastic
{
	public override void update(float time)
	{
		float num = 0f;
		if (time == 0f || time == 1f)
		{
			num = time;
		}
		else
		{
			float num2 = m_fPeriod / 4f;
			num = (float)(Math.Pow(2.0, -10f * time) * Math.Sin((time - num2) * (float)Math.PI * 2f / m_fPeriod) + 1.0);
		}
		m_pOther.update(num);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseElasticIn.actionWithAction((CCActionInterval)m_pOther.reverse(), m_fPeriod);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseElasticOut cCEaseElasticOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseElasticOut = pZone.m_pCopyObject as CCEaseElasticOut;
		}
		else
		{
			cCEaseElasticOut = new CCEaseElasticOut();
			pZone = new CCZone(cCEaseElasticOut);
		}
		cCEaseElasticOut.initWithAction((CCActionInterval)m_pOther.copy(), m_fPeriod);
		return cCEaseElasticOut;
	}

	public new static CCEaseElasticOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseElasticOut cCEaseElasticOut = new CCEaseElasticOut();
		cCEaseElasticOut?.initWithAction(pAction);
		return cCEaseElasticOut;
	}

	public new static CCEaseElasticOut actionWithAction(CCActionInterval pAction, float fPeriod)
	{
		CCEaseElasticOut cCEaseElasticOut = new CCEaseElasticOut();
		cCEaseElasticOut?.initWithAction(pAction, fPeriod);
		return cCEaseElasticOut;
	}
}
