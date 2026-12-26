using System;

namespace cocos2d;

public class CCEaseSineInOut : CCActionEase
{
	public override void update(float time)
	{
		m_pOther.update(-0.5f * ((float)Math.Cos((float)Math.PI * time) - 1f));
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseSineInOut cCEaseSineInOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseSineInOut = (CCEaseSineInOut)pZone.m_pCopyObject;
		}
		else
		{
			cCEaseSineInOut = new CCEaseSineInOut();
			pZone = new CCZone(cCEaseSineInOut);
		}
		cCEaseSineInOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseSineInOut;
	}

	public new static CCEaseSineInOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseSineInOut cCEaseSineInOut = new CCEaseSineInOut();
		cCEaseSineInOut?.initWithAction(pAction);
		return cCEaseSineInOut;
	}
}
