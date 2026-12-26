using System.Collections.Generic;

namespace cocos2d;

public class CCPointArray
{
	private List<CCPoint> m_pControlPoints;

	public static CCPointArray arrayWithCapacity(int capacity)
	{
		return new CCPointArray(new List<CCPoint>(capacity));
	}

	public static CCPointArray create(int capacity)
	{
		return new CCPointArray(new List<CCPoint>(capacity));
	}

	public static CCPointArray create(List<CCPoint> pts)
	{
		return new CCPointArray(pts);
	}

	public CCPointArray()
	{
	}

	public CCPointArray copy()
	{
		return new CCPointArray(m_pControlPoints);
	}

	public CCPointArray(List<CCPoint> copy)
	{
		m_pControlPoints = copy;
	}

	public bool initWithCapacity(int capacity)
	{
		m_pControlPoints = new List<CCPoint>(capacity);
		return true;
	}

	public void addControlPoint(CCPoint controlPoint)
	{
		m_pControlPoints.Add(controlPoint);
	}

	public void insertControlPoint(CCPoint controlPoint, int index)
	{
		m_pControlPoints[index] = controlPoint;
	}

	public void replaceControlPoint(CCPoint controlPoint, int index)
	{
		CCPoint value = new CCPoint(controlPoint);
		m_pControlPoints[index] = value;
	}

	public CCPoint getControlPointAtIndex(int index)
	{
		return m_pControlPoints[index];
	}

	public void removeControlPointAtIndex(int index)
	{
		m_pControlPoints.RemoveAt(index);
	}

	public int count()
	{
		return m_pControlPoints.Count;
	}

	public CCPointArray reverse()
	{
		List<CCPoint> list = new List<CCPoint>(m_pControlPoints);
		list.Reverse();
		return new CCPointArray(list);
	}

	public void reverseInline()
	{
		int num = m_pControlPoints.Count;
		for (int i = 0; i < num / 2; i++)
		{
			CCPoint value = m_pControlPoints[i];
			m_pControlPoints[i] = m_pControlPoints[num - i - 1];
			m_pControlPoints[num - i - 1] = value;
		}
	}

	public List<CCPoint> getControlPoints()
	{
		return m_pControlPoints;
	}

	public void setControlPoints(List<CCPoint> controlPoints)
	{
		m_pControlPoints = controlPoints;
	}
}
