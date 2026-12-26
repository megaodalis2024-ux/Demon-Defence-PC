namespace cocos2d;

public class CCReuseGrid : CCActionInstant
{
	protected int m_nTimes;

	public bool initWithTimes(int times)
	{
		m_nTimes = times;
		return true;
	}

	public new virtual void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		if (m_pTarget.Grid != null)
		{
			_ = m_pTarget.Grid.Active;
			m_pTarget.Grid.ReuseGrid = m_pTarget.Grid.ReuseGrid + m_nTimes;
		}
	}

	public static CCReuseGrid actionWithTimes(int times)
	{
		CCReuseGrid cCReuseGrid = new CCReuseGrid();
		cCReuseGrid?.initWithTimes(times);
		return cCReuseGrid;
	}
}
