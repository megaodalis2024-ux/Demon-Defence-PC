namespace cocos2d;

public class CCTransitionFadeDown : CCTransitionFadeTR
{
	public override CCActionInterval actionWithSize(ccGridSize size)
	{
		return CCFadeOutDownTiles.actionWithSize(size, m_fDuration);
	}

	public new static CCTransitionFadeDown transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionFadeDown cCTransitionFadeDown = new CCTransitionFadeDown();
		if (cCTransitionFadeDown.initWithDuration(t, scene))
		{
			return cCTransitionFadeDown;
		}
		return null;
	}
}
