namespace cocos2d;

public class CCEaseBounceOut : CCEaseBounce
{
	public override void update(float time)
	{
		float dt = bounceTime(time);
		m_pOther.update(dt);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseBounceIn.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseBounceOut cCEaseBounceOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseBounceOut = pZone.m_pCopyObject as CCEaseBounceOut;
		}
		else
		{
			cCEaseBounceOut = new CCEaseBounceOut();
			pZone = new CCZone(cCEaseBounceOut);
		}
		cCEaseBounceOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseBounceOut;
	}

	public new static CCEaseBounceOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseBounceOut cCEaseBounceOut = new CCEaseBounceOut();
		cCEaseBounceOut?.initWithAction(pAction);
		return cCEaseBounceOut;
	}
}
