namespace cocos2d;

public class CCTransitionFlipY : CCTransitionSceneOriented
{
	public override void onEnter()
	{
		base.onEnter();
		m_pInScene.visible = false;
		float deltaAngleZ;
		float angleZ;
		float deltaAngleZ2;
		float angleZ2;
		if (m_eOrientation == tOrientation.kOrientationLeftOver)
		{
			deltaAngleZ = 90f;
			angleZ = 270f;
			deltaAngleZ2 = 90f;
			angleZ2 = 0f;
		}
		else
		{
			deltaAngleZ = -90f;
			angleZ = 90f;
			deltaAngleZ2 = -90f;
			angleZ2 = 0f;
		}
		CCActionInterval action = (CCActionInterval)CCSequence.actions(CCDelayTime.actionWithDuration(m_fDuration / 2f), CCShow.action(), CCOrbitCamera.actionWithDuration(m_fDuration / 2f, 1f, 0f, angleZ, deltaAngleZ, 90f, 0f), CCCallFunc.actionWithTarget(this, finish));
		CCActionInterval action2 = (CCActionInterval)CCSequence.actions(CCOrbitCamera.actionWithDuration(m_fDuration / 2f, 1f, 0f, angleZ2, deltaAngleZ2, 90f, 0f), CCHide.action(), CCDelayTime.actionWithDuration(m_fDuration / 2f));
		m_pInScene.runAction(action);
		m_pOutScene.runAction(action2);
	}

	public new static CCTransitionFlipY transitionWithDuration(float t, CCScene s, tOrientation o)
	{
		CCTransitionFlipY cCTransitionFlipY = new CCTransitionFlipY();
		cCTransitionFlipY.initWithDuration(t, s, o);
		return cCTransitionFlipY;
	}
}
