using System;

namespace cocos2d;

public class CCEaseIn : CCEaseRateAction
{
	public override void update(float time)
	{
		m_pOther.update((float)Math.Pow(time, m_fRate));
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseIn cCEaseIn = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseIn = pZone.m_pCopyObject as CCEaseIn;
		}
		else
		{
			cCEaseIn = new CCEaseIn();
			pZone = new CCZone(cCEaseIn);
		}
		cCEaseIn.initWithAction((CCActionInterval)m_pOther.copy(), m_fRate);
		return cCEaseIn;
	}

	public new static CCEaseIn actionWithAction(CCActionInterval pAction, float fRate)
	{
		CCEaseIn cCEaseIn = new CCEaseIn();
		cCEaseIn?.initWithAction(pAction, fRate);
		return cCEaseIn;
	}
}
