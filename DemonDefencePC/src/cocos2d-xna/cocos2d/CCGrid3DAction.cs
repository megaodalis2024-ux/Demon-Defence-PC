using System;

namespace cocos2d;

public class CCGrid3DAction : CCGridAction
{
	public override CCGridBase getGrid()
	{
		return CCGrid3D.gridWithSize(m_sGridSize);
	}

	public ccVertex3F vertex(ccGridSize pos)
	{
		CCGrid3D cCGrid3D = (CCGrid3D)m_pTarget.Grid;
		return cCGrid3D.vertex(pos);
	}

	public ccVertex3F originalVertex(ccGridSize pos)
	{
		CCGrid3D cCGrid3D = (CCGrid3D)m_pTarget.Grid;
		return cCGrid3D.originalVertex(pos);
	}

	public ccVertex3F originalVertex(int i, int j)
	{
		CCGrid3D cCGrid3D = (CCGrid3D)m_pTarget.Grid;
		return cCGrid3D.originalVertex(i, j);
	}

	public void setVertex(ccGridSize pos, ccVertex3F vertex)
	{
		CCGrid3D cCGrid3D = (CCGrid3D)m_pTarget.Grid;
		cCGrid3D.setVertex(pos, vertex);
	}

	public void setVertex(int i, int j, ccVertex3F vertex)
	{
		CCGrid3D cCGrid3D = (CCGrid3D)m_pTarget.Grid;
		cCGrid3D.setVertex(i, j, vertex);
	}

	public new static CCGrid3DAction actionWithSize(ccGridSize gridSize, float duration)
	{
		throw new NotImplementedException("win32 is not implemented");
	}
}
