using System;

namespace cocos2d;

public class CCShaky3D : CCGrid3DAction
{
	private Random random = new Random();

	protected int m_nRandrange;

	protected bool m_bShakeZ;

	public bool initWithRange(int range, bool shakeZ, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_nRandrange = range;
			m_bShakeZ = shakeZ;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCShaky3D cCShaky3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCShaky3D = (CCShaky3D)pZone.m_pCopyObject;
		}
		else
		{
			cCShaky3D = new CCShaky3D();
			pZone = new CCZone(cCShaky3D);
		}
		base.copyWithZone(pZone);
		cCShaky3D.initWithRange(m_nRandrange, m_bShakeZ, m_sGridSize, m_fDuration);
		return cCShaky3D;
	}

	public override void update(float time)
	{
		for (int i = 0; i < m_sGridSize.x + 1; i++)
		{
			for (int j = 0; j < m_sGridSize.y + 1; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(new ccGridSize(i, j));
				ccVertex3F2.x += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				ccVertex3F2.y += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				if (m_bShakeZ)
				{
					ccVertex3F2.z += random.Next() % (m_nRandrange * 2) - m_nRandrange;
				}
				setVertex(new ccGridSize(i, j), ccVertex3F2);
			}
		}
	}

	public static CCShaky3D actionWithRange(int range, bool shakeZ, ccGridSize gridSize, float duration)
	{
		CCShaky3D cCShaky3D = new CCShaky3D();
		if (cCShaky3D.initWithRange(range, shakeZ, gridSize, duration))
		{
			return cCShaky3D;
		}
		return null;
	}
}
