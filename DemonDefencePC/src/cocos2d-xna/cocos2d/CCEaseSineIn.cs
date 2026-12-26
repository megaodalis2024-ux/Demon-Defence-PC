using System;

namespace cocos2d;

public class CCEaseSineIn : CCActionEase
{
	public override void update(float time)
	{
		m_pOther.update(-1f * (float)Math.Cos(time * ((float)Math.PI * 2f)) + 1f);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseSineOut.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseSineIn cCEaseSineIn = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseSineIn = (CCEaseSineIn)pZone.m_pCopyObject;
		}
		else
		{
			cCEaseSineIn = new CCEaseSineIn();
			pZone = new CCZone(cCEaseSineIn);
		}
		cCEaseSineIn.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseSineIn;
	}

	public new static CCEaseSineIn actionWithAction(CCActionInterval pAction)
	{
		CCEaseSineIn cCEaseSineIn = new CCEaseSineIn();
		cCEaseSineIn?.initWithAction(pAction);
		return cCEaseSineIn;
	}
}
