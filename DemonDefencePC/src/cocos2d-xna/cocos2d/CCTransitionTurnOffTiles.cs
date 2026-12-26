namespace cocos2d;

public class CCTransitionTurnOffTiles : CCTransitionScene, ICCTransitionEaseScene
{
	public override void onEnter()
	{
		base.onEnter();
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		float num = winSize.width / winSize.height;
		int inx = (int)(12f * num);
		int iny = 12;
		CCTurnOffTiles action = CCTurnOffTiles.actionWithSize(new ccGridSize(inx, iny), m_fDuration);
		CCFiniteTimeAction cCFiniteTimeAction = easeActionWithAction(action);
		m_pOutScene.runAction(CCSequence.actions(cCFiniteTimeAction, CCCallFunc.actionWithTarget(this, finish), CCStopGrid.action()));
	}

	public virtual CCFiniteTimeAction easeActionWithAction(CCActionInterval action)
	{
		return action;
	}

	public new static CCTransitionTurnOffTiles transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionTurnOffTiles cCTransitionTurnOffTiles = new CCTransitionTurnOffTiles();
		if (cCTransitionTurnOffTiles.initWithDuration(t, scene))
		{
			return cCTransitionTurnOffTiles;
		}
		return null;
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = false;
	}
}
