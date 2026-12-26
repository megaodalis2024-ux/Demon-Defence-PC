namespace cocos2d;

public class CCCallFuncND : CCCallFuncN
{
	protected object m_pData;

	protected SEL_CallFuncND m_pCallFuncND;

	public static CCCallFuncND actionWithTarget(SelectorProtocol pSelectorTarget, SEL_CallFuncND selector, object d)
	{
		CCCallFuncND cCCallFuncND = new CCCallFuncND();
		if (cCCallFuncND != null && cCCallFuncND.initWithTarget(pSelectorTarget, selector, d))
		{
			return cCCallFuncND;
		}
		return null;
	}

	public bool initWithTarget(SelectorProtocol pSelectorTarget, SEL_CallFuncND selector, object d)
	{
		if (base.initWithTarget(pSelectorTarget))
		{
			m_pData = d;
			m_pCallFuncND = selector;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCCallFuncND cCCallFuncND = null;
		if (zone != null && zone.m_pCopyObject != null)
		{
			cCCallFuncND = (CCCallFuncND)zone.m_pCopyObject;
		}
		else
		{
			cCCallFuncND = new CCCallFuncND();
			zone = new CCZone(cCCallFuncND);
		}
		base.copyWithZone(zone);
		cCCallFuncND.initWithTarget(m_pSelectorTarget, m_pCallFuncND, m_pData);
		return cCCallFuncND;
	}

	public override void execute()
	{
		if (m_pCallFuncND != null)
		{
			m_pCallFuncND(m_pTarget, m_pData);
		}
	}
}
