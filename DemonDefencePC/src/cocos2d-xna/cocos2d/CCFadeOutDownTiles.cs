using System;

namespace cocos2d;

public class CCFadeOutDownTiles : CCFadeOutUpTiles
{
	public override float testFunc(ccGridSize pos, float time)
	{
		CCPoint cCPoint = new CCPoint((float)m_sGridSize.x * (1f - time), (float)m_sGridSize.y * (1f - time));
		if (pos.y == 0)
		{
			return 1f;
		}
		return (float)Math.Pow(cCPoint.y / (float)pos.y, 6.0);
	}

	public new static CCFadeOutDownTiles actionWithSize(ccGridSize gridSize, float time)
	{
		CCFadeOutDownTiles cCFadeOutDownTiles = new CCFadeOutDownTiles();
		if (cCFadeOutDownTiles.initWithSize(gridSize, time))
		{
			return cCFadeOutDownTiles;
		}
		return null;
	}
}
