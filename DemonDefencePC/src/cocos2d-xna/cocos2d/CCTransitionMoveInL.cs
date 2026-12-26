namespace cocos2d;

public class CCTransitionMoveInL : CCTransitionScene, ICCTransitionEaseScene
{
	public virtual void initScenes()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_pInScene.position = new CCPoint(0f - winSize.width, 0f);
	}

	public virtual CCActionInterval action()
	{
		return CCMoveTo.actionWithDuration(m_fDuration, new CCPoint(0f, 0f));
	}

	public override void onEnter()
	{
		base.onEnter();
		initScenes();
		CCActionInterval cCActionInterval = action();
		m_pInScene.runAction(CCSequence.actions(easeActionWithAction(cCActionInterval), CCCallFunc.actionWithTarget(this, finish)));
	}

	public new static CCTransitionMoveInL transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionMoveInL cCTransitionMoveInL = new CCTransitionMoveInL();
		if (cCTransitionMoveInL != null && cCTransitionMoveInL.initWithDuration(t, scene))
		{
			return cCTransitionMoveInL;
		}
		cCTransitionMoveInL = null;
		return null;
	}

	public CCFiniteTimeAction easeActionWithAction(CCActionInterval action)
	{
		return CCEaseOut.actionWithAction(action, 2f);
	}
}
