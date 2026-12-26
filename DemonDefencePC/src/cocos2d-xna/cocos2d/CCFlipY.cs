namespace cocos2d;

public class CCFlipY : CCActionInstant
{
	private bool m_bFlipY;

	public CCFlipY()
	{
		m_bFlipY = false;
	}

	~CCFlipY()
	{
	}

	public static CCFlipY actionWithFlipY(bool y)
	{
		CCFlipY cCFlipY = new CCFlipY();
		if (cCFlipY != null && cCFlipY.initWithFlipY(y))
		{
			return cCFlipY;
		}
		return null;
	}

	public bool initWithFlipY(bool y)
	{
		m_bFlipY = y;
		return true;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		((CCSprite)pTarget).IsFlipY = m_bFlipY;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithFlipY(!m_bFlipY);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCFlipY cCFlipY = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCFlipY = (CCFlipY)pZone.m_pCopyObject;
		}
		else
		{
			cCFlipY = new CCFlipY();
			pZone = new CCZone(cCFlipY);
		}
		base.copyWithZone(pZone);
		cCFlipY.initWithFlipY(m_bFlipY);
		return cCFlipY;
	}
}
