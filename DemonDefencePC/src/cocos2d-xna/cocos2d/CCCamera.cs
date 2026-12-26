using System;
using Microsoft.Xna.Framework;

namespace cocos2d;

public class CCCamera : CCObject
{
	protected float m_fEyeX;

	protected float m_fEyeY;

	protected float m_fEyeZ;

	protected float m_fCenterX;

	protected float m_fCenterY;

	protected float m_fCenterZ;

	protected float m_fUpX;

	protected float m_fUpY;

	protected float m_fUpZ;

	protected bool m_bDirty;

	public bool Dirty
	{
		get
		{
			return m_bDirty;
		}
		set
		{
			m_bDirty = value;
		}
	}

	public CCCamera()
	{
		init();
	}

	public void init()
	{
		restore();
	}

	public string description()
	{
		return $"<CCCamera | center = ({m_fCenterX},{m_fCenterY},{m_fCenterZ})>";
	}

	public void restore()
	{
		m_fEyeX = (m_fEyeY = 0f);
		m_fEyeZ = getZEye();
		m_fCenterX = (m_fCenterY = (m_fCenterZ = 0f));
		m_fUpX = 0f;
		m_fUpY = 1f;
		m_fUpZ = 0f;
		m_bDirty = false;
	}

	public Matrix? locate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (m_bDirty)
		{
			return Matrix.CreateLookAt(new Vector3(m_fEyeX, m_fEyeY, m_fEyeZ), new Vector3(m_fCenterX, m_fCenterY, m_fCenterZ), new Vector3(m_fUpX, m_fUpY, m_fUpZ));
		}
		return null;
	}

	public void setEyeXYZ(float fEyeX, float fEyeY, float fEyeZ)
	{
		m_fEyeX = fEyeX * CCDirector.sharedDirector().ContentScaleFactor;
		m_fEyeY = fEyeY * CCDirector.sharedDirector().ContentScaleFactor;
		m_fEyeZ = fEyeZ * CCDirector.sharedDirector().ContentScaleFactor;
		m_bDirty = true;
	}

	public void setCenterXYZ(float fCenterX, float fCenterY, float fCenterZ)
	{
		m_fCenterX = fCenterX * CCDirector.sharedDirector().ContentScaleFactor;
		m_fCenterY = fCenterY * CCDirector.sharedDirector().ContentScaleFactor;
		m_fCenterZ = fCenterZ * CCDirector.sharedDirector().ContentScaleFactor;
		m_bDirty = true;
	}

	public void setUpXYZ(float fUpX, float fUpY, float fUpZ)
	{
		m_fUpX = fUpX;
		m_fUpY = fUpY;
		m_fUpZ = fUpZ;
		m_bDirty = true;
	}

	public void getEyeXYZ(out float pEyeX, out float pEyeY, out float pEyeZ)
	{
		pEyeX = m_fEyeX / CCDirector.sharedDirector().ContentScaleFactor;
		pEyeY = m_fEyeY / CCDirector.sharedDirector().ContentScaleFactor;
		pEyeZ = m_fEyeZ / CCDirector.sharedDirector().ContentScaleFactor;
	}

	public void getCenterXYZ(out float pCenterX, out float pCenterY, out float pCenterZ)
	{
		pCenterX = m_fCenterX / CCDirector.sharedDirector().ContentScaleFactor;
		pCenterY = m_fCenterY / CCDirector.sharedDirector().ContentScaleFactor;
		pCenterZ = m_fCenterZ / CCDirector.sharedDirector().ContentScaleFactor;
	}

	public void getUpXYZ(out float pUpX, out float pUpY, out float pUpZ)
	{
		pUpX = m_fUpX;
		pUpY = m_fUpY;
		pUpZ = m_fUpZ;
	}

	public static float getZEye()
	{
		return 1.1920929E-07f;
	}
}
