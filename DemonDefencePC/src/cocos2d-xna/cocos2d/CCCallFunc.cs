namespace cocos2d;

public class CCCallFunc : CCActionInstant
{
	protected SelectorProtocol m_pSelectorTarget;

	protected string m_scriptFuncName;

	private SEL_CallFunc m_pCallFunc;

	public CCCallFunc()
	{
		m_pSelectorTarget = null;
		m_scriptFuncName = "";
		m_pCallFunc = null;
	}

	~CCCallFunc()
	{
	}

	public static CCCallFunc actionWithTarget(SelectorProtocol pSelectorTarget, SEL_CallFunc selector)
	{
		CCCallFunc cCCallFunc = new CCCallFunc();
		if (cCCallFunc != null && cCCallFunc.initWithTarget(pSelectorTarget))
		{
			cCCallFunc.m_pCallFunc = selector;
			return cCCallFunc;
		}
		return null;
	}

	public virtual bool initWithTarget(SelectorProtocol pSelectorTarget)
	{
		m_pSelectorTarget = pSelectorTarget;
		return true;
	}

	public virtual void execute()
	{
		if (m_pCallFunc != null)
		{
			m_pCallFunc();
		}
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		execute();
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCCallFunc cCCallFunc = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCCallFunc = (CCCallFunc)pZone.m_pCopyObject;
		}
		else
		{
			cCCallFunc = new CCCallFunc();
			pZone = new CCZone(cCCallFunc);
		}
		base.copyWithZone(pZone);
		cCCallFunc.initWithTarget(m_pSelectorTarget);
		cCCallFunc.m_pCallFunc = m_pCallFunc;
		cCCallFunc.m_scriptFuncName = m_scriptFuncName;
		return cCCallFunc;
	}

	public SelectorProtocol getTargetCallback()
	{
		return m_pSelectorTarget;
	}

	public void setTargetCallback(SelectorProtocol pSel)
	{
		if (pSel != m_pSelectorTarget)
		{
			m_pSelectorTarget = pSel;
		}
	}
}
