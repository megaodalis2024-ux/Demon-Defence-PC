using System;

namespace cocos2d.actions.action_intervals.action_ease;

public class CCEaseElasticInOut : CCEaseElastic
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
			time *= 2f;
			if (m_fPeriod == 0f)
			{
				m_fPeriod = 0.45000002f;
			}
			float num2 = m_fPeriod / 4f;
			time--;
			num = ((!(time < 0f)) ? ((float)(Math.Pow(2.0, -10f * time) * Math.Sin((time - num2) * ((float)Math.PI * 2f) / m_fPeriod) * 0.5 + 1.0)) : ((float)(-0.5 * Math.Pow(2.0, 10f * time) * Math.Sin((time - num2) * ((float)Math.PI * 2f) / m_fPeriod))));
		}
		m_pOther.update(num);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseInOut.actionWithAction((CCActionInterval)m_pOther.reverse(), m_fPeriod);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseElasticInOut cCEaseElasticInOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseElasticInOut = pZone.m_pCopyObject as CCEaseElasticInOut;
		}
		else
		{
			cCEaseElasticInOut = new CCEaseElasticInOut();
			pZone = new CCZone(cCEaseElasticInOut);
		}
		cCEaseElasticInOut.initWithAction((CCActionInterval)m_pOther.copy(), m_fPeriod);
		return cCEaseElasticInOut;
	}

	public new static CCEaseElasticInOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseElasticInOut cCEaseElasticInOut = new CCEaseElasticInOut();
		cCEaseElasticInOut?.initWithAction(pAction);
		return cCEaseElasticInOut;
	}

	public new static CCEaseElasticInOut actionWithAction(CCActionInterval pAction, float fPeriod)
	{
		CCEaseElasticInOut cCEaseElasticInOut = new CCEaseElasticInOut();
		cCEaseElasticInOut?.initWithAction(pAction, fPeriod);
		return cCEaseElasticInOut;
	}
}
