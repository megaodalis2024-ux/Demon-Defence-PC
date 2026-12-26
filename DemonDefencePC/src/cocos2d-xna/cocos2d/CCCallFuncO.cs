namespace cocos2d;

public class CCCallFuncO : CCCallFunc
{
	private CCObject m_pObject;

	private SEL_CallFuncO m_pCallFuncO;

	public CCCallFuncO()
	{
		m_pObject = null;
		m_pCallFuncO = null;
	}

	~CCCallFuncO()
	{
	}

	public static CCCallFuncO actionWithTarget(SelectorProtocol pSelectorTarget, SEL_CallFuncO selector, CCObject pObject)
	{
		CCCallFuncO cCCallFuncO = new CCCallFuncO();
		if (cCCallFuncO != null && cCCallFuncO.initWithTarget(pSelectorTarget, selector, pObject))
		{
			return cCCallFuncO;
		}
		return null;
	}

	public bool initWithTarget(SelectorProtocol pSelectorTarget, SEL_CallFuncO selector, CCObject pObject)
	{
		if (base.initWithTarget(pSelectorTarget))
		{
			m_pObject = pObject;
			m_pCallFuncO = selector;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCCallFuncO cCCallFuncO = null;
		if (zone != null && zone.m_pCopyObject != null)
		{
			cCCallFuncO = (CCCallFuncO)zone.m_pCopyObject;
		}
		else
		{
			cCCallFuncO = new CCCallFuncO();
			zone = new CCZone(cCCallFuncO);
		}
		base.copyWithZone(zone);
		cCCallFuncO.initWithTarget(m_pSelectorTarget, m_pCallFuncO, m_pObject);
		return cCCallFuncO;
	}

	public override void execute()
	{
		if (m_pCallFuncO != null)
		{
			m_pCallFuncO(m_pObject);
		}
	}

	public CCObject getObject()
	{
		return m_pObject;
	}

	public void setObject(CCObject pObj)
	{
		if (pObj != m_pObject)
		{
			m_pObject = pObj;
		}
	}
}
