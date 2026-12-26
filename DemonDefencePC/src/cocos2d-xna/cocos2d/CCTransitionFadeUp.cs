namespace cocos2d;

public class CCTransitionFadeUp : CCTransitionFadeTR
{
	public override CCActionInterval actionWithSize(ccGridSize size)
	{
		return CCFadeOutUpTiles.actionWithSize(size, m_fDuration);
	}

	public new static CCTransitionFadeUp transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionFadeUp cCTransitionFadeUp = new CCTransitionFadeUp();
		if (cCTransitionFadeUp.initWithDuration(t, scene))
		{
			return cCTransitionFadeUp;
		}
		return null;
	}
}
