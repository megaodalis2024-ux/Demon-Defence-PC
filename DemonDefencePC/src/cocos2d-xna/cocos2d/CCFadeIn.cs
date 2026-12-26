namespace cocos2d;

public class CCFadeIn : CCActionInterval
{
	public new static CCFadeIn actionWithDuration(float d)
	{
		CCFadeIn cCFadeIn = new CCFadeIn();
		cCFadeIn.initWithDuration(d);
		return cCFadeIn;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCFadeIn cCFadeIn = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCFadeIn = (CCFadeIn)pZone.m_pCopyObject;
		}
		else
		{
			cCFadeIn = new CCFadeIn();
			pZone = new CCZone(cCFadeIn);
		}
		base.copyWithZone(pZone);
		return cCFadeIn;
	}

	public override void update(float time)
	{
		if (m_pTarget is ICCRGBAProtocol iCCRGBAProtocol)
		{
			iCCRGBAProtocol.Opacity = (byte)(255f * time);
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCFadeOut.actionWithDuration(m_fDuration);
	}
}
