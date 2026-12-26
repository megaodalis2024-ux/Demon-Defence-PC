using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCScheduler
{
	private static CCScheduler g_sharedScheduler;

	protected float m_fTimeScale;

	protected List<tListEntry> m_pUpdatesNegList;

	protected List<tListEntry> m_pUpdates0List;

	protected List<tListEntry> m_pUpdatesPosList;

	protected Dictionary<SelectorProtocol, tHashUpdateEntry> m_pHashForUpdates;

	protected Dictionary<SelectorProtocol, tHashSelectorEntry> m_pHashForSelectors;

	protected tHashSelectorEntry m_pCurrentTarget;

	protected bool m_bCurrentTargetSalvaged;

	protected bool m_bUpdateHashLocked;

	private List<tListEntry> m_listToDelete;

	public float timeScale
	{
		get
		{
			return m_fTimeScale;
		}
		set
		{
			m_fTimeScale = value;
		}
	}

	~CCScheduler()
	{
		unscheduleAllSelectors();
		m_pHashForSelectors.Clear();
		m_pHashForUpdates.Clear();
		m_pUpdatesNegList.Clear();
		m_pUpdates0List.Clear();
		m_pUpdatesPosList.Clear();
		m_listToDelete.Clear();
		g_sharedScheduler = null;
	}

	public void tick(float dt)
	{
		m_bUpdateHashLocked = true;
		if (m_fTimeScale != 1f)
		{
			dt *= m_fTimeScale;
		}
		for (int i = 0; i < m_pUpdatesNegList.Count; i++)
		{
			tListEntry tListEntry2 = m_pUpdatesNegList[i];
			if (!tListEntry2.paused && !tListEntry2.markedForDeletion)
			{
				tListEntry2.target.update(dt);
			}
		}
		for (int j = 0; j < m_pUpdates0List.Count; j++)
		{
			tListEntry tListEntry3 = m_pUpdates0List[j];
			if (!tListEntry3.paused && !tListEntry3.markedForDeletion)
			{
				tListEntry3.target.update(dt);
			}
		}
		for (int k = 0; k < m_pUpdatesPosList.Count; k++)
		{
			tListEntry tListEntry4 = m_pUpdatesPosList[k];
			if (!tListEntry4.paused && !tListEntry4.markedForDeletion)
			{
				tListEntry4.target.update(dt);
			}
		}
		SelectorProtocol[] array = new SelectorProtocol[m_pHashForSelectors.Keys.Count];
		m_pHashForSelectors.Keys.CopyTo(array, 0);
		for (int l = 0; l < array.Length; l++)
		{
			if (!m_pHashForSelectors.ContainsKey(array[l]))
			{
				continue;
			}
			tHashSelectorEntry tHashSelectorEntry2 = (m_pCurrentTarget = m_pHashForSelectors[array[l]]);
			m_bCurrentTargetSalvaged = false;
			if (!m_pCurrentTarget.paused)
			{
				tHashSelectorEntry2.timerIndex = 0u;
				while (tHashSelectorEntry2.timerIndex < tHashSelectorEntry2.timers.Count)
				{
					tHashSelectorEntry2.currentTimer = tHashSelectorEntry2.timers[(int)tHashSelectorEntry2.timerIndex];
					tHashSelectorEntry2.currentTimerSalvaged = false;
					tHashSelectorEntry2.currentTimer.update(dt);
					tHashSelectorEntry2.currentTimer = null;
					tHashSelectorEntry2.timerIndex++;
				}
			}
			if (m_bCurrentTargetSalvaged && m_pCurrentTarget.timers.Count == 0)
			{
				removeHashElement(m_pCurrentTarget);
			}
		}
		for (int m = 0; m < m_pUpdatesNegList.Count; m++)
		{
			tListEntry tListEntry5 = m_pUpdatesNegList[m];
			if (tListEntry5.markedForDeletion)
			{
				m_listToDelete.Add(tListEntry5);
			}
		}
		for (int n = 0; n < m_pUpdates0List.Count; n++)
		{
			tListEntry tListEntry6 = m_pUpdates0List[n];
			if (tListEntry6.markedForDeletion)
			{
				m_listToDelete.Add(tListEntry6);
			}
		}
		for (int num = 0; num < m_pUpdatesPosList.Count; num++)
		{
			tListEntry tListEntry7 = m_pUpdatesPosList[num];
			if (tListEntry7.markedForDeletion)
			{
				m_listToDelete.Add(tListEntry7);
			}
		}
		foreach (tListEntry item in m_listToDelete)
		{
			removeUpdateFromHash(item);
		}
		m_listToDelete.Clear();
	}

	public void scheduleSelector(SEL_SCHEDULE selector, SelectorProtocol target, float fInterval, bool bPaused)
	{
		if (selector == null)
		{
			throw new ArgumentNullException("selector", "Schedule selector can not be null");
		}
		if (target == null)
		{
			throw new ArgumentNullException("target", "Schedule target must be set.");
		}
		tHashSelectorEntry tHashSelectorEntry2 = null;
		if (!m_pHashForSelectors.ContainsKey(target))
		{
			tHashSelectorEntry2 = new tHashSelectorEntry();
			tHashSelectorEntry2.target = target;
			m_pHashForSelectors[target] = tHashSelectorEntry2;
			tHashSelectorEntry2.paused = bPaused;
		}
		else
		{
			tHashSelectorEntry2 = m_pHashForSelectors[target];
		}
		if (tHashSelectorEntry2.timers == null)
		{
			tHashSelectorEntry2.timers = new List<CCTimer>();
		}
		else
		{
			foreach (CCTimer timer in tHashSelectorEntry2.timers)
			{
				if (selector == timer.m_pfnSelector)
				{
					CCLog.Log("CCSheduler#scheduleSelector. Selector already scheduled.");
					timer.m_fInterval = fInterval;
					return;
				}
			}
		}
		CCTimer cCTimer = new CCTimer();
		cCTimer.initWithTarget(target, selector, fInterval);
		tHashSelectorEntry2.timers.Add(cCTimer);
	}

	public void scheduleUpdateForTarget(SelectorProtocol targt, int nPriority, bool bPaused)
	{
		tHashUpdateEntry tHashUpdateEntry2 = null;
		if (m_pHashForUpdates.ContainsKey(targt))
		{
			tHashUpdateEntry2 = m_pHashForUpdates[targt];
			tHashUpdateEntry2.entry.markedForDeletion = false;
		}
		if (nPriority == 0)
		{
			appendIn(m_pUpdates0List, targt, bPaused);
		}
		else if (nPriority < 0)
		{
			priorityIn(m_pUpdatesNegList, targt, nPriority, bPaused);
		}
		else
		{
			priorityIn(m_pUpdatesPosList, targt, nPriority, bPaused);
		}
	}

	public void unscheduleSelector(SEL_SCHEDULE selector, SelectorProtocol target)
	{
		if (selector == null || target == null || !m_pHashForSelectors.ContainsKey(target))
		{
			return;
		}
		tHashSelectorEntry tHashSelectorEntry2 = m_pHashForSelectors[target];
		for (int i = 0; i < tHashSelectorEntry2.timers.Count; i++)
		{
			CCTimer cCTimer = tHashSelectorEntry2.timers[i];
			if (selector != cCTimer.m_pfnSelector)
			{
				continue;
			}
			if (cCTimer == tHashSelectorEntry2.currentTimer && !tHashSelectorEntry2.currentTimerSalvaged)
			{
				tHashSelectorEntry2.currentTimerSalvaged = true;
			}
			tHashSelectorEntry2.timers.RemoveAt(i);
			if (tHashSelectorEntry2.timerIndex >= i)
			{
				tHashSelectorEntry2.timerIndex--;
			}
			if (tHashSelectorEntry2.timers.Count == 0)
			{
				if (m_pCurrentTarget == tHashSelectorEntry2)
				{
					m_bCurrentTargetSalvaged = true;
				}
				else
				{
					removeHashElement(tHashSelectorEntry2);
				}
			}
			break;
		}
	}

	public void unscheduleAllSelectorsForTarget(SelectorProtocol target)
	{
		if (target == null)
		{
			return;
		}
		if (m_pHashForSelectors.ContainsKey(target))
		{
			tHashSelectorEntry tHashSelectorEntry2 = m_pHashForSelectors[target];
			if (tHashSelectorEntry2.timers.Contains(tHashSelectorEntry2.currentTimer))
			{
				tHashSelectorEntry2.currentTimerSalvaged = true;
			}
			tHashSelectorEntry2.timers.Clear();
			if (m_pCurrentTarget == tHashSelectorEntry2)
			{
				m_bCurrentTargetSalvaged = true;
			}
			else
			{
				removeHashElement(tHashSelectorEntry2);
			}
		}
		unscheduleUpdateForTarget(target);
	}

	public void unscheduleUpdateForTarget(SelectorProtocol target)
	{
		if (target != null && m_pHashForUpdates.ContainsKey(target))
		{
			tHashUpdateEntry tHashUpdateEntry2 = m_pHashForUpdates[target];
			if (m_bUpdateHashLocked)
			{
				tHashUpdateEntry2.entry.markedForDeletion = true;
			}
			else
			{
				removeUpdateFromHash(tHashUpdateEntry2.entry);
			}
		}
	}

	public void unscheduleAllSelectors()
	{
		tHashSelectorEntry[] array = new tHashSelectorEntry[m_pHashForSelectors.Values.Count];
		m_pHashForSelectors.Values.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			unscheduleAllSelectorsForTarget(array[i].target);
		}
		tListEntry[] array2 = m_pUpdates0List.ToArray();
		for (int j = 0; j < array2.Length; j++)
		{
			unscheduleAllSelectorsForTarget(array2[j].target);
		}
		array2 = m_pUpdatesNegList.ToArray();
		for (int k = 0; k < array2.Length; k++)
		{
			unscheduleAllSelectorsForTarget(array2[k].target);
		}
		array2 = m_pUpdatesPosList.ToArray();
		for (int l = 0; l < array2.Length; l++)
		{
			unscheduleAllSelectorsForTarget(array2[l].target);
		}
	}

	public void pauseTarget(SelectorProtocol target)
	{
		if (target == null)
		{
			return;
		}
		if (m_pHashForSelectors.ContainsKey(target))
		{
			m_pHashForSelectors[target].paused = true;
		}
		if (m_pHashForUpdates.ContainsKey(target))
		{
			tHashUpdateEntry tHashUpdateEntry2 = m_pHashForUpdates[target];
			if (tHashUpdateEntry2 != null)
			{
				tHashUpdateEntry2.entry.paused = true;
			}
		}
	}

	public void resumeTarget(SelectorProtocol target)
	{
		if (target != null)
		{
			if (m_pHashForSelectors.ContainsKey(target))
			{
				m_pHashForSelectors[target].paused = false;
			}
			if (m_pHashForUpdates.ContainsKey(target))
			{
				tHashUpdateEntry tHashUpdateEntry2 = m_pHashForUpdates[target];
				tHashUpdateEntry2.entry.paused = false;
			}
		}
	}

	public bool isTargetPaused(SelectorProtocol target)
	{
		if (target == null)
		{
			return false;
		}
		if (m_pHashForSelectors.ContainsKey(target))
		{
			return m_pHashForSelectors[target].paused;
		}
		return false;
	}

	public static CCScheduler sharedScheduler()
	{
		if (g_sharedScheduler == null)
		{
			g_sharedScheduler = new CCScheduler();
			g_sharedScheduler.init();
		}
		return g_sharedScheduler;
	}

	public static void purgeSharedScheduler()
	{
		g_sharedScheduler = null;
	}

	private void removeHashElement(tHashSelectorEntry element)
	{
		element.timers.Clear();
		element.target = null;
		SelectorProtocol key = null;
		foreach (KeyValuePair<SelectorProtocol, tHashSelectorEntry> pHashForSelector in m_pHashForSelectors)
		{
			if (element == pHashForSelector.Value)
			{
				key = pHashForSelector.Key;
				break;
			}
		}
		m_pHashForSelectors.Remove(key);
	}

	private void removeUpdateFromHash(tListEntry entry)
	{
		if (!m_pHashForUpdates.ContainsKey(entry.target))
		{
			return;
		}
		tHashUpdateEntry tHashUpdateEntry2 = m_pHashForUpdates[entry.target];
		tHashUpdateEntry2.list.Remove(entry);
		tHashUpdateEntry2.entry = null;
		tHashUpdateEntry2.target = null;
		SelectorProtocol key = null;
		foreach (KeyValuePair<SelectorProtocol, tHashUpdateEntry> pHashForUpdate in m_pHashForUpdates)
		{
			if (tHashUpdateEntry2 == pHashForUpdate.Value)
			{
				key = pHashForUpdate.Key;
				break;
			}
		}
		m_pHashForUpdates.Remove(key);
	}

	private CCScheduler()
	{
	}

	private bool init()
	{
		m_fTimeScale = 1f;
		m_pUpdatesNegList = new List<tListEntry>();
		m_pUpdates0List = new List<tListEntry>();
		m_pUpdatesPosList = new List<tListEntry>();
		m_pHashForUpdates = new Dictionary<SelectorProtocol, tHashUpdateEntry>();
		m_pHashForSelectors = new Dictionary<SelectorProtocol, tHashSelectorEntry>();
		m_listToDelete = new List<tListEntry>();
		return true;
	}

	private void priorityIn(List<tListEntry> list, SelectorProtocol target, int nPriority, bool bPaused)
	{
		tListEntry tListEntry2 = new tListEntry();
		tListEntry2.target = target;
		tListEntry2.priority = nPriority;
		tListEntry2.paused = bPaused;
		tListEntry2.markedForDeletion = false;
		int num = 0;
		foreach (tListEntry item in list)
		{
			if (nPriority >= item.priority)
			{
				num++;
				continue;
			}
			break;
		}
		list.Insert(num, tListEntry2);
		tHashUpdateEntry tHashUpdateEntry2 = new tHashUpdateEntry();
		tHashUpdateEntry2.target = target;
		tHashUpdateEntry2.list = list;
		tHashUpdateEntry2.entry = tListEntry2;
		m_pHashForUpdates.Add(target, tHashUpdateEntry2);
	}

	private void appendIn(List<tListEntry> list, SelectorProtocol target, bool bPaused)
	{
		tListEntry tListEntry2 = new tListEntry();
		tListEntry2.target = target;
		tListEntry2.paused = bPaused;
		tListEntry2.markedForDeletion = false;
		list.Add(tListEntry2);
		tHashUpdateEntry tHashUpdateEntry2 = new tHashUpdateEntry();
		tHashUpdateEntry2.target = target;
		tHashUpdateEntry2.list = list;
		tHashUpdateEntry2.entry = tListEntry2;
		m_pHashForUpdates.Add(target, tHashUpdateEntry2);
	}
}
