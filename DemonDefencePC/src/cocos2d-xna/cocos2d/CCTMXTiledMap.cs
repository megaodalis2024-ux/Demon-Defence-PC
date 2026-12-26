using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCTMXTiledMap : CCNode
{
	protected CCSize m_tMapSize;

	protected CCSize m_tTileSize;

	protected int m_nMapOrientation;

	protected List<CCTMXObjectGroup> m_pObjectGroups;

	protected Dictionary<string, string> m_pProperties;

	protected Dictionary<int, Dictionary<string, string>> m_pTileProperties;

	protected Dictionary<string, CCTMXLayer> m_pTMXLayers;

	public CCSize MapSize
	{
		get
		{
			return m_tMapSize;
		}
		set
		{
			m_tMapSize = value;
		}
	}

	public CCSize TileSize
	{
		get
		{
			return m_tTileSize;
		}
		set
		{
			m_tTileSize = value;
		}
	}

	public int MapOrientation
	{
		get
		{
			return m_nMapOrientation;
		}
		set
		{
			m_nMapOrientation = value;
		}
	}

	public List<CCTMXObjectGroup> ObjectGroups
	{
		get
		{
			return m_pObjectGroups;
		}
		set
		{
			m_pObjectGroups = value;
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

	public static CCTMXTiledMap tiledMapWithTMXFile(string tmxFile)
	{
		CCTMXTiledMap cCTMXTiledMap = new CCTMXTiledMap();
		if (cCTMXTiledMap.initWithTMXFile(tmxFile))
		{
			return cCTMXTiledMap;
		}
		return null;
	}

	public bool initWithTMXFile(string tmxFile)
	{
		contentSize = new CCSize(0f, 0f);
		CCTMXMapInfo cCTMXMapInfo = CCTMXMapInfo.formatWithTMXFile(tmxFile);
		if (cCTMXMapInfo == null)
		{
			return false;
		}
		m_tMapSize = cCTMXMapInfo.MapSize;
		m_tTileSize = cCTMXMapInfo.TileSize;
		m_nMapOrientation = cCTMXMapInfo.Orientation;
		ObjectGroups = cCTMXMapInfo.ObjectGroups;
		Properties = cCTMXMapInfo.Properties;
		m_pTileProperties = cCTMXMapInfo.TileProperties;
		int num = 0;
		List<CCTMXLayerInfo> layers = cCTMXMapInfo.Layers;
		if (layers != null && layers.Count > 0)
		{
			if (m_pTMXLayers == null)
			{
				m_pTMXLayers = new Dictionary<string, CCTMXLayer>();
			}
			for (int i = 0; i < layers.Count; i++)
			{
				CCTMXLayerInfo cCTMXLayerInfo = layers[i];
				if (cCTMXLayerInfo != null && cCTMXLayerInfo.m_bVisible)
				{
					CCTMXLayer cCTMXLayer = parseLayer(cCTMXLayerInfo, cCTMXMapInfo);
					addChild(cCTMXLayer, num, num);
					string layerName = cCTMXLayer.LayerName;
					m_pTMXLayers.Add(layerName, cCTMXLayer);
					CCSize cCSize = cCTMXLayer.contentSize;
					CCSize cCSize2 = contentSize;
					cCSize2.width = Math.Max(cCSize2.width, cCSize.width);
					cCSize2.height = Math.Max(cCSize2.height, cCSize.height);
					contentSize = cCSize2;
					num++;
				}
			}
		}
		return true;
	}

	public CCTMXLayer layerNamed(string layerName)
	{
		return m_pTMXLayers[layerName];
	}

	public CCTMXObjectGroup objectGroupNamed(string groupName)
	{
		if (m_pObjectGroups != null && m_pObjectGroups.Count > 0)
		{
			for (int i = 0; i < m_pObjectGroups.Count; i++)
			{
				CCTMXObjectGroup cCTMXObjectGroup = m_pObjectGroups[i];
				if (cCTMXObjectGroup != null && cCTMXObjectGroup.GroupName == groupName)
				{
					return cCTMXObjectGroup;
				}
			}
		}
		return null;
	}

	public string propertyNamed(string propertyName)
	{
		return m_pProperties[propertyName];
	}

	public Dictionary<string, string> propertiesForGID(int GID)
	{
		return m_pTileProperties[GID];
	}

	private CCTMXLayer parseLayer(CCTMXLayerInfo layerInfo, CCTMXMapInfo mapInfo)
	{
		CCTMXTilesetInfo tilesetInfo = tilesetForLayer(layerInfo, mapInfo);
		CCTMXLayer cCTMXLayer = CCTMXLayer.layerWithTilesetInfo(tilesetInfo, layerInfo, mapInfo);
		layerInfo.m_bOwnTiles = false;
		cCTMXLayer.setupTiles();
		return cCTMXLayer;
	}

	private CCTMXTilesetInfo tilesetForLayer(CCTMXLayerInfo layerInfo, CCTMXMapInfo mapInfo)
	{
		CCSize tLayerSize = layerInfo.m_tLayerSize;
		List<CCTMXTilesetInfo> tilesets = mapInfo.Tilesets;
		if (tilesets != null && tilesets.Count > 0)
		{
			for (int i = 0; i < tilesets.Count; i++)
			{
				CCTMXTilesetInfo cCTMXTilesetInfo = tilesets[i];
				if (cCTMXTilesetInfo == null)
				{
					continue;
				}
				for (int j = 0; (float)j < tLayerSize.height; j++)
				{
					for (int k = 0; (float)k < tLayerSize.width; k++)
					{
						int num = (int)((float)k + tLayerSize.width * (float)j);
						int num2 = layerInfo.m_pTiles[num];
						if (num2 != 0 && num2 >= cCTMXTilesetInfo.m_uFirstGid)
						{
							mapInfo.Tilesets.Reverse();
							return cCTMXTilesetInfo;
						}
					}
				}
			}
		}
		CCLog.Log("cocos2d: Warning: TMX Layer '{0}' has no tiles", layerInfo.m_sName);
		return null;
	}
}
