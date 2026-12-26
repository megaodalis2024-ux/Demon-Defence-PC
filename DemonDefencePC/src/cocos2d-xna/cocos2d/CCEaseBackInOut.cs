namespace cocos2d;

public class CCEaseBackInOut : CCActionEase
{
	public override void update(float time)
	{
		float num = 2.5949094f;
		time *= 2f;
		if (time < 1f)
		{
			m_pOther.update(time * time * ((num + 1f) * time - num) / 2f);
			return;
		}
		time -= 2f;
		m_pOther.update(time * time * (num + 1f + num) / 2f + 1f);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCEaseBackInOut cCEaseBackInOut = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCEaseBackInOut = pZone.m_pCopyObject as CCEaseBackInOut;
		}
		else
		{
			cCEaseBackInOut = new CCEaseBackInOut();
			pZone = new CCZone(cCEaseBackInOut);
		}
		cCEaseBackInOut.initWithAction((CCActionInterval)m_pOther.copy());
		return cCEaseBackInOut;
	}

	public new static CCEaseBackInOut actionWithAction(CCActionInterval pAction)
	{
		CCEaseBackInOut cCEaseBackInOut = new CCEaseBackInOut();
		cCEaseBackInOut?.initWithAction(pAction);
		return cCEaseBackInOut;
	}
}
