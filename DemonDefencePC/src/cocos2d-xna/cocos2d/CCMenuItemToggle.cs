using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCMenuItemToggle : CCMenuItem, ICCRGBAProtocol
{
	private byte m_cOpacity;

	private ccColor3B m_tColor;

	private int m_uSelectedIndex;

	public List<CCMenuItem> m_pSubItems;

	public byte Opacity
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

	public ccColor3B Color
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

	public int SelectedIndex
	{
		get
		{
			return m_uSelectedIndex;
		}
		set
		{
			if (value != m_uSelectedIndex)
			{
				m_uSelectedIndex = value;
			}
			removeChildByTag(32767, cleanup: false);
			CCMenuItem cCMenuItem = m_pSubItems[m_uSelectedIndex];
			addChild(cCMenuItem, 0, 32767);
			CCSize cCSize = (contentSize = new CCSize(cCMenuItem.contentSize.width, cCMenuItem.contentSize.height));
			cCMenuItem.position = new CCPoint(cCSize.width / 2f, cCSize.height / 2f);
		}
	}

	public List<CCMenuItem> SubItems
	{
		get
		{
			return m_pSubItems;
		}
		set
		{
			m_pSubItems = value;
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
			foreach (CCMenuItem pSubItem in m_pSubItems)
			{
				pSubItem.Enabled = value;
			}
		}
	}

	public static CCMenuItemToggle itemWithTarget(SelectorProtocol target, SEL_MenuHandler selector, params CCMenuItem[] items)
	{
		CCMenuItemToggle cCMenuItemToggle = new CCMenuItemToggle();
		cCMenuItemToggle.initWithTarget(target, selector, items);
		return cCMenuItemToggle;
	}

	public bool initWithTarget(SelectorProtocol target, SEL_MenuHandler selector, CCMenuItem[] items)
	{
		initWithTarget(target, selector);
		m_pSubItems = new List<CCMenuItem>();
		foreach (CCMenuItem item in items)
		{
			m_pSubItems.Add(item);
		}
		SelectedIndex = 0;
		return true;
	}

	public static CCMenuItemToggle itemWithItem(CCMenuItem item)
	{
		CCMenuItemToggle cCMenuItemToggle = new CCMenuItemToggle();
		cCMenuItemToggle.initWithItem(item);
		return cCMenuItemToggle;
	}

	public bool initWithItem(CCMenuItem item)
	{
		initWithTarget(null, null);
		m_pSubItems = new List<CCMenuItem>();
		m_pSubItems.Add(item);
		SelectedIndex = 0;
		return true;
	}

	public void addSubItem(CCMenuItem item)
	{
		m_pSubItems.Add(item);
	}

	public CCMenuItem selectedItem()
	{
		return m_pSubItems[m_uSelectedIndex];
	}

	public override void activate()
	{
		if (m_bIsEnabled)
		{
			int selectedIndex = (m_uSelectedIndex + 1) % m_pSubItems.Count;
			SelectedIndex = selectedIndex;
		}
		base.activate();
	}

	public override void selected()
	{
		base.selected();
		m_pSubItems[m_uSelectedIndex].selected();
	}

	public override void unselected()
	{
		base.unselected();
		m_pSubItems[m_uSelectedIndex].unselected();
	}
}
