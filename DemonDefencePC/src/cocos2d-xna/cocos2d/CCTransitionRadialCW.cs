namespace cocos2d;

public class CCTransitionRadialCW : CCTransitionRadialCCW
{
	private const int kSceneRadial = int.MaxValue;

	public override void onExit()
	{
		removeChildByTag(int.MaxValue, cleanup: false);
		base.onExit();
	}

	public new static CCTransitionRadialCW transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionRadialCW cCTransitionRadialCW = new CCTransitionRadialCW();
		cCTransitionRadialCW.initWithDuration(t, scene);
		return cCTransitionRadialCW;
	}

	protected override CCProgressTimerType radialType()
	{
		return CCProgressTimerType.kCCProgressTimerTypeRadialCW;
	}
}
