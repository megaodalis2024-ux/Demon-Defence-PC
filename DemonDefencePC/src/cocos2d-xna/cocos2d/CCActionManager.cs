using System.Collections.Generic;

namespace cocos2d;

public class CCActionManager : CCObject, SelectorProtocol
{
	protected Dictionary<CCObject, tHashElement> m_pTargets;

	protected tHashElement m_pCurrentTarget;

	protected bool m_bCurrentTargetSalvaged;

	private static CCActionManager g_sharedActionManager;

	private CCActionManager()
	{
	}

	~CCActionManager()
	{
		removeAllActions();
		m_pTargets.Clear();
		g_sharedActionManager = null;
	}

	public bool init()
	{
		m_pTargets = new Dictionary<CCObject, tHashElement>();
		CCScheduler.sharedScheduler().scheduleUpdateForTarget(this, 0, bPaused: false);
		return true;
	}

	public void addAction(CCAction action, CCNode target, bool paused)
	{
		tHashElement tHashElement2 = null;
		if (!m_pTargets.ContainsKey(target))
		{
			tHashElement2 = new tHashElement();
			tHashElement2.paused = paused;
			tHashElement2.target = target;
			m_pTargets.Add(target, tHashElement2);
		}
		else
		{
			tHashElement2 = m_pTargets[target];
		}
		actionAllocWithHashElement(tHashElement2);
		tHashElement2.actions.Add(action);
		action.startWithTarget(target);
	}

	public void removeAllActions()
	{
		CCObject[] array = new CCObject[m_pTargets.Keys.Count];
		m_pTargets.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			removeAllActionsFromTarget(array[i]);
		}
	}

	public void removeAllActionsFromTarget(CCObject target)
	{
		if (target == null)
		{
			return;
		}
		if (m_pTargets.ContainsKey(target))
		{
			tHashElement tHashElement2 = m_pTargets[target];
			if (tHashElement2.actions.Contains(tHashElement2.currentAction) && !tHashElement2.currentActionSalvaged)
			{
				tHashElement2.currentActionSalvaged = true;
			}
			tHashElement2.actions.Clear();
			if (m_pCurrentTarget == tHashElement2)
			{
				m_bCurrentTargetSalvaged = true;
			}
			else
			{
				deleteHashElement(tHashElement2);
			}
		}
		else
		{
			CCLog.Log("cocos2d: removeAllActionsFromTarget: Target not found");
		}
	}

	public void removeAction(CCAction action)
	{
		if (action == null)
		{
			return;
		}
		CCObject originalTarget = action.originalTarget;
		if (m_pTargets.ContainsKey(originalTarget))
		{
			tHashElement tHashElement2 = m_pTargets[originalTarget];
			int num = tHashElement2.actions.IndexOf(action);
			if (num != -1)
			{
				removeActionAtIndex(num, tHashElement2);
			}
		}
		else
		{
			CCLog.Log("cocos2d: removeAction: Target not found");
		}
	}

	public void removeActionByTag(int tag, CCObject target)
	{
		if (!m_pTargets.ContainsKey(target))
		{
			return;
		}
		tHashElement tHashElement2 = m_pTargets[target];
		int count = tHashElement2.actions.Count;
		for (int i = 0; i < count; i++)
		{
			CCAction cCAction = tHashElement2.actions[i];
			if (cCAction.tag == tag && cCAction.originalTarget == target)
			{
				removeActionAtIndex(i, tHashElement2);
				break;
			}
		}
	}

	public CCAction getActionByTag(uint tag, CCObject target)
	{
		if (m_pTargets.ContainsKey(target))
		{
			tHashElement tHashElement2 = m_pTargets[target];
			if (tHashElement2.actions != null)
			{
				int count = tHashElement2.actions.Count;
				for (int i = 0; i < count; i++)
				{
					CCAction cCAction = tHashElement2.actions[i];
					if (cCAction.tag == (int)tag)
					{
						return cCAction;
					}
				}
			}
			else
			{
				CCLog.Log("cocos2d : getActionByTag: Target not found");
			}
		}
		else
		{
			CCLog.Log("cocos2d : getActionByTag: Target not found");
		}
		return null;
	}

	public uint numberOfRunningActionsInTarget(CCObject target)
	{
		if (m_pTargets.ContainsKey(target))
		{
			tHashElement tHashElement2 = m_pTargets[target];
			if (tHashElement2.actions == null)
			{
				return 0u;
			}
			return (uint)tHashElement2.actions.Count;
		}
		return 0u;
	}

	public void pauseTarget(CCObject target)
	{
		if (m_pTargets.ContainsKey(target))
		{
			m_pTargets[target].paused = true;
		}
	}

	public void resumeTarget(CCObject target)
	{
		if (m_pTargets.ContainsKey(target))
		{
			m_pTargets[target].paused = false;
		}
	}

	public static CCActionManager sharedManager()
	{
		CCActionManager cCActionManager = g_sharedActionManager;
		if (cCActionManager == null)
		{
			cCActionManager = (g_sharedActionManager = new CCActionManager());
			if (!g_sharedActionManager.init())
			{
				cCActionManager = (g_sharedActionManager = null);
			}
		}
		return cCActionManager;
	}

	public void purgeSharedManager()
	{
		CCScheduler.sharedScheduler().unscheduleAllSelectorsForTarget(this);
		g_sharedActionManager = null;
	}

	protected void removeActionAtIndex(int index, tHashElement element)
	{
		CCAction cCAction = element.actions[index];
		if (cCAction == element.currentAction && !element.currentActionSalvaged)
		{
			element.currentActionSalvaged = true;
		}
		element.actions.RemoveAt(index);
		if (element.actionIndex >= index)
		{
			element.actionIndex--;
		}
		if (element.actions.Count == 0)
		{
			if (m_pCurrentTarget == element)
			{
				m_bCurrentTargetSalvaged = true;
			}
			else
			{
				deleteHashElement(element);
			}
		}
	}

	protected void deleteHashElement(tHashElement element)
	{
		element.actions.Clear();
		element.target = null;
		CCObject cCObject = null;
		foreach (KeyValuePair<CCObject, tHashElement> pTarget in m_pTargets)
		{
			if (element == pTarget.Value)
			{
				cCObject = pTarget.Key;
				break;
			}
		}
		if (cCObject != null)
		{
			m_pTargets.Remove(cCObject);
		}
	}

	protected void actionAllocWithHashElement(tHashElement element)
	{
		if (element.actions == null)
		{
			element.actions = new List<CCAction>();
		}
	}

	public void update(float dt)
	{
		CCObject[] array = new CCObject[m_pTargets.Keys.Count];
		m_pTargets.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if (!m_pTargets.ContainsKey(array[i]))
			{
				continue;
			}
			tHashElement pCurrentTarget = m_pTargets[array[i]];
			m_pCurrentTarget = pCurrentTarget;
			m_bCurrentTargetSalvaged = false;
			if (!m_pCurrentTarget.paused)
			{
				m_pCurrentTarget.actionIndex = 0;
				while (m_pCurrentTarget.actionIndex < m_pCurrentTarget.actions.Count)
				{
					m_pCurrentTarget.currentAction = m_pCurrentTarget.actions[m_pCurrentTarget.actionIndex];
					if (m_pCurrentTarget.currentAction != null)
					{
						m_pCurrentTarget.currentActionSalvaged = false;
						m_pCurrentTarget.currentAction.step(dt);
						if (m_pCurrentTarget.currentAction.isDone())
						{
							m_pCurrentTarget.currentAction.stop();
							CCAction currentAction = m_pCurrentTarget.currentAction;
							m_pCurrentTarget.currentAction = null;
							removeAction(currentAction);
						}
						m_pCurrentTarget.currentAction = null;
					}
					m_pCurrentTarget.actionIndex++;
				}
			}
			if (m_bCurrentTargetSalvaged && m_pCurrentTarget.actions.Count == 0)
			{
				deleteHashElement(m_pCurrentTarget);
			}
		}
		m_pCurrentTarget = null;
	}
}
