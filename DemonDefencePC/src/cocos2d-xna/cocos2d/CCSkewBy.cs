namespace cocos2d;

public class CCSkewBy : CCSkewTo
{
	public override bool initWithDuration(float t, float sx, float sy)
	{
		bool result = false;
		if (base.initWithDuration(t, sx, sy))
		{
			m_fSkewX = sx;
			m_fSkewY = sy;
			result = true;
		}
		return result;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_fDeltaX = m_fSkewX;
		m_fDeltaY = m_fSkewY;
		m_fEndSkewX = m_fStartSkewX + m_fDeltaX;
		m_fEndSkewY = m_fStartSkewY + m_fDeltaY;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, 0f - m_fSkewX, 0f - m_fSkewY);
	}

	public new static CCSkewBy actionWithDuration(float t, float deltaSkewX, float deltaSkewY)
	{
		CCSkewBy cCSkewBy = new CCSkewBy();
		cCSkewBy?.initWithDuration(t, deltaSkewX, deltaSkewY);
		return cCSkewBy;
	}
}
