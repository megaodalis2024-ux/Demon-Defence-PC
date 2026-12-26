using System;

namespace cocos2d;

public class CCSpawn : CCActionInterval
{
	protected CCFiniteTimeAction m_pOne = new CCFiniteTimeAction();

	protected CCFiniteTimeAction m_pTwo = new CCFiniteTimeAction();

	public static CCFiniteTimeAction actions(params CCFiniteTimeAction[] actions)
	{
		return actionsWithArray(actions);
	}

	public static CCFiniteTimeAction actionsWithArray(CCFiniteTimeAction[] actions)
	{
		CCFiniteTimeAction cCFiniteTimeAction = actions[0];
		for (int i = 1; i < actions.Length; i++)
		{
			cCFiniteTimeAction = actionOneTwo(cCFiniteTimeAction, actions[i]);
		}
		return cCFiniteTimeAction;
	}

	public static CCSpawn actionOneTwo(CCFiniteTimeAction action1, CCFiniteTimeAction action2)
	{
		CCSpawn cCSpawn = new CCSpawn();
		cCSpawn.initOneTwo(action1, action2);
		return cCSpawn;
	}

	public bool initOneTwo(CCFiniteTimeAction action1, CCFiniteTimeAction action2)
	{
		bool result = false;
		float num = action1.duration;
		float num2 = action2.duration;
		if (initWithDuration(Math.Max(num, num2)))
		{
			m_pOne = action1;
			m_pTwo = action2;
			if (num > num2)
			{
				m_pTwo = CCSequence.actionOneTwo(action2, CCDelayTime.actionWithDuration(num - num2));
			}
			else if (num < num2)
			{
				m_pOne = CCSequence.actionOneTwo(action1, CCDelayTime.actionWithDuration(num2 - num));
			}
			result = true;
		}
		return result;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCSpawn cCSpawn = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCSpawn = cCZone.m_pCopyObject as CCSpawn;
			if (cCSpawn == null)
			{
				return null;
			}
		}
		else
		{
			cCSpawn = new CCSpawn();
			cCZone = new CCZone(cCSpawn);
		}
		base.copyWithZone(cCZone);
		CCFiniteTimeAction cCFiniteTimeAction = m_pOne.copy() as CCFiniteTimeAction;
		CCFiniteTimeAction cCFiniteTimeAction2 = m_pTwo.copy() as CCFiniteTimeAction;
		if (cCFiniteTimeAction == null || cCFiniteTimeAction2 == null)
		{
			return null;
		}
		cCSpawn.initOneTwo(cCFiniteTimeAction, cCFiniteTimeAction2);
		return cCSpawn;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_pOne.startWithTarget(target);
		m_pTwo.startWithTarget(target);
	}

	public override void stop()
	{
		m_pOne.stop();
		m_pTwo.stop();
		base.stop();
	}

	public override void update(float dt)
	{
		if (m_pOne != null)
		{
			m_pOne.update(dt);
		}
		if (m_pTwo != null)
		{
			m_pTwo.update(dt);
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionOneTwo(m_pOne.reverse(), m_pTwo.reverse());
	}
}
