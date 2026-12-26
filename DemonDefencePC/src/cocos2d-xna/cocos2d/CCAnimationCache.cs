using System.Collections.Generic;

namespace cocos2d;

public class CCAnimationCache : CCObject
{
	private Dictionary<string, CCAnimation> m_pAnimations;

	private static CCAnimationCache s_pSharedAnimationCache;

	~CCAnimationCache()
	{
	}

	public static CCAnimationCache sharedAnimationCache()
	{
		if (s_pSharedAnimationCache == null)
		{
			s_pSharedAnimationCache = new CCAnimationCache();
			s_pSharedAnimationCache.init();
		}
		return s_pSharedAnimationCache;
	}

	public static void purgeSharedAnimationCache()
	{
		s_pSharedAnimationCache = null;
	}

	public void addAnimation(CCAnimation animation, string name)
	{
		m_pAnimations.Add(name, animation);
	}

	public void removeAnimationByName(string name)
	{
		if (name != null)
		{
			m_pAnimations.Remove(name);
		}
	}

	public CCAnimation animationByName(string name)
	{
		CCAnimation value = new CCAnimation();
		if (m_pAnimations.TryGetValue(name, out value))
		{
			return value;
		}
		return null;
	}

	public bool init()
	{
		m_pAnimations = new Dictionary<string, CCAnimation>();
		return true;
	}
}
