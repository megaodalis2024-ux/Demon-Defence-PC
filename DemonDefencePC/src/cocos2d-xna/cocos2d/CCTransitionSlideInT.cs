namespace cocos2d;

public class CCTransitionSlideInT : CCTransitionSlideInL
{
	public override void initScenes()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_pInScene.position = new CCPoint(0f, winSize.height - 0.5f);
	}

	public override CCActionInterval action()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		return CCMoveBy.actionWithDuration(m_fDuration, new CCPoint(0f, 0f - (winSize.height - 0.5f)));
	}

	public new static CCTransitionSlideInT transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionSlideInT cCTransitionSlideInT = new CCTransitionSlideInT();
		if (cCTransitionSlideInT != null && cCTransitionSlideInT.initWithDuration(t, scene))
		{
			return cCTransitionSlideInT;
		}
		cCTransitionSlideInT = null;
		return null;
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = false;
	}
}
