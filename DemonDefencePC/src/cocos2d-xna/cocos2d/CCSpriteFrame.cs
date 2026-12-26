namespace cocos2d;

public class CCSpriteFrame : CCObject
{
	protected CCRect m_obRectInPixels;

	protected bool m_bRotated;

	protected CCRect m_obRect;

	protected CCPoint m_obOffsetInPixels;

	protected CCSize m_obOriginalSizeInPixels;

	protected CCTexture2D m_pobTexture;

	public CCRect RectInPixels
	{
		get
		{
			return m_obRectInPixels;
		}
		set
		{
			m_obRectInPixels = value;
			m_obRect = ccMacros.CC_RECT_PIXELS_TO_POINTS(m_obRectInPixels);
		}
	}

	public bool IsRotated
	{
		get
		{
			return m_bRotated;
		}
		set
		{
			m_bRotated = value;
		}
	}

	public CCRect Rect
	{
		get
		{
			return m_obRect;
		}
		set
		{
			m_obRect = value;
			m_obRectInPixels = ccMacros.CC_RECT_POINTS_TO_PIXELS(m_obRect);
		}
	}

	public CCPoint OffsetInPixels
	{
		get
		{
			return m_obOffsetInPixels;
		}
		set
		{
			m_obOffsetInPixels = value;
		}
	}

	public CCSize OriginalSizeInPixels
	{
		get
		{
			return m_obOriginalSizeInPixels;
		}
		set
		{
			m_obOriginalSizeInPixels = value;
		}
	}

	public CCTexture2D Texture
	{
		get
		{
			return m_pobTexture;
		}
		set
		{
			m_pobTexture = value;
		}
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCSpriteFrame cCSpriteFrame = new CCSpriteFrame();
		cCSpriteFrame.initWithTexture(m_pobTexture, m_obRectInPixels, m_bRotated, m_obOffsetInPixels, m_obOriginalSizeInPixels);
		return cCSpriteFrame;
	}

	public static CCSpriteFrame frameWithTexture(CCTexture2D pobTexture, CCRect rect)
	{
		CCSpriteFrame cCSpriteFrame = new CCSpriteFrame();
		cCSpriteFrame.initWithTexture(pobTexture, rect);
		return cCSpriteFrame;
	}

	public static CCSpriteFrame frameWithTexture(CCTexture2D pobTexture, CCRect rect, bool rotated, CCPoint offset, CCSize originalSize)
	{
		CCSpriteFrame cCSpriteFrame = new CCSpriteFrame();
		cCSpriteFrame.initWithTexture(pobTexture, rect, rotated, offset, originalSize);
		return cCSpriteFrame;
	}

	public bool initWithTexture(CCTexture2D pobTexture, CCRect rect)
	{
		CCRect cCRect = ccMacros.CC_RECT_POINTS_TO_PIXELS(rect);
		return initWithTexture(pobTexture, cCRect, rotated: false, new CCPoint(0f, 0f), cCRect.size);
	}

	public bool initWithTexture(CCTexture2D pobTexture, CCRect rect, bool rotated, CCPoint offset, CCSize originalSize)
	{
		m_pobTexture = pobTexture;
		m_obRectInPixels = rect;
		m_obRect = ccMacros.CC_RECT_PIXELS_TO_POINTS(rect);
		m_bRotated = rotated;
		m_obOffsetInPixels = offset;
		m_obOriginalSizeInPixels = originalSize;
		return true;
	}
}
