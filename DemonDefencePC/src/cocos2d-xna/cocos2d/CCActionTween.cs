namespace cocos2d;

public class CCActionTween : CCActionInterval
{
	protected string m_strKey;

	protected float m_fFrom;

	protected float m_fTo;

	protected float m_fDelta;

	protected CCActionTweenDelegate m_pDelegate;

	public CCActionTween(CCActionTweenDelegate d)
	{
		m_pDelegate = d;
	}

	public static CCActionTween actionWithDuration(float aDuration, string key, float from, float to, CCActionTweenDelegate d)
	{
		return create(aDuration, key, from, to, d);
	}

	public static CCActionTween create(float aDuration, string key, float from, float to, CCActionTweenDelegate d)
	{
		CCActionTween cCActionTween = new CCActionTween(d);
		cCActionTween.initWithDuration(aDuration, key, from, to);
		return cCActionTween;
	}

	public virtual bool initWithDuration(float aDuration, string key, float from, float to)
	{
		if (initWithDuration(aDuration))
		{
			m_strKey = key;
			m_fTo = to;
			m_fFrom = from;
			return true;
		}
		return false;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_fDelta = m_fTo - m_fFrom;
	}

	public override void update(float dt)
	{
		m_pDelegate(m_fTo - m_fDelta * (1f - dt), m_strKey);
	}

	public override CCFiniteTimeAction reverse()
	{
		return create(m_fDuration, m_strKey, m_fTo, m_fFrom, m_pDelegate);
	}
}
