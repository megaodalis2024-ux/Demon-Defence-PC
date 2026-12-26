namespace cocos2d;

public class CCTransitionCrossFade : CCTransitionScene
{
	private const int kSceneFade = int.MaxValue;

	public override void draw()
	{
	}

	public override void onEnter()
	{
		base.onEnter();
		new ccColor4B(0, 0, 0, 0);
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		CCLayer cCLayer = new CCLayer();
		CCRenderTexture cCRenderTexture = CCRenderTexture.renderTextureWithWidthAndHeight((int)winSize.width, (int)winSize.height);
		if (cCRenderTexture != null)
		{
			cCRenderTexture.Sprite.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCRenderTexture.position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			cCRenderTexture.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCRenderTexture.begin();
			m_pInScene.visit();
			cCRenderTexture.end();
			CCRenderTexture cCRenderTexture2 = CCRenderTexture.renderTextureWithWidthAndHeight((int)winSize.width, (int)winSize.height);
			cCRenderTexture2.Sprite.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCRenderTexture2.position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			cCRenderTexture2.anchorPoint = new CCPoint(0.5f, 0.5f);
			cCRenderTexture2.begin();
			m_pOutScene.visit();
			cCRenderTexture2.end();
			ccBlendFunc blendFunc = new ccBlendFunc(1, 1);
			ccBlendFunc blendFunc2 = new ccBlendFunc(770, 771);
			cCRenderTexture.Sprite.BlendFunc = blendFunc;
			cCRenderTexture2.Sprite.BlendFunc = blendFunc2;
			cCLayer.addChild(cCRenderTexture);
			cCLayer.addChild(cCRenderTexture2);
			cCRenderTexture.Sprite.Opacity = byte.MaxValue;
			cCRenderTexture2.Sprite.Opacity = byte.MaxValue;
			CCAction action = CCSequence.actions(CCFadeTo.actionWithDuration(m_fDuration, 0), CCCallFunc.actionWithTarget(this, hideOutShowIn), CCCallFunc.actionWithTarget(this, finish));
			cCRenderTexture2.Sprite.runAction(action);
			addChild(cCLayer, 2, int.MaxValue);
		}
	}

	public override void onExit()
	{
		removeChildByTag(int.MaxValue, cleanup: false);
		base.onExit();
	}

	public new static CCTransitionCrossFade transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionCrossFade cCTransitionCrossFade = new CCTransitionCrossFade();
		if (cCTransitionCrossFade.initWithDuration(t, scene))
		{
			return cCTransitionCrossFade;
		}
		return null;
	}
}
