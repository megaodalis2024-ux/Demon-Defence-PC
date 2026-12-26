namespace cocos2d;

public class CCEaseBackOut : CCActionEase
{
	public override void update(float time)
	{
		float num = 1.70158f;
		time--;
		m_pOther.update(time * time * ((num + 1f) * time + num) + 1f);
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseBackIn.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseBackOut cCEaseBackOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseBackOut = pZone.m_pCopyObject as CCEaseBackOut;
		}
		else
		{
			cCEaseBackOut = new CCEaseBackOut();
			pZone = new CCZone(cCEaseBackOut);
		}
		cCEaseBackOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseBackOut;
	}

	public new static CCEaseBackOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseBackOut cCEaseBackOut = new CCEaseBackOut();
		cCEaseBackOut?.initWithAction(pAction);
		return cCEaseBackOut;
	}
}
