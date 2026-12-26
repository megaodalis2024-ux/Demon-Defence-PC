using System;

namespace cocos2d;

public class CCOrbitCamera : CCActionCamera
{
	protected float m_fRadius;

	protected float m_fDeltaRadius;

	protected float m_fAngleZ;

	protected float m_fDeltaAngleZ;

	protected float m_fAngleX;

	protected float m_fDeltaAngleX;

	protected float m_fRadZ;

	protected float m_fRadDeltaZ;

	protected float m_fRadX;

	protected float m_fRadDeltaX;

	public CCOrbitCamera()
	{
		m_fRadius = 0f;
		m_fDeltaRadius = 0f;
		m_fAngleZ = 0f;
		m_fDeltaAngleZ = 0f;
		m_fAngleX = 0f;
		m_fDeltaAngleX = 0f;
		m_fRadZ = 0f;
		m_fRadDeltaZ = 0f;
		m_fRadX = 0f;
		m_fRadDeltaX = 0f;
	}

	public static CCOrbitCamera actionWithDuration(float t, float radius, float deltaRadius, float angleZ, float deltaAngleZ, float angleX, float deltaAngleX)
	{
		CCOrbitCamera cCOrbitCamera = new CCOrbitCamera();
		if (cCOrbitCamera.initWithDuration(t, radius, deltaRadius, angleZ, deltaAngleZ, angleX, deltaAngleX))
		{
			return cCOrbitCamera;
		}
		return null;
	}

	public bool initWithDuration(float t, float radius, float deltaRadius, float angleZ, float deltaAngleZ, float angleX, float deltaAngleX)
	{
		if (initWithDuration(t))
		{
			m_fRadius = radius;
			m_fDeltaRadius = deltaRadius;
			m_fAngleZ = angleZ;
			m_fDeltaAngleZ = deltaAngleZ;
			m_fAngleX = angleX;
			m_fDeltaAngleX = deltaAngleX;
			m_fRadDeltaZ = ccMacros.CC_DEGREES_TO_RADIANS(deltaAngleZ);
			m_fRadDeltaX = ccMacros.CC_DEGREES_TO_RADIANS(deltaAngleX);
			return true;
		}
		return false;
	}

	public void sphericalRadius(out float newRadius, out float zenith, out float azimuth)
	{
		CCCamera camera = m_pTarget.Camera;
		camera.getEyeXYZ(out var pEyeX, out var pEyeY, out var pEyeZ);
		camera.getCenterXYZ(out var pCenterX, out var pCenterY, out var pCenterZ);
		float num = pEyeX - pCenterX;
		float num2 = pEyeY - pCenterY;
		float num3 = pEyeZ - pCenterZ;
		float num4 = (float)Math.Sqrt((float)Math.Pow(num, 2.0) + (float)Math.Pow(num2, 2.0) + (float)Math.Pow(num3, 2.0));
		float num5 = (float)Math.Sqrt((float)Math.Pow(num, 2.0) + (float)Math.Pow(num2, 2.0));
		if (num5 == 0f)
		{
			num5 = ccMacros.FLT_EPSILON;
		}
		if (num4 == 0f)
		{
			num4 = ccMacros.FLT_EPSILON;
		}
		zenith = (float)Math.Acos(num3 / num4);
		if (num < 0f)
		{
			azimuth = (float)Math.PI - (float)Math.Sin(num2 / num5);
		}
		else
		{
			azimuth = (float)Math.Sin(num2 / num5);
		}
		newRadius = num4 / CCCamera.getZEye();
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCOrbitCamera cCOrbitCamera = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCOrbitCamera = (CCOrbitCamera)pZone.m_pCopyObject;
		}
		else
		{
			cCOrbitCamera = new CCOrbitCamera();
			pZone = new CCZone(cCOrbitCamera);
		}
		copyWithZone(pZone);
		cCOrbitCamera.initWithDuration(m_fDuration, m_fRadius, m_fDeltaRadius, m_fAngleZ, m_fDeltaAngleZ, m_fAngleX, m_fDeltaAngleX);
		return cCOrbitCamera;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		startWithTargetUsedByCCOrbitCamera(pTarget);
		sphericalRadius(out var newRadius, out var zenith, out var azimuth);
		if (float.IsNaN(m_fRadius))
		{
			m_fRadius = newRadius;
		}
		if (float.IsNaN(m_fAngleZ))
		{
			m_fAngleZ = ccMacros.CC_RADIANS_TO_DEGREES(zenith);
		}
		if (float.IsNaN(m_fAngleX))
		{
			m_fAngleX = ccMacros.CC_RADIANS_TO_DEGREES(azimuth);
		}
		m_fRadZ = ccMacros.CC_DEGREES_TO_RADIANS(m_fAngleZ);
		m_fRadX = ccMacros.CC_DEGREES_TO_RADIANS(m_fAngleX);
	}

	public override void update(float dt)
	{
		float num = (m_fRadius + m_fDeltaRadius * dt) * CCCamera.getZEye();
		float num2 = m_fRadZ + m_fRadDeltaZ * dt;
		float num3 = m_fRadX + m_fRadDeltaX * dt;
		float fEyeX = (float)Math.Sin(num2) * (float)Math.Cos(num3) * num + m_fCenterXOrig;
		float fEyeY = (float)Math.Sin(num2) * (float)Math.Sin(num3) * num + m_fCenterYOrig;
		float fEyeZ = (float)Math.Cos(num2) * num + m_fCenterZOrig;
		m_pTarget.Camera.setEyeXYZ(fEyeX, fEyeY, fEyeZ);
	}
}
