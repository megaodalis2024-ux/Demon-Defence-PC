using System;

namespace cocos2d;

public class CCEaseOut : CCEaseRateAction
{
	public override void update(float time)
	{
		m_pOther.update((float)Math.Pow(time, 1f / m_fRate));
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseOut cCEaseOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseOut = (CCEaseOut)pZone.m_pCopyObject;
		}
		else
		{
			cCEaseOut = new CCEaseOut();
			pZone = new CCZone(cCEaseOut);
		}
		cCEaseOut.initWithAction((CCActionInterval)m_pOther.copy(), m_fRate);
		return cCEaseOut;
	}

	public new static CCEaseOut actionWithAction(CCActionInterval pAction, float fRate)
	{
		CCEaseOut cCEaseOut = new CCEaseOut();
		cCEaseOut?.initWithAction(pAction, fRate);
		return cCEaseOut;
	}
}
