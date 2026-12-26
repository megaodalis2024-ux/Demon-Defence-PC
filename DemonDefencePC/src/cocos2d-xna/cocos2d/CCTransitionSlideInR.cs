namespace cocos2d;

public class CCTransitionSlideInR : CCTransitionSlideInL
{
	public override void initScenes()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_pInScene.position = new CCPoint(winSize.width - 0.5f, 0f);
	}

	public override CCActionInterval action()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		return CCMoveBy.actionWithDuration(m_fDuration, new CCPoint(0f - (winSize.width - 0.5f), 0f));
	}

	public new static CCTransitionSlideInR transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionSlideInR cCTransitionSlideInR = new CCTransitionSlideInR();
		if (cCTransitionSlideInR != null && cCTransitionSlideInR.initWithDuration(t, scene))
		{
			return cCTransitionSlideInR;
		}
		cCTransitionSlideInR = null;
		return null;
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = true;
	}
}
