using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCTileMapAtlas : CCAtlasNode
{
	private tImageTGA m_pTGAInfo;

	protected Dictionary<string, int> m_pPosToAtlasIndex;

	protected int m_nItemsToRender;

	public tImageTGA TGAInfo
	{
		get
		{
			return m_pTGAInfo;
		}
		set
		{
			m_pTGAInfo = value;
		}
	}

	public static CCTileMapAtlas tileMapAtlasWithTileFile(string tile, string mapFile, int tileWidth, int tileHeight)
	{
		CCTileMapAtlas cCTileMapAtlas = new CCTileMapAtlas();
		if (cCTileMapAtlas.initWithTileFile(tile, mapFile, tileWidth, tileHeight))
		{
			return cCTileMapAtlas;
		}
		return null;
	}

	public bool initWithTileFile(string tile, string mapFile, int tileWidth, int tileHeight)
	{
		loadTGAfile(mapFile);
		calculateItemsToRender();
		if (initWithTileFile(tile, tileWidth, tileHeight, m_nItemsToRender))
		{
			m_pPosToAtlasIndex = new Dictionary<string, int>();
			updateAtlasValues();
			contentSize = new CCSize(m_pTGAInfo.width * m_uItemWidth, m_pTGAInfo.height * m_uItemHeight);
			return true;
		}
		return false;
	}

	public ccColor3B tileAt(ccGridSize position)
	{
		throw new NotImplementedException();
	}

	private void setTile(ccColor3B tile, ccGridSize position)
	{
	}

	public void releaseMap()
	{
		m_pTGAInfo = null;
		m_pPosToAtlasIndex = null;
	}

	private void loadTGAfile(string file)
	{
	}

	private void calculateItemsToRender()
	{
		m_nItemsToRender = 0;
		for (int i = 0; i < m_pTGAInfo.width; i++)
		{
			for (int j = 0; j < m_pTGAInfo.height; j++)
			{
				ccColor3B ccColor3B2 = new ccColor3B();
				ccColor3B2.r = m_pTGAInfo.imageData[0];
				ccColor3B2.g = m_pTGAInfo.imageData[1];
				ccColor3B2.b = m_pTGAInfo.imageData[2];
			}
		}
	}

	private void updateAtlasValueAt(ccGridSize pos, ccColor3B value, int index)
	{
	}

	private new void updateAtlasValues()
	{
	}
}
