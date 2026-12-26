using System;

namespace cocos2d;

public class CCWaves : CCGrid3DAction
{
	protected int m_nWaves;

	protected float m_fAmplitude;

	protected float m_fAmplitudeRate;

	protected bool m_bVertical;

	protected bool m_bHorizontal;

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

	public bool initWithWaves(int wav, float amp, bool h, bool v, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_nWaves = wav;
			m_fAmplitude = amp;
			m_fAmplitudeRate = 1f;
			m_bHorizontal = h;
			m_bVertical = v;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCWaves cCWaves = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCWaves = (CCWaves)pZone.m_pCopyObject;
		}
		else
		{
			cCWaves = new CCWaves();
			pZone = new CCZone(cCWaves);
		}
		base.copyWithZone(pZone);
		cCWaves.initWithWaves(m_nWaves, m_fAmplitude, m_bHorizontal, m_bVertical, m_sGridSize, m_fDuration);
		return cCWaves;
	}

	public override void update(float time)
	{
		for (int i = 0; i < m_sGridSize.x + 1; i++)
		{
			for (int j = 0; j < m_sGridSize.y + 1; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(new ccGridSize(i, j));
				if (m_bVertical)
				{
					ccVertex3F2.x += (float)Math.Sin(time * (float)Math.PI * (float)m_nWaves * 2f + ccVertex3F2.y * 0.01f) * m_fAmplitude * m_fAmplitudeRate;
				}
				if (m_bHorizontal)
				{
					ccVertex3F2.y += (float)Math.Sin(time * (float)Math.PI * (float)m_nWaves * 2f + ccVertex3F2.x * 0.01f) * m_fAmplitude * m_fAmplitudeRate;
				}
				setVertex(new ccGridSize(i, j), ccVertex3F2);
			}
		}
	}

	public static CCWaves actionWithWaves(int wav, float amp, bool h, bool v, ccGridSize gridSize, float duration)
	{
		CCWaves cCWaves = new CCWaves();
		if (cCWaves.initWithWaves(wav, amp, h, v, gridSize, duration))
		{
			return cCWaves;
		}
		return null;
	}
}
