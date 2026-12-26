using System;

namespace cocos2d;

public class CCTwirl : CCGrid3DAction
{
	protected CCPoint m_position;

	protected int m_nTwirls;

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

	public bool initWithPosition(CCPoint pos, int t, float amp, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_positionInPixels = new CCPoint();
			setPosition(pos);
			m_nTwirls = t;
			m_fAmplitude = amp;
			m_fAmplitudeRate = 1f;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCTwirl cCTwirl = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCTwirl = (CCTwirl)pZone.m_pCopyObject;
		}
		else
		{
			cCTwirl = new CCTwirl();
			pZone = new CCZone(cCTwirl);
		}
		base.copyWithZone(pZone);
		cCTwirl.initWithPosition(m_position, m_nTwirls, m_fAmplitude, m_sGridSize, m_fDuration);
		return cCTwirl;
	}

	public override void update(float time)
	{
		CCPoint positionInPixels = m_positionInPixels;
		for (int i = 0; i < m_sGridSize.x + 1; i++)
		{
			for (int j = 0; j < m_sGridSize.y + 1; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(new ccGridSize(i, j));
				CCPoint cCPoint = new CCPoint((float)i - (float)m_sGridSize.x / 2f, (float)j - (float)m_sGridSize.y / 2f);
				float num = (float)Math.Sqrt(cCPoint.x * cCPoint.x + cCPoint.y * cCPoint.y);
				float num2 = 0.1f * m_fAmplitude * m_fAmplitudeRate;
				float num3 = num * (float)Math.Cos((float)Math.PI / 2f + time * (float)Math.PI * (float)m_nTwirls * 2f) * num2;
				CCPoint cCPoint2 = new CCPoint();
				cCPoint2.x = (float)Math.Sin(num3) * (ccVertex3F2.y - positionInPixels.y) + (float)Math.Cos(num3) * (ccVertex3F2.x - positionInPixels.x);
				cCPoint2.y = (float)Math.Cos(num3) * (ccVertex3F2.y - positionInPixels.y) - (float)Math.Sin(num3) * (ccVertex3F2.x - positionInPixels.x);
				ccVertex3F2.x = positionInPixels.x + cCPoint2.x;
				ccVertex3F2.y = positionInPixels.y + cCPoint2.y;
				setVertex(new ccGridSize(i, j), ccVertex3F2);
			}
		}
	}

	public static CCTwirl actionWithPosition(CCPoint pos, int t, float amp, ccGridSize gridSize, float duration)
	{
		CCTwirl cCTwirl = new CCTwirl();
		if (cCTwirl.initWithPosition(pos, t, amp, gridSize, duration))
		{
			return cCTwirl;
		}
		return null;
	}
}
