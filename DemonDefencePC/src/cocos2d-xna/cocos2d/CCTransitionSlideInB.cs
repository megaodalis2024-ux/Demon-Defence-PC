namespace cocos2d;

public class CCTransitionSlideInB : CCTransitionSlideInL
{
	public override void initScenes()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_pInScene.position = new CCPoint(0f, 0f - (winSize.height - 0.5f));
	}

	public override CCActionInterval action()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		return CCMoveBy.actionWithDuration(m_fDuration, new CCPoint(0f, winSize.height - 0.5f));
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = true;
	}

	public new static CCTransitionSlideInB transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionSlideInB cCTransitionSlideInB = new CCTransitionSlideInB();
		if (cCTransitionSlideInB != null && cCTransitionSlideInB.initWithDuration(t, scene))
		{
			return cCTransitionSlideInB;
		}
		cCTransitionSlideInB = null;
		return null;
	}
}
