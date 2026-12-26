namespace cocos2d;

public class CCCallFuncN : CCCallFunc
{
	private SEL_CallFuncN m_pCallFuncN;

	public CCCallFuncN()
	{
		m_pCallFuncN = null;
	}

	~CCCallFuncN()
	{
	}

	public static CCCallFuncN actionWithTarget(SelectorProtocol pSelectorTarget, SEL_CallFuncN selector)
	{
		CCCallFuncN cCCallFuncN = new CCCallFuncN();
		if (cCCallFuncN != null && cCCallFuncN.initWithTarget(pSelectorTarget, selector))
		{
			return cCCallFuncN;
		}
		return null;
	}

	public bool initWithTarget(SelectorProtocol pSelectorTarget, SEL_CallFuncN selector)
	{
		if (base.initWithTarget(pSelectorTarget))
		{
			m_pCallFuncN = selector;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCCallFuncN cCCallFuncN = null;
		if (zone != null && zone.m_pCopyObject != null)
		{
			cCCallFuncN = (CCCallFuncN)zone.m_pCopyObject;
		}
		else
		{
			cCCallFuncN = new CCCallFuncN();
			zone = new CCZone(cCCallFuncN);
		}
		base.copyWithZone(zone);
		cCCallFuncN.initWithTarget(m_pSelectorTarget, m_pCallFuncN);
		return cCCallFuncN;
	}

	public override void execute()
	{
		if (m_pCallFuncN != null)
		{
			m_pCallFuncN(m_pTarget);
		}
	}
}
