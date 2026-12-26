namespace cocos2d;

public class CCFadeOut : CCActionInterval
{
	public new static CCFadeOut actionWithDuration(float d)
	{
		CCFadeOut cCFadeOut = new CCFadeOut();
		cCFadeOut.initWithDuration(d);
		return cCFadeOut;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCFadeOut cCFadeOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCFadeOut = (CCFadeOut)pZone.m_pCopyObject;
		}
		else
		{
			cCFadeOut = new CCFadeOut();
			pZone = new CCZone(cCFadeOut);
		}
		base.copyWithZone(pZone);
		return cCFadeOut;
	}

	public override void update(float time)
	{
		if (m_pTarget is ICCRGBAProtocol iCCRGBAProtocol)
		{
			iCCRGBAProtocol.Opacity = (byte)(255f * (1f - time));
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCFadeIn.actionWithDuration(m_fDuration);
	}
}
