using System;

namespace cocos2d;

public class CCRipple3D : CCGrid3DAction
{
	protected CCPoint m_position;

	protected float m_fRadius;

	protected int m_nWaves;

	protected float m_fAmplitude;

	protected float m_fAmplitudeRate;

	protected CCPoint m_positionInPixels;

	public CCPoint getPosition()
	{
		return m_position;
	}

	public void setPosition(CCPoint position)
	{
		m_position = position;
		m_positionInPixels.x = position.x * CCDirector.sharedDirector().ContentScaleFactor;
		m_positionInPixels.y = position.y * CCDirector.sharedDirector().ContentScaleFactor;
	}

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

	public bool initWithPosition(CCPoint pos, float r, int wav, float amp, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_positionInPixels = new CCPoint();
			setPosition(pos);
			m_fRadius = r;
			m_nWaves = wav;
			m_fAmplitude = amp;
			m_fAmplitudeRate = 1f;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCRipple3D cCRipple3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCRipple3D = (CCRipple3D)pZone.m_pCopyObject;
		}
		else
		{
			cCRipple3D = new CCRipple3D();
			pZone = new CCZone(cCRipple3D);
		}
		base.copyWithZone(pZone);
		cCRipple3D.initWithPosition(m_position, m_fRadius, m_nWaves, m_fAmplitude, m_sGridSize, m_fDuration);
		return cCRipple3D;
	}

	public override void update(float time)
	{
		for (int i = 0; i < m_sGridSize.x + 1; i++)
		{
			for (int j = 0; j < m_sGridSize.y + 1; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(new ccGridSize(i, j));
				CCPoint cCPoint = CCPointExtension.ccpSub(m_positionInPixels, new CCPoint(ccVertex3F2.x, ccVertex3F2.y));
				float num = (float)Math.Sqrt(cCPoint.x * cCPoint.x + cCPoint.y * cCPoint.y);
				if (num < m_fRadius)
				{
					num = m_fRadius - num;
					float num2 = (float)Math.Pow(num / m_fRadius, 2.0);
					ccVertex3F2.z += (float)Math.Sin(time * (float)Math.PI * (float)m_nWaves * 2f + num * 0.1f) * m_fAmplitude * m_fAmplitudeRate * num2;
				}
				setVertex(new ccGridSize(i, j), ccVertex3F2);
			}
		}
	}

	public static CCRipple3D actionWithPosition(CCPoint pos, float r, int wav, float amp, ccGridSize gridSize, float duration)
	{
		CCRipple3D cCRipple3D = new CCRipple3D();
		if (cCRipple3D.initWithPosition(pos, r, wav, amp, gridSize, duration))
		{
			return cCRipple3D;
		}
		return null;
	}
}
