namespace cocos2d;

public class CCEaseBackIn : CCActionEase
{
	public override void update(float time)
	{
		float num = 1.70158f;
		m_pOther.update(time * time * ((num + 1f) * time - num));
	}

	public override CCFiniteTimeAction reverse()
	{
		return CCEaseBackOut.actionWithAction((CCActionInterval)m_pOther.reverse());
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseBackIn cCEaseBackIn = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseBackIn = pZone.m_pCopyObject as CCEaseBackIn;
		}
		else
		{
			cCEaseBackIn = new CCEaseBackIn();
			pZone = new CCZone(cCEaseBackIn);
		}
		cCEaseBackIn.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseBackIn;
	}

	public new static CCEaseBackIn actionWithAction(CCActionInterval pAction)
	{
		CCEaseBackIn cCEaseBackIn = new CCEaseBackIn();
		cCEaseBackIn?.initWithAction(pAction);
		return cCEaseBackIn;
	}
}
