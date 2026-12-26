namespace cocos2d;

public class CCTransitionSplitCols : CCTransitionScene, ICCTransitionEaseScene
{
	public virtual CCActionInterval action()
	{
		return CCSplitCols.actionWithCols(3, m_fDuration / 2f);
	}

	public override void onEnter()
	{
		base.onEnter();
		m_pInScene.visible = false;
		CCActionInterval cCActionInterval = action();
		CCActionInterval cCActionInterval2 = (CCActionInterval)CCSequence.actions(cCActionInterval, CCCallFunc.actionWithTarget(this, hideOutShowIn), cCActionInterval.reverse());
		runAction(CCSequence.actions(easeActionWithAction(cCActionInterval2), CCCallFunc.actionWithTarget(this, finish), CCStopGrid.action()));
	}

	public virtual CCFiniteTimeAction easeActionWithAction(CCActionInterval action)
	{
		return CCEaseInOut.actionWithAction(action, 3f);
	}

	public new static CCTransitionSplitCols transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionSplitCols cCTransitionSplitCols = new CCTransitionSplitCols();
		if (cCTransitionSplitCols.initWithDuration(t, scene))
		{
			return cCTransitionSplitCols;
		}
		return null;
	}
}
