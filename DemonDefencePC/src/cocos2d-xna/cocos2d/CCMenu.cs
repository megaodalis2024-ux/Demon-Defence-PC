using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCMenu : CCLayer, ICCRGBAProtocol, ICCTouchDelegate
{
	public const float kDefaultPadding = 5f;

	public int kCCMenuTouchPriority = -128;

	protected tCCMenuState m_eState;

	protected CCMenuItem m_pSelectedItem;

	protected ccColor3B m_tColor;

	protected byte m_cOpacity;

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

	public byte Opacity
	{
		get
		{
			return m_cOpacity;
		}
		set
		{
			m_cOpacity = value;
			if (m_pChildren == null || m_pChildren.Count <= 0)
			{
				return;
			}
			foreach (CCNode pChild in m_pChildren)
			{
				if (pChild != null && pChild is ICCRGBAProtocol iCCRGBAProtocol)
				{
					iCCRGBAProtocol.Opacity = m_cOpacity;
				}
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

	public CCMenu()
	{
		m_cOpacity = 0;
		m_pSelectedItem = null;
	}

	public new static CCMenu node()
	{
		CCMenu cCMenu = new CCMenu();
		if (cCMenu != null && cCMenu.init())
		{
			return cCMenu;
		}
		return null;
	}

	public static CCMenu menuWithItems(params CCMenuItem[] item)
	{
		CCMenu cCMenu = new CCMenu();
		if (cCMenu != null && cCMenu.initWithItems(item))
		{
			return cCMenu;
		}
		return null;
	}

	public static CCMenu menuWithItem(CCMenuItem item)
	{
		return menuWithItems(item);
	}

	public new bool init()
	{
		return initWithItems((CCMenuItem[])null);
	}

	private bool initWithItems(params CCMenuItem[] item)
	{
		if (base.init())
		{
			m_bIsTouchEnabled = true;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			m_bIsRelativeAnchorPoint = false;
			anchorPoint = new CCPoint(0.5f, 0.5f);
			contentSize = winSize;
			CCApplication.sharedApplication().statusBarFrame(out var rect);
			ccDeviceOrientation deviceOrientation = CCDirector.sharedDirector().deviceOrientation;
			if (deviceOrientation == ccDeviceOrientation.kCCDeviceOrientationLandscapeLeft || deviceOrientation == ccDeviceOrientation.kCCDeviceOrientationLandscapeRight)
			{
				winSize.height -= rect.size.width;
			}
			else
			{
				winSize.height -= rect.size.height;
			}
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			if (item != null)
			{
				foreach (CCMenuItem child in item)
				{
					addChild(child);
				}
			}
			m_pSelectedItem = null;
			m_eState = tCCMenuState.kCCMenuStateWaiting;
			return true;
		}
		return false;
	}

	public void alignItemsVertically()
	{
		alignItemsVerticallyWithPadding(5f);
	}

	public void alignItemsVerticallyWithPadding(float padding)
	{
		float num = 0f - padding;
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			foreach (CCNode pChild in m_pChildren)
			{
				if (pChild != null)
				{
					num += pChild.contentSize.height * pChild.scaleY + padding;
				}
			}
		}
		float num2 = num / 2f;
		if (m_pChildren == null || m_pChildren.Count <= 0)
		{
			return;
		}
		foreach (CCNode pChild2 in m_pChildren)
		{
			if (pChild2 != null)
			{
				pChild2.position = new CCPoint(0f, num2 - pChild2.contentSize.height * pChild2.scaleY / 2f);
				num2 -= pChild2.contentSize.height * pChild2.scaleY + padding;
			}
		}
	}

	public void alignItemsHorizontally()
	{
		alignItemsHorizontallyWithPadding(5f);
	}

	public void alignItemsHorizontallyWithPadding(float padding)
	{
		float num = 0f - padding;
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			foreach (CCNode pChild in m_pChildren)
			{
				if (pChild != null)
				{
					num += pChild.contentSize.width * pChild.scaleX + padding;
				}
			}
		}
		float num2 = (0f - num) / 2f;
		if (m_pChildren == null || m_pChildren.Count <= 0)
		{
			return;
		}
		foreach (CCNode pChild2 in m_pChildren)
		{
			if (pChild2 != null)
			{
				pChild2.position = new CCPoint(num2 + pChild2.contentSize.width * pChild2.scaleX / 2f, 0f);
				num2 += pChild2.contentSize.width * pChild2.scaleX + padding;
			}
		}
	}

	public void alignItemsInColumns(params int[] columns)
	{
		int num = -5;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5;
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			foreach (CCNode pChild in m_pChildren)
			{
				if (pChild != null)
				{
					num5 = columns[num2];
					float height = pChild.contentSize.height;
					num3 = (int)(((float)num3 >= height) ? ((float)num3) : height);
					num4++;
					if (num4 >= num5)
					{
						num += num3 + 5;
						num4 = 0;
						num3 = 0;
						num2++;
					}
				}
			}
		}
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		num2 = 0;
		num3 = 0;
		num5 = 0;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = num / 2;
		if (m_pChildren == null || m_pChildren.Count <= 0)
		{
			return;
		}
		foreach (CCNode pChild2 in m_pChildren)
		{
			if (pChild2 == null)
			{
				continue;
			}
			if (num5 == 0)
			{
				num5 = columns[num2];
				if (num5 == 0)
				{
					throw new ArgumentException("Can not have a zero column size for a row.");
				}
				num6 = (winSize.width - 10f) / (float)num5;
				num7 = num6 / 2f;
			}
			float num9 = pChild2.contentSize.height * pChild2.scaleY;
			num3 = (int)(((float)num3 >= num9) ? ((float)num3) : num9);
			pChild2.position = new CCPoint(5f + num7 - (winSize.width - 10f) / 2f, num8 - pChild2.contentSize.height * pChild2.scaleY / 2f);
			num7 += num6;
			num4++;
			if (num4 >= num5)
			{
				num8 -= (float)(num3 + 5);
				num4 = 0;
				num5 = 0;
				num3 = 0;
				num2++;
			}
		}
	}

	public void alignItemsInRows(params int[] rows)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int num = -10;
		int num2 = -5;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6;
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			foreach (CCNode pChild in m_pChildren)
			{
				if (pChild != null)
				{
					num6 = rows[num3];
					float num7 = pChild.contentSize.width * pChild.scaleX;
					num4 = (int)(((float)num4 >= num7) ? ((float)num4) : num7);
					num2 += (int)(pChild.contentSize.height * pChild.scaleY + 5f);
					num5++;
					if (num5 >= num6)
					{
						list.Add(num4);
						list2.Add(num2);
						num += num4 + 10;
						num5 = 0;
						num4 = 0;
						num2 = -5;
						num3++;
					}
				}
			}
		}
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		num3 = 0;
		num4 = 0;
		num6 = 0;
		float num8 = -num / 2;
		float num9 = 0f;
		if (m_pChildren == null || m_pChildren.Count <= 0)
		{
			return;
		}
		foreach (CCNode pChild2 in m_pChildren)
		{
			if (pChild2 != null)
			{
				if (num6 == 0)
				{
					num6 = rows[num3];
					num9 = list2[num3];
				}
				float num10 = pChild2.contentSize.width * pChild2.scaleX;
				num4 = (int)(((float)num4 >= num10) ? ((float)num4) : num10);
				pChild2.position = new CCPoint(num8 + (float)(list[num3] / 2), num9 - winSize.height / 2f);
				num9 -= pChild2.contentSize.height * pChild2.scaleY + 10f;
				num5++;
				if (num5 >= num6)
				{
					num8 += (float)(num4 + 5);
					num5 = 0;
					num6 = 0;
					num4 = 0;
					num3++;
				}
			}
		}
	}

	public override void registerWithTouchDispatcher()
	{
		CCTouchDispatcher.sharedDispatcher().addTargetedDelegate(this, kCCMenuTouchPriority, bSwallowsTouches: true);
	}

	public override bool ccTouchBegan(CCTouch touch, CCEvent ccevent)
	{
		if (m_eState != tCCMenuState.kCCMenuStateWaiting || !m_bIsVisible)
		{
			return false;
		}
		for (CCNode pParent = m_pParent; pParent != null; pParent = pParent.parent)
		{
			if (!pParent.visible)
			{
				return false;
			}
		}
		m_pSelectedItem = itemForTouch(touch);
		if (m_pSelectedItem != null)
		{
			m_eState = tCCMenuState.kCCMenuStateTrackingTouch;
			m_pSelectedItem.selected();
			return true;
		}
		return false;
	}

	public override void ccTouchEnded(CCTouch touch, CCEvent ccevent)
	{
		if (m_pSelectedItem != null)
		{
			m_pSelectedItem.unselected();
			m_pSelectedItem.activate();
		}
		m_eState = tCCMenuState.kCCMenuStateWaiting;
	}

	public override void ccTouchCancelled(CCTouch touch, CCEvent ccevent)
	{
		if (m_pSelectedItem != null)
		{
			m_pSelectedItem.unselected();
		}
		m_eState = tCCMenuState.kCCMenuStateWaiting;
	}

	public override void ccTouchMoved(CCTouch touch, CCEvent ccevent)
	{
		CCMenuItem cCMenuItem = itemForTouch(touch);
		if (cCMenuItem != m_pSelectedItem)
		{
			if (m_pSelectedItem != null)
			{
				m_pSelectedItem.unselected();
			}
			m_pSelectedItem = cCMenuItem;
			if (m_pSelectedItem != null)
			{
				m_pSelectedItem.selected();
			}
		}
	}

	public virtual void destroy()
	{
	}

	public virtual void keep()
	{
	}

	public override void onExit()
	{
		if (m_eState == tCCMenuState.kCCMenuStateTrackingTouch)
		{
			m_pSelectedItem.unselected();
			m_eState = tCCMenuState.kCCMenuStateWaiting;
			m_pSelectedItem = null;
		}
		base.onExit();
	}

	public virtual ICCRGBAProtocol convertToRGBAProtocol()
	{
		return this;
	}

	protected CCMenuItem itemForTouch(CCTouch touch)
	{
		CCPoint obPoint = touch.locationInView(touch.view());
		obPoint = CCDirector.sharedDirector().convertToGL(obPoint);
		if (m_pChildren != null && m_pChildren.Count > 0)
		{
			foreach (CCNode pChild in m_pChildren)
			{
				if (pChild != null && pChild.visible && ((CCMenuItem)pChild).Enabled)
				{
					CCPoint point = pChild.convertToNodeSpace(obPoint);
					CCRect cCRect = ((CCMenuItem)pChild).rect();
					cCRect.origin = CCPoint.Zero;
					if (CCRect.CCRectContainsPoint(cCRect, point))
					{
						return (CCMenuItem)pChild;
					}
				}
			}
		}
		return null;
	}
}
