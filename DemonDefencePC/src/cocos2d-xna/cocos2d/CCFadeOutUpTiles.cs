using System;

namespace cocos2d;

public class CCFadeOutUpTiles : CCFadeOutTRTiles
{
	public override float testFunc(ccGridSize pos, float time)
	{
		CCPoint cCPoint = new CCPoint((float)m_sGridSize.x * time, (float)m_sGridSize.y * time);
		if (cCPoint.y == 0f)
		{
			return 1f;
		}
		return (float)Math.Pow((float)pos.y / cCPoint.y, 6.0);
	}

	public override void transformTile(ccGridSize pos, float distance)
	{
		ccQuad3 ccQuad4 = originalTile(pos);
		if (ccQuad4 != null)
		{
			CCPoint cCPoint = m_pTarget.Grid.Step;
			ccQuad4.bl.y += cCPoint.y / 2f * (1f - distance);
			ccQuad4.br.y += cCPoint.y / 2f * (1f - distance);
			ccQuad4.tl.y -= cCPoint.y / 2f * (1f - distance);
			ccQuad4.tr.y -= cCPoint.y / 2f * (1f - distance);
			setTile(pos, ccQuad4);
		}
	}

	public new static CCFadeOutUpTiles actionWithSize(ccGridSize gridSize, float time)
	{
		CCFadeOutUpTiles cCFadeOutUpTiles = new CCFadeOutUpTiles();
		if (cCFadeOutUpTiles.initWithSize(gridSize, time))
		{
			return cCFadeOutUpTiles;
		}
		return null;
	}
}
