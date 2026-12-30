using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCSprite : CCNode, ICCTextureProtocol, ICCBlendProtocol, ICCRGBAProtocol
{
	private byte m_nOpacity;

	private ccColor3B m_sColor = new ccColor3B();

	private bool m_bDirty;

	private ccV3F_C4B_T2F_Quad m_sQuad = new ccV3F_C4B_T2F_Quad();

	private bool m_bRectRotated;

	private int m_uAtlasIndex;

	private CCRect m_obTextureRect;

	private bool m_bUseBatchNode;

	private ccBlendFunc m_sBlendFunc = new ccBlendFunc();

	protected CCTextureAtlas m_pobTextureAtlas;

	protected CCSpriteBatchNode m_pobBatchNode;

	private ccHonorParentTransform m_eHonorParentTransform;

	private CCPoint m_obOffsetPositionInPixels;

	protected bool m_bRecursiveDirty;

	protected bool m_bHasChildren;

	protected CCTexture2D m_pobTexture;

	private bool m_bUsesBatchNode;

	protected CCRect m_obRect;

	protected CCRect m_obRectInPixels;

	protected CCPoint m_obUnflippedOffsetPositionFromCenter;

	protected ccColor3B m_sColorUnmodified;

	protected bool m_bOpacityModifyRGB;

	protected bool m_bFlipX;

	protected bool m_bFlipY;

	public byte Opacity
	{
		get
		{
			return m_nOpacity;
		}
		set
		{
			m_nOpacity = value;
			if (m_bOpacityModifyRGB)
			{
				Color = m_sColorUnmodified;
			}
			updateColor();
		}
	}

	public ccColor3B Color
	{
		get
		{
			if (m_bOpacityModifyRGB)
			{
				return m_sColorUnmodified;
			}
			return m_sColor;
		}
		set
		{
			m_sColor = new ccColor3B(value.r, value.g, value.b);
			m_sColorUnmodified = new ccColor3B(value.r, value.g, value.b);
			if (m_bOpacityModifyRGB)
			{
				m_sColor.r = (byte)(value.r * m_nOpacity / 255);
				m_sColor.g = (byte)(value.g * m_nOpacity / 255);
				m_sColor.b = (byte)(value.b * m_nOpacity / 255);
			}
			updateColor();
		}
	}

	public virtual bool IsOpacityModifyRGB
	{
		get
		{
			return m_bOpacityModifyRGB;
		}
		set
		{
			ccColor3B sColor = m_sColor;
			m_bOpacityModifyRGB = value;
			m_sColor = sColor;
		}
	}

	public bool dirty
	{
		get
		{
			return m_bDirty;
		}
		set
		{
			m_bDirty = value;
		}
	}

	public ccV3F_C4B_T2F_Quad quad => m_sQuad;

	public bool rectRotated => m_bRectRotated;

	public int atlasIndex
	{
		get
		{
			return m_uAtlasIndex;
		}
		set
		{
			m_uAtlasIndex = value;
		}
	}

	public CCRect textureRect => m_obTextureRect;

	public bool IsUseBatchNode
	{
		get
		{
			return m_bUseBatchNode;
		}
		set
		{
			m_bUseBatchNode = value;
		}
	}

	public ccBlendFunc BlendFunc
	{
		get
		{
			return m_sBlendFunc;
		}
		set
		{
			m_sBlendFunc = value;
		}
	}

	public ccHonorParentTransform honorParentTransform
	{
		get
		{
			return m_eHonorParentTransform;
		}
		set
		{
			m_eHonorParentTransform = value;
		}
	}

	public CCPoint offsetPositionInPixels => m_obOffsetPositionInPixels;

	public override CCPoint position
	{
		get
		{
			return base.position;
		}
		set
		{
			base.position = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override CCPoint positionInPixels
	{
		get
		{
			return base.positionInPixels;
		}
		set
		{
			base.positionInPixels = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override float rotation
	{
		get
		{
			return base.rotation;
		}
		set
		{
			base.rotation = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override float skewX
	{
		get
		{
			return base.skewX;
		}
		set
		{
			base.skewX = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override float skewY
	{
		get
		{
			return base.skewY;
		}
		set
		{
			base.skewY = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override float scaleX
	{
		get
		{
			return base.scaleX;
		}
		set
		{
			base.scaleX = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override float scaleY
	{
		get
		{
			return base.scaleY;
		}
		set
		{
			base.scaleY = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override float scale
	{
		get
		{
			return base.scale;
		}
		set
		{
			base.scale = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override float vertexZ
	{
		get
		{
			return base.vertexZ;
		}
		set
		{
			base.vertexZ = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override CCPoint anchorPoint
	{
		get
		{
			return base.anchorPoint;
		}
		set
		{
			base.anchorPoint = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override bool isRelativeAnchorPoint
	{
		get
		{
			return base.isRelativeAnchorPoint;
		}
		set
		{
			base.isRelativeAnchorPoint = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public override bool visible
	{
		get
		{
			return base.visible;
		}
		set
		{
			base.visible = value;
			SET_DIRTY_RECURSIVELY();
		}
	}

	public bool IsFlipX
	{
		get
		{
			return m_bFlipX;
		}
		set
		{
			if (m_bFlipX != value)
			{
				m_bFlipX = value;
				setTextureRectInPixels(m_obRectInPixels, m_bRectRotated, m_tContentSizeInPixels);
			}
		}
	}

	public bool IsFlipY
	{
		get
		{
			return m_bFlipY;
		}
		set
		{
			if (m_bFlipY != value)
			{
				m_bFlipY = value;
				setTextureRectInPixels(m_obRectInPixels, m_bRectRotated, m_tContentSizeInPixels);
			}
		}
	}

	public virtual CCTexture2D Texture
	{
		get
		{
			return m_pobTexture;
		}
		set
		{
			m_pobTexture = value;
			updateBlendFunc();
		}
	}

	public CCSpriteFrame DisplayFrame
	{
		get
		{
			return CCSpriteFrame.frameWithTexture(m_pobTexture, m_obRectInPixels, m_bRectRotated, m_obUnflippedOffsetPositionFromCenter, m_tContentSizeInPixels);
		}
		set
		{
			m_obUnflippedOffsetPositionFromCenter = value.OffsetInPixels;
			CCTexture2D texture = value.Texture;
			if (texture != m_pobTexture)
			{
				Texture = texture;
			}
			m_bRectRotated = value.IsRotated;
			setTextureRectInPixels(value.RectInPixels, value.IsRotated, value.OriginalSizeInPixels);
		}
	}

	public CCSprite()
	{
		m_obOffsetPositionInPixels = new CCPoint();
		m_obRectInPixels = new CCRect();
		m_obUnflippedOffsetPositionFromCenter = new CCPoint();
	}

	public static CCSprite spriteWithTexture(CCTexture2D texture)
	{
		CCSprite cCSprite = new CCSprite();
		if (cCSprite != null && cCSprite.initWithTexture(texture))
		{
			return cCSprite;
		}
		cCSprite = null;
		return null;
	}

	public static CCSprite spriteWithTexture(CCTexture2D texture, CCRect rect)
	{
		CCSprite cCSprite = new CCSprite();
		if (cCSprite != null && cCSprite.initWithTexture(texture, rect))
		{
			return cCSprite;
		}
		cCSprite = null;
		return null;
	}

	public static CCSprite spriteWithTexture(CCTexture2D texture, CCRect rect, CCPoint offset)
	{
		return null;
	}

	public static CCSprite spriteWithSpriteFrame(CCSpriteFrame pSpriteFrame)
	{
		CCSprite cCSprite = new CCSprite();
		if (cCSprite != null && cCSprite.initWithSpriteFrame(pSpriteFrame))
		{
			return cCSprite;
		}
		return null;
	}

	public static CCSprite spriteWithSpriteFrameName(string pszSpriteFrameName)
	{
		CCSpriteFrame pSpriteFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszSpriteFrameName);
		_ = $"Invalid spriteFrameName: {pszSpriteFrameName}";
		return spriteWithSpriteFrame(pSpriteFrame);
	}

	public static CCSprite spriteWithFile(string fileName)
	{
		CCSprite cCSprite = new CCSprite();
		if (cCSprite.initWithFile(fileName))
		{
			return cCSprite;
		}
		return null;
	}

	public static CCSprite spriteWithFile(string fileName, CCRect rect)
	{
		CCSprite cCSprite = new CCSprite();
		if (cCSprite.initWithFile(fileName, rect))
		{
			return cCSprite;
		}
		return null;
	}

	public static CCSprite spriteWithBatchNode(CCSpriteBatchNode batchNode, CCRect rect)
	{
		CCSprite cCSprite = new CCSprite();
		if (cCSprite.initWithBatchNode(batchNode, rect))
		{
			return cCSprite;
		}
		return null;
	}

	public virtual bool init()
	{
		m_bDirty = (m_bRecursiveDirty = false);
		useSelfRender();
		m_bOpacityModifyRGB = true;
		m_nOpacity = byte.MaxValue;
		m_sColor = new ccColor3B(byte.MaxValue, byte.MaxValue, byte.MaxValue);
		m_sColorUnmodified = new ccColor3B(byte.MaxValue, byte.MaxValue, byte.MaxValue);
		m_sBlendFunc = new ccBlendFunc();
		m_sBlendFunc.src = ccMacros.CC_BLEND_SRC;
		m_sBlendFunc.dst = ccMacros.CC_BLEND_DST;
		Texture = null;
		m_sQuad = new ccV3F_C4B_T2F_Quad();
		m_bFlipX = (m_bFlipY = false);
		anchorPoint = CCPointExtension.ccp(0.5f, 0.5f);
		m_obOffsetPositionInPixels = new CCPoint();
		m_eHonorParentTransform = ccHonorParentTransform.CC_HONOR_PARENT_TRANSFORM_ALL;
		m_bHasChildren = false;
		ccColor4B colors = new ccColor4B(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		m_sQuad.bl.colors = colors;
		m_sQuad.br.colors = colors;
		m_sQuad.tl.colors = colors;
		m_sQuad.tr.colors = colors;
		setTextureRectInPixels(new CCRect(), rotated: false, new CCSize());
		return true;
	}

	// PC: View con la que se dibujo el sprite el frame anterior (desenfoque de movimiento por objeto).
	internal DemonDefencePC.MotionBlur.State pcBlur = new DemonDefencePC.MotionBlur.State { PrevFrame = int.MinValue };

	// PC: sombra del sprite de un fotograma a otro (gira suavemente con las luces).
	internal DemonDefencePC.ShadowState pcShadow;

	/// <summary>PC: rectangulo que ocupa de verdad la imagen dentro del sprite (sin el margen transparente del atlas).</summary>
	internal void pcVisibleRect(out float x0, out float y0, out float x1, out float y1)
	{
		x0 = m_obOffsetPositionInPixels.x;
		y0 = m_obOffsetPositionInPixels.y;
		x1 = x0 + m_obRectInPixels.size.width;
		y1 = y0 + m_obRectInPixels.size.height;
	}

	public override void draw()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		base.draw();
		CCApplication cCApplication = CCApplication.sharedApplication();
		bool flag = m_sBlendFunc.src != ccMacros.CC_BLEND_SRC || m_sBlendFunc.dst != ccMacros.CC_BLEND_DST;
		_ = ((DrawableGameComponent)cCApplication).GraphicsDevice.BlendState;
		if (flag)
		{
			((DrawableGameComponent)cCApplication).GraphicsDevice.BlendState = CachedBlend(m_sBlendFunc.src, m_sBlendFunc.dst);
		}
		if (Texture != null)
		{
			cCApplication.basicEffect.Texture = Texture.getTexture2D();
			cCApplication.basicEffect.TextureEnabled = true;
			cCApplication.basicEffect.Alpha = (float)(int)Opacity / 255f;
			if (DemonDefencePC.Camera25D.ShadowPass)
			{
				cCApplication.basicEffect.Alpha *= DemonDefencePC.Camera25D.ShadowOpacity;
			}
			cCApplication.basicEffect.VertexColorEnabled = true;
		}
		// PC: tinte de rebote de la iluminacion dinamica (solo sprites del tablero de batalla).
		bool lightTinted = DemonDefencePC.DynamicLighting.ApplySpriteTint(this, cCApplication.basicEffect);
		VertexPositionColorTexture[] vertices = m_sQuad.getVertices(ccDirectorProjection.kCCDirectorProjection3D);
		short[] indexes = m_sQuad.getIndexes(ccDirectorProjection.kCCDirectorProjection3D);
		// PC: estela de desenfoque de movimiento si el sprite se mueve rapido (solo en el tablero).
		DemonDefencePC.MotionBlur.DrawTrail(this, cCApplication.basicEffect, ((DrawableGameComponent)cCApplication).GraphicsDevice,
			vertices, indexes, ref pcBlur);
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>((PrimitiveType)0, vertices, 0, 4, indexes, 0, 2);
		}
		cCApplication.basicEffect.VertexColorEnabled = false;
		if (lightTinted)
		{
			cCApplication.basicEffect.DiffuseColor = Microsoft.Xna.Framework.Vector3.One;
		}
		if (flag)
		{
			((DrawableGameComponent)cCApplication).GraphicsDevice.BlendState = CachedBlend(ccMacros.CC_BLEND_SRC, ccMacros.CC_BLEND_DST);
		}
	}

	// PC: un BlendState por combinacion src/dst (los mismos valores que antes se creaban en cada draw).
	private static readonly System.Collections.Generic.Dictionary<long, BlendState> s_blendCache = new System.Collections.Generic.Dictionary<long, BlendState>();

	private static BlendState CachedBlend(int src, int dst)
	{
		long key = ((long)src << 32) | (uint)dst;
		if (!s_blendCache.TryGetValue(key, out BlendState state))
		{
			state = new BlendState();
			state.ColorSourceBlend = OGLES.GetXNABlend(src);
			state.AlphaSourceBlend = OGLES.GetXNABlend(src);
			state.ColorDestinationBlend = OGLES.GetXNABlend(dst);
			state.AlphaDestinationBlend = OGLES.GetXNABlend(dst);
			s_blendCache[key] = state;
		}
		return state;
	}

	public override void removeChild(CCNode child, bool cleanup)
	{
		if (m_bUseBatchNode)
		{
			m_pobBatchNode.removeSpriteFromAtlas((CCSprite)child);
		}
		base.removeChild(child, cleanup);
	}

	public override void removeAllChildrenWithCleanup(bool cleanup)
	{
		if (m_bUseBatchNode)
		{
			foreach (CCNode pChild in m_pChildren)
			{
				m_pobBatchNode.removeSpriteFromAtlas((CCSprite)pChild);
			}
		}
		base.removeAllChildrenWithCleanup(cleanup);
		m_bHasChildren = false;
	}

	public override void reorderChild(CCNode child, int zOrder)
	{
		if (zOrder != child.zOrder)
		{
			if (m_bUseBatchNode)
			{
				removeChild(child, cleanup: false);
				addChild(child, zOrder);
			}
			else
			{
				base.reorderChild(child, zOrder);
			}
		}
	}

	public override void addChild(CCNode child)
	{
		base.addChild(child);
	}

	public override void addChild(CCNode child, int zOrder)
	{
		base.addChild(child, zOrder);
	}

	public override void addChild(CCNode child, int zOrder, int tag)
	{
		base.addChild(child, zOrder, tag);
		if (m_bUseBatchNode)
		{
			int uIndex = m_pobBatchNode.atlasIndexForChild((CCSprite)child, zOrder);
			m_pobBatchNode.insertChild((CCSprite)child, uIndex);
		}
		m_bHasChildren = true;
	}

	public virtual void setDirtyRecursively(bool bValue)
	{
		m_bDirty = (m_bRecursiveDirty = bValue);
		if (!m_bHasChildren)
		{
			return;
		}
		foreach (CCNode pChild in m_pChildren)
		{
			((CCSprite)pChild).setDirtyRecursively(bValue: true);
		}
	}

	private void SET_DIRTY_RECURSIVELY()
	{
		if (m_bUseBatchNode)
		{
			m_bDirty = (m_bRecursiveDirty = true);
			if (m_bHasChildren)
			{
				setDirtyRecursively(bValue: true);
			}
		}
	}

	private void updateColor()
	{
		m_sQuad.bl.colors = new ccColor4B(m_sColor.r, m_sColor.g, m_sColor.b, m_nOpacity);
		m_sQuad.br.colors = new ccColor4B(m_sColor.r, m_sColor.g, m_sColor.b, m_nOpacity);
		m_sQuad.tl.colors = new ccColor4B(m_sColor.r, m_sColor.g, m_sColor.b, m_nOpacity);
		m_sQuad.tr.colors = new ccColor4B(m_sColor.r, m_sColor.g, m_sColor.b, m_nOpacity);
		if (m_bUseBatchNode)
		{
			if (m_uAtlasIndex != ccMacros.CCSpriteIndexNotInitialized)
			{
				m_pobTextureAtlas.updateQuad(m_sQuad, m_uAtlasIndex);
			}
			else
			{
				m_bDirty = true;
			}
		}
	}

	public bool initWithTexture(CCTexture2D texture)
	{
		if (texture == null)
		{
			throw new ArgumentNullException("texture", "Texture cannot be null");
		}
		CCRect cCRect = new CCRect();
		cCRect.size = texture.getContentSize();
		return initWithTexture(texture, cCRect);
	}

	public bool initWithTexture(CCTexture2D texture, CCRect rect)
	{
		if (texture == null)
		{
			throw new ArgumentNullException("texture", "Texture cannot be null");
		}
		init();
		Texture = texture;
		setTextureRect(rect);
		return true;
	}

	public bool initWithSpriteFrame(CCSpriteFrame pSpriteFrame)
	{
		if (pSpriteFrame == null)
		{
			throw new ArgumentNullException("pSpriteFrame", "SpriteFrame cannot be null");
		}
		bool result = initWithTexture(pSpriteFrame.Texture, pSpriteFrame.Rect);
		DisplayFrame = pSpriteFrame;
		return result;
	}

	public bool initWithSpriteFrameName(string spriteFrameName)
	{
		if (spriteFrameName == null)
		{
			throw new ArgumentNullException("spriteFrameName", "spriteFrameName cannot be null");
		}
		CCSpriteFrame pSpriteFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(spriteFrameName);
		return initWithSpriteFrame(pSpriteFrame);
	}

	public bool initWithFile(string fileName)
	{
		CCTexture2D cCTexture2D = CCTextureCache.sharedTextureCache().addImage(fileName);
		if (cCTexture2D != null)
		{
			CCRect cCRect = new CCRect();
			cCRect.size = cCTexture2D.getContentSize();
			return initWithTexture(cCTexture2D, cCRect);
		}
		return false;
	}

	public bool initWithFile(string fileName, CCRect rect)
	{
		CCTexture2D cCTexture2D = CCTextureCache.sharedTextureCache().addImage(fileName);
		if (cCTexture2D != null)
		{
			return initWithTexture(cCTexture2D, rect);
		}
		return false;
	}

	public bool initWithBatchNode(CCSpriteBatchNode batchNode, CCRect rect)
	{
		if (initWithTexture(batchNode.Texture, rect))
		{
			useBatchNode(batchNode);
			return true;
		}
		return false;
	}

	public bool initWithBatchNodeRectInPixels(CCSpriteBatchNode batchNode, CCRect rect)
	{
		if (initWithTexture(batchNode.Texture))
		{
			setTextureRectInPixels(rect, rotated: false, rect.size);
			useBatchNode(batchNode);
			return true;
		}
		return false;
	}

	public void updateTransform()
	{
		if (!m_bDirty)
		{
			return;
		}
		if (!m_bIsVisible)
		{
			m_sQuad.br.vertices = (m_sQuad.tl.vertices = (m_sQuad.tr.vertices = (m_sQuad.bl.vertices = new ccVertex3F(0f, 0f, 0f))));
			m_pobTextureAtlas.updateQuad(m_sQuad, m_uAtlasIndex);
			return;
		}
		CCAffineTransform cCAffineTransform;
		if (m_pParent == null || m_pParent == m_pobBatchNode)
		{
			float num = 0f - ccMacros.CC_DEGREES_TO_RADIANS(m_fRotation);
			float num2 = (float)Math.Cos(num);
			float num3 = (float)Math.Sin(num);
			cCAffineTransform = CCAffineTransform.CCAffineTransformMake(num2 * m_fScaleX, num3 * m_fScaleX, (0f - num3) * m_fScaleY, num2 * m_fScaleY, m_tPositionInPixels.x, m_tPositionInPixels.y);
			if (m_fSkewX > 0f || m_fSkewY > 0f)
			{
				CCAffineTransform t = CCAffineTransform.CCAffineTransformMake(1f, (float)Math.Tan(ccMacros.CC_DEGREES_TO_RADIANS(m_fSkewY)), (float)Math.Tan(ccMacros.CC_DEGREES_TO_RADIANS(m_fSkewX)), 1f, 0f, 0f);
				cCAffineTransform = CCAffineTransform.CCAffineTransformConcat(t, cCAffineTransform);
			}
			cCAffineTransform = CCAffineTransform.CCAffineTransformTranslate(cCAffineTransform, 0f - m_tAnchorPointInPixels.x, 0f - m_tAnchorPointInPixels.y);
		}
		else
		{
			cCAffineTransform = CCAffineTransform.CCAffineTransformMakeIdentity();
			ccHonorParentTransform ccHonorParentTransform2 = ccHonorParentTransform.CC_HONOR_PARENT_TRANSFORM_ALL;
			CCNode cCNode = this;
			while (cCNode != null && cCNode is CCSprite && cCNode != m_pobBatchNode)
			{
				transformValues_ transformValues_2 = new transformValues_();
				((CCSprite)cCNode).getTransformValues(transformValues_2);
				if (!transformValues_2.visible)
				{
					m_sQuad.br.vertices = (m_sQuad.tl.vertices = (m_sQuad.tr.vertices = (m_sQuad.bl.vertices = new ccVertex3F(0f, 0f, 0f))));
					m_pobTextureAtlas.updateQuad(m_sQuad, m_uAtlasIndex);
					m_bDirty = (m_bRecursiveDirty = false);
					return;
				}
				CCAffineTransform cCAffineTransform2 = CCAffineTransform.CCAffineTransformMakeIdentity();
				if (ccHonorParentTransform2 != 0)
				{
					cCAffineTransform2 = CCAffineTransform.CCAffineTransformTranslate(cCAffineTransform2, transformValues_2.pos.x, transformValues_2.pos.y);
				}
				if (ccHonorParentTransform2 != 0)
				{
					cCAffineTransform2 = CCAffineTransform.CCAffineTransformRotate(cCAffineTransform2, 0f - ccMacros.CC_DEGREES_TO_RADIANS(transformValues_2.rotation));
				}
				if (ccHonorParentTransform2 != 0)
				{
					CCAffineTransform t2 = CCAffineTransform.CCAffineTransformMake(1f, (float)Math.Tan(ccMacros.CC_DEGREES_TO_RADIANS(transformValues_2.skew.y)), (float)Math.Tan(ccMacros.CC_DEGREES_TO_RADIANS(transformValues_2.skew.x)), 1f, 0f, 0f);
					cCAffineTransform2 = CCAffineTransform.CCAffineTransformConcat(t2, cCAffineTransform2);
				}
				if (ccHonorParentTransform2 != 0)
				{
					cCAffineTransform2 = CCAffineTransform.CCAffineTransformScale(cCAffineTransform2, transformValues_2.scale.x, transformValues_2.scale.y);
				}
				cCAffineTransform2 = CCAffineTransform.CCAffineTransformTranslate(cCAffineTransform2, 0f - transformValues_2.ap.x, 0f - transformValues_2.ap.y);
				cCAffineTransform = CCAffineTransform.CCAffineTransformConcat(cCAffineTransform, cCAffineTransform2);
				ccHonorParentTransform2 = ((CCSprite)cCNode).honorParentTransform;
				cCNode = cCNode.parent;
			}
		}
		CCSize size = m_obRectInPixels.size;
		float x = m_obOffsetPositionInPixels.x;
		float y = m_obOffsetPositionInPixels.y;
		float num4 = x + size.width;
		float num5 = y + size.height;
		float tx = cCAffineTransform.tx;
		float ty = cCAffineTransform.ty;
		float a = cCAffineTransform.a;
		float b = cCAffineTransform.b;
		float d = cCAffineTransform.d;
		float num6 = 0f - cCAffineTransform.c;
		float num7 = x * a - y * num6 + tx;
		float num8 = x * b + y * d + ty;
		float num9 = num4 * a - y * num6 + tx;
		float num10 = num4 * b + y * d + ty;
		float num11 = num4 * a - num5 * num6 + tx;
		float num12 = num4 * b + num5 * d + ty;
		float num13 = x * a - num5 * num6 + tx;
		float num14 = x * b + num5 * d + ty;
		m_sQuad.bl.vertices = new ccVertex3F(num7, num8, m_fVertexZ);
		m_sQuad.br.vertices = new ccVertex3F(num9, num10, m_fVertexZ);
		m_sQuad.tl.vertices = new ccVertex3F(num13, num14, m_fVertexZ);
		m_sQuad.tr.vertices = new ccVertex3F(num11, num12, m_fVertexZ);
		m_pobTextureAtlas.updateQuad(m_sQuad, m_uAtlasIndex);
		m_bDirty = (m_bRecursiveDirty = false);
	}

	public void useSelfRender()
	{
		m_uAtlasIndex = ccMacros.CCSpriteIndexNotInitialized;
		m_bUseBatchNode = false;
		m_pobTextureAtlas = null;
		m_pobBatchNode = null;
		m_bDirty = (m_bRecursiveDirty = false);
		float num = 0f + m_obOffsetPositionInPixels.x;
		float num2 = 0f + m_obOffsetPositionInPixels.y;
		float x = num + m_obRectInPixels.size.width;
		float y = num2 + m_obRectInPixels.size.height;
		m_sQuad.bl.vertices = ccTypes.vertex3(num, num2, 0f);
		m_sQuad.br.vertices = ccTypes.vertex3(x, num2, 0f);
		m_sQuad.tl.vertices = ccTypes.vertex3(num, y, 0f);
		m_sQuad.tr.vertices = ccTypes.vertex3(x, y, 0f);
	}

	public void setTextureRect(CCRect rect)
	{
		CCRect cCRect = ccMacros.CC_RECT_POINTS_TO_PIXELS(rect);
		m_obTextureRect = rect;
		setTextureRectInPixels(cCRect, rotated: false, cCRect.size);
	}

	public void setTextureRectInPixels(CCRect rect, bool rotated, CCSize size)
	{
		m_obRectInPixels = rect;
		m_obRect = ccMacros.CC_RECT_PIXELS_TO_POINTS(rect);
		m_bRectRotated = rotated;
		contentSizeInPixels = size;
		updateTextureCoords(m_obRectInPixels);
		CCPoint obUnflippedOffsetPositionFromCenter = m_obUnflippedOffsetPositionFromCenter;
		if (m_bFlipX)
		{
			obUnflippedOffsetPositionFromCenter.x = 0f - obUnflippedOffsetPositionFromCenter.x;
		}
		if (m_bFlipY)
		{
			obUnflippedOffsetPositionFromCenter.y = 0f - obUnflippedOffsetPositionFromCenter.y;
		}
		m_obOffsetPositionInPixels.x = obUnflippedOffsetPositionFromCenter.x + (m_tContentSizeInPixels.width - m_obRectInPixels.size.width) / 2f;
		m_obOffsetPositionInPixels.y = obUnflippedOffsetPositionFromCenter.y + (m_tContentSizeInPixels.height - m_obRectInPixels.size.height) / 2f;
		if (m_bUseBatchNode)
		{
			m_bDirty = true;
			return;
		}
		float num = 0f + m_obOffsetPositionInPixels.x;
		float num2 = 0f + m_obOffsetPositionInPixels.y;
		float x = num + m_obRectInPixels.size.width;
		float y = num2 + m_obRectInPixels.size.height;
		m_sQuad.bl.vertices = ccTypes.vertex3(num, num2, 0f);
		m_sQuad.br.vertices = ccTypes.vertex3(x, num2, 0f);
		m_sQuad.tl.vertices = ccTypes.vertex3(num, y, 0f);
		m_sQuad.tr.vertices = ccTypes.vertex3(x, y, 0f);
	}

	public void useBatchNode(CCSpriteBatchNode batchNode)
	{
		m_bUseBatchNode = true;
		m_pobTextureAtlas = batchNode.TextureAtlas;
		m_pobBatchNode = batchNode;
	}

	public bool isFrameDisplayed(CCSpriteFrame pFrame)
	{
		CCRect rect = pFrame.Rect;
		if (CCRect.CCRectEqualToRect(rect, m_obRect))
		{
			return pFrame.Texture.Name == m_pobTexture.Name;
		}
		return false;
	}

	public void setDisplayFrameWithAnimationName(string animationName, int frameIndex)
	{
		CCAnimation cCAnimation = CCAnimationCache.sharedAnimationCache().animationByName(animationName);
		CCSpriteFrame displayFrame = cCAnimation.getFrames()[frameIndex];
		DisplayFrame = displayFrame;
	}

	protected void updateTextureCoords(CCRect rect)
	{
		CCTexture2D cCTexture2D = (m_bUsesBatchNode ? m_pobTextureAtlas.Texture : m_pobTexture);
		if (cCTexture2D == null)
		{
			return;
		}
		float num = cCTexture2D.PixelsWide;
		float num2 = cCTexture2D.PixelsHigh;
		if (m_bRectRotated)
		{
			float x = rect.origin.x / num;
			float y = x + rect.size.height / num;
			float x2 = rect.origin.y / num2;
			float y2 = x2 + rect.size.width / num2;
			if (m_bFlipX)
			{
				ccMacros.CC_SWAP(ref x2, ref y2);
			}
			if (m_bFlipY)
			{
				ccMacros.CC_SWAP(ref x, ref y);
			}
			m_sQuad.bl.texCoords.u = x;
			m_sQuad.bl.texCoords.v = x2;
			m_sQuad.br.texCoords.u = x;
			m_sQuad.br.texCoords.v = y2;
			m_sQuad.tl.texCoords.u = y;
			m_sQuad.tl.texCoords.v = x2;
			m_sQuad.tr.texCoords.u = y;
			m_sQuad.tr.texCoords.v = y2;
		}
		else
		{
			float x = rect.origin.x / num;
			float y = x + rect.size.width / num;
			float x2 = rect.origin.y / num2;
			float y2 = x2 + rect.size.height / num2;
			if (m_bFlipX)
			{
				ccMacros.CC_SWAP(ref x, ref y);
			}
			if (m_bFlipY)
			{
				ccMacros.CC_SWAP(ref x2, ref y2);
			}
			m_sQuad.bl.texCoords.u = x;
			m_sQuad.bl.texCoords.v = y2;
			m_sQuad.br.texCoords.u = y;
			m_sQuad.br.texCoords.v = y2;
			m_sQuad.tl.texCoords.u = x;
			m_sQuad.tl.texCoords.v = x2;
			m_sQuad.tr.texCoords.u = y;
			m_sQuad.tr.texCoords.v = x2;
		}
	}

	protected void updateBlendFunc()
	{
		if (m_pobTexture == null || !m_pobTexture.HasPremultipliedAlpha)
		{
			m_sBlendFunc.src = 770;
			m_sBlendFunc.dst = 771;
			IsOpacityModifyRGB = false;
		}
		else
		{
			m_sBlendFunc.src = ccMacros.CC_BLEND_SRC;
			m_sBlendFunc.dst = ccMacros.CC_BLEND_DST;
			IsOpacityModifyRGB = true;
		}
	}

	protected void getTransformValues(transformValues_ tv)
	{
		tv.pos = m_tPositionInPixels;
		tv.scale.x = m_fScaleX;
		tv.scale.y = m_fScaleY;
		tv.rotation = m_fRotation;
		tv.skew.x = m_fSkewX;
		tv.skew.y = m_fSkewY;
		tv.ap = m_tAnchorPointInPixels;
		tv.visible = m_bIsVisible;
	}
}
