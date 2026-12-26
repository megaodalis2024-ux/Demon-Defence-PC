using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace cocos2d;

public class CCSpriteBatchNode : CCNode, ICCTextureProtocol, ICCBlendProtocol
{
	private const int defaultCapacity = 29;

	protected CCTextureAtlas m_pobTextureAtlas;

	protected ccBlendFunc m_blendFunc = new ccBlendFunc();

	protected List<CCSprite> m_pobDescendants;

	public CCTextureAtlas TextureAtlas
	{
		get
		{
			return m_pobTextureAtlas;
		}
		set
		{
			if (value != m_pobTextureAtlas)
			{
				m_pobTextureAtlas = value;
			}
		}
	}

	public ccBlendFunc BlendFunc
	{
		get
		{
			return m_blendFunc;
		}
		set
		{
			m_blendFunc = value;
		}
	}

	public List<CCSprite> Descendants => m_pobDescendants;

	public virtual CCTexture2D Texture
	{
		get
		{
			return m_pobTextureAtlas.Texture;
		}
		set
		{
			m_pobTextureAtlas.Texture = value;
			updateBlendFunc();
		}
	}

	public static CCSpriteBatchNode batchNodeWithTexture(CCTexture2D tex)
	{
		CCSpriteBatchNode cCSpriteBatchNode = new CCSpriteBatchNode();
		cCSpriteBatchNode.initWithTexture(tex, 29);
		return cCSpriteBatchNode;
	}

	public static CCSpriteBatchNode batchNodeWithTexture(CCTexture2D tex, int capacity)
	{
		CCSpriteBatchNode cCSpriteBatchNode = new CCSpriteBatchNode();
		cCSpriteBatchNode.initWithTexture(tex, capacity);
		return cCSpriteBatchNode;
	}

	public static CCSpriteBatchNode batchNodeWithFile(string fileImage)
	{
		CCSpriteBatchNode cCSpriteBatchNode = new CCSpriteBatchNode();
		cCSpriteBatchNode.initWithFile(fileImage, 29);
		return cCSpriteBatchNode;
	}

	public static CCSpriteBatchNode batchNodeWithFile(string fileImage, int capacity)
	{
		CCSpriteBatchNode cCSpriteBatchNode = new CCSpriteBatchNode();
		cCSpriteBatchNode.initWithFile(fileImage, capacity);
		return cCSpriteBatchNode;
	}

	public bool initWithFile(string fileImage, int capacity)
	{
		CCTexture2D tex = CCTextureCache.sharedTextureCache().addImage(fileImage);
		return initWithTexture(tex, capacity);
	}

	public bool initWithTexture(CCTexture2D tex, int capacity)
	{
		m_blendFunc.src = 1;
		m_blendFunc.dst = 771;
		m_pobTextureAtlas = new CCTextureAtlas();
		m_pobTextureAtlas.initWithTexture(tex, capacity);
		updateBlendFunc();
		contentSize = tex.getContentSize();
		m_pChildren = new List<CCNode>();
		m_pobDescendants = new List<CCSprite>();
		return true;
	}

	private void updateBlendFunc()
	{
		if (!m_pobTextureAtlas.Texture.HasPremultipliedAlpha)
		{
			m_blendFunc.src = 770;
			m_blendFunc.dst = 771;
		}
	}

	public void increaseAtlasCapacity()
	{
		int newCapacity = (m_pobTextureAtlas.Capacity + 1) * 4 / 3;
		CCLog.Log($"cocos2d: CCSpriteBatchNode: resizing TextureAtlas capacity from [{(long)m_pobTextureAtlas.Capacity}] to [{(long)m_pobTextureAtlas.Capacity}].");
		if (!m_pobTextureAtlas.resizeCapacity(newCapacity))
		{
			CCLog.Log("cocos2d: WARNING: Not enough memory to resize the atlas");
		}
	}

	public void removeChildAtIndex(int index, bool doCleanup)
	{
		if (index >= 0 && index < m_pChildren.Count)
		{
			removeChild((CCSprite)m_pChildren[index], doCleanup);
		}
	}

	public void insertChild(CCSprite pobSprite, int uIndex)
	{
		pobSprite.useBatchNode(this);
		pobSprite.atlasIndex = uIndex;
		pobSprite.dirty = true;
		if (m_pobTextureAtlas.TotalQuads == m_pobTextureAtlas.Capacity)
		{
			increaseAtlasCapacity();
		}
		ccV3F_C4B_T2F_Quad quad = pobSprite.quad;
		m_pobTextureAtlas.insertQuad(quad, uIndex);
		m_pobDescendants.Insert(uIndex, pobSprite);
		uint num = 0u;
		if (m_pobDescendants != null && m_pobDescendants.Count > 0)
		{
			for (int i = 0; i < m_pobDescendants.Count; i++)
			{
				CCObject cCObject = m_pobDescendants[i];
				if (cCObject is CCSprite cCSprite)
				{
					if (num > uIndex)
					{
						cCSprite.atlasIndex++;
					}
					num++;
				}
			}
		}
		List<CCNode> list = pobSprite.children;
		if (list == null || list.Count <= 0)
		{
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			CCObject cCObject2 = list[j];
			if (cCObject2 is CCSprite cCSprite2)
			{
				uIndex = atlasIndexForChild(cCSprite2, cCSprite2.zOrder);
				insertChild(cCSprite2, uIndex);
			}
		}
	}

	public void removeSpriteFromAtlas(CCSprite pobSprite)
	{
		m_pobTextureAtlas.removeQuadAtIndex(pobSprite.atlasIndex);
		pobSprite.useSelfRender();
		uint num = (uint)m_pobDescendants.IndexOf(pobSprite);
		if (num != uint.MaxValue)
		{
			m_pobDescendants.RemoveAt((int)num);
			for (int count = m_pobDescendants.Count; num < count; num++)
			{
				m_pobDescendants[(int)num].atlasIndex--;
			}
		}
		List<CCNode> list = pobSprite.children;
		if (list == null || list.Count <= 0)
		{
			return;
		}
		CCObject cCObject = null;
		for (int i = 0; i < list.Count; i++)
		{
			cCObject = list[i];
			if (cCObject is CCSprite pobSprite2)
			{
				removeSpriteFromAtlas(pobSprite2);
			}
		}
	}

	public int rebuildIndexInOrder(CCSprite pobParent, int uIndex)
	{
		List<CCNode> list = pobParent.children;
		if (list != null && list.Count > 0)
		{
			CCObject cCObject = null;
			for (int i = 0; i < list.Count; i++)
			{
				cCObject = list[i];
				if (cCObject is CCSprite { zOrder: <0 } cCSprite)
				{
					uIndex = rebuildIndexInOrder(cCSprite, uIndex);
				}
			}
		}
		if (!pobParent.Equals(this))
		{
			pobParent.atlasIndex = uIndex;
			uIndex++;
		}
		if (list != null && list.Count > 0)
		{
			CCObject cCObject2 = null;
			for (int j = 0; j < list.Count; j++)
			{
				cCObject2 = list[j];
				if (cCObject2 is CCSprite { zOrder: >=0 } cCSprite2)
				{
					uIndex = rebuildIndexInOrder(cCSprite2, uIndex);
				}
			}
		}
		return uIndex;
	}

	public int highestAtlasIndexInChild(CCSprite pSprite)
	{
		List<CCNode> list = pSprite.children;
		if (list != null || list.Count == 0)
		{
			return pSprite.atlasIndex;
		}
		return highestAtlasIndexInChild(list.Last() as CCSprite);
	}

	public int lowestAtlasIndexInChild(CCSprite pSprite)
	{
		List<CCNode> list = pSprite.children;
		if (list != null || list.Count == 0)
		{
			return pSprite.atlasIndex;
		}
		return lowestAtlasIndexInChild(list[0] as CCSprite);
	}

	public int atlasIndexForChild(CCSprite pobSprite, int nZ)
	{
		List<CCNode> list = pobSprite.parent.children;
		uint num = (uint)list.IndexOf(pobSprite);
		bool flag = pobSprite.parent is CCSpriteBatchNode;
		CCSprite cCSprite = null;
		if (num != 0 && num < uint.MaxValue)
		{
			cCSprite = list[(int)(num - 1)] as CCSprite;
		}
		if (flag)
		{
			if (num == 0)
			{
				return 0;
			}
			return highestAtlasIndexInChild(cCSprite) + 1;
		}
		if (num == 0)
		{
			if (!(pobSprite.parent is CCSprite cCSprite2))
			{
				return 0;
			}
			if (nZ < 0)
			{
				return cCSprite2.atlasIndex;
			}
			return cCSprite2.atlasIndex + 1;
		}
		if ((cCSprite.zOrder < 0 && nZ < 0) || (cCSprite.zOrder >= 0 && nZ >= 0))
		{
			return highestAtlasIndexInChild(cCSprite) + 1;
		}
		CCSprite cCSprite3 = pobSprite.parent as CCSprite;
		return cCSprite3.atlasIndex + 1;
	}

	public override void visit()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (m_bIsVisible)
		{
			transform();
			draw();
			CCApplication.sharedApplication().basicEffect.World = CCApplication.sharedApplication().basicEffect.World * Matrix.Invert(m_tCCNodeTransform);
			m_tCCNodeTransform = Matrix.Identity;
		}
	}

	public override void addChild(CCNode child, int zOrder, int tag)
	{
		if (child is CCSprite pobSprite)
		{
			base.addChild(child, zOrder, tag);
			int uIndex = atlasIndexForChild(pobSprite, zOrder);
			insertChild(pobSprite, uIndex);
		}
	}

	public override void reorderChild(CCNode child, int zOrder)
	{
		if (zOrder != child.zOrder)
		{
			removeChild((CCSprite)child, cleanup: false);
			addChild(child, zOrder);
		}
	}

	public override void removeChild(CCNode child, bool cleanup)
	{
		if (child is CCSprite cCSprite)
		{
			removeSpriteFromAtlas(cCSprite);
			base.removeChild(cCSprite, cleanup);
		}
	}

	public override void removeAllChildrenWithCleanup(bool cleanup)
	{
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			CCObject cCObject = null;
			for (int i = 0; i < m_pChildren.Count; i++)
			{
				cCObject = m_pChildren[i];
				if (cCObject is CCSprite pobSprite)
				{
					removeSpriteFromAtlas(pobSprite);
				}
			}
		}
		base.removeAllChildrenWithCleanup(cleanup);
		m_pobDescendants.Clear();
		m_pobTextureAtlas.removeAllQuads();
	}

	public override void draw()
	{
		base.draw();
		if (m_pobTextureAtlas.TotalQuads == 0)
		{
			return;
		}
		if (m_pobDescendants != null && m_pobDescendants.Count > 0)
		{
			foreach (CCSprite pobDescendant in m_pobDescendants)
			{
				pobDescendant.updateTransform();
			}
		}
		m_pobTextureAtlas.drawQuads();
	}

	protected void addQuadFromSprite(CCSprite sprite, int index)
	{
		while (index >= m_pobTextureAtlas.Capacity || m_pobTextureAtlas.Capacity == m_pobTextureAtlas.TotalQuads)
		{
			increaseAtlasCapacity();
		}
		sprite.useBatchNode(this);
		sprite.atlasIndex = index;
		_ = -901;
		ccV3F_C4B_T2F_Quad quad = sprite.quad;
		m_pobTextureAtlas.insertQuad(quad, index);
		sprite.dirty = true;
		sprite.updateTransform();
	}

	protected CCSpriteBatchNode addSpriteWithoutQuad(CCSprite child, int z, int aTag)
	{
		child.atlasIndex = z;
		int num = 0;
		if (m_pobDescendants != null && m_pobDescendants.Count > 0)
		{
			CCObject cCObject = null;
			for (int i = 0; i < m_pobDescendants.Count; i++)
			{
				cCObject = m_pobDescendants[num];
				if (cCObject is CCSprite cCSprite && cCSprite.atlasIndex >= z)
				{
					num++;
				}
			}
		}
		m_pobDescendants.Insert(num, child);
		base.addChild(child, z, aTag);
		return this;
	}
}
