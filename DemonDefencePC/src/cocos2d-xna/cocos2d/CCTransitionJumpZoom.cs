namespace cocos2d;

public class CCTransitionJumpZoom : CCTransitionScene
{
	public override void onEnter()
	{
		base.onEnter();
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_pInScene.scale = 0.5f;
		m_pInScene.position = new CCPoint(winSize.width, 0f);
		m_pInScene.anchorPoint = new CCPoint(0.5f, 0.5f);
		m_pOutScene.anchorPoint = new CCPoint(0.5f, 0.5f);
		CCActionInterval cCActionInterval = CCJumpBy.actionWithDuration(m_fDuration / 4f, new CCPoint(0f - winSize.width, 0f), winSize.width / 4f, 2u);
		CCActionInterval cCActionInterval2 = CCScaleTo.actionWithDuration(m_fDuration / 4f, 1f);
		CCActionInterval cCActionInterval3 = CCScaleTo.actionWithDuration(m_fDuration / 4f, 0.5f);
		CCActionInterval action = (CCActionInterval)CCSequence.actions(cCActionInterval3, cCActionInterval);
		CCActionInterval cCActionInterval4 = (CCActionInterval)CCSequence.actions(cCActionInterval, cCActionInterval2);
		CCActionInterval cCActionInterval5 = CCDelayTime.actionWithDuration(m_fDuration / 2f);
		m_pOutScene.runAction(action);
		m_pInScene.runAction(CCSequence.actions(cCActionInterval5, cCActionInterval4, CCCallFunc.actionWithTarget(this, finish)));
	}

	public new static CCTransitionJumpZoom transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionJumpZoom cCTransitionJumpZoom = new CCTransitionJumpZoom();
		if (cCTransitionJumpZoom != null && cCTransitionJumpZoom.initWithDuration(t, scene))
		{
			return cCTransitionJumpZoom;
		}
		cCTransitionJumpZoom = null;
		return null;
	}
}
