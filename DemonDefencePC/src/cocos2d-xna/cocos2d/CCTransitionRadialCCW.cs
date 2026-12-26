namespace cocos2d;

public class CCTransitionRadialCCW : CCTransitionScene
{
	private const int kSceneRadial = int.MaxValue;

	public override void onEnter()
	{
		base.onEnter();
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		CCRenderTexture cCRenderTexture = CCRenderTexture.renderTextureWithWidthAndHeight((int)winSize.width, (int)winSize.height);
		if (cCRenderTexture != null)
		{
			cCRenderTexture.Sprite.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCRenderTexture.position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			cCRenderTexture.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCRenderTexture.clear(0f, 0f, 0f, 1f);
			cCRenderTexture.begin();
			m_pOutScene.visit();
			cCRenderTexture.end();
			hideOutShowIn();
			CCProgressTimer cCProgressTimer = CCProgressTimer.progressWithTexture(cCRenderTexture.Sprite.Texture);
			cCProgressTimer.Type = radialType();
			cCProgressTimer.Percentage = 100f;
			cCProgressTimer.position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			cCProgressTimer.anchorPoint = new CCPoint(0.5f, 0.5f);
			CCAction action = CCSequence.actions(CCProgressFromTo.actionWithDuration(m_fDuration, 100f, 0f), CCCallFunc.actionWithTarget(this, finish));
			cCProgressTimer.runAction(action);
			addChild(cCProgressTimer, 2, int.MaxValue);
		}
	}

	public override void onExit()
	{
		removeChildByTag(int.MaxValue, cleanup: false);
		base.onExit();
	}

	public new static CCTransitionRadialCCW transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionRadialCCW cCTransitionRadialCCW = new CCTransitionRadialCCW();
		cCTransitionRadialCCW.initWithDuration(t, scene);
		return cCTransitionRadialCCW;
	}

	protected override void sceneOrder()
	{
		m_bIsInSceneOnTop = false;
	}

	protected virtual CCProgressTimerType radialType()
	{
		return CCProgressTimerType.kCCProgressTimerTypeRadialCCW;
	}
}
