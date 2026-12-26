using System;

namespace cocos2d;

public class CCShatteredTiles3D : CCTiledGrid3DAction
{
	protected int m_nRandrange;

	protected bool m_bOnce;

	protected bool m_bShatterZ;

	public bool initWithRange(int nRange, bool bShatterZ, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_bOnce = false;
			m_nRandrange = nRange;
			m_bShatterZ = bShatterZ;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCShatteredTiles3D cCShatteredTiles3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCShatteredTiles3D = (CCShatteredTiles3D)pZone.m_pCopyObject;
		}
		else
		{
			cCShatteredTiles3D = new CCShatteredTiles3D();
			pZone = new CCZone(cCShatteredTiles3D);
		}
		base.copyWithZone(pZone);
		cCShatteredTiles3D.initWithRange(m_nRandrange, m_bShatterZ, m_sGridSize, m_fDuration);
		return cCShatteredTiles3D;
	}

	public override void update(float time)
	{
		if (m_bOnce)
		{
			return;
		}
		for (int i = 0; i < m_sGridSize.x; i++)
		{
			for (int j = 0; j < m_sGridSize.y; j++)
			{
				ccQuad3 ccQuad4 = originalTile(i, j);
				if (ccQuad4 == null)
				{
					return;
				}
				Random random = new Random();
				ccQuad4.bl.x += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccQuad4.br.x += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccQuad4.tl.x += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccQuad4.tr.x += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccQuad4.bl.y += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccQuad4.br.y += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccQuad4.tl.y += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccQuad4.tr.y += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				if (m_bShatterZ)
				{
					ccQuad4.bl.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
					ccQuad4.br.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
					ccQuad4.tl.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
					ccQuad4.tr.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				}
				setTile(i, j, ccQuad4);
			}
		}
		m_bOnce = true;
	}

	public static CCShatteredTiles3D actionWithRange(int nRange, bool bShatterZ, ccGridSize gridSize, float duration)
	{
		CCShatteredTiles3D cCShatteredTiles3D = new CCShatteredTiles3D();
		if (cCShatteredTiles3D.initWithRange(nRange, bShatterZ, gridSize, duration))
		{
			return cCShatteredTiles3D;
		}
		return null;
	}
}
