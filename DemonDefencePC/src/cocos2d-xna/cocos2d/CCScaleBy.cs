namespace cocos2d;

public class CCScaleBy : CCScaleTo
{
	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_fDeltaX = m_fStartScaleX * m_fEndScaleX - m_fStartScaleX;
		m_fDeltaY = m_fStartScaleY * m_fEndScaleY - m_fStartScaleY;
	}

	public override CCFiniteTimeAction reverse()
	{
		return actionWithDuration(m_fDuration, 1f / m_fEndScaleX, 1f / m_fEndScaleY);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCScaleTo cCScaleTo = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCScaleTo = (CCScaleBy)pZone.m_pCopyObject;
		}
		else
		{
			cCScaleTo = new CCScaleBy();
			pZone = new CCZone(cCScaleTo);
		}
		base.copyWithZone(pZone);
		cCScaleTo.initWithDuration(m_fDuration, m_fEndScaleX, m_fEndScaleY);
		return cCScaleTo;
	}

	public new static CCScaleBy actionWithDuration(float duration, float s)
	{
		CCScaleBy cCScaleBy = new CCScaleBy();
		cCScaleBy.initWithDuration(duration, s);
		return cCScaleBy;
	}

	public new static CCScaleBy actionWithDuration(float duration, float sx, float sy)
	{
		CCScaleBy cCScaleBy = new CCScaleBy();
		cCScaleBy.initWithDuration(duration, sx, sy);
		return cCScaleBy;
	}
}
