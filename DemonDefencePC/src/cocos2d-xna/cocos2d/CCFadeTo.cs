namespace cocos2d;

public class CCFadeTo : CCActionInterval
{
	protected byte m_toOpacity;

	protected byte m_fromOpacity;

	public bool initWithDuration(float duration, byte opacity)
	{
		if (initWithDuration(duration))
		{
			m_toOpacity = opacity;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCFadeTo cCFadeTo = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCFadeTo = (CCFadeTo)pZone.m_pCopyObject;
		}
		else
		{
			cCFadeTo = new CCFadeTo();
			pZone = new CCZone(cCFadeTo);
		}
		base.copyWithZone(pZone);
		cCFadeTo.initWithDuration(m_fDuration, m_toOpacity);
		return cCFadeTo;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		if (pTarget is ICCRGBAProtocol iCCRGBAProtocol)
		{
			m_fromOpacity = iCCRGBAProtocol.Opacity;
		}
	}

	public override void update(float time)
	{
		if (m_pTarget is ICCRGBAProtocol iCCRGBAProtocol)
		{
			iCCRGBAProtocol.Opacity = (byte)((float)(int)m_fromOpacity + (float)(m_toOpacity - m_fromOpacity) * time);
		}
	}

	public static CCFadeTo actionWithDuration(float duration, byte opacity)
	{
		CCFadeTo cCFadeTo = new CCFadeTo();
		cCFadeTo.initWithDuration(duration, opacity);
		return cCFadeTo;
	}
}
