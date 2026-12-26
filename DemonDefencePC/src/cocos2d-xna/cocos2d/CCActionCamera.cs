namespace cocos2d;

public class CCActionCamera : CCActionInterval
{
	protected float m_fCenterXOrig;

	protected float m_fCenterYOrig;

	protected float m_fCenterZOrig;

	protected float m_fEyeXOrig;

	protected float m_fEyeYOrig;

	protected float m_fEyeZOrig;

	protected float m_fUpXOrig;

	protected float m_fUpYOrig;

	protected float m_fUpZOrig;

	public CCActionCamera()
	{
		m_fCenterXOrig = 0f;
		m_fCenterYOrig = 0f;
		m_fCenterZOrig = 0f;
		m_fEyeXOrig = 0f;
		m_fEyeYOrig = 0f;
		m_fEyeZOrig = 0f;
		m_fUpXOrig = 0f;
		m_fUpYOrig = 0f;
		m_fUpZOrig = 0f;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		CCCamera camera = pTarget.Camera;
		camera.getCenterXYZ(out m_fCenterXOrig, out m_fCenterYOrig, out m_fCenterZOrig);
		camera.getEyeXYZ(out m_fEyeXOrig, out m_fEyeYOrig, out m_fEyeZOrig);
		camera.getUpXYZ(out m_fUpXOrig, out m_fUpYOrig, out m_fUpZOrig);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCReverseTime.actionWithAction(this);
	}
}
