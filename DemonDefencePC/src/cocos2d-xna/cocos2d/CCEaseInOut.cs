using System;

namespace cocos2d;

public class CCEaseInOut : CCEaseRateAction
{
	public override void update(float time)
	{
		int num = 1;
		int num2 = (int)m_fRate;
		if (num2 % 2 == 0)
		{
			num = -1;
		}
		time *= 2f;
		if (time < 1f)
		{
			m_pOther.update(0.5f * (float)Math.Pow(time, m_fRate));
		}
		else
		{
			m_pOther.update((float)num * 0.5f * ((float)Math.Pow(time - 2f, m_fRate) + (float)(num * 2)));
		}
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseInOut cCEaseInOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseInOut = pZone.m_pCopyObject as CCEaseInOut;
		}
		else
		{
			cCEaseInOut = new CCEaseInOut();
			pZone = new CCZone(cCEaseInOut);
		}
		cCEaseInOut.initWithAction((CCActionInterval)m_pOther.copy(), m_fRate);
		return cCEaseInOut;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithAction((CCActionInterval)m_pOther.reverse(), m_fRate);
	}

	public new static CCEaseInOut actionWithAction(CCActionInterval pAction, float fRate)
	{
		CCEaseInOut cCEaseInOut = new CCEaseInOut();
		cCEaseInOut?.initWithAction(pAction, fRate);
		return cCEaseInOut;
	}
}
