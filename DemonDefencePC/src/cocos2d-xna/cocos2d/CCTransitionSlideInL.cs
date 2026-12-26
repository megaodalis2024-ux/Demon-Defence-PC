using System;

namespace cocos2d;

public class CCTransitionSlideInL : CCTransitionScene, ICCTransitionEaseScene
{
	public virtual void initScenes()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_pInScene.position = new CCPoint(0f - (winSize.width - 0.5f), 0f);
	}

	public virtual CCActionInterval action()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		return CCMoveBy.actionWithDuration(m_fDuration, new CCPoint(winSize.width - 0.5f, 0f));
	}

	public override void onEnter()
	{
		base.onEnter();
		initScenes();
		CCActionInterval cCActionInterval = action();
		CCActionInterval cCActionInterval2 = action();
		CCActionInterval cCActionInterval3 = easeActionWithAction(cCActionInterval);
		CCActionInterval cCActionInterval4 = (CCActionInterval)CCSequence.actions(easeActionWithAction(cCActionInterval2), CCCallFunc.actionWithTarget(this, finish));
		m_pInScene.runAction(cCActionInterval3);
		m_pOutScene.runAction(cCActionInterval4);
	}

	public virtual CCActionInterval easeActionWithAction(CCActionInterval action)
	{
		return CCEaseOut.actionWithAction(action, 2f);
	}

	public new static CCTransitionSlideInL transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionSlideInL cCTransitionSlideInL = new CCTransitionSlideInL();
		if (cCTransitionSlideInL != null && cCTransitionSlideInL.initWithDuration(t, scene))
		{
			return cCTransitionSlideInL;
		}
		cCTransitionSlideInL = null;
		return null;
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = false;
	}

	CCFiniteTimeAction ICCTransitionEaseScene.easeActionWithAction(CCActionInterval action)
	{
		throw new NotImplementedException();
	}
}
