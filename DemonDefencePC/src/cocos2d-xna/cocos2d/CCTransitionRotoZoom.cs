namespace cocos2d;

public class CCTransitionRotoZoom : CCTransitionScene
{
	public override void onEnter()
	{
		base.onEnter();
		m_pInScene.scale = 0.001f;
		m_pOutScene.scale = 1f;
		m_pInScene.anchorPoint = new CCPoint(0.5f, 0.5f);
		m_pOutScene.anchorPoint = new CCPoint(0.5f, 0.5f);
		CCActionInterval cCActionInterval = (CCActionInterval)CCSequence.actions(CCSpawn.actions(CCScaleBy.actionWithDuration(m_fDuration / 2f, 0.001f), CCRotateBy.actionWithDuration(m_fDuration / 2f, 720f)), CCDelayTime.actionWithDuration(m_fDuration / 2f));
		m_pOutScene.runAction(cCActionInterval);
		m_pInScene.runAction(CCSequence.actions(cCActionInterval.reverse(), CCCallFunc.actionWithTarget(this, finish)));
	}

	public new static CCTransitionRotoZoom transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionRotoZoom cCTransitionRotoZoom = new CCTransitionRotoZoom();
		if (cCTransitionRotoZoom != null && cCTransitionRotoZoom.initWithDuration(t, scene))
		{
			return cCTransitionRotoZoom;
		}
		cCTransitionRotoZoom = null;
		return null;
	}
}
