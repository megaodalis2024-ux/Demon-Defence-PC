namespace cocos2d;

public class CCCardinalSplineTo : CCActionInterval
{
	protected CCPointArray m_pPoints;

	protected float m_fDeltaT;

	protected float m_fTension;

	public static CCCardinalSplineTo actionWithDuration(float duration, CCPointArray points, float tension)
	{
		return create(duration, points, tension);
	}

	public static CCCardinalSplineTo create(float duration, CCPointArray points, float tension)
	{
		CCCardinalSplineTo cCCardinalSplineTo = new CCCardinalSplineTo();
		cCCardinalSplineTo.initWithDuration(duration, points, tension);
		return cCCardinalSplineTo;
	}

	public virtual bool initWithDuration(float duration, CCPointArray points, float tension)
	{
		if (points == null || points.count() == 0)
		{
			return false;
		}
		if (initWithDuration(duration))
		{
			setPoints(points);
			m_fTension = tension;
			return true;
		}
		return false;
	}

	public new virtual CCCardinalSplineTo copyWithZone(CCZone pZone)
	{
		CCCardinalSplineTo cCCardinalSplineTo;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCCardinalSplineTo = (CCCardinalSplineTo)pZone.m_pCopyObject;
		}
		else
		{
			cCCardinalSplineTo = new CCCardinalSplineTo();
			pZone = new CCZone(cCCardinalSplineTo);
		}
		base.copyWithZone(pZone);
		cCCardinalSplineTo.initWithDuration(duration, m_pPoints, m_fTension);
		return cCCardinalSplineTo;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_fDeltaT = 1f / (float)m_pPoints.count();
	}

	public override void update(float time)
	{
		int num;
		float t;
		if (time == 1f)
		{
			num = m_pPoints.count() - 1;
			t = 1f;
		}
		else
		{
			num = (int)(time / m_fDeltaT);
			t = (time - m_fDeltaT * (float)num) / m_fDeltaT;
		}
		CCPoint controlPointAtIndex = m_pPoints.getControlPointAtIndex(num - 1);
		CCPoint controlPointAtIndex2 = m_pPoints.getControlPointAtIndex(num);
		CCPoint controlPointAtIndex3 = m_pPoints.getControlPointAtIndex(num + 1);
		CCPoint controlPointAtIndex4 = m_pPoints.getControlPointAtIndex(num + 2);
		CCPoint newPos = ccUtils.ccCardinalSplineAt(controlPointAtIndex, controlPointAtIndex2, controlPointAtIndex3, controlPointAtIndex4, m_fTension, t);
		updatePosition(newPos);
	}

	public new virtual CCActionInterval reverse()
	{
		CCPointArray points = m_pPoints.reverse();
		return create(m_fDuration, points, m_fTension);
	}

	public virtual void updatePosition(CCPoint newPos)
	{
		m_pTarget.position = new CCPoint(newPos);
	}

	public virtual CCPointArray getPoints()
	{
		return m_pPoints;
	}

	public virtual void setPoints(CCPointArray points)
	{
		m_pPoints = points;
	}
}
