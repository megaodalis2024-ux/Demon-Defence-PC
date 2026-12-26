using System.Collections.Generic;

namespace cocos2d;

public class CCTargetedTouchHandler : CCTouchHandler
{
	protected bool m_bSwallowsTouches;

	protected List<CCTouch> m_pClaimedTouches;

	public bool IsSwallowsTouches
	{
		get
		{
			return m_bSwallowsTouches;
		}
		set
		{
			m_bSwallowsTouches = value;
		}
	}

	public List<CCTouch> ClaimedTouches => m_pClaimedTouches;

	public bool initWithDelegate(ICCTargetedTouchDelegate pDelegate, int nPriority, bool bSwallow)
	{
		if (base.initWithDelegate(pDelegate, nPriority))
		{
			m_pClaimedTouches = new List<CCTouch>();
			m_bSwallowsTouches = bSwallow;
			return true;
		}
		return false;
	}

	public static CCTargetedTouchHandler handlerWithDelegate(ICCTargetedTouchDelegate pDelegate, int nPriority, bool bSwallow)
	{
		CCTargetedTouchHandler cCTargetedTouchHandler = new CCTargetedTouchHandler();
		cCTargetedTouchHandler.initWithDelegate(pDelegate, nPriority, bSwallow);
		return cCTargetedTouchHandler;
	}
}
