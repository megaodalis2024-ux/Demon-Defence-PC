using System;

namespace cocos2d;

public class CCLens3D : CCGrid3DAction
{
	protected CCPoint m_position;

	protected float m_fRadius;

	protected float m_fLensEffect;

	protected CCPoint m_positionInPixels;

	protected bool m_bDirty;

	public float getLensEffect()
	{
		return m_fLensEffect;
	}

	public void setLensEffect(float fLensEffect)
	{
		m_fLensEffect = fLensEffect;
	}

	public CCPoint getPosition()
	{
		return m_position;
	}

	public void setPosition(CCPoint pos)
	{
		if (!CCPoint.CCPointEqualToPoint(pos, m_position))
		{
			m_position = pos;
			m_positionInPixels.x = pos.x * CCDirector.sharedDirector().ContentScaleFactor;
			m_positionInPixels.y = pos.y * CCDirector.sharedDirector().ContentScaleFactor;
			m_bDirty = true;
		}
	}

	public bool initWithPosition(CCPoint pos, float r, ccGridSize gridSize, float duration)
	{
		if (base.initWithSize(gridSize, duration))
		{
			m_position = new CCPoint(-1f, -1f);
			m_positionInPixels = new CCPoint();
			setPosition(pos);
			m_fRadius = r;
			m_fLensEffect = 0.7f;
			m_bDirty = true;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCLens3D cCLens3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCLens3D = (CCLens3D)pZone.m_pCopyObject;
		}
		else
		{
			cCLens3D = new CCLens3D();
			pZone = new CCZone(cCLens3D);
		}
		base.copyWithZone(pZone);
		cCLens3D.initWithPosition(m_position, m_fRadius, m_sGridSize, m_fDuration);
		return cCLens3D;
	}

	public override void update(float time)
	{
		if (!m_bDirty)
		{
			return;
		}
		for (int i = 0; i < m_sGridSize.x + 1; i++)
		{
			for (int j = 0; j < m_sGridSize.y + 1; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(new ccGridSize(i, j));
				CCPoint cCPoint = new CCPoint(m_positionInPixels.x - new CCPoint(ccVertex3F2.x, ccVertex3F2.y).x, m_positionInPixels.y - new CCPoint(ccVertex3F2.x, ccVertex3F2.y).y);
				float num = CCPointExtension.ccpLength(cCPoint);
				if (num < m_fRadius)
				{
					num = m_fRadius - num;
					float num2 = num / m_fRadius;
					if (num2 == 0f)
					{
						num2 = 0.001f;
					}
					float num3 = (float)Math.Log(num2) * m_fLensEffect;
					float s = (float)Math.Exp(num3) * m_fRadius;
					if (Math.Sqrt(cCPoint.x * cCPoint.x + cCPoint.y * cCPoint.y) > 0.0)
					{
						cCPoint = CCPointExtension.ccpNormalize(cCPoint);
						CCPoint v = CCPointExtension.ccpMult(cCPoint, s);
						ccVertex3F2.z += CCPointExtension.ccpLength(v) * m_fLensEffect;
					}
				}
				setVertex(new ccGridSize(i, j), ccVertex3F2);
			}
		}
		m_bDirty = false;
	}

	public static CCLens3D actionWithPosition(CCPoint pos, float r, ccGridSize gridSize, float duration)
	{
		CCLens3D cCLens3D = new CCLens3D();
		if (cCLens3D.initWithPosition(pos, r, gridSize, duration))
		{
			return cCLens3D;
		}
		return null;
	}
}
