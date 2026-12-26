using System;

namespace cocos2d;

public class CCLiquid : CCGrid3DAction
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
		CCLiquid cCLiquid = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCLiquid = (CCLiquid)pZone.m_pCopyObject;
		}
		else
		{
			cCLiquid = new CCLiquid();
			pZone = new CCZone(cCLiquid);
		}
		base.copyWithZone(pZone);
		cCLiquid.initWithWaves(m_nWaves, m_fAmplitude, m_sGridSize, m_fDuration);
		return cCLiquid;
	}

	public override void update(float time)
	{
		float num = time * (float)Math.PI * (float)m_nWaves * 2f;
		float num2 = m_fAmplitude * m_fAmplitudeRate;
		for (int i = 1; i < m_sGridSize.x; i++)
		{
			for (int j = 1; j < m_sGridSize.y; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(i, j);
				ccVertex3F2.x += (float)Math.Sin(num + ccVertex3F2.x * 0.01f) * num2;
				ccVertex3F2.y += (float)Math.Sin(num + ccVertex3F2.y * 0.01f) * num2;
				setVertex(i, j, ccVertex3F2);
			}
		}
	}

	public static CCLiquid actionWithWaves(int wav, float amp, ccGridSize gridSize, float duration)
	{
		CCLiquid cCLiquid = new CCLiquid();
		cCLiquid?.initWithWaves(wav, amp, gridSize, duration);
		return cCLiquid;
	}
}
