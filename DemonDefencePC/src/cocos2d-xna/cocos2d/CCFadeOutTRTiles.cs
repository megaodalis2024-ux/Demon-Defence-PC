using System;

namespace cocos2d;

public class CCFadeOutTRTiles : CCTiledGrid3DAction
{
	public virtual float testFunc(ccGridSize pos, float time)
	{
		CCPoint cCPoint = new CCPoint((float)m_sGridSize.x * time, (float)m_sGridSize.y * time);
		if (cCPoint.x + cCPoint.y == 0f)
		{
			return 1f;
		}
		return (float)Math.Pow((float)(pos.x + pos.y) / (cCPoint.x + cCPoint.y), 6.0);
	}

	public void turnOnTile(ccGridSize pos)
	{
		setTile(pos, originalTile(pos));
	}

	public void turnOffTile(ccGridSize pos)
	{
		ccQuad3 coords = new ccQuad3();
		setTile(pos, coords);
	}

	public virtual void transformTile(ccGridSize pos, float distance)
	{
		ccQuad3 ccQuad4 = originalTile(pos);
		if (ccQuad4 != null)
		{
			CCPoint cCPoint = m_pTarget.Grid.Step;
			ccQuad4.bl.x += cCPoint.x / 2f * (1f - distance);
			ccQuad4.bl.y += cCPoint.y / 2f * (1f - distance);
			ccQuad4.br.x -= cCPoint.x / 2f * (1f - distance);
			ccQuad4.br.y += cCPoint.y / 2f * (1f - distance);
			ccQuad4.tl.x += cCPoint.x / 2f * (1f - distance);
			ccQuad4.tl.y -= cCPoint.y / 2f * (1f - distance);
			ccQuad4.tr.x -= cCPoint.x / 2f * (1f - distance);
			ccQuad4.tr.y -= cCPoint.y / 2f * (1f - distance);
			setTile(pos, ccQuad4);
		}
	}

	public override void update(float time)
	{
		for (int i = 0; i < m_sGridSize.x; i++)
		{
			for (int j = 0; j < m_sGridSize.y; j++)
			{
				float num = testFunc(new ccGridSize(i, j), time);
				if (num == 0f)
				{
					turnOffTile(new ccGridSize(i, j));
				}
				else if (num < 1f)
				{
					transformTile(new ccGridSize(i, j), num);
				}
				else
				{
					turnOnTile(new ccGridSize(i, j));
				}
			}
		}
	}

	public new static CCFadeOutTRTiles actionWithSize(ccGridSize gridSize, float time)
	{
		CCFadeOutTRTiles cCFadeOutTRTiles = new CCFadeOutTRTiles();
		if (cCFadeOutTRTiles.initWithSize(gridSize, time))
		{
			return cCFadeOutTRTiles;
		}
		return null;
	}
}
