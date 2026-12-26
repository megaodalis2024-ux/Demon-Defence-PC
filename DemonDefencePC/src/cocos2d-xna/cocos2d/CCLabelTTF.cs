using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCLabelTTF : CCSprite, ICCLabelProtocol
{
	protected SpriteFont spriteFont;

	protected CCSize m_tDimensions = new CCSize();

	protected CCTextAlignment m_eAlignment;

	protected string m_pFontName;

	protected float m_fFontSize;

	protected string m_pString;

	public CCLabelTTF()
	{
		m_eAlignment = CCTextAlignment.CCTextAlignmentCenter;
		m_pFontName = string.Empty;
		m_fFontSize = 0f;
	}

	public string description()
	{
		return $"<CCLabelTTF | FontName = {m_pFontName}, FontSize = {m_fFontSize}>";
	}

	public static CCLabelTTF labelWithString(string label, CCSize dimensions, CCTextAlignment alignment, string fontName, float fontSize)
	{
		CCLabelTTF cCLabelTTF = new CCLabelTTF();
		if (cCLabelTTF != null && cCLabelTTF.initWithString(label, dimensions, alignment, fontName, fontSize))
		{
			return cCLabelTTF;
		}
		return null;
	}

	public static CCLabelTTF labelWithString(string label, string fontName, float fontSize)
	{
		CCLabelTTF cCLabelTTF = new CCLabelTTF();
		if (cCLabelTTF.initWithString(label, fontName, fontSize))
		{
			return cCLabelTTF;
		}
		return null;
	}

	public bool initWithString(string label, CCSize dimensions, CCTextAlignment alignment, string fontName, float fontSize)
	{
		if (init())
		{
			m_tDimensions = new CCSize(dimensions.width * CCDirector.sharedDirector().ContentScaleFactor, dimensions.height * CCDirector.sharedDirector().ContentScaleFactor);
			m_eAlignment = alignment;
			m_pFontName = fontName;
			m_fFontSize = fontSize * CCDirector.sharedDirector().ContentScaleFactor;
			setString(label);
			return true;
		}
		return false;
	}

	public bool initWithString(string label, string fontName, float fontSize)
	{
		if (base.init())
		{
			m_tDimensions = new CCSize(0f, 0f);
			m_pFontName = fontName;
			m_fFontSize = fontSize * CCDirector.sharedDirector().ContentScaleFactor;
			setString(label);
			return true;
		}
		return false;
	}

	public void setString(string label)
	{
		m_pString = label;
		CCTexture2D cCTexture2D;
		if (CCSize.CCSizeEqualToSize(m_tDimensions, new CCSize(0f, 0f)))
		{
			cCTexture2D = new CCTexture2D();
			cCTexture2D.initWithString(label, m_pFontName.ToString(), m_fFontSize);
		}
		else
		{
			cCTexture2D = new CCTexture2D();
			cCTexture2D.initWithString(label, m_tDimensions, m_eAlignment, m_pFontName.ToString(), m_fFontSize);
		}
		Texture = cCTexture2D;
		CCRect cCRect = new CCRect(0f, 0f, 0f, 0f);
		cCRect.size = m_pobTexture.getContentSize();
		setTextureRect(cCRect);
	}

	public string getString()
	{
		return m_pString.ToString();
	}

	public virtual ICCLabelProtocol convertToLabelProtocol()
	{
		return this;
	}
}
