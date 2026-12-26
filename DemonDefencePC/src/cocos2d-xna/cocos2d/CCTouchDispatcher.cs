using System.Collections.Generic;
using System.Linq;

namespace cocos2d;

public class CCTouchDispatcher : IEGLTouchDelegate
{
	private static CCTouchDispatcher pSharedDispatcher;

	protected List<CCTouchHandler> m_pTargetedHandlers;

	protected List<CCTouchHandler> m_pStandardHandlers;

	private bool m_bLocked;

	private bool m_bToAdd;

	private bool m_bToRemove;

	private List<CCTouchHandler> m_pHandlersToAdd;

	private List<object> m_pHandlersToRemove;

	private bool m_bToQuit;

	private bool m_bDispatchEvents;

	public bool IsDispatchEvents
	{
		get
		{
			return m_bDispatchEvents;
		}
		set
		{
			m_bDispatchEvents = value;
		}
	}

	public static CCTouchDispatcher sharedDispatcher()
	{
		if (pSharedDispatcher == null)
		{
			pSharedDispatcher = new CCTouchDispatcher();
			pSharedDispatcher.init();
		}
		return pSharedDispatcher;
	}

	private CCTouchDispatcher()
	{
	}

	public bool init()
	{
		m_bDispatchEvents = true;
		m_pTargetedHandlers = new List<CCTouchHandler>();
		m_pStandardHandlers = new List<CCTouchHandler>();
		m_pHandlersToAdd = new List<CCTouchHandler>();
		m_pHandlersToRemove = new List<object>();
		m_bToRemove = false;
		m_bToAdd = false;
		m_bToQuit = false;
		m_bLocked = false;
		return true;
	}

	public void addStandardDelegate(ICCStandardTouchDelegate pDelegate, int nPriority)
	{
		CCTouchHandler cCTouchHandler = CCStandardTouchHandler.handlerWithDelegate(pDelegate, nPriority);
		if (!m_bLocked)
		{
			forceAddHandler(cCTouchHandler, m_pStandardHandlers);
			return;
		}
		m_pHandlersToAdd.Add(cCTouchHandler);
		m_bToAdd = true;
	}

	public void addTargetedDelegate(ICCTargetedTouchDelegate pDelegate, int nPriority, bool bSwallowsTouches)
	{
		CCTouchHandler cCTouchHandler = CCTargetedTouchHandler.handlerWithDelegate(pDelegate, nPriority, bSwallowsTouches);
		if (!m_bLocked)
		{
			forceAddHandler(cCTouchHandler, m_pTargetedHandlers);
			return;
		}
		m_pHandlersToAdd.Add(cCTouchHandler);
		m_bToAdd = true;
	}

	public void removeDelegate(ICCTouchDelegate pDelegate)
	{
		if (pDelegate != null)
		{
			if (!m_bLocked)
			{
				forceRemoveDelegate(pDelegate);
				return;
			}
			m_pHandlersToRemove.Add(pDelegate);
			m_bToRemove = true;
		}
	}

	public void removeAllDelegates()
	{
		if (!m_bLocked)
		{
			forceRemoveAllDelegates();
		}
		else
		{
			m_bToQuit = true;
		}
	}

	public void setPriority(int nPriority, ICCTouchDelegate pDelegate)
	{
		CCTouchHandler cCTouchHandler = null;
		cCTouchHandler = findHandler(pDelegate);
		cCTouchHandler.Priority = nPriority;
		rearrangeHandlers(m_pTargetedHandlers);
		rearrangeHandlers(m_pStandardHandlers);
	}

	public void touches(List<CCTouch> pTouches, CCEvent pEvent, int uIndex)
	{
		m_bLocked = true;
		int count = m_pTargetedHandlers.Count;
		int count2 = m_pStandardHandlers.Count;
		bool flag = count > 0 && count2 > 0;
		List<CCTouch> list;
		if (flag)
		{
			CCTouch[] source = pTouches.ToArray();
			list = source.ToList();
		}
		else
		{
			list = pTouches;
		}
		if (count > 0)
		{
			foreach (CCTouch pTouch in pTouches)
			{
				foreach (CCTargetedTouchHandler pTargetedHandler in m_pTargetedHandlers)
				{
					ICCTargetedTouchDelegate iCCTargetedTouchDelegate = (ICCTargetedTouchDelegate)pTargetedHandler.Delegate;
					CCTouch.CurrentHandler = iCCTargetedTouchDelegate;
					bool flag2 = false;
					if (uIndex == 0)
					{
						flag2 = iCCTargetedTouchDelegate.ccTouchBegan(pTouch, pEvent);
						if (flag2)
						{
							pTargetedHandler.ClaimedTouches.Add(pTouch);
						}
					}
					else if (pTargetedHandler.ClaimedTouches.Contains(pTouch))
					{
						flag2 = true;
						switch ((CCTouchType)uIndex)
						{
						case CCTouchType.CCTOUCHMOVED:
							iCCTargetedTouchDelegate.ccTouchMoved(pTouch, pEvent);
							break;
						case CCTouchType.CCTOUCHENDED:
							iCCTargetedTouchDelegate.ccTouchEnded(pTouch, pEvent);
							pTargetedHandler.ClaimedTouches.Remove(pTouch);
							break;
						case CCTouchType.CCTOUCHCANCELLED:
							iCCTargetedTouchDelegate.ccTouchCancelled(pTouch, pEvent);
							pTargetedHandler.ClaimedTouches.Remove(pTouch);
							break;
						}
					}
					if (flag2 && pTargetedHandler.IsSwallowsTouches)
					{
						if (flag)
						{
							list.Remove(pTouch);
						}
						break;
					}
				}
			}
		}
		if (count2 > 0 && list.Count > 0)
		{
			foreach (CCStandardTouchHandler pStandardHandler in m_pStandardHandlers)
			{
				ICCStandardTouchDelegate iCCStandardTouchDelegate = (ICCStandardTouchDelegate)pStandardHandler.Delegate;
				CCTouch.CurrentHandler = iCCStandardTouchDelegate;
				switch ((CCTouchType)uIndex)
				{
				case CCTouchType.CCTOUCHBEGAN:
					iCCStandardTouchDelegate.ccTouchesBegan(list, pEvent);
					break;
				case CCTouchType.CCTOUCHMOVED:
					iCCStandardTouchDelegate.ccTouchesMoved(list, pEvent);
					break;
				case CCTouchType.CCTOUCHENDED:
					iCCStandardTouchDelegate.ccTouchesEnded(list, pEvent);
					break;
				case CCTouchType.CCTOUCHCANCELLED:
					iCCStandardTouchDelegate.ccTouchesCancelled(list, pEvent);
					break;
				}
			}
		}
		if (flag)
		{
			list = null;
		}
		CCTouch.CurrentHandler = null;
		m_bLocked = false;
		if (m_bToRemove)
		{
			m_bToRemove = false;
			for (int i = 0; i < m_pHandlersToRemove.Count; i++)
			{
				forceRemoveDelegate((ICCTouchDelegate)m_pHandlersToRemove[i]);
			}
			m_pHandlersToRemove.Clear();
		}
		if (m_bToAdd)
		{
			m_bToAdd = false;
			foreach (CCTouchHandler item in m_pHandlersToAdd)
			{
				if (item is CCTargetedTouchHandler && item.Delegate is ICCTargetedTouchDelegate)
				{
					forceAddHandler(item, m_pTargetedHandlers);
				}
				else if (item is CCStandardTouchHandler && item.Delegate is ICCStandardTouchDelegate)
				{
					forceAddHandler(item, m_pStandardHandlers);
				}
				else
				{
					CCLog.Log("ERROR: inconsistent touch handler and delegate found in m_pHandlersToAdd of CCTouchDispatcher");
				}
			}
			m_pHandlersToAdd.Clear();
		}
		if (m_bToQuit)
		{
			m_bToQuit = false;
			forceRemoveAllDelegates();
		}
	}

	public virtual void touchesBegan(List<CCTouch> touches, CCEvent pEvent)
	{
		if (m_bDispatchEvents)
		{
			this.touches(touches, pEvent, 0);
		}
	}

	public virtual void touchesMoved(List<CCTouch> touches, CCEvent pEvent)
	{
		if (m_bDispatchEvents)
		{
			this.touches(touches, pEvent, 1);
		}
	}

	public virtual void touchesEnded(List<CCTouch> touches, CCEvent pEvent)
	{
		if (m_bDispatchEvents)
		{
			this.touches(touches, pEvent, 2);
		}
	}

	public virtual void touchesCancelled(List<CCTouch> touches, CCEvent pEvent)
	{
		if (m_bDispatchEvents)
		{
			this.touches(touches, pEvent, 3);
		}
	}

	public CCTouchHandler findHandler(ICCTouchDelegate pDelegate)
	{
		foreach (CCTouchHandler pTargetedHandler in m_pTargetedHandlers)
		{
			if (pTargetedHandler.Delegate == pDelegate)
			{
				return pTargetedHandler;
			}
		}
		foreach (CCTouchHandler pStandardHandler in m_pStandardHandlers)
		{
			if (pStandardHandler.Delegate == pDelegate)
			{
				return pStandardHandler;
			}
		}
		return null;
	}

	protected void forceRemoveDelegate(ICCTouchDelegate pDelegate)
	{
		foreach (CCTouchHandler pStandardHandler in m_pStandardHandlers)
		{
			if (pStandardHandler != null && pStandardHandler.Delegate == pDelegate)
			{
				m_pStandardHandlers.Remove(pStandardHandler);
				break;
			}
		}
		foreach (CCTouchHandler pTargetedHandler in m_pTargetedHandlers)
		{
			if (pTargetedHandler != null && pTargetedHandler.Delegate == pDelegate)
			{
				m_pTargetedHandlers.Remove(pTargetedHandler);
				break;
			}
		}
	}

	protected void forceAddHandler(CCTouchHandler pHandler, List<CCTouchHandler> pArray)
	{
		int num = 0;
		for (int i = 0; i < pArray.Count; i++)
		{
			CCTouchHandler cCTouchHandler = pArray[i];
			if (cCTouchHandler != null)
			{
				if (cCTouchHandler.Priority < pHandler.Priority)
				{
					num++;
				}
				if (cCTouchHandler.Delegate == pHandler.Delegate)
				{
					return;
				}
			}
		}
		pArray.Insert(num, pHandler);
	}

	protected void forceRemoveAllDelegates()
	{
		m_pStandardHandlers.Clear();
		m_pTargetedHandlers.Clear();
	}

	protected void rearrangeHandlers(List<CCTouchHandler> pArray)
	{
		pArray.Sort(less);
	}

	private int less(CCTouchHandler p1, CCTouchHandler p2)
	{
		return p1.Priority - p2.Priority;
	}
}
