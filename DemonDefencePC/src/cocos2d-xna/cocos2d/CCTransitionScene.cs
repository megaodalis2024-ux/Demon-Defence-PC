using System;

namespace cocos2d;

public class CCTransitionScene : CCScene
{
	protected CCScene m_pInScene;

	protected CCScene m_pOutScene;

	protected float m_fDuration;

	protected bool m_bIsInSceneOnTop;

	protected bool m_bIsSendCleanupToScene;

	public override void draw()
	{
		base.draw();
		if (m_bIsInSceneOnTop)
		{
			m_pInScene.visit();
			m_pOutScene.visit();
			m_pInScene.visitDraw();
		}
		else
		{
			m_pOutScene.visit();
			m_pInScene.visit();
			m_pOutScene.visitDraw();
		}
	}

	public override void onEnter()
	{
		base.onEnter();
		m_pInScene.onEnter();
	}

	public override void onExit()
	{
		base.onExit();
		m_pOutScene.onExit();
		m_pInScene.onEnterTransitionDidFinish();
	}

	public override void cleanup()
	{
		base.cleanup();
		if (m_bIsSendCleanupToScene)
		{
			m_pOutScene.cleanup();
		}
	}

	public static CCTransitionScene transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionScene cCTransitionScene = new CCTransitionScene();
		if (cCTransitionScene.initWithDuration(t, scene))
		{
			return cCTransitionScene;
		}
		return null;
	}

	public virtual bool initWithDuration(float t, CCScene scene)
	{
		if (scene == null)
		{
			throw new ArgumentNullException("scene", "Target scene must not be null");
		}
		if (init())
		{
			m_fDuration = t;
			m_pInScene = scene;
			m_pOutScene = CCDirector.sharedDirector().runningScene;
			m_eSceneType = ccSceneFlag.ccTransitionScene;
			if (m_pInScene == m_pOutScene)
			{
				throw new ArgumentException("scene", "Target and source scenes must be different");
			}
			CCTouchDispatcher.sharedDispatcher().IsDispatchEvents = false;
			sceneOrder();
			return true;
		}
		return false;
	}

	public void finish()
	{
		m_pInScene.visible = true;
		m_pInScene.position = new CCPoint(0f, 0f);
		m_pInScene.scale = 1f;
		m_pInScene.rotation = 0f;
		m_pInScene.Camera.restore();
		m_pOutScene.visible = false;
		m_pOutScene.position = new CCPoint(0f, 0f);
		m_pOutScene.scale = 1f;
		m_pOutScene.rotation = 0f;
		m_pOutScene.Camera.restore();
		schedule(setNewScene, 0f);
	}

	public void hideOutShowIn()
	{
		m_pInScene.visible = true;
		m_pOutScene.visible = false;
	}

	protected virtual void sceneOrder()
	{
		m_bIsInSceneOnTop = true;
	}

	private void setNewScene(float dt)
	{
		unschedule(setNewScene);
		CCDirector cCDirector = CCDirector.sharedDirector();
		m_bIsSendCleanupToScene = cCDirector.isSendCleanupToScene();
		cCDirector.replaceScene(m_pInScene);
		CCTouchDispatcher.sharedDispatcher().IsDispatchEvents = true;
		m_pOutScene.visible = true;
	}
}
