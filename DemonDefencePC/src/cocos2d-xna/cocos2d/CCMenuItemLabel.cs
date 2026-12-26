using System;
using Microsoft.Xna.Framework;

namespace cocos2d;

public class CCMenuItemLabel : CCMenuItem, ICCRGBAProtocol
{
	private new const uint kCurrentItem = 3233828865u;

	private new const uint kZoomActionTag = 3233828866u;

	protected ccColor3B m_tColorBackup;

	protected float m_fOriginalScale;

	protected CCNode m_pLabel;

	public ccColor3B DisabledColor { get; set; }

	public CCNode Label
	{
		get
		{
			return m_pLabel;
		}
		set
		{
			if (value != null)
			{
				addChild(value);
				value.anchorPoint = new CCPoint(0f, 0f);
				contentSize = value.contentSize;
			}
			if (m_pLabel != null)
			{
				removeChild(m_pLabel, cleanup: true);
			}
			m_pLabel = value;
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
			if (m_bIsEnabled != value)
			{
				if (!value)
				{
					m_tColorBackup = (m_pLabel as ICCRGBAProtocol).Color;
					(m_pLabel as ICCRGBAProtocol).Color = DisabledColor;
				}
				else
				{
					(m_pLabel as ICCRGBAProtocol).Color = m_tColorBackup;
				}
			}
			base.Enabled = value;
		}
	}

	public ccColor3B Color
	{
		get
		{
			return (m_pLabel as ICCRGBAProtocol).Color;
		}
		set
		{
			(m_pLabel as ICCRGBAProtocol).Color = value;
		}
	}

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

	public static CCMenuItemLabel itemWithLabel(CCNode label, SelectorProtocol target, SEL_MenuHandler selector)
	{
		CCMenuItemLabel cCMenuItemLabel = new CCMenuItemLabel();
		cCMenuItemLabel.initWithLabel(label, target, selector);
		return cCMenuItemLabel;
	}

	public static CCMenuItemLabel itemWithLabel(CCNode label)
	{
		CCMenuItemLabel cCMenuItemLabel = new CCMenuItemLabel();
		cCMenuItemLabel.initWithLabel(label, null, null);
		return cCMenuItemLabel;
	}

	protected bool initWithLabel(CCNode label, SelectorProtocol target, SEL_MenuHandler selector)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		initWithTarget(target, selector);
		m_fOriginalScale = 1f;
		m_tColorBackup = new ccColor3B(Microsoft.Xna.Framework.Color.White);
		DisabledColor = new ccColor3B(126, 126, 126);
		Label = label;
		return true;
	}

	public void setString(string label)
	{
		((ICCLabelProtocol)m_pLabel).setString(label);
		contentSize = m_pLabel.contentSize;
	}

	public override void activate()
	{
		if (Enabled)
		{
			stopAllActions();
			scale = m_fOriginalScale;
			base.activate();
		}
	}

	public override void selected()
	{
		if (Enabled)
		{
			base.selected();
			CCAction actionByTag = getActionByTag(-1061138430);
			if (actionByTag != null)
			{
				stopAction(actionByTag);
			}
			else
			{
				m_fOriginalScale = scale;
			}
			CCAction cCAction = CCScaleTo.actionWithDuration(0.1f, m_fOriginalScale * 1.2f);
			cCAction.tag = -1061138430;
			runAction(cCAction);
		}
	}

	public override void unselected()
	{
		if (m_bIsEnabled)
		{
			base.unselected();
			stopActionByTag(-1061138430);
			CCAction cCAction = CCScaleTo.actionWithDuration(0.1f, m_fOriginalScale);
			cCAction.tag = -1061138430;
			runAction(cCAction);
		}
	}

	public virtual ICCRGBAProtocol convertToRGBAProtocol()
	{
		return this;
	}
}
