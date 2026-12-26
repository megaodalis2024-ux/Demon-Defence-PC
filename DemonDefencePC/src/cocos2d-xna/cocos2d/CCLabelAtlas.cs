namespace cocos2d;

public class CCLabelAtlas : CCAtlasNode, ICCLabelProtocol
{
	protected string m_sString;

	protected char m_cMapStartChar;

	public CCLabelAtlas()
	{
		m_sString = "";
	}

	public static CCLabelAtlas labelWithString(string label, string charMapFile, int itemWidth, int itemHeight, char startCharMap)
	{
		CCLabelAtlas cCLabelAtlas = new CCLabelAtlas();
		if (cCLabelAtlas != null && cCLabelAtlas.initWithString(label, charMapFile, itemWidth, itemHeight, startCharMap))
		{
			return cCLabelAtlas;
		}
		return null;
	}

	public bool initWithString(string label, string charMapFile, int itemWidth, int itemHeight, char startCharMap)
	{
		if (initWithTileFile(charMapFile, itemWidth, itemHeight, label.Length))
		{
			m_cMapStartChar = startCharMap;
			setString(label);
			return true;
		}
		return false;
	}

	public override void updateAtlasValues()
	{
		char[] array = m_sString.ToCharArray();
		CCTexture2D texture = m_pTextureAtlas.Texture;
		float num = texture.PixelsWide;
		float num2 = texture.PixelsHigh;
		for (int i = 0; i < m_sString.Length; i++)
		{
			ccV3F_C4B_T2F_Quad ccV3F_C4B_T2F_Quad2 = new ccV3F_C4B_T2F_Quad();
			char c = (char)(array[i] - m_cMapStartChar);
			float num3 = c % m_uItemsPerRow;
			float num4 = c / m_uItemsPerRow;
			float num5 = num3 * (float)m_uItemWidth / num;
			float u = num5 + (float)m_uItemWidth / num;
			float num6 = num4 * (float)m_uItemHeight / num2;
			float v = num6 + (float)m_uItemHeight / num2;
			ccV3F_C4B_T2F_Quad2.tl.texCoords.u = num5;
			ccV3F_C4B_T2F_Quad2.tl.texCoords.v = num6;
			ccV3F_C4B_T2F_Quad2.tr.texCoords.u = u;
			ccV3F_C4B_T2F_Quad2.tr.texCoords.v = num6;
			ccV3F_C4B_T2F_Quad2.bl.texCoords.u = num5;
			ccV3F_C4B_T2F_Quad2.bl.texCoords.v = v;
			ccV3F_C4B_T2F_Quad2.br.texCoords.u = u;
			ccV3F_C4B_T2F_Quad2.br.texCoords.v = v;
			ccV3F_C4B_T2F_Quad2.tl.colors = (ccV3F_C4B_T2F_Quad2.tr.colors = (ccV3F_C4B_T2F_Quad2.bl.colors = (ccV3F_C4B_T2F_Quad2.br.colors = new ccColor4B(m_tColor.r, m_tColor.g, m_tColor.b, m_cOpacity))));
			ccV3F_C4B_T2F_Quad2.bl.vertices.x = i * m_uItemWidth;
			ccV3F_C4B_T2F_Quad2.bl.vertices.y = 0f;
			ccV3F_C4B_T2F_Quad2.bl.vertices.z = 0f;
			ccV3F_C4B_T2F_Quad2.br.vertices.x = i * m_uItemWidth + m_uItemWidth;
			ccV3F_C4B_T2F_Quad2.br.vertices.y = 0f;
			ccV3F_C4B_T2F_Quad2.br.vertices.z = 0f;
			ccV3F_C4B_T2F_Quad2.tl.vertices.x = i * m_uItemWidth;
			ccV3F_C4B_T2F_Quad2.tl.vertices.y = m_uItemHeight;
			ccV3F_C4B_T2F_Quad2.tl.vertices.z = 0f;
			ccV3F_C4B_T2F_Quad2.tr.vertices.x = i * m_uItemWidth + m_uItemWidth;
			ccV3F_C4B_T2F_Quad2.tr.vertices.y = m_uItemHeight;
			ccV3F_C4B_T2F_Quad2.tr.vertices.z = 0f;
			m_pTextureAtlas.updateQuad(ccV3F_C4B_T2F_Quad2, i);
		}
	}

	public virtual ICCLabelProtocol convertToLabelProtocol()
	{
		return this;
	}

	public void setString(string label)
	{
		int length = label.Length;
		if (length > m_pTextureAtlas.TotalQuads)
		{
			m_pTextureAtlas.resizeCapacity(length);
		}
		children.Clear();
		m_sString = label;
		updateAtlasValues();
		CCSize cCSize = new CCSize();
		cCSize.width = length * m_uItemWidth;
		cCSize.height = m_uItemHeight;
		contentSizeInPixels = cCSize;
		m_uQuadsToDraw = length;
	}

	public string getString()
	{
		return m_sString;
	}
}
