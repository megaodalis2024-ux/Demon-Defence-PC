using System;

namespace cocos2d;

public class CCTransitionShrinkGrow : CCTransitionScene, ICCTransitionEaseScene
{
	public override void onEnter()
	{
		base.onEnter();
		m_pInScene.scale = 0.001f;
		m_pOutScene.scale = 1f;
		m_pInScene.anchorPoint = new CCPoint(2f / 3f, 0.5f);
		m_pOutScene.anchorPoint = new CCPoint(1f / 3f, 0.5f);
		CCActionInterval action = CCScaleTo.actionWithDuration(m_fDuration, 0.01f);
		CCActionInterval action2 = CCScaleTo.actionWithDuration(m_fDuration, 1f);
		m_pInScene.runAction(easeActionWithAction(action2));
		m_pOutScene.runAction(CCSequence.actions(easeActionWithAction(action), CCCallFunc.actionWithTarget(this, finish)));
	}

	public virtual CCActionInterval easeActionWithAction(CCActionInterval action)
	{
		return CCEaseOut.actionWithAction(action, 2f);
	}

	public new static CCTransitionShrinkGrow transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionShrinkGrow cCTransitionShrinkGrow = new CCTransitionShrinkGrow();
		if (cCTransitionShrinkGrow != null && cCTransitionShrinkGrow.initWithDuration(t, scene))
		{
			return cCTransitionShrinkGrow;
		}
		cCTransitionShrinkGrow = null;
		return null;
	}

	CCFiniteTimeAction ICCTransitionEaseScene.easeActionWithAction(CCActionInterval action)
	{
		throw new NotImplementedException();
	}
}
