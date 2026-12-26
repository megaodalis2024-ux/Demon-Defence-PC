using System;

namespace cocos2d;

public class CCActionInterval : CCFiniteTimeAction
{
	protected float m_elapsed;

	protected bool m_bFirstTick;

	public float elapsed => m_elapsed;

	public bool initWithDuration(float d)
	{
		m_fDuration = d;
		if (m_fDuration == 0f)
		{
			m_fDuration = ccMacros.FLT_EPSILON;
		}
		m_elapsed = 0f;
		m_bFirstTick = true;
		return true;
	}

	public override bool isDone()
	{
		return m_elapsed >= m_fDuration;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCActionInterval cCActionInterval = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCActionInterval = (CCActionInterval)cCZone.m_pCopyObject;
		}
		else
		{
			cCActionInterval = new CCActionInterval();
			cCZone = new CCZone(cCActionInterval);
		}
		base.copyWithZone(cCZone);
		cCActionInterval.initWithDuration(m_fDuration);
		return cCActionInterval;
	}

	public override void step(float dt)
	{
		if (m_bFirstTick)
		{
			m_bFirstTick = false;
			m_elapsed = 0f;
		}
		else
		{
			m_elapsed += dt;
		}
		update(Math.Min(1f, m_elapsed / m_fDuration));
	}

	protected void startWithTargetUsedByCCOrbitCamera(CCNode target)
	{
		base.startWithTarget(target);
		m_elapsed = 0f;
		m_bFirstTick = true;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_elapsed = 0f;
		m_bFirstTick = true;
	}

	public override CCFiniteTimeAction reverse()
	{
		throw new NotImplementedException();
	}

	public void setAmplitudeRate(float amp)
	{
		throw new NotImplementedException();
	}

	public float getAmplitudeRate()
	{
		throw new NotImplementedException();
	}

	public static CCActionInterval actionWithDuration(float d)
	{
		CCActionInterval cCActionInterval = new CCActionInterval();
		cCActionInterval.initWithDuration(d);
		return cCActionInterval;
	}
}
