namespace cocos2d;

public class CCTransitionPageTurn : CCTransitionScene
{
	protected bool m_bBack;

	public static CCTransitionPageTurn transitionWithDuration(float t, CCScene scene, bool backwards)
	{
		CCTransitionPageTurn cCTransitionPageTurn = new CCTransitionPageTurn();
		cCTransitionPageTurn.initWithDuration(t, scene, backwards);
		return cCTransitionPageTurn;
	}

	public virtual bool initWithDuration(float t, CCScene scene, bool backwards)
	{
		m_bBack = backwards;
		base.initWithDuration(t, scene);
		return true;
	}

	public CCActionInterval actionWithSize(ccGridSize vector)
	{
		if (m_bBack)
		{
			return CCReverseTime.actionWithAction(CCPageTurn3D.actionWithSize(vector, m_fDuration));
		}
		return CCPageTurn3D.actionWithSize(vector, m_fDuration);
	}

	public override void onEnter()
	{
		base.onEnter();
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		int x;
		int y;
		if (winSize.width > winSize.height)
		{
			x = 16;
			y = 12;
		}
		else
		{
			x = 12;
			y = 16;
		}
		CCActionInterval cCActionInterval = actionWithSize(ccTypes.ccg(x, y));
		if (!m_bBack)
		{
			m_pOutScene.runAction(CCSequence.actions(cCActionInterval, CCCallFunc.actionWithTarget(this, finish), CCStopGrid.action()));
		}
		else
		{
			m_pInScene.visible = false;
			m_pInScene.runAction(CCSequence.actions(CCShow.action(), cCActionInterval, CCCallFunc.actionWithTarget(this, finish), CCStopGrid.action()));
		}
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = m_bBack;
	}
}
