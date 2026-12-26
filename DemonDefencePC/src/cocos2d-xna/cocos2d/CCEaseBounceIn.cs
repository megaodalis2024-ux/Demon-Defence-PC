namespace cocos2d;

public class CCEaseBounceIn : CCEaseBounce
{
	public override void update(float time)
	{
		float dt = 1f - bounceTime(1f - time);
		m_pOther.update(dt);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseBounceOut.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseBounceIn cCEaseBounceIn = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseBounceIn = pZone.m_pCopyObject as CCEaseBounceIn;
		}
		else
		{
			cCEaseBounceIn = new CCEaseBounceIn();
			pZone = new CCZone(cCEaseBounceIn);
		}
		cCEaseBounceIn.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseBounceIn;
	}

	public new static CCEaseBounceIn actionWithAction(CCActionInterval pAction)
	{
		CCEaseBounceIn cCEaseBounceIn = new CCEaseBounceIn();
		cCEaseBounceIn?.initWithAction(pAction);
		return cCEaseBounceIn;
	}
}
