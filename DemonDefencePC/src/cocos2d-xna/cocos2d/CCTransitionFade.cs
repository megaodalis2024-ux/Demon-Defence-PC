using Microsoft.Xna.Framework;

namespace cocos2d;

public class CCTransitionFade : CCTransitionScene
{
	private const int kSceneFade = int.MaxValue;

	protected ccColor4B m_tColor;

	public static CCTransitionFade transitionWithDuration(float duration, CCScene scene, ccColor3B color)
	{
		CCTransitionFade cCTransitionFade = new CCTransitionFade();
		cCTransitionFade.initWithDuration(duration, scene, color);
		return cCTransitionFade;
	}

	public virtual bool initWithDuration(float duration, CCScene scene, ccColor3B color)
	{
		if (base.initWithDuration(duration, scene))
		{
			m_tColor = new ccColor4B();
			m_tColor.r = color.r;
			m_tColor.g = color.g;
			m_tColor.b = color.b;
			m_tColor.a = 0;
		}
		return true;
	}

	public new static CCTransitionScene transitionWithDuration(float t, CCScene scene)
	{
		return transitionWithDuration(t, scene, new ccColor3B());
	}

	public override bool initWithDuration(float t, CCScene scene)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		initWithDuration(t, scene, new ccColor3B(Color.Black));
		return true;
	}

	public override void onEnter()
	{
		base.onEnter();
		CCLayerColor child = CCLayerColor.layerWithColor(m_tColor);
		m_pInScene.visible = false;
		addChild(child, 2, int.MaxValue);
		CCNode childByTag = getChildByTag(int.MaxValue);
		CCActionInterval action = (CCActionInterval)CCSequence.actions(CCFadeIn.actionWithDuration(m_fDuration / 2f), CCCallFunc.actionWithTarget(this, hideOutShowIn), CCFadeOut.actionWithDuration(m_fDuration / 2f), CCCallFunc.actionWithTarget(this, finish));
		childByTag.runAction(action);
	}

	public override void onExit()
	{
		base.onExit();
		removeChildByTag(int.MaxValue, cleanup: false);
	}
}
