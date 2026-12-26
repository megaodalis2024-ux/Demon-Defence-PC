namespace cocos2d;

public class CCFlipX : CCActionInstant
{
	private bool m_bFlipX;

	public CCFlipX()
	{
		m_bFlipX = false;
	}

	~CCFlipX()
	{
	}

	public static CCFlipX actionWithFlipX(bool x)
	{
		CCFlipX cCFlipX = new CCFlipX();
		if (cCFlipX != null && cCFlipX.initWithFlipX(x))
		{
			return cCFlipX;
		}
		return null;
	}

	public bool initWithFlipX(bool x)
	{
		m_bFlipX = x;
		return true;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		((CCSprite)pTarget).IsFlipX = m_bFlipX;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithFlipX(!m_bFlipX);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCFlipX cCFlipX = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCFlipX = (CCFlipX)pZone.m_pCopyObject;
		}
		else
		{
			cCFlipX = new CCFlipX();
			pZone = new CCZone(cCFlipX);
		}
		base.copyWithZone(pZone);
		cCFlipX.initWithFlipX(m_bFlipX);
		return cCFlipX;
	}
}
