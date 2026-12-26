using System.Collections.Generic;

namespace cocos2d;

public class CCAnimate : CCActionInterval
{
	private CCAnimation m_pAnimation;

	private CCSpriteFrame m_pOrigFrame;

	private bool m_bRestoreOriginalFrame;

	public static CCAnimate actionWithAnimation(CCAnimation pAnimation)
	{
		CCAnimate cCAnimate = new CCAnimate();
		cCAnimate.initWithAnimation(pAnimation, bRestoreOriginalFrame: true);
		return cCAnimate;
	}

	public bool initWithAnimation(CCAnimation pAnimation)
	{
		return initWithAnimation(pAnimation, bRestoreOriginalFrame: true);
	}

	public static CCAnimate actionWithAnimation(CCAnimation pAnimation, bool bRestoreOriginalFrame)
	{
		CCAnimate cCAnimate = new CCAnimate();
		cCAnimate.initWithAnimation(pAnimation, bRestoreOriginalFrame);
		return cCAnimate;
	}

	public bool initWithAnimation(CCAnimation pAnimation, bool bRestoreOriginalFrame)
	{
		if (initWithDuration((float)pAnimation.getFrames().Count * pAnimation.getDelay()))
		{
			m_bRestoreOriginalFrame = bRestoreOriginalFrame;
			m_pAnimation = pAnimation;
			m_pOrigFrame = null;
			return true;
		}
		return false;
	}

	public static CCAnimate actionWithDuration(float duration, CCAnimation pAnimation, bool bRestoreOriginalFrame)
	{
		CCAnimate cCAnimate = new CCAnimate();
		cCAnimate.initWithDuration(duration, pAnimation, bRestoreOriginalFrame);
		return cCAnimate;
	}

	public bool initWithDuration(float duration, CCAnimation pAnimation, bool bRestoreOriginalFrame)
	{
		if (initWithDuration(duration))
		{
			m_bRestoreOriginalFrame = bRestoreOriginalFrame;
			m_pAnimation = pAnimation;
			m_pOrigFrame = null;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCAnimate cCAnimate = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCAnimate = (CCAnimate)pZone.m_pCopyObject;
		}
		else
		{
			cCAnimate = new CCAnimate();
			pZone = new CCZone(cCAnimate);
		}
		base.copyWithZone(pZone);
		cCAnimate.initWithDuration(m_fDuration, m_pAnimation, m_bRestoreOriginalFrame);
		return cCAnimate;
	}

	~CCAnimate()
	{
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		CCSprite cCSprite = (CCSprite)pTarget;
		if (m_bRestoreOriginalFrame)
		{
			m_pOrigFrame = cCSprite.DisplayFrame;
		}
	}

	public override void stop()
	{
		if (m_bRestoreOriginalFrame && m_pTarget != null)
		{
			((CCSprite)m_pTarget).DisplayFrame = m_pOrigFrame;
		}
		base.stop();
	}

	public override void update(float time)
	{
		List<CCSpriteFrame> frames = m_pAnimation.getFrames();
		int count = frames.Count;
		int num = (int)(time * (float)count);
		if (num >= count)
		{
			num = count - 1;
		}
		CCSprite cCSprite = (CCSprite)m_pTarget;
		if (!cCSprite.isFrameDisplayed(frames[num]))
		{
			cCSprite.DisplayFrame = frames[num];
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		List<CCSpriteFrame> frames = m_pAnimation.getFrames();
		List<CCSpriteFrame> list = new List<CCSpriteFrame>(frames.Count);
		if (frames.Count > 0)
		{
			for (int num = frames.Count - 1; num >= 0; num--)
			{
				CCSpriteFrame cCSpriteFrame = frames[num];
				if (cCSpriteFrame == null)
				{
					break;
				}
				list.Insert(frames.Count - 1 - num, (CCSpriteFrame)cCSpriteFrame.copy());
			}
		}
		CCAnimation pAnimation = CCAnimation.animationWithFrames(list, m_pAnimation.getDelay());
		return actionWithDuration(m_fDuration, pAnimation, m_bRestoreOriginalFrame);
	}
}
