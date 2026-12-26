namespace cocos2d;

public class CCRepeatForever : CCActionInterval
{
	protected CCActionInterval m_pInnerAction;

	public CCActionInterval InnerAction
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

	public static CCRepeatForever actionWithAction(CCActionInterval action)
	{
		CCRepeatForever cCRepeatForever = new CCRepeatForever();
		cCRepeatForever.initWithAction(action);
		return cCRepeatForever;
	}

	public bool initWithAction(CCActionInterval action)
	{
		m_pInnerAction = action;
		return true;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCRepeatForever cCRepeatForever = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCRepeatForever = cCZone.m_pCopyObject as CCRepeatForever;
			if (cCRepeatForever == null)
			{
				return null;
			}
		}
		else
		{
			cCRepeatForever = new CCRepeatForever();
			cCZone = new CCZone(cCRepeatForever);
		}
		base.copyWithZone(cCZone);
		if (!(m_pInnerAction.copy() is CCActionInterval cCActionInterval))
		{
			return null;
		}
		cCRepeatForever.initWithAction(cCActionInterval);
		return cCRepeatForever;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_pInnerAction.startWithTarget(target);
	}

	public override void step(float dt)
	{
		m_pInnerAction.step(dt);
		if (m_pInnerAction.isDone())
		{
			float dt2 = dt + m_pInnerAction.duration - m_pInnerAction.elapsed;
			m_pInnerAction.startWithTarget(m_pTarget);
			m_pInnerAction.step(dt2);
		}
	}

	public override bool isDone()
	{
		return false;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithAction(m_pInnerAction.reverse() as CCActionInterval);
	}
}
