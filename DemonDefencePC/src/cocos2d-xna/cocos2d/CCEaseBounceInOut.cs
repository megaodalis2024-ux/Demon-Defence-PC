namespace cocos2d;

public class CCEaseBounceInOut : CCEaseBounce
{
	public override void update(float time)
	{
		float num = 0f;
		if (time < 0.5f)
		{
			time *= 2f;
			num = (1f - bounceTime(1f - time)) * 0.5f;
		}
		else
		{
			num = bounceTime(time * 2f - 1f) * 0.5f + 0.5f;
		}
		m_pOther.update(num);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseBounceInOut cCEaseBounceInOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseBounceInOut = pZone.m_pCopyObject as CCEaseBounceInOut;
		}
		else
		{
			cCEaseBounceInOut = new CCEaseBounceInOut();
			pZone = new CCZone(cCEaseBounceInOut);
		}
		cCEaseBounceInOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseBounceInOut;
	}

	public new static CCEaseBounceInOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseBounceInOut cCEaseBounceInOut = new CCEaseBounceInOut();
		cCEaseBounceInOut?.initWithAction(pAction);
		return cCEaseBounceInOut;
	}
}
