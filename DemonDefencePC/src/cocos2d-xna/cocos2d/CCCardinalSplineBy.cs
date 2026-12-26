namespace cocos2d;

public class CCCardinalSplineBy : CCCardinalSplineTo
{
	protected CCPoint m_startPosition;

	public new static CCCardinalSplineBy actionWithDuration(float duration, CCPointArray points, float tension)
	{
		return create(duration, points, tension);
	}

	public new static CCCardinalSplineBy create(float duration, CCPointArray points, float tension)
	{
		CCCardinalSplineBy cCCardinalSplineBy = new CCCardinalSplineBy();
		cCCardinalSplineBy.initWithDuration(duration, points, tension);
		return cCCardinalSplineBy;
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_startPosition = pTarget.position;
	}

	public new virtual CCActionInterval reverse()
	{
		CCPointArray cCPointArray = m_pPoints.copy();
		CCPoint v = cCPointArray.getControlPointAtIndex(0);
		for (int i = 1; i < cCPointArray.count(); i++)
		{
			CCPoint controlPointAtIndex = cCPointArray.getControlPointAtIndex(i);
			CCPoint controlPoint = controlPointAtIndex.Sub(v);
			cCPointArray.replaceControlPoint(controlPoint, i);
			v = controlPointAtIndex;
		}
		CCPointArray cCPointArray2 = cCPointArray.reverse();
		v = cCPointArray2.getControlPointAtIndex(cCPointArray2.count() - 1);
		cCPointArray2.removeControlPointAtIndex(cCPointArray2.count() - 1);
		v = v.Neg();
		cCPointArray2.insertControlPoint(v, 0);
		for (int j = 1; j < cCPointArray2.count(); j++)
		{
			CCPoint controlPointAtIndex2 = cCPointArray2.getControlPointAtIndex(j);
			controlPointAtIndex2 = controlPointAtIndex2.Neg();
			CCPoint cCPoint = controlPointAtIndex2.Add(v);
			cCPointArray2.replaceControlPoint(cCPoint, j);
			v = cCPoint;
		}
		return create(m_fDuration, cCPointArray2, m_fTension);
	}

	public new virtual void updatePosition(CCPoint newPos)
	{
		m_pTarget.position = newPos.Add(m_startPosition);
	}
}
