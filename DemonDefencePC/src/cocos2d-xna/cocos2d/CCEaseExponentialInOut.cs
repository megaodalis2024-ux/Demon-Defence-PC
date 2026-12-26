using System;

namespace cocos2d;

public class CCEaseExponentialInOut : CCActionEase
{
	public override void update(float time)
	{
		time /= 0.5f;
		time = ((!(time < 1f)) ? (0.5f * (0f - (float)Math.Pow(2.0, 10f * (time - 1f)) + 2f)) : (0.5f * (float)Math.Pow(2.0, 10f * (time - 1f))));
		m_pOther.update(time);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseExponentialInOut cCEaseExponentialInOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseExponentialInOut = pZone.m_pCopyObject as CCEaseExponentialInOut;
		}
		else
		{
			cCEaseExponentialInOut = new CCEaseExponentialInOut();
			pZone = new CCZone(cCEaseExponentialInOut);
		}
		cCEaseExponentialInOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseExponentialInOut;
	}

	public new static CCEaseExponentialInOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseExponentialInOut cCEaseExponentialInOut = new CCEaseExponentialInOut();
		cCEaseExponentialInOut?.initWithAction(pAction);
		return cCEaseExponentialInOut;
	}
}
