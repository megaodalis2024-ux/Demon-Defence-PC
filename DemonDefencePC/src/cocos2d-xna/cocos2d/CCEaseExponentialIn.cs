using System;

namespace cocos2d;

public class CCEaseExponentialIn : CCActionEase
{
	public override void update(float time)
	{
		m_pOther.update((time == 0f) ? 0f : ((float)Math.Pow(2.0, 10f * (time / 1f - 1f)) - 0.001f));
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseExponentialOut.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseExponentialIn cCEaseExponentialIn = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseExponentialIn = pZone.m_pCopyObject as CCEaseExponentialIn;
		}
		else
		{
			cCEaseExponentialIn = new CCEaseExponentialIn();
			pZone = new CCZone(cCEaseExponentialIn);
		}
		cCEaseExponentialIn.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseExponentialIn;
	}

	public new static CCEaseExponentialIn actionWithAction(CCActionInterval pAction)
	{
		CCEaseExponentialIn cCEaseExponentialIn = new CCEaseExponentialIn();
		cCEaseExponentialIn?.initWithAction(pAction);
		return cCEaseExponentialIn;
	}
}
