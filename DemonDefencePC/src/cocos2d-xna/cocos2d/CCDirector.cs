using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public abstract class CCDirector : CCObject
{
	private readonly double kDefaultFPS = 60.0;

	private static CCDirector s_sharedDirector = new CCDisplayLinkDirector();

	private static bool s_bFirstRun = true;

	protected bool m_bPurgeDirecotorInNextLoop;

	protected double m_dAnimationInterval;

	protected double m_dOldAnimationInterval;

	private bool m_bLandscape;

	private bool m_bDisplayFPS;

	private float m_fAccumDt;

	private float m_fFrameRate;

	private bool m_bPaused;

	private uint m_uTotalFrames;

	private uint m_uFrames;

	private float m_fDeltaTime;

	private CCScene m_pRunningScene;

	private CCScene m_pNextScene;

	private bool m_bSendCleanupToScene;

	private List<CCScene> m_pobScenesStack = new List<CCScene>();

	private ccDirectorProjection m_eProjection;

	private CCSize m_obWinSizeInPoints;

	private CCSize m_obWinSizeInPixels;

	private float m_fContentScaleFactor = 1f;

	private string m_pszFPS;

	private CCNode m_pNotificationNode;

	private ccDeviceOrientation m_eDeviceOrientation;

	private bool m_bIsContentScaleSupported;

	private bool m_bRetinaDisplay;

	public CCScene runningScene => m_pRunningScene;

	public virtual double animationInterval
	{
		get
		{
			return m_dAnimationInterval;
		}
		set
		{
		}
	}

	public bool DisplayFPS
	{
		get
		{
			return m_bDisplayFPS;
		}
		set
		{
			m_bDisplayFPS = value;
		}
	}

	public bool isPaused => m_bPaused;

	public ccDirectorProjection Projection
	{
		set
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			CCApplication cCApplication = CCApplication.sharedApplication();
			CCSize size = CCApplication.sharedApplication().getSize();
			_ = zEye;
			switch (value)
			{
			case ccDirectorProjection.kCCDirectorProjection2D:
				cCApplication.viewMatrix = Matrix.CreateLookAt(new Vector3(size.width / 2f, size.height / 2f, 5f), new Vector3(size.width / 2f, size.height / 2f, 0f), Vector3.Up);
				cCApplication.projectionMatrix = Matrix.CreateOrthographicOffCenter((0f - size.width) / 2f, size.width / 2f, (0f - size.height) / 2f, size.height / 2f, -1024f, 1024f);
				cCApplication.worldMatrix = Matrix.Identity;
				break;
			case ccDirectorProjection.kCCDirectorProjection3D:
				cCApplication.viewMatrix = Matrix.CreateLookAt(new Vector3(size.width / 2f, size.height / 2f, size.height / 1.1566f), new Vector3(size.width / 2f, size.height / 2f, 0f), Vector3.Up);
				cCApplication.projectionMatrix = Matrix.CreatePerspectiveFieldOfView((float)Math.PI / 3f, size.width / size.height, 0.5f, 1500f);
				cCApplication.worldMatrix = Matrix.Identity;
				break;
			}
			m_eProjection = value;
		}
	}

	public CCSize winSizeInPixels
	{
		get
		{
			CCSize winSize = getWinSize();
			winSize.width *= sharedDirector().ContentScaleFactor;
			winSize.height *= sharedDirector().ContentScaleFactor;
			return winSize;
		}
	}

	public CCSize displaySizeInPixels => new CCSize(m_obWinSizeInPixels.width, m_obWinSizeInPixels.height);

	public float zEye => m_obWinSizeInPixels.height / 1.1566f;

	public ccDeviceOrientation deviceOrientation
	{
		get
		{
			return m_eDeviceOrientation;
		}
		set
		{
			Orientation orientation = CCApplication.sharedApplication().setOrientation((Orientation)value);
			ccDeviceOrientation ccDeviceOrientation2 = (ccDeviceOrientation)orientation;
			if (m_eDeviceOrientation != ccDeviceOrientation2)
			{
				m_eDeviceOrientation = ccDeviceOrientation2;
				m_obWinSizeInPoints = CCApplication.sharedApplication().getSize();
				m_obWinSizeInPixels = new CCSize(m_obWinSizeInPoints.width * m_fContentScaleFactor, m_obWinSizeInPoints.height * m_fContentScaleFactor);
				Projection = m_eProjection;
			}
			else
			{
				m_obWinSizeInPoints = CCApplication.sharedApplication().getSize();
				m_obWinSizeInPixels = new CCSize(m_obWinSizeInPoints.width * m_fContentScaleFactor, m_obWinSizeInPoints.height * m_fContentScaleFactor);
				Projection = m_eProjection;
			}
		}
	}

	public float ContentScaleFactor
	{
		get
		{
			return m_fContentScaleFactor;
		}
		set
		{
			if (value != m_fContentScaleFactor)
			{
				m_fContentScaleFactor = value;
				m_obWinSizeInPixels = new CCSize(m_obWinSizeInPoints.width * value, m_obWinSizeInPoints.height * value);
				updateContentScaleFactor();
				Projection = m_eProjection;
			}
		}
	}

	public static bool setDirectorType(ccDirectorType obDirectorType)
	{
		sharedDirector();
		return true;
	}

	public static CCDirector sharedDirector()
	{
		if (s_bFirstRun)
		{
			s_sharedDirector.init();
			s_bFirstRun = false;
		}
		return s_sharedDirector;
	}

	public virtual bool init()
	{
		m_dOldAnimationInterval = (m_dAnimationInterval = 1.0 / kDefaultFPS);
		m_eProjection = ccDirectorProjection.kCCDirectorProjection3D;
		m_bDisplayFPS = false;
		m_uTotalFrames = (m_uFrames = 0u);
		m_pszFPS = "";
		m_bPaused = false;
		m_bPaused = false;
		m_bPurgeDirecotorInNextLoop = false;
		m_obWinSizeInPixels = (m_obWinSizeInPoints = new CCSize(0f, 0f));
		m_eDeviceOrientation = ccDeviceOrientation.kCCDeviceOrientationPortrait;
		m_bRetinaDisplay = false;
		m_fContentScaleFactor = 1f;
		m_bIsContentScaleSupported = false;
		return true;
	}

	public abstract void mainLoop(GameTime gameTime);

	protected void drawScene(GameTime gameTime)
	{
		if (!m_bPaused)
		{
			m_fDeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
		}
		if (m_pNextScene != null)
		{
			setNextScene();
		}
		applyOrientation();
		if (m_pRunningScene != null)
		{
			m_pRunningScene.visit();
		}
		if (m_pNotificationNode != null)
		{
			m_pNotificationNode.visit();
		}
		if (m_bDisplayFPS)
		{
			showFPS();
		}
		m_uTotalFrames++;
	}

	protected void setNextScene()
	{
		if (!(m_pNextScene is CCTransitionScene))
		{
			if (m_pRunningScene != null)
			{
				m_pRunningScene.onExit();
				CCApplication.sharedApplication().ClearTouches();
			}
			if (m_bSendCleanupToScene && m_pRunningScene != null)
			{
				m_pRunningScene.cleanup();
			}
		}
		m_pRunningScene = m_pNextScene;
		m_pNextScene = null;
		if (m_pRunningScene != null)
		{
			m_pRunningScene.onEnter();
			if (m_pRunningScene is CCTransitionScene)
			{
				m_pRunningScene.onEnterTransitionDidFinish();
			}
		}
	}

	public void runWithScene(CCScene pScene)
	{
		pushScene(pScene);
		startAnimation();
	}

	public void pushScene(CCScene pScene)
	{
		m_bSendCleanupToScene = false;
		m_pobScenesStack.Add(pScene);
		m_pNextScene = pScene;
	}

	public void popScene()
	{
		if (m_pobScenesStack.Count > 0)
		{
			m_pobScenesStack.RemoveAt(m_pobScenesStack.Count - 1);
		}
		int count = m_pobScenesStack.Count;
		if (count == 0)
		{
			((GameComponent)CCApplication.sharedApplication()).Game.Exit();
			end();
		}
		else
		{
			m_bSendCleanupToScene = true;
			m_pNextScene = m_pobScenesStack[count - 1];
		}
	}

	public CCScene getLastScene()
	{
		if (m_pobScenesStack.Count > 1)
		{
			return m_pobScenesStack[m_pobScenesStack.Count - 2];
		}
		return null;
	}

	public void replaceScene(CCScene pScene)
	{
		int count = m_pobScenesStack.Count;
		m_bSendCleanupToScene = true;
		m_pobScenesStack[count - 1] = pScene;
		m_pNextScene = pScene;
	}

	public bool isSendCleanupToScene()
	{
		return m_bSendCleanupToScene;
	}

	protected void purgeDirector()
	{
		_ = m_pRunningScene;
		m_pRunningScene = null;
		m_pNextScene = null;
		m_pobScenesStack.Clear();
		stopAnimation();
	}

	protected void updateContentScaleFactor()
	{
		if (CCApplication.sharedApplication().canSetContentScaleFactor)
		{
			CCApplication.sharedApplication().setContentScaleFactor(m_fContentScaleFactor);
			m_bIsContentScaleSupported = true;
		}
	}

	protected void showFPS()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		m_uFrames++;
		m_fAccumDt += m_fDeltaTime;
		if (m_fAccumDt > ccMacros.CC_DIRECTOR_FPS_INTERVAL)
		{
			m_fFrameRate = (float)m_uFrames / m_fAccumDt;
			m_uFrames = 0u;
			m_fAccumDt = 0f;
			m_pszFPS = "";
		}
		SpriteFont val = CCApplication.sharedApplication().content.Load<SpriteFont>("fonts/Arial");
		CCApplication.sharedApplication().spriteBatch.Begin(SpriteSortMode.Deferred, null, DemonDefencePC.DisplayManager.SceneSampler, null, null, null, DemonDefencePC.DisplayManager.LogicalToTarget);
		CCApplication.sharedApplication().spriteBatch.DrawString(val, m_pszFPS, new Vector2(0f, CCApplication.sharedApplication().getSize().height - 50f), new Color(0, 255, 255));
		CCApplication.sharedApplication().spriteBatch.End();
	}

	public uint getFrames()
	{
		return m_uFrames;
	}

	public CCSize getWinSize()
	{
		return new CCSize(m_obWinSizeInPoints.width, m_obWinSizeInPoints.height);
	}

	public void reshapeProjection(CCSize newWindowSize)
	{
		m_obWinSizeInPoints = CCApplication.sharedApplication().getSize();
		m_obWinSizeInPixels = new CCSize(m_obWinSizeInPoints.width * m_fContentScaleFactor, m_obWinSizeInPoints.height * m_fContentScaleFactor);
		Projection = m_eProjection;
	}

	public CCPoint convertToGL(CCPoint obPoint)
	{
		CCSize obWinSizeInPoints = m_obWinSizeInPoints;
		return new CCPoint(obPoint.x, obWinSizeInPoints.height - obPoint.y);
	}

	public CCPoint convertToUI(CCPoint obPoint)
	{
		CCSize obWinSizeInPoints = m_obWinSizeInPoints;
		return new CCPoint(obPoint.x, obWinSizeInPoints.height - obPoint.y);
	}

	public void endToLua()
	{
		end();
	}

	public void end()
	{
		m_bPurgeDirecotorInNextLoop = true;
	}

	public void pause()
	{
		if (!m_bPaused)
		{
			m_dOldAnimationInterval = m_dAnimationInterval;
			animationInterval = 0.25;
			m_bPaused = true;
		}
	}

	public void resume()
	{
		if (m_bPaused)
		{
			animationInterval = m_dOldAnimationInterval;
			m_bPaused = false;
		}
	}

	public abstract void stopAnimation();

	public abstract void startAnimation();

	public void purgeCachedData()
	{
		CCTextureCache.sharedTextureCache().removeAllTextures();
		DemonDefencePC.HdTextures.PurgeCache(DemonDefencePC.BattlePreloader.GetKeepKeysSnapshot());
	}

	public void setGLDefaultValues()
	{
		Projection = m_eProjection;
	}

	public void setAlphaBlending(bool bOn)
	{
	}

	public void setDepthTest(bool bOn)
	{
	}

	public void setOpenGLView()
	{
		m_obWinSizeInPoints = CCApplication.sharedApplication().getSize();
		m_obWinSizeInPixels = new CCSize(m_obWinSizeInPoints.width * m_fContentScaleFactor, m_obWinSizeInPoints.height * m_fContentScaleFactor);
		setGLDefaultValues();
		if (m_fContentScaleFactor != 1f)
		{
			updateContentScaleFactor();
		}
		CCTouchDispatcher cCTouchDispatcher = CCTouchDispatcher.sharedDispatcher();
		CCApplication.sharedApplication().TouchDelegate = cCTouchDispatcher;
		cCTouchDispatcher.IsDispatchEvents = true;
	}

	public void showProfilers()
	{
	}

	public void applyOrientation()
	{
	}

	public bool enableRetinaDisplay(bool enabled)
	{
		if (enabled && m_fContentScaleFactor == 2f)
		{
			return true;
		}
		if (!enabled && m_fContentScaleFactor == 1f)
		{
			return false;
		}
		if (!CCApplication.sharedApplication().canSetContentScaleFactor)
		{
			return false;
		}
		float contentScaleFactor = ((!enabled) ? 1 : 2);
		CCApplication.sharedApplication().setContentScaleFactor(contentScaleFactor);
		if (m_fContentScaleFactor == 2f)
		{
			m_bRetinaDisplay = true;
		}
		else
		{
			m_bRetinaDisplay = false;
		}
		return true;
	}

	public bool isRetinaDisplay()
	{
		return m_bRetinaDisplay;
	}
}
