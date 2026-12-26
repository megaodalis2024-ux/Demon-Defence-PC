using System;

namespace cocos2d;

public class CCFadeOutBLTiles : CCFadeOutTRTiles
{
	public override float testFunc(ccGridSize pos, float time)
	{
		CCPoint cCPoint = new CCPoint((float)m_sGridSize.x * (1f - time), (float)m_sGridSize.y * (1f - time));
		if (pos.x + pos.y == 0)
		{
			return 1f;
		}
		return (float)Math.Pow((cCPoint.x + cCPoint.y) / (float)(pos.x + pos.y), 6.0);
	}

	public new static CCFadeOutBLTiles actionWithSize(ccGridSize gridSize, float time)
	{
		CCFadeOutBLTiles cCFadeOutBLTiles = new CCFadeOutBLTiles();
		if (cCFadeOutBLTiles.initWithSize(gridSize, time))
		{
			return cCFadeOutBLTiles;
		}
		return null;
	}
}
