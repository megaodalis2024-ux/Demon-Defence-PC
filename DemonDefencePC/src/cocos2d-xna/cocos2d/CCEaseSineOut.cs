using System;

namespace cocos2d;

public class CCEaseSineOut : CCActionEase
{
	public override void update(float time)
	{
		m_pOther.update((float)Math.Sin(time * ((float)Math.PI * 2f)));
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseSineIn.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseSineOut cCEaseSineOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseSineOut = pZone.m_pCopyObject as CCEaseSineOut;
		}
		else
		{
			cCEaseSineOut = new CCEaseSineOut();
			pZone = new CCZone(cCEaseSineOut);
		}
		cCEaseSineOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseSineOut;
	}

	public new static CCEaseSineOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseSineOut cCEaseSineOut = new CCEaseSineOut();
		cCEaseSineOut?.initWithAction(pAction);
		return cCEaseSineOut;
	}
}
