namespace cocos2d;

public class CCTiledGrid3DAction : CCGridAction
{
	public virtual ccQuad3 tile(ccGridSize pos)
	{
		return tile(pos.x, pos.y);
	}

	public virtual ccQuad3 tile(int x, int y)
	{
		return ((CCTiledGrid3D)m_pTarget.Grid)?.tile(x, y);
	}

	public virtual ccQuad3 originalTile(ccGridSize pos)
	{
		return originalTile(pos.x, pos.y);
	}

	public virtual ccQuad3 originalTile(int x, int y)
	{
		return ((CCTiledGrid3D)m_pTarget.Grid)?.originalTile(x, y);
	}

	public virtual void setTile(ccGridSize pos, ccQuad3 coords)
	{
		setTile(pos.x, pos.y, coords);
	}

	public virtual void setTile(int x, int y, ccQuad3 coords)
	{
		if (coords != null)
		{
			((CCTiledGrid3D)m_pTarget.Grid)?.setTile(x, y, coords);
		}
	}

	public override CCGridBase getGrid()
	{
		return CCTiledGrid3D.gridWithSize(m_sGridSize);
	}

	public new static CCTiledGrid3DAction actionWithSize(ccGridSize gridSize, float duration)
	{
		CCTiledGrid3DAction cCTiledGrid3DAction = new CCTiledGrid3DAction();
		cCTiledGrid3DAction.initWithSize(gridSize, duration);
		return cCTiledGrid3DAction;
	}
}
