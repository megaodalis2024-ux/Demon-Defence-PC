using System;

namespace cocos2d;

public class CCWavesTiles3D : CCTiledGrid3DAction
{
	protected int m_nWaves;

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

	public bool initWithWaves(int wav, float amp, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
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
		CCWavesTiles3D cCWavesTiles3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCWavesTiles3D = (CCWavesTiles3D)pZone.m_pCopyObject;
		}
		else
		{
			cCWavesTiles3D = new CCWavesTiles3D();
			pZone = new CCZone(cCWavesTiles3D);
		}
		base.copyWithZone(pZone);
		cCWavesTiles3D.initWithWaves(m_nWaves, m_fAmplitude, m_sGridSize, m_fDuration);
		return cCWavesTiles3D;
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
				ccQuad4.bl.z = (float)Math.Sin(time * (float)Math.PI * (float)m_nWaves * 2f + (ccQuad4.bl.y + ccQuad4.bl.x) * 0.01f) * m_fAmplitude * m_fAmplitudeRate;
				ccQuad4.br.z = ccQuad4.bl.z;
				ccQuad4.tl.z = ccQuad4.bl.z;
				ccQuad4.tr.z = ccQuad4.bl.z;
				setTile(i, j, ccQuad4);
			}
		}
	}

	public static CCWavesTiles3D actionWithWaves(int wav, float amp, ccGridSize gridSize, float duration)
	{
		CCWavesTiles3D cCWavesTiles3D = new CCWavesTiles3D();
		if (cCWavesTiles3D.initWithWaves(wav, amp, gridSize, duration))
		{
			return cCWavesTiles3D;
		}
		return null;
	}
}
