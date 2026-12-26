using System;

namespace cocos2d;

public class CCEaseElasticIn : CCEaseElastic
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
			time--;
			num = 0f - (float)(Math.Pow(2.0, 10f * time) * Math.Sin((time - num2) * (float)Math.PI * 2f / m_fPeriod));
		}
		m_pOther.update(num);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseElasticOut.actionWithAction((CCActionInterval)m_pOther.reverse(), m_fPeriod);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseElasticIn cCEaseElasticIn = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseElasticIn = pZone.m_pCopyObject as CCEaseElasticIn;
		}
		else
		{
			cCEaseElasticIn = new CCEaseElasticIn();
			pZone = new CCZone(cCEaseElasticIn);
		}
		cCEaseElasticIn.initWithAction((CCActionInterval)m_pOther.copy(), m_fPeriod);
		return cCEaseElasticIn;
	}

	public new static CCEaseElasticIn actionWithAction(CCActionInterval pAction)
	{
		CCEaseElasticIn cCEaseElasticIn = new CCEaseElasticIn();
		cCEaseElasticIn?.initWithAction(pAction);
		return cCEaseElasticIn;
	}

	public new static CCEaseElasticIn actionWithAction(CCActionInterval pAction, float fPeriod)
	{
		CCEaseElasticIn cCEaseElasticIn = new CCEaseElasticIn();
		cCEaseElasticIn?.initWithAction(pAction, fPeriod);
		return cCEaseElasticIn;
	}
}
