using System;

namespace cocos2d;

public class CCEaseExponentialOut : CCActionEase
{
	public override void update(float time)
	{
		m_pOther.update((time == 1f) ? 1f : (0f - (float)Math.Pow(2.0, -10f * time / 1f) + 1f));
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseExponentialIn.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseExponentialOut cCEaseExponentialOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseExponentialOut = pZone.m_pCopyObject as CCEaseExponentialOut;
		}
		else
		{
			cCEaseExponentialOut = new CCEaseExponentialOut();
			pZone = new CCZone(cCEaseExponentialOut);
		}
		cCEaseExponentialOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseExponentialOut;
	}

	public new static CCEaseExponentialOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseExponentialOut cCEaseExponentialOut = new CCEaseExponentialOut();
		cCEaseExponentialOut?.initWithAction(pAction);
		return cCEaseExponentialOut;
	}
}
