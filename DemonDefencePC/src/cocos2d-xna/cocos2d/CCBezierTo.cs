namespace cocos2d;

public class CCBezierTo : CCBezierBy
{
	public new static CCBezierTo actionWithDuration(float t, ccBezierConfig c)
	{
		CCBezierTo cCBezierTo = new CCBezierTo();
		cCBezierTo.initWithDuration(t, c);
		return cCBezierTo;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_sConfig.controlPoint_1 = CCPointExtension.ccpSub(m_sConfig.controlPoint_1, m_startPosition);
		m_sConfig.controlPoint_2 = CCPointExtension.ccpSub(m_sConfig.controlPoint_2, m_startPosition);
		m_sConfig.endPosition = CCPointExtension.ccpSub(m_sConfig.endPosition, m_startPosition);
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCBezierTo cCBezierTo = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCBezierTo = cCZone.m_pCopyObject as CCBezierTo;
			if (cCBezierTo == null)
			{
				return null;
			}
		}
		else
		{
			cCBezierTo = new CCBezierTo();
			cCZone = new CCZone(cCBezierTo);
		}
		base.copyWithZone(cCZone);
		cCBezierTo.initWithDuration(m_fDuration, m_sConfig);
		return cCBezierTo;
	}
}
