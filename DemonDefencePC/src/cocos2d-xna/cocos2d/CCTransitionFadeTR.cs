namespace cocos2d;

public class CCTransitionFadeTR : CCTransitionScene, ICCTransitionEaseScene
{
	public virtual CCActionInterval actionWithSize(ccGridSize size)
	{
		return CCFadeOutTRTiles.actionWithSize(size, m_fDuration);
	}

	public override void onEnter()
	{
		base.onEnter();
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		float num = winSize.width / winSize.height;
		int inx = (int)(12f * num);
		int iny = 12;
		CCActionInterval action = actionWithSize(new ccGridSize(inx, iny));
		m_pOutScene.runAction(CCSequence.actions(easeActionWithAction(action), CCCallFunc.actionWithTarget(this, finish), CCStopGrid.action()));
	}

	public virtual CCFiniteTimeAction easeActionWithAction(CCActionInterval action)
	{
		return action;
	}

	public new static CCTransitionFadeTR transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionFadeTR cCTransitionFadeTR = new CCTransitionFadeTR();
		if (cCTransitionFadeTR.initWithDuration(t, scene))
		{
			return cCTransitionFadeTR;
		}
		return null;
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = false;
	}
}
