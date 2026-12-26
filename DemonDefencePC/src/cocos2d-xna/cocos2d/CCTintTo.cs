namespace cocos2d;

public class CCTintTo : CCActionInterval
{
	protected ccColor3B m_to;

	protected ccColor3B m_from;

	public bool initWithDuration(float duration, byte red, byte green, byte blue)
	{
		if (initWithDuration(duration))
		{
			m_to = new ccColor3B(red, green, blue);
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCTintTo cCTintTo = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCTintTo = cCZone.m_pCopyObject as CCTintTo;
			if (cCTintTo == null)
			{
				return null;
			}
		}
		else
		{
			cCTintTo = new CCTintTo();
			cCZone = new CCZone(cCTintTo);
		}
		base.copyWithZone(cCZone);
		cCTintTo.initWithDuration(m_fDuration, m_to.r, m_to.g, m_to.b);
		return cCTintTo;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		if (m_pTarget is ICCRGBAProtocol iCCRGBAProtocol)
		{
			m_from = iCCRGBAProtocol.Color;
		}
	}

	public override void update(float dt)
	{
		if (m_pTarget is ICCRGBAProtocol iCCRGBAProtocol)
		{
			iCCRGBAProtocol.Color = new ccColor3B((byte)((float)(int)m_from.r + (float)(m_to.r - m_from.r) * dt), (byte)((float)(int)m_from.g + (float)(m_to.g - m_from.g) * dt), (byte)((float)(int)m_from.b + (float)(m_to.b - m_from.b) * dt));
		}
	}

	public static CCTintTo actionWithDuration(float duration, byte red, byte green, byte blue)
	{
		CCTintTo cCTintTo = new CCTintTo();
		cCTintTo.initWithDuration(duration, red, green, blue);
		return cCTintTo;
	}
}
