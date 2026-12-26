using System;

namespace cocos2d;

public class CCMenuItemSprite : CCMenuItem, ICCRGBAProtocol
{
	private CCNode m_pNormalImage;

	private CCNode m_pSelectedImage;

	private CCNode m_pDisabledImage;

	private CCNode NormalImage
	{
		get
		{
			return m_pNormalImage;
		}
		set
		{
			if (value != null)
			{
				addChild(value);
				value.anchorPoint = new CCPoint(0f, 0f);
				value.visible = true;
			}
			if (m_pNormalImage != null)
			{
				removeChild(m_pNormalImage, cleanup: true);
			}
			m_pNormalImage = value;
		}
	}

	private CCNode SelectedImage
	{
		get
		{
			return m_pSelectedImage;
		}
		set
		{
			if (value != null)
			{
				addChild(value);
				value.anchorPoint = new CCPoint(0f, 0f);
				value.visible = false;
			}
			if (m_pSelectedImage != null)
			{
				removeChild(m_pSelectedImage, cleanup: true);
			}
			m_pSelectedImage = value;
		}
	}

	private CCNode DisabledImage
	{
		get
		{
			return m_pDisabledImage;
		}
		set
		{
			if (value != null)
			{
				addChild(value);
				value.anchorPoint = new CCPoint(0f, 0f);
				value.visible = false;
			}
			if (m_pDisabledImage != null)
			{
				removeChild(m_pDisabledImage, cleanup: true);
			}
			m_pDisabledImage = value;
		}
	}

	public ccColor3B Color { get; set; }

	public byte Opacity
	{
		get
		{
			return (m_pNormalImage as ICCRGBAProtocol).Opacity;
		}
		set
		{
			(m_pNormalImage as ICCRGBAProtocol).Opacity = value;
			if (m_pSelectedImage != null)
			{
				(m_pSelectedImage as ICCRGBAProtocol).Opacity = value;
			}
			if (m_pDisabledImage != null)
			{
				(m_pDisabledImage as ICCRGBAProtocol).Opacity = value;
			}
		}
	}

	public override bool Enabled
	{
		get
		{
			return base.Enabled;
		}
		set
		{
			base.Enabled = value;
			if (m_pSelectedImage != null)
			{
				m_pSelectedImage.visible = false;
			}
			if (value)
			{
				m_pNormalImage.visible = true;
				if (m_pDisabledImage != null)
				{
					m_pDisabledImage.visible = false;
				}
			}
			else if (m_pDisabledImage != null)
			{
				m_pDisabledImage.visible = true;
				m_pNormalImage.visible = false;
			}
			else
			{
				m_pNormalImage.visible = true;
			}
		}
	}

	public bool IsOpacityModifyRGB
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public CCMenuItemSprite()
	{
		m_pNormalImage = null;
		m_pSelectedImage = null;
		m_pDisabledImage = null;
	}

	public static CCMenuItemSprite itemFromNormalSprite(CCNode normalSprite, CCNode selectedSprite)
	{
		return itemFromNormalSprite(normalSprite, selectedSprite, null, null, null);
	}

	public static CCMenuItemSprite itemFromNormalSprite(CCNode normalSprite, CCNode selectedSprite, SelectorProtocol target, SEL_MenuHandler selector)
	{
		return itemFromNormalSprite(normalSprite, selectedSprite, null, target, selector);
	}

	public static CCMenuItemSprite itemFromNormalSprite(CCNode normalSprite, CCNode selectedSprite, CCNode disabledSprite, SelectorProtocol target, SEL_MenuHandler selector)
	{
		CCMenuItemSprite cCMenuItemSprite = new CCMenuItemSprite();
		cCMenuItemSprite.initFromNormalSprite(normalSprite, selectedSprite, disabledSprite, target, selector);
		return cCMenuItemSprite;
	}

	public bool initFromNormalSprite(CCNode normalSprite, CCNode selectedSprite, CCNode disabledSprite, SelectorProtocol target, SEL_MenuHandler selector)
	{
		if (normalSprite == null)
		{
			throw new ArgumentNullException("normalSprite");
		}
		initWithTarget(target, selector);
		NormalImage = normalSprite;
		SelectedImage = selectedSprite;
		DisabledImage = disabledSprite;
		contentSize = m_pNormalImage.contentSize;
		return true;
	}

	public override void selected()
	{
		base.selected();
		if (m_pDisabledImage != null)
		{
			m_pDisabledImage.visible = false;
		}
		if (m_pSelectedImage != null)
		{
			m_pNormalImage.visible = false;
			m_pSelectedImage.visible = true;
		}
		else
		{
			m_pNormalImage.visible = true;
		}
	}

	public override void unselected()
	{
		base.unselected();
		m_pNormalImage.visible = true;
		if (m_pSelectedImage != null)
		{
			m_pSelectedImage.visible = false;
		}
		if (m_pDisabledImage != null)
		{
			m_pDisabledImage.visible = false;
		}
	}

	public virtual ICCRGBAProtocol convertToRGBAProtocol()
	{
		return this;
	}
}
