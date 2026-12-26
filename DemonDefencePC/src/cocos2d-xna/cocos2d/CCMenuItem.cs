using System;

namespace cocos2d;

public class CCMenuItem : CCNode
{
	public const int kCurrentItem = 32767;

	public const uint kZoomActionTag = 3233828866u;

	protected static uint _fontSize = 32u;

	protected static string _fontName = "Arial";

	protected static bool _fontNameRelease = false;

	protected bool m_bIsSelected;

	protected bool m_bIsEnabled;

	protected SelectorProtocol m_pListener;

	protected SEL_MenuHandler m_pfnSelector;

	protected string m_functionName;

	public virtual bool Enabled
	{
		get
		{
			return m_bIsEnabled;
		}
		set
		{
			m_bIsEnabled = value;
		}
	}

	public virtual bool Selected => m_bIsSelected;

	public CCMenuItem()
	{
		m_bIsSelected = false;
		m_bIsEnabled = false;
		m_pListener = null;
		m_pfnSelector = null;
	}

	public static CCMenuItem itemWithTarget(SelectorProtocol rec, SEL_MenuHandler selector)
	{
		CCMenuItem cCMenuItem = new CCMenuItem();
		cCMenuItem.initWithTarget(rec, selector);
		return cCMenuItem;
	}

	public bool initWithTarget(SelectorProtocol rec, SEL_MenuHandler selector)
	{
		anchorPoint = new CCPoint(0.5f, 0.5f);
		m_pListener = rec;
		m_pfnSelector = selector;
		m_bIsEnabled = true;
		m_bIsSelected = false;
		return true;
	}

	public CCRect rect()
	{
		return new CCRect(m_tPosition.x - m_tContentSize.width * m_tAnchorPoint.x, m_tPosition.y - m_tContentSize.height * m_tAnchorPoint.y, m_tContentSize.width, m_tContentSize.height);
	}

	public virtual void activate()
	{
		if (m_bIsEnabled)
		{
			_ = m_pListener;
			if (m_pfnSelector != null)
			{
				m_pfnSelector(this);
			}
		}
	}

	public virtual void selected()
	{
		m_bIsSelected = true;
	}

	public virtual void unselected()
	{
		m_bIsSelected = false;
	}

	public virtual void registerScriptHandler(string pszFunctionName)
	{
		throw new NotImplementedException();
	}

	public virtual void setTarget(SelectorProtocol rec, SEL_MenuHandler selector)
	{
		m_pListener = rec;
		m_pfnSelector = selector;
	}
}
