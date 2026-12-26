namespace cocos2d;

public class CCTimer
{
	public SEL_SCHEDULE m_pfnSelector;

	public float m_fInterval;

	protected object m_pTarget;

	protected float m_fElapsed;

	public float elapsed
	{
		get
		{
			return m_fElapsed;
		}
		set
		{
			m_fElapsed = value;
		}
	}

	public bool initWithTarget(object target, SEL_SCHEDULE selector)
	{
		return initWithTarget(target, selector, 0f);
	}

	public bool initWithTarget(object target, SEL_SCHEDULE selector, float fSeconds)
	{
		m_pTarget = target;
		m_pfnSelector = selector;
		m_fElapsed = -1f;
		m_fInterval = fSeconds;
		return true;
	}

	public void update(float dt)
	{
		if (m_fElapsed == -1f)
		{
			m_fElapsed = 0f;
		}
		else
		{
			m_fElapsed += dt;
		}
		if (m_fElapsed >= m_fInterval && m_pfnSelector != null)
		{
			m_pfnSelector(m_fElapsed);
			m_fElapsed = 0f;
		}
	}
}
