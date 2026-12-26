namespace cocos2d;

public class CCTouchHandler
{
	protected ICCTouchDelegate m_pDelegate;

	protected int m_nPriority;

	protected int m_nEnabledSelectors;

	public ICCTouchDelegate Delegate
	{
		get
		{
			return m_pDelegate;
		}
		set
		{
			m_pDelegate = value;
		}
	}

	public int Priority
	{
		get
		{
			return m_nPriority;
		}
		set
		{
			m_nPriority = value;
		}
	}

	public int getEnabledSelectors
	{
		get
		{
			return m_nEnabledSelectors;
		}
		set
		{
			m_nEnabledSelectors = value;
		}
	}

	public virtual bool initWithDelegate(ICCTouchDelegate pDelegate, int nPriority)
	{
		m_pDelegate = pDelegate;
		m_nPriority = nPriority;
		m_nEnabledSelectors = 0;
		return true;
	}

	public static CCTouchHandler handlerWithDelegate(ICCTouchDelegate pDelegate, int nPriority)
	{
		CCTouchHandler cCTouchHandler = new CCTouchHandler();
		if (cCTouchHandler.initWithDelegate(pDelegate, nPriority))
		{
			return null;
		}
		return null;
	}
}
