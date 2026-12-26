namespace cocos2d;

public class CCGridAction : CCActionInterval
{
	protected ccGridSize m_sGridSize;

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCZone cCZone = null;
		CCGridAction cCGridAction = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCGridAction = (CCGridAction)pZone.m_pCopyObject;
		}
		else
		{
			cCGridAction = new CCGridAction();
			pZone = (cCZone = new CCZone(cCGridAction));
		}
		base.copyWithZone(pZone);
		cCGridAction.initWithSize(m_sGridSize, m_fDuration);
		if (cCZone != null)
		{
			cCZone = null;
		}
		return cCGridAction;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		CCGridBase grid = getGrid();
		CCNode pTarget2 = m_pTarget;
		CCGridBase grid2 = pTarget2.Grid;
		if (grid2 != null && grid2.ReuseGrid > 0)
		{
			if (grid2.Active && grid2.GridSize.x == m_sGridSize.x && grid2.GridSize.y == m_sGridSize.y)
			{
				grid2.reuse();
			}
			return;
		}
		if (grid2 != null && grid2.Active)
		{
			grid2.Active = false;
		}
		pTarget2.Grid = grid;
		pTarget2.Grid.Active = true;
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCReverseTime.actionWithAction(this);
	}

	public virtual CCGridBase getGrid()
	{
		return null;
	}

	public static CCGridAction actionWithSize(ccGridSize gridSize, float duration)
	{
		CCGridAction cCGridAction = new CCGridAction();
		if (cCGridAction.initWithSize(gridSize, duration))
		{
			return cCGridAction;
		}
		return null;
	}

	public virtual bool initWithSize(ccGridSize gridSize, float duration)
	{
		if (initWithDuration(duration))
		{
			m_sGridSize = gridSize;
			return true;
		}
		return false;
	}
}
