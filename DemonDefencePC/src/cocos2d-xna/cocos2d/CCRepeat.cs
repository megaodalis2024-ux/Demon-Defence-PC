namespace cocos2d;

public class CCRepeat : CCActionInterval
{
	protected CCFiniteTimeAction m_pInnerAction;

	protected uint m_uTimes;

	protected uint m_uTotal;

	public CCFiniteTimeAction InnerAction
	{
		get
		{
			return m_pInnerAction;
		}
		set
		{
			m_pInnerAction = value;
		}
	}

	public bool initWithAction(CCFiniteTimeAction action, uint times)
	{
		float d = action.duration * (float)times;
		if (initWithDuration(d))
		{
			m_uTimes = times;
			m_pInnerAction = action;
			m_uTotal = 0u;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCRepeat cCRepeat = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCRepeat = cCZone.m_pCopyObject as CCRepeat;
			if (cCRepeat == null)
			{
				return null;
			}
		}
		else
		{
			cCRepeat = new CCRepeat();
			cCZone = new CCZone(cCRepeat);
		}
		base.copyWithZone(cCZone);
		if (!(m_pInnerAction.copy() is CCFiniteTimeAction cCFiniteTimeAction))
		{
			return null;
		}
		cCRepeat.initWithAction(cCFiniteTimeAction, m_uTimes);
		return cCRepeat;
	}

	public override void startWithTarget(CCNode target)
	{
		m_uTotal = 0u;
		base.startWithTarget(target);
		m_pInnerAction.startWithTarget(target);
	}

	public override void stop()
	{
		m_pInnerAction.stop();
		base.stop();
	}

	public override void update(float dt)
	{
		float num = dt * (float)m_uTimes;
		if (num > (float)(m_uTotal + 1))
		{
			m_pInnerAction.update(1f);
			m_uTotal++;
			m_pInnerAction.stop();
			m_pInnerAction.startWithTarget(m_pTarget);
			if (m_uTotal == m_uTimes)
			{
				m_pInnerAction.update(0f);
			}
			else
			{
				m_pInnerAction.update(num - (float)m_uTotal);
			}
		}
		else
		{
			float num2 = num % 1f;
			if (dt == 1f)
			{
				num2 = 1f;
				m_uTotal++;
			}
			m_pInnerAction.update((num2 > 1f) ? 1f : num2);
		}
	}

	public override bool isDone()
	{
		return m_uTotal == m_uTimes;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithAction(m_pInnerAction.reverse(), m_uTimes);
	}

	public static CCRepeat actionWithAction(CCFiniteTimeAction action, uint times)
	{
		CCRepeat cCRepeat = new CCRepeat();
		cCRepeat.initWithAction(action, times);
		return cCRepeat;
	}
}
