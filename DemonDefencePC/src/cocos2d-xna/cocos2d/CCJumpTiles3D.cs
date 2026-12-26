using System;

namespace cocos2d;

public class CCJumpTiles3D : CCTiledGrid3DAction
{
	protected int m_nJumps;

	protected float m_fAmplitude;

	protected float m_fAmplitudeRate;

	public float Amplitude
	{
		get
		{
			return m_fAmplitude;
		}
		set
		{
			m_fAmplitude = value;
		}
	}

	public float AmplitudeRate
	{
		get
		{
			return m_fAmplitudeRate;
		}
		set
		{
			m_fAmplitudeRate = value;
		}
	}

	public bool initWithJumps(int j, float amp, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_nJumps = j;
			m_fAmplitude = amp;
			m_fAmplitudeRate = 1f;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCJumpTiles3D cCJumpTiles3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCJumpTiles3D = (CCJumpTiles3D)pZone.m_pCopyObject;
		}
		else
		{
			cCJumpTiles3D = new CCJumpTiles3D();
			pZone = new CCZone(cCJumpTiles3D);
		}
		base.copyWithZone(pZone);
		cCJumpTiles3D.initWithJumps(m_nJumps, m_fAmplitude, m_sGridSize, m_fDuration);
		return cCJumpTiles3D;
	}

	public override void update(float time)
	{
		float num = (float)Math.Sin((float)Math.PI * time * (float)m_nJumps * 2f) * m_fAmplitude * m_fAmplitudeRate;
		float num2 = (float)(Math.Sin((float)Math.PI * (time * (float)m_nJumps * 2f + 1f)) * (double)m_fAmplitude * (double)m_fAmplitudeRate);
		ccGridSize ccGridSize2 = new ccGridSize();
		for (int i = 0; i < m_sGridSize.x; i++)
		{
			for (int j = 0; j < m_sGridSize.y; j++)
			{
				ccGridSize2.set(i, j);
				ccQuad3 ccQuad4 = originalTile(i, j);
				if (ccQuad4 == null)
				{
					return;
				}
				if ((i + j) % 2 == 0)
				{
					ccQuad4.bl.z += num;
					ccQuad4.br.z += num;
					ccQuad4.tl.z += num;
					ccQuad4.tr.z += num;
				}
				else
				{
					ccQuad4.bl.z += num2;
					ccQuad4.br.z += num2;
					ccQuad4.tl.z += num2;
					ccQuad4.tr.z += num2;
				}
				setTile(i, j, ccQuad4);
			}
		}
	}

	public static CCJumpTiles3D actionWithJumps(int j, float amp, ccGridSize gridSize, float duration)
	{
		CCJumpTiles3D cCJumpTiles3D = new CCJumpTiles3D();
		if (cCJumpTiles3D.initWithJumps(j, amp, gridSize, duration))
		{
			return cCJumpTiles3D;
		}
		return null;
	}
}
