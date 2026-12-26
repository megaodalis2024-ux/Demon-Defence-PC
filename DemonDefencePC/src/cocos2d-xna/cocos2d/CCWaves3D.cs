using System;

namespace cocos2d;

public class CCWaves3D : CCGrid3DAction
{
	protected int m_nWaves;

	protected float m_fAmplitude;

	protected float m_fAmplitudeRate;

	public float getAmplitude()
	{
		return m_fAmplitude;
	}

	public void setAmplitude(float fAmplitude)
	{
		m_fAmplitude = fAmplitude;
	}

	public new float getAmplitudeRate()
	{
		return m_fAmplitudeRate;
	}

	public new void setAmplitudeRate(float fAmplitudeRate)
	{
		m_fAmplitudeRate = fAmplitudeRate;
	}

	public bool initWithWaves(int wav, float amp, ccGridSize gridSize, float duration)
	{
		if (initWithSize(gridSize, duration))
		{
			m_nWaves = wav;
			m_fAmplitude = amp;
			m_fAmplitudeRate = 1f;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCWaves3D cCWaves3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCWaves3D = (CCWaves3D)pZone.m_pCopyObject;
		}
		else
		{
			cCWaves3D = new CCWaves3D();
			pZone = new CCZone(cCWaves3D);
		}
		copyWithZone(pZone);
		cCWaves3D.initWithWaves(m_nWaves, m_fAmplitude, m_sGridSize, m_fDuration);
		return cCWaves3D;
	}

	public override void update(float time)
	{
		for (int i = 0; i < m_sGridSize.x + 1; i++)
		{
			for (int j = 0; j < m_sGridSize.y + 1; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(new ccGridSize(i, j));
				ccVertex3F2.z += (float)Math.Sin((float)Math.PI * time * (float)m_nWaves * 2f + (ccVertex3F2.y + ccVertex3F2.x) * 0.01f) * m_fAmplitude * m_fAmplitudeRate;
				setVertex(new ccGridSize(i, j), ccVertex3F2);
			}
		}
	}

	public static CCWaves3D actionWithWaves(int wav, float amp, ccGridSize gridSize, float duration)
	{
		CCWaves3D cCWaves3D = new CCWaves3D();
		if (cCWaves3D.initWithWaves(wav, amp, gridSize, duration))
		{
			return cCWaves3D;
		}
		return null;
	}
}
