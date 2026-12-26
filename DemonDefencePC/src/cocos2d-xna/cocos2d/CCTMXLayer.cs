using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCTMXLayer : CCSpriteBatchNode
{
	protected CCSize m_tLayerSize;

	protected CCSize m_tMapTileSize;

	protected int[] m_pTiles;

	protected CCTMXTilesetInfo m_pTileSet;

	protected CCTMXOrientatio m_uLayerOrientation;

	protected Dictionary<string, string> m_pProperties;

	protected string m_sLayerName;

	protected byte m_cOpacity;

	protected int m_uMinGID;

	protected int m_uMaxGID;

	protected int m_nVertexZvalue;

	protected bool m_bUseAutomaticVertexZ;

	protected float m_fAlphaFuncValue;

	protected CCSprite m_pReusedTile;

	protected ccCArray m_pAtlasIndexArray;

	protected float m_fContentScaleFactor;

	public CCSize LayerSize
	{
		get
		{
			return m_tLayerSize;
		}
		set
		{
			m_tLayerSize = value;
		}
	}

	public CCSize MapTileSize
	{
		get
		{
			return m_tMapTileSize;
		}
		set
		{
			m_tMapTileSize = value;
		}
	}

	public int[] Tiles
	{
		get
		{
			return m_pTiles;
		}
		set
		{
			m_pTiles = value;
		}
	}

	public virtual CCTMXTilesetInfo TileSet
	{
		get
		{
			return m_pTileSet;
		}
		set
		{
			m_pTileSet = value;
		}
	}

	public CCTMXOrientatio LayerOrientation
	{
		get
		{
			return m_uLayerOrientation;
		}
		set
		{
			m_uLayerOrientation = value;
		}
	}

	public Dictionary<string, string> Properties
	{
		get
		{
			return m_pProperties;
		}
		set
		{
			m_pProperties = value;
		}
	}

	public string LayerName
	{
		get
		{
			return m_sLayerName;
		}
		set
		{
			m_sLayerName = value;
		}
	}

	public static CCTMXLayer layerWithTilesetInfo(CCTMXTilesetInfo tilesetInfo, CCTMXLayerInfo layerInfo, CCTMXMapInfo mapInfo)
	{
		CCTMXLayer cCTMXLayer = new CCTMXLayer();
		if (cCTMXLayer.initWithTilesetInfo(tilesetInfo, layerInfo, mapInfo))
		{
			return cCTMXLayer;
		}
		return null;
	}

	public bool initWithTilesetInfo(CCTMXTilesetInfo tilesetInfo, CCTMXLayerInfo layerInfo, CCTMXMapInfo mapInfo)
	{
		CCSize tLayerSize = layerInfo.m_tLayerSize;
		float num = tLayerSize.width * tLayerSize.height;
		float num2 = num * 0.35f + 1f;
		CCTexture2D tex = null;
		if (tilesetInfo != null)
		{
			tex = CCTextureCache.sharedTextureCache().addImage(tilesetInfo.m_sSourceImage);
		}
		if (initWithTexture(tex, (int)num2))
		{
			m_sLayerName = layerInfo.m_sName;
			m_tLayerSize = layerInfo.m_tLayerSize;
			m_pTiles = layerInfo.m_pTiles;
			m_uMinGID = layerInfo.m_uMinGID;
			m_uMaxGID = layerInfo.m_uMaxGID;
			m_cOpacity = layerInfo.m_cOpacity;
			m_pProperties = layerInfo.Properties;
			m_fContentScaleFactor = CCDirector.sharedDirector().ContentScaleFactor;
			m_pTileSet = tilesetInfo;
			m_tMapTileSize = mapInfo.TileSize;
			m_uLayerOrientation = (CCTMXOrientatio)mapInfo.Orientation;
			CCPoint cCPoint = calculateLayerOffset(layerInfo.m_tOffset);
			position = cCPoint;
			m_pAtlasIndexArray = ccCArray.ccCArrayNew((int)num);
			contentSizeInPixels = new CCSize(m_tLayerSize.width * m_tMapTileSize.width, m_tLayerSize.height * m_tMapTileSize.height);
			m_tMapTileSize.width /= m_fContentScaleFactor;
			m_tMapTileSize.height /= m_fContentScaleFactor;
			m_bUseAutomaticVertexZ = false;
			m_nVertexZvalue = 0;
			m_fAlphaFuncValue = 0f;
			return true;
		}
		return false;
	}

	public void releaseMap()
	{
		if (m_pTiles != null)
		{
			m_pTiles = null;
		}
		if (m_pAtlasIndexArray != null)
		{
			m_pAtlasIndexArray = null;
		}
	}

	public CCSprite tileAt(CCPoint pos)
	{
		CCSprite cCSprite = null;
		int num = tileGIDAt(pos);
		if (num != 0)
		{
			int num2 = (int)(pos.x + pos.y * m_tLayerSize.width);
			cCSprite = (CCSprite)getChildByTag(num2);
			if (cCSprite == null)
			{
				CCRect cCRect = m_pTileSet.rectForGID(num);
				cCRect = new CCRect(cCRect.origin.x / m_fContentScaleFactor, cCRect.origin.y / m_fContentScaleFactor, cCRect.size.width / m_fContentScaleFactor, cCRect.size.height / m_fContentScaleFactor);
				cCSprite = new CCSprite();
				cCSprite.initWithBatchNode(this, cCRect);
				cCSprite.position = positionAt(pos);
				cCSprite.vertexZ = vertexZForPos(pos);
				cCSprite.anchorPoint = new CCPoint(0f, 0f);
				cCSprite.Opacity = m_cOpacity;
				int z = atlasIndexForExistantZ(num2);
				addSpriteWithoutQuad(cCSprite, z, num2);
			}
		}
		return cCSprite;
	}

	public int tileGIDAt(CCPoint pos)
	{
		int num = (int)(pos.x + pos.y * m_tLayerSize.width);
		return m_pTiles[num];
	}

	public void setTileGID(int gid, CCPoint pos)
	{
		int num = tileGIDAt(pos);
		if (num == gid)
		{
			return;
		}
		if (gid == 0)
		{
			removeTileAt(pos);
			return;
		}
		if (num == 0)
		{
			insertTileForGID(gid, pos);
			return;
		}
		int num2 = (int)(pos.x + pos.y * m_tLayerSize.width);
		CCSprite cCSprite = (CCSprite)getChildByTag(num2);
		if (cCSprite != null)
		{
			CCRect cCRect = m_pTileSet.rectForGID(gid);
			cCRect = new CCRect(cCRect.origin.x / m_fContentScaleFactor, cCRect.origin.y / m_fContentScaleFactor, cCRect.size.width / m_fContentScaleFactor, cCRect.size.height / m_fContentScaleFactor);
			cCSprite.setTextureRectInPixels(cCRect, rotated: false, cCRect.size);
			m_pTiles[num2] = gid;
		}
		else
		{
			updateTileForGID(gid, pos);
		}
	}

	public void removeTileAt(CCPoint pos)
	{
		if (tileGIDAt(pos) == 0)
		{
			return;
		}
		int num = (int)(pos.x + pos.y * m_tLayerSize.width);
		int num2 = atlasIndexForExistantZ(num);
		m_pTiles[num] = 0;
		ccCArray.ccCArrayRemoveValueAtIndex(m_pAtlasIndexArray, num2);
		CCSprite cCSprite = (CCSprite)getChildByTag(num);
		if (cCSprite != null)
		{
			base.removeChild(cCSprite, cleanup: true);
			return;
		}
		m_pobTextureAtlas.removeQuadAtIndex(num2);
		if (m_pChildren == null || m_pChildren.Count <= 0)
		{
			return;
		}
		CCObject cCObject = null;
		for (int i = 0; i < m_pChildren.Count; i++)
		{
			CCSprite cCSprite2 = (CCSprite)cCObject;
			if (cCSprite2 != null)
			{
				int atlasIndex = cCSprite2.atlasIndex;
				if (atlasIndex >= num2)
				{
					cCSprite2.atlasIndex = atlasIndex - 1;
				}
			}
		}
	}

	public CCPoint positionAt(CCPoint pos)
	{
		CCPoint result = new CCPoint(0f, 0f);
		switch (m_uLayerOrientation)
		{
		case CCTMXOrientatio.CCTMXOrientationOrtho:
			result = positionForOrthoAt(pos);
			break;
		case CCTMXOrientatio.CCTMXOrientationIso:
			result = positionForIsoAt(pos);
			break;
		case CCTMXOrientatio.CCTMXOrientationHex:
			result = positionForHexAt(pos);
			break;
		}
		return result;
	}

	public string propertyNamed(string propertyName)
	{
		return m_pProperties[propertyName];
	}

	public void setupTiles()
	{
		m_pTileSet.m_tImageSize = m_pobTextureAtlas.Texture.ContentSizeInPixels;
		for (int i = 0; (float)i < m_tLayerSize.height; i++)
		{
			for (int j = 0; (float)j < m_tLayerSize.width; j++)
			{
				int num = (int)((float)j + m_tLayerSize.width * (float)i);
				int num2 = m_pTiles[num];
				if (num2 != 0)
				{
					appendTileForGID(num2, new CCPoint(j, i));
					m_uMinGID = Math.Min(num2, m_uMinGID);
					m_uMaxGID = Math.Max(num2, m_uMaxGID);
				}
			}
		}
	}

	public override void addChild(CCNode child, int zOrder, int tag)
	{
		base.addChild(child, zOrder, tag);
	}

	public override void removeChild(CCNode child, bool cleanup)
	{
		if (child is CCSprite { atlasIndex: var atlasIndex })
		{
			int num = m_pAtlasIndexArray.arr[atlasIndex];
			m_pTiles[num] = 0;
			ccCArray.ccCArrayRemoveValueAtIndex(m_pAtlasIndexArray, atlasIndex);
		}
	}

	private CCPoint positionForIsoAt(CCPoint pos)
	{
		return new CCPoint(m_tMapTileSize.width / 2f * (m_tLayerSize.width + pos.x - pos.y - 1f), m_tMapTileSize.height / 2f * (m_tLayerSize.height * 2f - pos.x - pos.y - 2f));
	}

	private CCPoint positionForOrthoAt(CCPoint pos)
	{
		return new CCPoint(pos.x * m_tMapTileSize.width, (m_tLayerSize.height - pos.y - 1f) * m_tMapTileSize.height);
	}

	private CCPoint positionForHexAt(CCPoint pos)
	{
		float num = 0f;
		if ((int)pos.x % 2 == 1)
		{
			num = (0f - m_tMapTileSize.height) / 2f;
		}
		return new CCPoint(pos.x * m_tMapTileSize.width * 3f / 4f, (m_tLayerSize.height - pos.y - 1f) * m_tMapTileSize.height + num);
	}

	private CCPoint calculateLayerOffset(CCPoint pos)
	{
		CCPoint result = new CCPoint(0f, 0f);
		switch (m_uLayerOrientation)
		{
		case CCTMXOrientatio.CCTMXOrientationOrtho:
			result = new CCPoint(pos.x * m_tMapTileSize.width, (0f - pos.y) * m_tMapTileSize.height);
			break;
		case CCTMXOrientatio.CCTMXOrientationIso:
			result = new CCPoint(m_tMapTileSize.width / 2f * (pos.x - pos.y), m_tMapTileSize.height / 2f * (0f - pos.x - pos.y));
			break;
		}
		return result;
	}

	private CCSprite appendTileForGID(int gid, CCPoint pos)
	{
		CCRect cCRect = m_pTileSet.rectForGID(gid);
		cCRect = new CCRect(cCRect.origin.x / m_fContentScaleFactor, cCRect.origin.y / m_fContentScaleFactor, cCRect.size.width / m_fContentScaleFactor, cCRect.size.height / m_fContentScaleFactor);
		int value = (int)(pos.x + pos.y * m_tLayerSize.width);
		if (m_pReusedTile == null)
		{
			m_pReusedTile = new CCSprite();
			m_pReusedTile.initWithBatchNode(this, cCRect);
		}
		else
		{
			m_pReusedTile = new CCSprite();
			m_pReusedTile.initWithBatchNode(this, cCRect);
		}
		m_pReusedTile.position = positionAt(pos);
		m_pReusedTile.vertexZ = vertexZForPos(pos);
		m_pReusedTile.anchorPoint = new CCPoint(0f, 0f);
		m_pReusedTile.Opacity = byte.MaxValue;
		int num = m_pAtlasIndexArray.num;
		addQuadFromSprite(m_pReusedTile, num);
		ccCArray.ccCArrayInsertValueAtIndex(m_pAtlasIndexArray, value, num);
		return m_pReusedTile;
	}

	private CCSprite insertTileForGID(int gid, CCPoint pos)
	{
		CCRect cCRect = m_pTileSet.rectForGID(gid);
		cCRect = new CCRect(cCRect.origin.x / m_fContentScaleFactor, cCRect.origin.y / m_fContentScaleFactor, cCRect.size.width / m_fContentScaleFactor, cCRect.size.height / m_fContentScaleFactor);
		int num = (int)(pos.x + pos.y * m_tLayerSize.width);
		if (m_pReusedTile == null)
		{
			m_pReusedTile = new CCSprite();
			m_pReusedTile.initWithBatchNode(this, cCRect);
		}
		else
		{
			m_pReusedTile = new CCSprite();
			m_pReusedTile.initWithBatchNode(this, cCRect);
		}
		m_pReusedTile.positionInPixels = positionAt(pos);
		m_pReusedTile.vertexZ = vertexZForPos(pos);
		m_pReusedTile.anchorPoint = new CCPoint(0f, 0f);
		m_pReusedTile.Opacity = m_cOpacity;
		int num2 = atlasIndexForNewZ(num);
		addQuadFromSprite(m_pReusedTile, num2);
		ccCArray.ccCArrayInsertValueAtIndex(m_pAtlasIndexArray, num, num2);
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			CCObject cCObject = null;
			for (int i = 0; i < m_pChildren.Count; i++)
			{
				CCSprite cCSprite = (CCSprite)cCObject;
				if (cCSprite != null)
				{
					int atlasIndex = cCSprite.atlasIndex;
					if (atlasIndex >= num2)
					{
						cCSprite.atlasIndex = atlasIndex + 1;
					}
				}
			}
		}
		m_pTiles[num] = gid;
		return m_pReusedTile;
	}

	private CCSprite updateTileForGID(int gid, CCPoint pos)
	{
		CCRect cCRect = m_pTileSet.rectForGID(gid);
		cCRect = new CCRect(cCRect.origin.x / m_fContentScaleFactor, cCRect.origin.y / m_fContentScaleFactor, cCRect.size.width / m_fContentScaleFactor, cCRect.size.height / m_fContentScaleFactor);
		int num = (int)(pos.x + pos.y * m_tLayerSize.width);
		if (m_pReusedTile == null)
		{
			m_pReusedTile = new CCSprite();
			m_pReusedTile.initWithBatchNode(this, cCRect);
		}
		else
		{
			m_pReusedTile = new CCSprite();
			m_pReusedTile.initWithBatchNode(this, cCRect);
		}
		m_pReusedTile.positionInPixels = positionAt(pos);
		m_pReusedTile.vertexZ = vertexZForPos(pos);
		m_pReusedTile.anchorPoint = new CCPoint(0f, 0f);
		m_pReusedTile.Opacity = m_cOpacity;
		int atlasIndex = atlasIndexForExistantZ(num);
		m_pReusedTile.atlasIndex = atlasIndex;
		m_pReusedTile.dirty = true;
		m_pReusedTile.updateTransform();
		m_pTiles[num] = gid;
		return m_pReusedTile;
	}

	private void parseInternalProperties()
	{
		string text = propertyNamed("cc_vertexz");
		if (text != null)
		{
			if (text == "automatic")
			{
				m_bUseAutomaticVertexZ = true;
			}
			else
			{
				m_nVertexZvalue = ccUtils.ccParseInt(text);
			}
		}
		string text2 = propertyNamed("cc_alpha_func");
		if (text2 != null)
		{
			m_fAlphaFuncValue = ccUtils.ccParseFloat(text2);
		}
	}

	private int vertexZForPos(CCPoint pos)
	{
		int result = 0;
		uint num = 0u;
		if (m_bUseAutomaticVertexZ)
		{
			switch (m_uLayerOrientation)
			{
			case CCTMXOrientatio.CCTMXOrientationOrtho:
				result = (int)(0f - (m_tLayerSize.height - pos.y));
				break;
			case CCTMXOrientatio.CCTMXOrientationIso:
				num = (uint)(m_tLayerSize.width + m_tLayerSize.height);
				result = (int)(0f - ((float)num - (pos.x + pos.y)));
				break;
			}
		}
		else
		{
			result = m_nVertexZvalue;
		}
		return result;
	}

	private int compareInts(object a, object b)
	{
		return (int)a - (int)b;
	}

	private int atlasIndexForExistantZ(int z)
	{
		return Array.IndexOf(m_pAtlasIndexArray.arr, z);
	}

	private int atlasIndexForNewZ(int z)
	{
		int num = 0;
		for (num = 0; num < m_pAtlasIndexArray.num; num++)
		{
			int num2 = m_pAtlasIndexArray.arr[num];
			if (z < num2)
			{
				break;
			}
		}
		return num;
	}
}
