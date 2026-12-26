using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace cocos2d;

public class CCNode : CCObject, SelectorProtocol
{
	private static int kCCNodeTagInvalid = -1;

	protected List<CCNode> m_pChildren;

	protected CCPoint m_tPosition;

	protected CCPoint m_tPositionInPixels;

	protected float m_fScaleX;

	protected float m_fScaleY;

	protected float m_fRotation;

	protected CCPoint m_tAnchorPoint;

	protected CCPoint m_tAnchorPointInPixels;

	protected CCSize m_tContentSize;

	protected CCSize m_tContentSizeInPixels;

	protected bool m_bIsVisible;

	protected int m_nZOrder;

	protected float m_fVertexZ;

	protected float m_fSkewX;

	protected float m_fSkewY;

	protected bool m_bIsRunning;

	protected CCNode m_pParent;

	protected bool m_bIsRelativeAnchorPoint;

	protected int m_nTag;

	protected object m_pUserData;

	private CCCamera m_pCamera;

	private CCGridBase m_pGrid;

	protected CCAffineTransform m_tTransform;

	protected CCAffineTransform m_tInverse;

	protected Matrix m_tCCNodeTransform;

	protected Matrix m_tView;

	private float[] m_pTransformGL = new float[16];

	protected bool m_bIsTransformDirty;

	/// <summary>PC: el nodo forma parte del escenario estatico horneado (DemonDefencePC.StaticMapBake).</summary>
	public bool pcBaked;

	protected bool m_bIsInverseDirty;

	protected bool m_bIsTransformGLDirty;

	public List<CCNode> children => m_pChildren;

	public virtual CCPoint position
	{
		get
		{
			return m_tPosition;
		}
		set
		{
			m_tPosition = value;
			if (ccMacros.CC_CONTENT_SCALE_FACTOR() == 1)
			{
				m_tPositionInPixels = m_tPosition;
			}
			else
			{
				m_tPositionInPixels = CCPointExtension.ccpMult(value, ccMacros.CC_CONTENT_SCALE_FACTOR());
			}
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public virtual CCPoint positionInPixels
	{
		get
		{
			return m_tPositionInPixels;
		}
		set
		{
			m_tPositionInPixels = value;
			if (ccMacros.CC_CONTENT_SCALE_FACTOR() == 1)
			{
				m_tPosition = m_tPositionInPixels;
			}
			else
			{
				m_tPosition = CCPointExtension.ccpMult(value, 1 / ccMacros.CC_CONTENT_SCALE_FACTOR());
			}
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public virtual float scale
	{
		get
		{
			return m_fScaleX;
		}
		set
		{
			m_fScaleX = (m_fScaleY = value);
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public virtual float scaleX
	{
		get
		{
			return m_fScaleX;
		}
		set
		{
			m_fScaleX = value;
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public virtual float scaleY
	{
		get
		{
			return m_fScaleY;
		}
		set
		{
			m_fScaleY = value;
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public virtual float rotation
	{
		get
		{
			return m_fRotation;
		}
		set
		{
			m_fRotation = value;
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public virtual CCPoint anchorPoint
	{
		get
		{
			return m_tAnchorPoint;
		}
		set
		{
			if (!CCPoint.CCPointEqualToPoint(value, m_tAnchorPoint))
			{
				m_tAnchorPoint = value;
				m_tAnchorPointInPixels = CCPointExtension.ccp(m_tContentSizeInPixels.width * m_tAnchorPoint.x, m_tContentSizeInPixels.height * m_tAnchorPoint.y);
				m_bIsTransformDirty = (m_bIsInverseDirty = true);
				m_bIsTransformGLDirty = true;
			}
		}
	}

	public CCPoint anchorPointInPixels => m_tAnchorPointInPixels;

	public virtual CCSize contentSize
	{
		get
		{
			return m_tContentSize;
		}
		set
		{
			if (!CCSize.CCSizeEqualToSize(value, m_tContentSize))
			{
				m_tContentSize = value;
				if (ccMacros.CC_CONTENT_SCALE_FACTOR() == 1)
				{
					m_tContentSizeInPixels = m_tContentSize;
				}
				else
				{
					m_tContentSizeInPixels = new CCSize(value.width * (float)ccMacros.CC_CONTENT_SCALE_FACTOR(), value.height * (float)ccMacros.CC_CONTENT_SCALE_FACTOR());
				}
				m_tAnchorPointInPixels = CCPointExtension.ccp(m_tContentSizeInPixels.width * m_tAnchorPoint.x, m_tContentSizeInPixels.height * m_tAnchorPoint.y);
				m_bIsTransformDirty = (m_bIsInverseDirty = true);
				m_bIsTransformGLDirty = true;
			}
		}
	}

	public CCSize contentSizeInPixels
	{
		get
		{
			return m_tContentSizeInPixels;
		}
		set
		{
			if (!CCSize.CCSizeEqualToSize(value, m_tContentSizeInPixels))
			{
				m_tContentSizeInPixels = value;
				if (ccMacros.CC_CONTENT_SCALE_FACTOR() == 1)
				{
					m_tContentSize = m_tContentSizeInPixels;
				}
				else
				{
					m_tContentSize = new CCSize(value.width / (float)ccMacros.CC_CONTENT_SCALE_FACTOR(), value.height / (float)ccMacros.CC_CONTENT_SCALE_FACTOR());
				}
				m_tAnchorPointInPixels = CCPointExtension.ccp(m_tContentSizeInPixels.width * m_tAnchorPoint.x, m_tContentSizeInPixels.height * m_tAnchorPoint.y);
				m_bIsTransformDirty = (m_bIsInverseDirty = true);
				m_bIsTransformGLDirty = true;
			}
		}
	}

	public virtual bool visible
	{
		get
		{
			return m_bIsVisible;
		}
		set
		{
			m_bIsVisible = value;
		}
	}

	public int zOrder
	{
		get
		{
			return m_nZOrder;
		}
		private set
		{
			m_nZOrder = value;
		}
	}

	public virtual float vertexZ
	{
		get
		{
			return m_fVertexZ / CCDirector.sharedDirector().ContentScaleFactor;
		}
		set
		{
			m_fVertexZ = value * CCDirector.sharedDirector().ContentScaleFactor;
		}
	}

	public virtual float skewX
	{
		get
		{
			return m_fSkewX;
		}
		set
		{
			m_fSkewX = value;
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public virtual float skewY
	{
		get
		{
			return m_fSkewY;
		}
		set
		{
			m_fSkewY = value;
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public bool isRunning => m_bIsRunning;

	public CCNode parent
	{
		get
		{
			return m_pParent;
		}
		set
		{
			m_pParent = value;
		}
	}

	public virtual bool isRelativeAnchorPoint
	{
		get
		{
			return m_bIsRelativeAnchorPoint;
		}
		set
		{
			m_bIsRelativeAnchorPoint = value;
			m_bIsTransformDirty = (m_bIsInverseDirty = true);
			m_bIsTransformGLDirty = true;
		}
	}

	public int tag
	{
		get
		{
			return m_nTag;
		}
		set
		{
			m_nTag = value;
		}
	}

	public object userData
	{
		get
		{
			return m_pUserData;
		}
		set
		{
			m_pUserData = value;
		}
	}

	public CCCamera Camera
	{
		get
		{
			if (m_pCamera == null)
			{
				m_pCamera = new CCCamera();
			}
			return m_pCamera;
		}
	}

	public CCGridBase Grid
	{
		get
		{
			return m_pGrid;
		}
		set
		{
			m_pGrid = value;
		}
	}

	public CCNode()
	{
		m_fScaleX = 1f;
		m_fScaleY = 1f;
		m_tPosition = new CCPoint();
		m_tPositionInPixels = new CCPoint();
		m_bIsVisible = true;
		m_tAnchorPoint = new CCPoint();
		m_tAnchorPointInPixels = new CCPoint();
		m_tContentSize = new CCSize();
		m_tContentSizeInPixels = new CCSize();
		m_bIsRelativeAnchorPoint = true;
		m_nTag = kCCNodeTagInvalid;
		m_bIsTransformDirty = true;
		m_bIsInverseDirty = true;
		m_pChildren = new List<CCNode>();
		m_bIsTransformGLDirty = true;
	}

	~CCNode()
	{
		foreach (CCNode pChild in m_pChildren)
		{
			pChild.parent = null;
		}
	}

	public static CCNode node()
	{
		return new CCNode();
	}

	public virtual void onEnter()
	{
		foreach (CCNode pChild in m_pChildren)
		{
			pChild?.onEnter();
		}
		resumeSchedulerAndActions();
		m_bIsRunning = true;
	}

	public virtual void onEnterTransitionDidFinish()
	{
		foreach (CCNode pChild in m_pChildren)
		{
			pChild?.onEnterTransitionDidFinish();
		}
	}

	public virtual void onExit()
	{
		pauseSchedulerAndActions();
		m_bIsRunning = false;
		foreach (CCNode pChild in m_pChildren)
		{
			pChild?.onExit();
		}
	}

	public virtual void addChild(CCNode child)
	{
		if (child == null)
		{
			throw new ArgumentNullException("child", "Child can not be null.");
		}
		addChild(child, child.zOrder, child.tag);
	}

	public virtual void addChild(CCNode child, int zOrder)
	{
		if (child == null)
		{
			throw new ArgumentNullException("child", "Child can not be null.");
		}
		addChild(child, zOrder, child.tag);
	}

	public virtual void addChild(CCNode child, int zOrder, int tag)
	{
		if (child == null)
		{
			throw new ArgumentNullException("child", "Child can not be null.");
		}
		if (child.m_pParent == null)
		{
			insertChild(child, zOrder);
			child.m_nTag = tag;
			child.parent = this;
			if (m_bIsRunning)
			{
				child.onEnter();
				child.onEnterTransitionDidFinish();
			}
		}
	}

	private void insertChild(CCNode child, int z)
	{
		CCNode cCNode = ((m_pChildren.Count > 0) ? m_pChildren[m_pChildren.Count - 1] : null);
		if (cCNode == null || cCNode.zOrder <= z)
		{
			m_pChildren.Add(child);
		}
		else
		{
			int num = 0;
			foreach (CCNode pChild in m_pChildren)
			{
				if (pChild != null && pChild.m_nZOrder > z)
				{
					m_pChildren.Insert(num, child);
					break;
				}
				num++;
			}
		}
		child.zOrder = z;
	}

	private void detachChild(CCNode child, bool doCleanup)
	{
		if (m_bIsRunning)
		{
			child.onExit();
		}
		if (doCleanup)
		{
			child.cleanup();
		}
		child.parent = null;
		m_pChildren.Remove(child);
	}

	public void removeFromParentAndCleanup(bool cleanup)
	{
		m_pParent.removeChild(this, cleanup);
	}

	public virtual void removeChild(CCNode child, bool cleanup)
	{
		if (m_pChildren != null && m_pChildren.Contains(child))
		{
			detachChild(child, cleanup);
		}
	}

	public void removeChildByTag(int tag, bool cleanup)
	{
		CCNode childByTag = getChildByTag(tag);
		if (childByTag == null)
		{
			CCLog.Log("cocos2d: removeChildByTag: child not found!");
		}
		else
		{
			removeChild(childByTag, cleanup);
		}
	}

	public virtual void removeAllChildrenWithCleanup(bool cleanup)
	{
		foreach (CCNode pChild in m_pChildren)
		{
			if (pChild != null)
			{
				if (m_bIsRunning)
				{
					pChild.onExit();
				}
				if (cleanup)
				{
					pChild.cleanup();
				}
				pChild.parent = null;
			}
		}
		m_pChildren.Clear();
	}

	public CCNode getChildByTag(int tag)
	{
		foreach (CCNode pChild in m_pChildren)
		{
			if (pChild != null && pChild.m_nTag == tag)
			{
				return pChild;
			}
		}
		return null;
	}

	public virtual void reorderChild(CCNode child, int zOrder)
	{
		m_pChildren.Remove(child);
		insertChild(child, zOrder);
	}

	public virtual void cleanup()
	{
		stopAllActions();
		unscheduleAllSelectors();
		foreach (CCNode pChild in m_pChildren)
		{
			pChild?.cleanup();
		}
	}

	public virtual void draw()
	{
	}

	public virtual void visit()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Matrix world = CCApplication.sharedApplication().basicEffect.World;
		if (!m_bIsVisible)
		{
			return;
		}
		// PC: escenario estatico ya horneado en una textura (se dibuja de una vez al entrar en el tablero).
		if (DemonDefencePC.StaticMapBake.SkipNode(this))
		{
			return;
		}
		m_tCCNodeTransform = Matrix.Identity;
		Matrix val = Matrix.Identity * CCApplication.sharedApplication().basicEffect.View;
		// PC 2.5D: el tablero de batalla usa la camara inclinada y el HUD la plana.
		DemonDefencePC.Camera25D.NodeState camState = DemonDefencePC.Camera25D.EnterNode(this);
		if (m_pGrid != null && m_pGrid.Active)
		{
			m_pGrid.beforeDraw();
			transformAncestors();
		}
		transform();
		int i = 0;
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			for (; i < m_pChildren.Count; i++)
			{
				CCNode cCNode = m_pChildren[i];
				if (cCNode == null || cCNode.m_nZOrder >= 0)
				{
					break;
				}
				Matrix world2 = CCApplication.sharedApplication().basicEffect.World;
				cCNode.visit();
				CCApplication.sharedApplication().basicEffect.World = world2;
			}
		}
		draw();
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			for (; i < m_pChildren.Count; i++)
			{
				CCNode cCNode = m_pChildren[i];
				if (cCNode != null)
				{
					Matrix world3 = CCApplication.sharedApplication().basicEffect.World;
					cCNode.visit();
					CCApplication.sharedApplication().basicEffect.World = world3;
				}
			}
		}
		if (m_pGrid != null && m_pGrid.Active)
		{
			m_pGrid.afterDraw(this);
		}
		CCApplication.sharedApplication().basicEffect.World = world;
		CCApplication.sharedApplication().basicEffect.View = val;
		CCApplication.sharedApplication().viewMatrix = val;
		DemonDefencePC.Camera25D.ExitNode(camState);
	}

	public virtual void visitDraw()
	{
		if (m_bIsVisible && m_pGrid != null && m_pGrid.Active)
		{
			m_pGrid.blit();
		}
	}

	public virtual void update(float dt)
	{
	}

	public void transform()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		CCApplication cCApplication = CCApplication.sharedApplication();
		if (m_bIsTransformGLDirty)
		{
			CCAffineTransform t = nodeToParentTransform();
			TransformUtils.CGAffineToGL(t, ref m_pTransformGL);
			m_bIsTransformGLDirty = false;
		}
		m_tCCNodeTransform = TransformUtils.CGAffineToMatrix(m_pTransformGL);
		if (m_fVertexZ > 0f)
		{
			m_tCCNodeTransform *= Matrix.CreateRotationZ(m_fVertexZ);
		}
		if (m_pCamera != null && (m_pGrid == null || !m_pGrid.Active))
		{
			if (m_tAnchorPointInPixels.x == 0f)
			{
				_ = m_tAnchorPointInPixels.y;
			}
			Matrix? val = m_pCamera.locate();
			if (val.HasValue)
			{
				m_tCCNodeTransform = Matrix.CreateTranslation(0f - m_tAnchorPointInPixels.x, 0f - m_tAnchorPointInPixels.y, 0f) * val.Value * Matrix.CreateTranslation(m_tAnchorPointInPixels.x, m_tAnchorPointInPixels.y, 0f) * m_tCCNodeTransform;
			}
		}
		cCApplication.basicEffect.World = m_tCCNodeTransform * cCApplication.basicEffect.World;
	}

	public void transformAncestors()
	{
		if (m_pParent != null)
		{
			m_pParent.transformAncestors();
			m_pParent.transform();
		}
	}

	public CCRect boundingBox()
	{
		CCRect pixels = boundingBoxInPixels();
		return ccMacros.CC_RECT_PIXELS_TO_POINTS(pixels);
	}

	public CCRect boundingBoxInPixels()
	{
		CCRect rect = new CCRect(0f, 0f, m_tContentSizeInPixels.width, m_tContentSizeInPixels.height);
		return CCAffineTransform.CCRectApplyAffineTransform(rect, nodeToParentTransform());
	}

	public CCAction runAction(CCAction action)
	{
		CCActionManager.sharedManager().addAction(action, this, !m_bIsRunning);
		return action;
	}

	public void stopAllActions()
	{
		CCActionManager.sharedManager().removeAllActionsFromTarget(this);
	}

	public void stopAction(CCAction action)
	{
		CCActionManager.sharedManager().removeAction(action);
	}

	public void stopActionByTag(int tag)
	{
		CCActionManager.sharedManager().removeActionByTag(tag, this);
	}

	public CCAction getActionByTag(int tag)
	{
		return CCActionManager.sharedManager().getActionByTag((uint)tag, this);
	}

	public uint numberOfRunningActions()
	{
		return CCActionManager.sharedManager().numberOfRunningActionsInTarget(this);
	}

	public void scheduleUpdate()
	{
		scheduleUpdateWithPriority(0);
	}

	[Obsolete("Use scheduleUpdate() instead")]
	public void sheduleUpdate()
	{
		scheduleUpdateWithPriority(0);
	}

	public void scheduleUpdateWithPriority(int priority)
	{
		CCScheduler.sharedScheduler().scheduleUpdateForTarget(this, priority, !m_bIsRunning);
	}

	public void unscheduleUpdate()
	{
		CCScheduler.sharedScheduler().unscheduleUpdateForTarget(this);
	}

	public void schedule(SEL_SCHEDULE selector)
	{
		schedule(selector, 0f);
	}

	public void schedule(SEL_SCHEDULE selector, float interval)
	{
		CCScheduler.sharedScheduler().scheduleSelector(selector, this, interval, !m_bIsRunning);
	}

	public void unschedule(SEL_SCHEDULE selector)
	{
		if (selector != null)
		{
			CCScheduler.sharedScheduler().unscheduleSelector(selector, this);
		}
	}

	public void unscheduleAllSelectors()
	{
		CCScheduler.sharedScheduler().unscheduleAllSelectorsForTarget(this);
	}

	[Obsolete("use unscheduleAllSelectors()")]
	public void unsheduleAllSelectors()
	{
		unscheduleAllSelectors();
	}

	public void resumeSchedulerAndActions()
	{
		CCScheduler.sharedScheduler().resumeTarget(this);
		CCActionManager.sharedManager().resumeTarget(this);
	}

	public void pauseSchedulerAndActions()
	{
		CCScheduler.sharedScheduler().pauseTarget(this);
		CCActionManager.sharedManager().pauseTarget(this);
	}

	public CCAffineTransform nodeToParentTransform()
	{
		if (m_bIsTransformDirty)
		{
			m_tTransform = CCAffineTransform.CCAffineTransformMakeIdentity();
			if (!m_bIsRelativeAnchorPoint && !m_tAnchorPointInPixels.IsZero)
			{
				m_tTransform = CCAffineTransform.CCAffineTransformTranslate(m_tTransform, m_tAnchorPointInPixels.x, m_tAnchorPointInPixels.y);
			}
			if (!m_tPositionInPixels.IsZero)
			{
				m_tTransform = CCAffineTransform.CCAffineTransformTranslate(m_tTransform, m_tPositionInPixels.x, m_tPositionInPixels.y);
			}
			if (m_fRotation != 0f)
			{
				m_tTransform = CCAffineTransform.CCAffineTransformRotate(m_tTransform, 0f - ccMacros.CC_DEGREES_TO_RADIANS(m_fRotation));
			}
			if (m_fSkewX != 0f || m_fSkewY != 0f)
			{
				CCAffineTransform t = CCAffineTransform.CCAffineTransformMake(1f, (float)Math.Tan(ccMacros.CC_DEGREES_TO_RADIANS(m_fSkewY)), (float)Math.Tan(ccMacros.CC_DEGREES_TO_RADIANS(m_fSkewX)), 1f, 0f, 0f);
				m_tTransform = CCAffineTransform.CCAffineTransformConcat(t, m_tTransform);
			}
			if (m_fScaleX != 1f || m_fScaleY != 1f)
			{
				m_tTransform = CCAffineTransform.CCAffineTransformScale(m_tTransform, m_fScaleX, m_fScaleY);
			}
			if (!m_tAnchorPointInPixels.IsZero)
			{
				m_tTransform = CCAffineTransform.CCAffineTransformTranslate(m_tTransform, 0f - m_tAnchorPointInPixels.x, 0f - m_tAnchorPointInPixels.y);
			}
			m_bIsTransformDirty = false;
		}
		return m_tTransform;
	}

	public CCAffineTransform parentToNodeTransform()
	{
		if (m_bIsInverseDirty)
		{
			m_tInverse = CCAffineTransform.CCAffineTransformInvert(nodeToParentTransform());
			m_bIsInverseDirty = false;
		}
		return m_tInverse;
	}

	public CCAffineTransform nodeToWorldTransform()
	{
		CCAffineTransform cCAffineTransform = nodeToParentTransform();
		for (CCNode pParent = m_pParent; pParent != null; pParent = pParent.parent)
		{
			CCAffineTransform t = pParent.nodeToParentTransform();
			cCAffineTransform = CCAffineTransform.CCAffineTransformConcat(cCAffineTransform, t);
		}
		return cCAffineTransform;
	}

	/// <summary>PC: igual que TransformUtils.CGAffineToMatrix(nodeToWorldTransform()) (mismas operaciones en float),
	/// pero sin crear un CCAffineTransform por cada antepasado.</summary>
	public Matrix nodeToWorldMatrix()
	{
		CCAffineTransform t0 = nodeToParentTransform();
		float a = t0.a, b = t0.b, c = t0.c, d = t0.d, tx = t0.tx, ty = t0.ty;
		for (CCNode pParent = m_pParent; pParent != null; pParent = pParent.parent)
		{
			CCAffineTransform t2 = pParent.nodeToParentTransform();
			float na = a * t2.a + b * t2.c, nb = a * t2.b + b * t2.d;
			float nc = c * t2.a + d * t2.c, nd = c * t2.b + d * t2.d;
			float ntx = tx * t2.a + ty * t2.c + t2.tx, nty = tx * t2.b + ty * t2.d + t2.ty;
			a = na; b = nb; c = nc; d = nd; tx = ntx; ty = nty;
		}
		return new Matrix(a, b, 0f, 0f, c, d, 0f, 0f, 0f, 0f, 1f, 0f, tx, ty, 0f, 1f);
	}

	public CCAffineTransform worldToNodeTransform()
	{
		return CCAffineTransform.CCAffineTransformInvert(nodeToWorldTransform());
	}

	public CCPoint convertToNodeSpace(CCPoint worldPoint)
	{
		if (CCDirector.sharedDirector().ContentScaleFactor == 1f)
		{
			return CCAffineTransform.CCPointApplyAffineTransform(worldPoint, worldToNodeTransform());
		}
		CCPoint point = CCPointExtension.ccpMult(worldPoint, CCDirector.sharedDirector().ContentScaleFactor);
		point = CCAffineTransform.CCPointApplyAffineTransform(point, worldToNodeTransform());
		return CCPointExtension.ccpMult(point, 1f / CCDirector.sharedDirector().ContentScaleFactor);
	}

	public CCPoint convertToWorldSpace(CCPoint nodePoint)
	{
		if (CCDirector.sharedDirector().ContentScaleFactor == 1f)
		{
			return CCAffineTransform.CCPointApplyAffineTransform(nodePoint, nodeToWorldTransform());
		}
		CCPoint point = CCPointExtension.ccpMult(nodePoint, CCDirector.sharedDirector().ContentScaleFactor);
		point = CCAffineTransform.CCPointApplyAffineTransform(point, nodeToWorldTransform());
		return CCPointExtension.ccpMult(point, 1f / CCDirector.sharedDirector().ContentScaleFactor);
	}

	public CCPoint convertToNodeSpaceAR(CCPoint worldPoint)
	{
		CCPoint v = convertToNodeSpace(worldPoint);
		CCPoint v2 = ((CCDirector.sharedDirector().ContentScaleFactor != 1f) ? CCPointExtension.ccpMult(m_tAnchorPointInPixels, 1f / CCDirector.sharedDirector().ContentScaleFactor) : m_tAnchorPointInPixels);
		return CCPointExtension.ccpSub(v, v2);
	}

	public CCPoint convertToWorldSpaceAR(CCPoint nodePoint)
	{
		CCPoint v = ((CCDirector.sharedDirector().ContentScaleFactor != 1f) ? CCPointExtension.ccpMult(m_tAnchorPointInPixels, 1f / CCDirector.sharedDirector().ContentScaleFactor) : m_tAnchorPointInPixels);
		CCPoint nodePoint2 = CCPointExtension.ccpAdd(nodePoint, v);
		return convertToWorldSpace(nodePoint2);
	}

	public CCPoint convertTouchToNodeSpace(CCTouch touch)
	{
		CCPoint obPoint = touch.locationInView(touch.view());
		obPoint = CCDirector.sharedDirector().convertToGL(obPoint);
		return convertToNodeSpace(obPoint);
	}

	public CCPoint convertTouchToNodeSpaceAR(CCTouch touch)
	{
		CCPoint obPoint = touch.locationInView(touch.view());
		obPoint = CCDirector.sharedDirector().convertToGL(obPoint);
		return convertToNodeSpaceAR(obPoint);
	}

	private CCPoint convertToWindowSpace(CCPoint nodePoint)
	{
		CCPoint obPoint = convertToWorldSpace(nodePoint);
		return CCDirector.sharedDirector().convertToUI(obPoint);
	}
}
