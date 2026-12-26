namespace cocos2d;

public class CCEaseBounce : CCActionEase
{
	public float bounceTime(float time)
	{
		if ((double)time < 372.0 / 1023.0)
		{
			return 7.5625f * time * time;
		}
		if ((double)time < 744.0 / 1023.0)
		{
			time -= 558f / 1023f;
			return 7.5625f * time * time + 0.75f;
		}
		if ((double)time < 930.0 / 1023.0)
		{
			time -= 837f / 1023f;
			return 7.5625f * time * time + 0.9375f;
		}
		time -= 21f / 22f;
		return 7.5625f * time * time + 63f / 64f;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseBounce cCEaseBounce = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseBounce = pZone.m_pCopyObject as CCEaseBounce;
		}
		else
		{
			cCEaseBounce = new CCEaseBounce();
			pZone = new CCZone(cCEaseBounce);
		}
		cCEaseBounce.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseBounce;
	}

	public new static CCEaseBounce actionWithAction(CCActionInterval pAction)
	{
		CCEaseBounce cCEaseBounce = new CCEaseBounce();
		cCEaseBounce?.initWithAction(pAction);
		return cCEaseBounce;
	}
}
