namespace cocos2d;

public class CCFiniteTimeAction : CCAction
{
	protected float m_fDuration;

	public float duration
	{
		get
		{
			return m_fDuration;
		}
		set
		{
			m_fDuration = value;
		}
	}

	~CCFiniteTimeAction()
	{
	}

	public virtual CCFiniteTimeAction reverse()
	{
		CCLog.Log("cocos2d: FiniteTimeAction#reverse: Implement me");
		return null;
	}
}
