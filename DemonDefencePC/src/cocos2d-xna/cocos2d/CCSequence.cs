namespace cocos2d;

public class CCSequence : CCActionInterval
{
	protected CCFiniteTimeAction[] m_pActions;

	protected float m_split;

	protected int m_last;

	public CCSequence()
	{
		m_pActions = new CCFiniteTimeAction[2];
	}

	public bool initOneTwo(CCFiniteTimeAction actionOne, CCFiniteTimeAction aciontTwo)
	{
		float d = actionOne.duration + aciontTwo.duration;
		initWithDuration(d);
		m_pActions[0] = actionOne;
		m_pActions[1] = aciontTwo;
		return true;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCSequence cCSequence = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCSequence = cCZone.m_pCopyObject as CCSequence;
			if (cCSequence == null)
			{
				return null;
			}
		}
		else
		{
			cCSequence = new CCSequence();
			cCZone = new CCZone(cCSequence);
		}
		base.copyWithZone(cCZone);
		CCFiniteTimeAction cCFiniteTimeAction = m_pActions[0].copy() as CCFiniteTimeAction;
		CCFiniteTimeAction cCFiniteTimeAction2 = m_pActions[1].copy() as CCFiniteTimeAction;
		if (cCFiniteTimeAction == null || cCFiniteTimeAction2 == null)
		{
			return null;
		}
		cCSequence.initOneTwo(cCFiniteTimeAction, cCFiniteTimeAction2);
		return cCSequence;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_split = m_pActions[0].duration / m_fDuration;
		m_last = -1;
	}

	public override void stop()
	{
		m_pActions[0].stop();
		m_pActions[1].stop();
		base.stop();
	}

	public override void update(float dt)
	{
		int num = 0;
		float num2 = 0f;
		if (dt >= m_split)
		{
			num = 1;
			num2 = ((m_split != 1f) ? ((dt - m_split) / (1f - m_split)) : 1f);
		}
		else
		{
			num = 0;
			num2 = ((m_split == 0f) ? 1f : (dt / m_split));
		}
		if (m_last == -1 && num == 1)
		{
			m_pActions[0].startWithTarget(m_pTarget);
			m_pActions[0].update(1f);
			m_pActions[0].stop();
		}
		if (m_last != num)
		{
			if (m_last != -1)
			{
				m_pActions[m_last].update(1f);
				m_pActions[m_last].stop();
			}
			m_pActions[num].startWithTarget(m_pTarget);
		}
		m_pActions[num].update(num2);
		m_last = num;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionOneTwo(m_pActions[1].reverse(), m_pActions[0].reverse());
	}

	public static CCFiniteTimeAction actions(params CCFiniteTimeAction[] actions)
	{
		return actionsWithArray(actions);
	}

	public static CCFiniteTimeAction actionsWithArray(CCFiniteTimeAction[] actions)
	{
		CCFiniteTimeAction cCFiniteTimeAction = actions[0];
		for (int i = 1; i < actions.Length; i++)
		{
			if (actions[i] != null)
			{
				cCFiniteTimeAction = actionOneTwo(cCFiniteTimeAction, actions[i]);
			}
		}
		return cCFiniteTimeAction;
	}

	public static CCSequence actionOneTwo(CCFiniteTimeAction actionOne, CCFiniteTimeAction actionTwo)
	{
		CCSequence cCSequence = new CCSequence();
		cCSequence.initOneTwo(actionOne, actionTwo);
		return cCSequence;
	}
}
