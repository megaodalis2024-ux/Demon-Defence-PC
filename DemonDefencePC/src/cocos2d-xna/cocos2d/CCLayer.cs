using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCLayer : CCNode, ICCTargetedTouchDelegate, ICCStandardTouchDelegate, ICCTouchDelegate
{
	protected bool m_bIsTouchEnabled;

	private bool m_bIsAccelerometerEnabled;

	private bool m_bIsKeypadEnabled;

	public bool isTouchEnabled
	{
		get
		{
			return m_bIsTouchEnabled;
		}
		set
		{
			if (m_bIsTouchEnabled == value)
			{
				return;
			}
			m_bIsTouchEnabled = value;
			if (isRunning)
			{
				if (value)
				{
					registerWithTouchDispatcher();
				}
				else
				{
					CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
				}
			}
		}
	}

	public bool isAccelerometerEnabled
	{
		get
		{
			return m_bIsAccelerometerEnabled;
		}
		set
		{
			if (value == m_bIsAccelerometerEnabled)
			{
				return;
			}
			m_bIsAccelerometerEnabled = value;
			if (isRunning)
			{
				if (value)
				{
					throw new NotImplementedException();
				}
				throw new NotImplementedException();
			}
		}
	}

	public bool isKeypadEnabled
	{
		get
		{
			return m_bIsKeypadEnabled;
		}
		set
		{
			if (value == m_bIsKeypadEnabled)
			{
				return;
			}
			m_bIsKeypadEnabled = value;
			if (isRunning)
			{
				if (value)
				{
					throw new NotImplementedException();
				}
				throw new NotImplementedException();
			}
		}
	}

	public CCLayer()
	{
		anchorPoint = CCPointExtension.ccp(0.5f, 0.5f);
		isRelativeAnchorPoint = false;
	}

	public new static CCLayer node()
	{
		CCLayer cCLayer = new CCLayer();
		if (cCLayer.init())
		{
			return cCLayer;
		}
		return null;
	}

	public virtual bool init()
	{
		bool result = false;
		CCDirector cCDirector = CCDirector.sharedDirector();
		if (cCDirector != null)
		{
			contentSize = cCDirector.getWinSize();
			m_bIsTouchEnabled = false;
			m_bIsAccelerometerEnabled = false;
			result = true;
		}
		return result;
	}

	public override void onEnter()
	{
		if (m_bIsTouchEnabled)
		{
			registerWithTouchDispatcher();
		}
		base.onEnter();
		if (m_bIsAccelerometerEnabled)
		{
			throw new NotImplementedException();
		}
		_ = m_bIsKeypadEnabled;
	}

	public override void onExit()
	{
		if (m_bIsTouchEnabled)
		{
			CCTouchDispatcher.sharedDispatcher().removeDelegate(this);
		}
		if (m_bIsAccelerometerEnabled)
		{
			throw new NotImplementedException();
		}
		_ = m_bIsKeypadEnabled;
		base.onExit();
	}

	public override void onEnterTransitionDidFinish()
	{
		if (m_bIsAccelerometerEnabled)
		{
			throw new NotImplementedException();
		}
		base.onEnterTransitionDidFinish();
	}

	public virtual bool ccTouchBegan(CCTouch touch, CCEvent event_)
	{
		return true;
	}

	public virtual void ccTouchMoved(CCTouch touch, CCEvent event_)
	{
	}

	public virtual void ccTouchEnded(CCTouch touch, CCEvent event_)
	{
	}

	public virtual void ccTouchCancelled(CCTouch touch, CCEvent event_)
	{
	}

	public virtual void ccTouchesBegan(List<CCTouch> touches, CCEvent event_)
	{
	}

	public virtual void ccTouchesMoved(List<CCTouch> touches, CCEvent event_)
	{
	}

	public virtual void ccTouchesEnded(List<CCTouch> touches, CCEvent event_)
	{
	}

	public virtual void ccTouchesCancelled(List<CCTouch> touches, CCEvent event_)
	{
	}

	public virtual void registerWithTouchDispatcher()
	{
		CCTouchDispatcher.sharedDispatcher().addStandardDelegate(this, 0);
	}
}
