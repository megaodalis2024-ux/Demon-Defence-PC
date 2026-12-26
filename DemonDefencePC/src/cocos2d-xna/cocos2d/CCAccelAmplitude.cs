using System;

namespace cocos2d;

public class CCAccelAmplitude : CCActionInterval
{
	protected float m_fRate;

	protected CCActionInterval m_pOther;

	public float Rate
	{
		get
		{
			return m_fRate;
		}
		set
		{
			m_fRate = value;
		}
	}

	public bool initWithAction(CCAction pAction, float duration)
	{
		if (initWithDuration(duration))
		{
			m_fRate = 1f;
			m_pOther = pAction as CCActionInterval;
			return true;
		}
		return false;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_pOther.startWithTarget(pTarget);
	}

	public override void update(float time)
	{
		((CCAccelAmplitude)m_pOther).setAmplitudeRate((float)Math.Pow(time, m_fRate));
		m_pOther.update(time);
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithAction(m_pOther.reverse(), m_fDuration);
	}

	public static CCAccelAmplitude actionWithAction(CCAction pAction, float duration)
	{
		CCAccelAmplitude cCAccelAmplitude = new CCAccelAmplitude();
		if (cCAccelAmplitude.initWithAction(pAction, duration))
		{
			return cCAccelAmplitude;
		}
		return null;
	}
}
