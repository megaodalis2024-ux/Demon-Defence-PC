namespace cocos2d;

public class CCPlace : CCActionInstant
{
	private CCPoint m_tPosition;

	public CCPlace()
	{
		m_tPosition = new CCPoint();
	}

	~CCPlace()
	{
	}

	public static CCPlace actionWithPosition(CCPoint pos)
	{
		CCPlace cCPlace = new CCPlace();
		if (cCPlace != null && cCPlace.initWithPosition(pos))
		{
			return cCPlace;
		}
		return null;
	}

	public bool initWithPosition(CCPoint pos)
	{
		m_tPosition = pos;
		return true;
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCPlace cCPlace = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCPlace = (CCPlace)pZone.m_pCopyObject;
		}
		else
		{
			cCPlace = new CCPlace();
			pZone = new CCZone(cCPlace);
		}
		base.copyWithZone(pZone);
		cCPlace.initWithPosition(m_tPosition);
		return cCPlace;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_pTarget.position = m_tPosition;
	}
}
