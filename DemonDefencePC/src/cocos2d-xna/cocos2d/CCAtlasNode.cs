namespace cocos2d;

public class CCAtlasNode : CCNode, ICCRGBAProtocol, ICCTextureProtocol, ICCBlendProtocol
{
	protected int m_uItemsPerRow;

	protected int m_uItemsPerColumn;

	protected int m_uItemWidth;

	protected int m_uItemHeight;

	protected ccColor3B m_tColorUnmodified;

	protected CCTextureAtlas m_pTextureAtlas;

	protected bool m_bIsOpacityModifyRGB;

	protected ccBlendFunc m_tBlendFunc;

	protected byte m_cOpacity;

	protected ccColor3B m_tColor;

	protected int m_uQuadsToDraw;

	public CCTextureAtlas TextureAtlas
	{
		get
		{
			return m_pTextureAtlas;
		}
		set
		{
			m_pTextureAtlas = value;
		}
	}

	public bool IsOpacityModifyRGB
	{
		get
		{
			return m_bIsOpacityModifyRGB;
		}
		set
		{
			ccColor3B tColor = m_tColor;
			m_bIsOpacityModifyRGB = value;
			m_tColor = tColor;
		}
	}

	public ccBlendFunc BlendFunc
	{
		get
		{
			return m_tBlendFunc;
		}
		set
		{
			m_tBlendFunc = value;
		}
	}

	public byte Opacity
	{
		get
		{
			return m_cOpacity;
		}
		set
		{
			m_cOpacity = value;
			if (m_bIsOpacityModifyRGB)
			{
				Color = m_tColorUnmodified;
			}
		}
	}

	public ccColor3B Color
	{
		get
		{
			if (m_bIsOpacityModifyRGB)
			{
				return m_tColorUnmodified;
			}
			return m_tColor;
		}
		set
		{
			m_tColor = new ccColor3B(value.r, value.g, value.b);
			m_tColorUnmodified = new ccColor3B(value.r, value.g, value.b);
			if (m_bIsOpacityModifyRGB)
			{
				m_tColor.r = (byte)(value.r * m_cOpacity / 255);
				m_tColor.g = (byte)(value.g * m_cOpacity / 255);
				m_tColor.b = (byte)(value.b * m_cOpacity / 255);
			}
			updateAtlasValues();
		}
	}

	public int QuadsToDraw
	{
		get
		{
			return m_uQuadsToDraw;
		}
		set
		{
			m_uQuadsToDraw = value;
		}
	}

	public virtual CCTexture2D Texture
	{
		get
		{
			return m_pTextureAtlas.Texture;
		}
		set
		{
			m_pTextureAtlas.Texture = value;
			updateBlendFunc();
			updateOpacityModifyRGB();
		}
	}

	public bool ccIsOpacityModifyRGB
	{
		get
		{
			return m_bIsOpacityModifyRGB;
		}
		set
		{
			ccColor3B tColor = m_tColor;
			m_bIsOpacityModifyRGB = value;
			m_tColor = tColor;
		}
	}

	public int ccQuadsToDraw
	{
		get
		{
			return m_uQuadsToDraw;
		}
		set
		{
			m_uQuadsToDraw = value;
		}
	}

	public CCTextureAtlas ccTextureAtlas
	{
		get
		{
			return m_pTextureAtlas;
		}
		set
		{
			m_pTextureAtlas = value;
		}
	}

	public CCAtlasNode()
	{
		m_tBlendFunc = new ccBlendFunc();
	}

	public static CCAtlasNode atlasWithTileFile(string tile, int tileWidth, int tileHeight, int itemsToRender)
	{
		CCAtlasNode cCAtlasNode = new CCAtlasNode();
		if (cCAtlasNode.initWithTileFile(tile, tileWidth, tileHeight, itemsToRender))
		{
			return cCAtlasNode;
		}
		return null;
	}

	public bool initWithTileFile(string tile, int tileWidth, int tileHeight, int itemsToRender)
	{
		m_uItemWidth = tileWidth;
		m_uItemHeight = tileHeight;
		m_cOpacity = byte.MaxValue;
		m_tColor = (m_tColorUnmodified = ccTypes.ccWHITE);
		m_bIsOpacityModifyRGB = true;
		m_tBlendFunc.src = ccMacros.CC_BLEND_SRC;
		m_tBlendFunc.dst = ccMacros.CC_BLEND_DST;
		m_pTextureAtlas = new CCTextureAtlas();
		m_pTextureAtlas.initWithFile(tile, itemsToRender);
		if (m_pTextureAtlas == null)
		{
			CCLog.Log("cocos2d: Could not initialize CCAtlasNode. Invalid Texture.");
			return false;
		}
		updateBlendFunc();
		updateOpacityModifyRGB();
		calculateMaxItems();
		m_uQuadsToDraw = itemsToRender;
		return true;
	}

	private void calculateMaxItems()
	{
		CCSize cCSize = m_pTextureAtlas.Texture.ContentSizeInPixels;
		m_uItemsPerColumn = (int)(cCSize.height / (float)m_uItemHeight);
		m_uItemsPerRow = (int)(cCSize.width / (float)m_uItemWidth);
	}

	public virtual void updateAtlasValues()
	{
	}

	public override void draw()
	{
		base.draw();
		m_pTextureAtlas.drawNumberOfQuads(m_uQuadsToDraw, 0);
	}

	public virtual ICCRGBAProtocol convertToRGBAProtocol()
	{
		return this;
	}

	private void updateBlendFunc()
	{
		if (!m_pTextureAtlas.Texture.HasPremultipliedAlpha)
		{
			m_tBlendFunc.src = 770;
			m_tBlendFunc.dst = 771;
		}
	}

	private void updateOpacityModifyRGB()
	{
		m_bIsOpacityModifyRGB = m_pTextureAtlas.Texture.HasPremultipliedAlpha;
	}
}
