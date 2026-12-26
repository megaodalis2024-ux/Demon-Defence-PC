using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCAnimation : CCObject
{
	protected string m_nameStr;

	protected float m_fDelay;

	protected List<CCSpriteFrame> m_pobFrames;

	public CCAnimation()
	{
		m_nameStr = null;
		m_pobFrames = new List<CCSpriteFrame>();
	}

	public bool initWithFrames(List<CCSpriteFrame> pFrames)
	{
		return initWithFrames(pFrames, 0f);
	}

	public bool initWithFrames(List<CCSpriteFrame> pFrames, float delay)
	{
		m_fDelay = delay;
		m_pobFrames = pFrames;
		return true;
	}

	public void addFrame(CCSpriteFrame pFrame)
	{
		m_pobFrames.Add(pFrame);
	}

	public void addFrameWithFileName(string pszFileName)
	{
		CCTexture2D cCTexture2D = CCTextureCache.sharedTextureCache().addImage(pszFileName);
		CCRect cCRect = new CCRect(0f, 0f, 0f, 0f);
		cCRect.size = cCTexture2D.getContentSize();
		CCSpriteFrame item = CCSpriteFrame.frameWithTexture(cCTexture2D, cCRect);
		m_pobFrames.Add(item);
	}

	public void addFrameWithTexture(CCTexture2D pobTexture, CCRect rect)
	{
		CCSpriteFrame item = CCSpriteFrame.frameWithTexture(pobTexture, rect);
		m_pobFrames.Add(item);
		throw new NotFiniteNumberException();
	}

	public bool init()
	{
		return initWithFrames(new List<CCSpriteFrame>(), 0f);
	}

	public static CCAnimation animation()
	{
		CCAnimation cCAnimation = new CCAnimation();
		cCAnimation.init();
		return cCAnimation;
	}

	public static CCAnimation animationWithFrames(List<CCSpriteFrame> frames)
	{
		CCAnimation cCAnimation = new CCAnimation();
		cCAnimation.initWithFrames(frames);
		return cCAnimation;
	}

	public static CCAnimation animationWithFrames(List<CCSpriteFrame> frames, float delay)
	{
		CCAnimation cCAnimation = new CCAnimation();
		cCAnimation.initWithFrames(frames, delay);
		return cCAnimation;
	}

	public string getName()
	{
		return m_nameStr;
	}

	public void setName(string pszName)
	{
		m_nameStr = pszName;
	}

	public float getDelay()
	{
		return m_fDelay;
	}

	public void setDelay(float fDelay)
	{
		m_fDelay = fDelay;
	}

	public List<CCSpriteFrame> getFrames()
	{
		return m_pobFrames;
	}

	public void setFrames(List<CCSpriteFrame> pFrames)
	{
		m_pobFrames = pFrames;
	}
}
