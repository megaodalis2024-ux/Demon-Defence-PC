using System;

namespace cocos2d;

public class CCTurnOffTiles : CCTiledGrid3DAction
{
	private Random random = new Random();

	protected int m_nSeed;

	protected int m_nTilesCount;

	protected int[] m_pTilesOrder;

	public bool initWithSeed(int s, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_nSeed = s;
			m_pTilesOrder = null;
			return true;
		}
		return false;
	}

	public void shuffle(int[] pArray, int nLen)
	{
		for (int num = nLen - 1; num >= 0; num--)
		{
			int num2 = random.Next() % (num + 1);
			int num3 = pArray[num];
			pArray[num] = pArray[num2];
			pArray[num2] = num3;
		}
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

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCTurnOffTiles cCTurnOffTiles = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCTurnOffTiles = (CCTurnOffTiles)pZone.m_pCopyObject;
		}
		else
		{
			cCTurnOffTiles = new CCTurnOffTiles();
			pZone = new CCZone(cCTurnOffTiles);
		}
		base.copyWithZone(pZone);
		cCTurnOffTiles.initWithSeed(m_nSeed, m_sGridSize, m_fDuration);
		return cCTurnOffTiles;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		if (m_nSeed != -1)
		{
			random.Next(m_nSeed);
		}
		m_nTilesCount = m_sGridSize.x * m_sGridSize.y;
		m_pTilesOrder = new int[m_nTilesCount];
		for (int i = 0; i < m_nTilesCount; i++)
		{
			m_pTilesOrder[i] = i;
		}
		shuffle(m_pTilesOrder, m_nTilesCount);
	}

	public override void update(float time)
	{
		int num = (int)(time * (float)m_nTilesCount);
		for (int i = 0; i < m_nTilesCount; i++)
		{
			int num2 = m_pTilesOrder[i];
			ccGridSize pos = new ccGridSize(num2 / m_sGridSize.y, num2 % m_sGridSize.y);
			if (i < num)
			{
				turnOffTile(pos);
			}
			else
			{
				turnOnTile(pos);
			}
		}
	}

	public new static CCTurnOffTiles actionWithSize(ccGridSize size, float d)
	{
		CCTurnOffTiles cCTurnOffTiles = new CCTurnOffTiles();
		if (cCTurnOffTiles.initWithSize(size, d))
		{
			return cCTurnOffTiles;
		}
		return null;
	}

	public static CCTurnOffTiles actionWithSeed(int s, ccGridSize gridSize, float duration)
	{
		CCTurnOffTiles cCTurnOffTiles = new CCTurnOffTiles();
		if (cCTurnOffTiles.initWithSeed(s, gridSize, duration))
		{
			return cCTurnOffTiles;
		}
		return null;
	}
}
