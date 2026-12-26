using System;

namespace cocos2d;

public class CCShakyTiles3D : CCTiledGrid3DAction
{
	protected int m_nRandrange;

	protected bool m_bShakeZ;

	public bool initWithRange(int nRange, bool bShakeZ, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_nRandrange = nRange;
			m_bShakeZ = bShakeZ;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCShakyTiles3D cCShakyTiles3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCShakyTiles3D = (CCShakyTiles3D)pZone.m_pCopyObject;
		}
		else
		{
			cCShakyTiles3D = new CCShakyTiles3D();
			pZone = new CCZone(cCShakyTiles3D);
		}
		base.copyWithZone(pZone);
		cCShakyTiles3D.initWithRange(m_nRandrange, m_bShakeZ, m_sGridSize, m_fDuration);
		return cCShakyTiles3D;
	}

	public override void update(float time)
	{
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
				if (m_bShakeZ)
				{
					ccQuad4.bl.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
					ccQuad4.br.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
					ccQuad4.tl.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
					ccQuad4.tr.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				}
				setTile(i, j, ccQuad4);
			}
		}
	}

	public static CCShakyTiles3D actionWithRange(int nRange, bool bShakeZ, ccGridSize gridSize, float duration)
	{
		CCShakyTiles3D cCShakyTiles3D = new CCShakyTiles3D();
		if (cCShakyTiles3D.initWithRange(nRange, bShakeZ, gridSize, duration))
		{
			return cCShakyTiles3D;
		}
		return null;
	}
}
