namespace cocos2d;

public class CCMenuItemFont : CCMenuItemLabel
{
	protected uint m_uFontSize;

	protected string m_strFontName;

	public static uint FontSize
	{
		get
		{
			return CCMenuItem._fontSize;
		}
		set
		{
			CCMenuItem._fontSize = value;
		}
	}

	public static string FontName
	{
		get
		{
			return CCMenuItem._fontName;
		}
		set
		{
			CCMenuItem._fontName = value;
		}
	}

	public uint FontSizeObj
	{
		get
		{
			return m_uFontSize;
		}
		set
		{
			m_uFontSize = value;
			recreateLabel();
		}
	}

	public string FontNameObj
	{
		get
		{
			return m_strFontName;
		}
		set
		{
			m_strFontName = value;
			recreateLabel();
		}
	}

	public static CCMenuItemFont itemFromString(string value)
	{
		CCMenuItemFont cCMenuItemFont = new CCMenuItemFont();
		cCMenuItemFont.initFromString(value, null, null);
		return cCMenuItemFont;
	}

	public static CCMenuItemFont itemFromString(string value, SelectorProtocol target, SEL_MenuHandler selector)
	{
		CCMenuItemFont cCMenuItemFont = new CCMenuItemFont();
		cCMenuItemFont.initFromString(value, target, selector);
		return cCMenuItemFont;
	}

	public bool initFromString(string value, SelectorProtocol target, SEL_MenuHandler selector)
	{
		m_strFontName = CCMenuItem._fontName;
		m_uFontSize = CCMenuItem._fontSize;
		CCLabelTTF label = CCLabelTTF.labelWithString(value, m_strFontName, m_uFontSize);
		initWithLabel(label, target, selector);
		return true;
	}

	protected void recreateLabel()
	{
	}
}
