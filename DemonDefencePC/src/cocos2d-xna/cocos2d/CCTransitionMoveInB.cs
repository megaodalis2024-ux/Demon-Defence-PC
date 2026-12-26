namespace cocos2d;

public class CCTransitionMoveInB : CCTransitionMoveInL
{
	public override void initScenes()
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_pInScene.position = new CCPoint(0f, 0f - winSize.height);
	}

	public new static CCTransitionMoveInB transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionMoveInB cCTransitionMoveInB = new CCTransitionMoveInB();
		if (cCTransitionMoveInB != null && cCTransitionMoveInB.initWithDuration(t, scene))
		{
			return cCTransitionMoveInB;
		}
		cCTransitionMoveInB = null;
		return null;
	}
}
