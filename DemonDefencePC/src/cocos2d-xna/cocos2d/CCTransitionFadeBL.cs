namespace cocos2d;

public class CCTransitionFadeBL : CCTransitionFadeTR
{
	public override CCActionInterval actionWithSize(ccGridSize size)
	{
		return CCFadeOutBLTiles.actionWithSize(size, m_fDuration);
	}

	public new static CCTransitionFadeBL transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionFadeBL cCTransitionFadeBL = new CCTransitionFadeBL();
		if (cCTransitionFadeBL.initWithDuration(t, scene))
		{
			return cCTransitionFadeBL;
		}
		return null;
	}
}
