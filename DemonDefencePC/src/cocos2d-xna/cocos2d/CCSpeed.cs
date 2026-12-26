namespace cocos2d;

public class CCSpeed : CCAction
{
	protected float m_fSpeed;

	protected CCActionInterval m_pInnerAction;

	public float speed
	{
		get
		{
			return m_fSpeed;
		}
		set
		{
			m_fSpeed = value;
		}
	}

	public bool initWithAction(CCActionInterval action, float fRate)
	{
		m_pInnerAction = action;
		m_fSpeed = fRate;
		return true;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = null;
		CCSpeed cCSpeed = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCSpeed = (CCSpeed)cCZone.m_pCopyObject;
		}
		else
		{
			cCSpeed = new CCSpeed();
			cCZone = new CCZone(cCSpeed);
		}
		base.copyWithZone(zone);
		cCSpeed.initWithAction((CCActionInterval)m_pInnerAction.copy(), m_fSpeed);
		return cCSpeed;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_pInnerAction.startWithTarget(target);
	}

	public override void stop()
	{
		m_pInnerAction.stop();
		base.stop();
	}

	public override void step(float dt)
	{
		m_pInnerAction.step(dt * m_fSpeed);
	}

	public override bool isDone()
	{
		return m_pInnerAction.isDone();
	}

	public virtual CCActionInterval reverse()
	{
		return (CCActionInterval)(object)actionWithAction((CCActionInterval)m_pInnerAction.reverse(), m_fSpeed);
	}

	public static CCSpeed actionWithAction(CCActionInterval action, float fRate)
	{
		CCSpeed cCSpeed = new CCSpeed();
		if (cCSpeed != null && cCSpeed.initWithAction(action, fRate))
		{
			return cCSpeed;
		}
		return null;
	}
}
