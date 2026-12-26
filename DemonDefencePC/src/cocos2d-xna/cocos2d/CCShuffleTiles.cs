using System;

namespace cocos2d;

public class CCShuffleTiles : CCTiledGrid3DAction
{
	protected int m_nSeed;

	protected int m_nTilesCount;

	protected int[] m_pTilesOrder;

	protected Tile[] m_pTiles;

	public bool initWithSeed(int s, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_nSeed = s;
			m_pTilesOrder = null;
			m_pTiles = null;
			return true;
		}
		return false;
	}

	public void shuffle(ref int[] pArray, int nLen)
	{
		Random random = new Random();
		for (int num = nLen - 1; num >= 0; num--)
		{
			int num2 = random.Next() % (num + 1);
			int num3 = pArray[num];
			pArray[num] = pArray[num2];
			pArray[num2] = num3;
		}
	}

	public ccGridSize getDelta(int x, int y)
	{
		int num = x * m_sGridSize.y + y;
		float num2 = m_pTilesOrder[num] / m_sGridSize.y;
		float num3 = m_pTilesOrder[num] % m_sGridSize.y;
		return new ccGridSize((int)(num2 - (float)x), (int)(num3 - (float)y));
	}

	public ccGridSize getDelta(ccGridSize pos)
	{
		return getDelta(pos.x, pos.y);
	}

	public void placeTile(int x, int y, Tile t)
	{
		ccQuad3 ccQuad4 = originalTile(x, y);
		if (ccQuad4 != null)
		{
			CCPoint cCPoint = m_pTarget.Grid.Step;
			ccQuad4.bl.x += (int)(t.position.x * cCPoint.x);
			ccQuad4.bl.y += (int)(t.position.y * cCPoint.y);
			ccQuad4.br.x += (int)(t.position.x * cCPoint.x);
			ccQuad4.br.y += (int)(t.position.y * cCPoint.y);
			ccQuad4.tl.x += (int)(t.position.x * cCPoint.x);
			ccQuad4.tl.y += (int)(t.position.y * cCPoint.y);
			ccQuad4.tr.x += (int)(t.position.x * cCPoint.x);
			ccQuad4.tr.y += (int)(t.position.y * cCPoint.y);
			setTile(x, y, ccQuad4);
		}
	}

	public void placeTile(ccGridSize pos, Tile t)
	{
		placeTile(pos.x, pos.y, t);
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		if (m_nSeed != -1)
		{
			m_nSeed = new Random().Next();
		}
		m_nTilesCount = m_sGridSize.x * m_sGridSize.y;
		m_pTilesOrder = new int[m_nTilesCount];
		for (int i = 0; i < m_nTilesCount; i++)
		{
			m_pTilesOrder[i] = i;
		}
		shuffle(ref m_pTilesOrder, m_nTilesCount);
		m_pTiles = new Tile[m_nTilesCount];
		int num = 0;
		for (int j = 0; j < m_sGridSize.x; j++)
		{
			for (int k = 0; k < m_sGridSize.y; k++)
			{
				Tile tile = new Tile();
				tile.position = new CCPoint(j, k);
				tile.startPosition = new CCPoint(j, k);
				tile.delta = getDelta(j, k);
				m_pTiles[num] = tile;
				num++;
			}
		}
	}

	public override void update(float time)
	{
		int num = 0;
		for (int i = 0; i < m_sGridSize.x; i++)
		{
			for (int j = 0; j < m_sGridSize.y; j++)
			{
				Tile tile = m_pTiles[num];
				if (tile != null)
				{
					tile.position = new CCPoint((float)tile.delta.x * time, (float)tile.delta.y * time);
					placeTile(i, j, tile);
					num++;
				}
			}
		}
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCShuffleTiles cCShuffleTiles = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCShuffleTiles = (CCShuffleTiles)pZone.m_pCopyObject;
		}
		else
		{
			cCShuffleTiles = new CCShuffleTiles();
			pZone = new CCZone(cCShuffleTiles);
		}
		base.copyWithZone(pZone);
		cCShuffleTiles.initWithSeed(m_nSeed, m_sGridSize, m_fDuration);
		return cCShuffleTiles;
	}

	public static CCShuffleTiles actionWithSeed(int s, ccGridSize gridSize, float duration)
	{
		CCShuffleTiles cCShuffleTiles = new CCShuffleTiles();
		if (cCShuffleTiles.initWithSeed(s, gridSize, duration))
		{
			return cCShuffleTiles;
		}
		return null;
	}
}
