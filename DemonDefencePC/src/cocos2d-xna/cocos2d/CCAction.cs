namespace cocos2d;

public class CCAction : CCObject
{
	protected CCNode m_pTarget;

	protected CCNode m_pOriginalTarget;

	protected int m_nTag;

	public CCNode target
	{
		get
		{
			return m_pTarget;
		}
		set
		{
			m_pTarget = value;
		}
	}

	public CCNode originalTarget
	{
		get
		{
			return m_pOriginalTarget;
		}
		set
		{
			m_pOriginalTarget = value;
		}
	}

	public int tag
	{
		get
		{
			return m_nTag;
		}
		set
		{
			m_nTag = value;
		}
	}

	public CCAction()
	{
		m_nTag = -1;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCAction cCAction = null;
		cCAction = ((zone == null || zone.m_pCopyObject == null) ? new CCAction() : ((CCAction)zone.m_pCopyObject));
		cCAction.m_nTag = m_nTag;
		return cCAction;
	}

	public virtual bool isDone()
	{
		return true;
	}

	public virtual void startWithTarget(CCNode target)
	{
		m_pOriginalTarget = (m_pTarget = target);
	}

	public virtual void stop()
	{
		m_pTarget = null;
	}

	public virtual void step(float dt)
	{
		CCLog.Log("[Action step]. override me");
	}

	public virtual void update(float dt)
	{
		CCLog.Log("[Action update]. override me");
	}

	public static CCAction action()
	{
		return new CCAction();
	}
}
