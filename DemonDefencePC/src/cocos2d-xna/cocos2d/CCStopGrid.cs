namespace cocos2d;

public class CCStopGrid : CCActionInstant
{
	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		CCGridBase grid = m_pTarget.Grid;
		if (grid != null && grid.Active)
		{
			grid.Active = false;
		}
	}

	public new static CCStopGrid action()
	{
		return new CCStopGrid();
	}
}
