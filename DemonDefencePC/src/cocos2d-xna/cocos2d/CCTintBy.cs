namespace cocos2d;

public class CCTintBy : CCActionInterval
{
	protected short m_deltaR;

	protected short m_deltaG;

	protected short m_deltaB;

	protected short m_fromR;

	protected short m_fromG;

	protected short m_fromB;

	public bool initWithDuration(float duration, short deltaRed, short deltaGreen, short deltaBlue)
	{
		if (initWithDuration(duration))
		{
			m_deltaR = deltaRed;
			m_deltaG = deltaGreen;
			m_deltaB = deltaBlue;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCTintBy cCTintBy = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCTintBy = cCZone.m_pCopyObject as CCTintBy;
			if (cCTintBy == null)
			{
				return null;
			}
		}
		else
		{
			cCTintBy = new CCTintBy();
			cCZone = new CCZone(cCTintBy);
		}
		base.copyWithZone(cCZone);
		cCTintBy.initWithDuration(m_fDuration, m_deltaR, m_deltaG, m_deltaB);
		return cCTintBy;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		if (target is ICCRGBAProtocol { Color: var color })
		{
			m_fromR = color.r;
			m_fromG = color.g;
			m_fromB = color.b;
		}
	}

	public override void update(float dt)
	{
		if (m_pTarget is ICCRGBAProtocol iCCRGBAProtocol)
		{
			iCCRGBAProtocol.Color = new ccColor3B((byte)((float)m_fromR + (float)m_deltaR * dt), (byte)((float)m_fromG + (float)m_deltaG * dt), (byte)((float)m_fromB + (float)m_deltaB * dt));
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, (short)(-m_deltaR), (short)(-m_deltaG), (short)(-m_deltaB));
	}

	public static CCTintBy actionWithDuration(float duration, short deltaRed, short deltaGreen, short deltaBlue)
	{
		CCTintBy cCTintBy = new CCTintBy();
		cCTintBy.initWithDuration(duration, deltaRed, deltaGreen, deltaBlue);
		return cCTintBy;
	}
}
