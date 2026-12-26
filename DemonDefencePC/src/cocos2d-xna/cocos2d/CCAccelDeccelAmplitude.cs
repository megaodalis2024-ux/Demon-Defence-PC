using System;

namespace cocos2d;

public class CCAccelDeccelAmplitude : CCActionInterval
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
		float num = time * 2f;
		if (num > 1f)
		{
			num--;
			num = 1f - num;
		}
		((CCAccelDeccelAmplitude)m_pOther).setAmplitudeRate((float)Math.Pow(num, m_fRate));
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithAction(m_pOther.reverse(), m_fDuration);
	}

	public static CCAccelDeccelAmplitude actionWithAction(CCAction pAction, float duration)
	{
		CCAccelDeccelAmplitude cCAccelDeccelAmplitude = new CCAccelDeccelAmplitude();
		if (cCAccelDeccelAmplitude.initWithAction(pAction, duration))
		{
			return cCAccelDeccelAmplitude;
		}
		return null;
	}
}
