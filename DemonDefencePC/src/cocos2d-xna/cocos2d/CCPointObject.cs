namespace cocos2d;

public class CCPointObject
{
	private CCPoint m_tRatio;

	private CCPoint m_tOffset;

	private CCNode m_pChild;

	public CCPoint Ratio
	{
		get
		{
			return m_tRatio;
		}
		set
		{
			m_tRatio = value;
		}
	}

	public CCPoint Offset
	{
		get
		{
			return m_tOffset;
		}
		set
		{
			m_tOffset = value;
		}
	}

	public CCNode Child
	{
		get
		{
			return m_pChild;
		}
		set
		{
			m_pChild = value;
		}
	}

	public static CCPointObject pointWithCCPoint(CCPoint ratio, CCPoint offset)
	{
		CCPointObject cCPointObject = new CCPointObject();
		cCPointObject.initWithCCPoint(ratio, offset);
		return cCPointObject;
	}

	public bool initWithCCPoint(CCPoint ratio, CCPoint offset)
	{
		m_tRatio = ratio;
		m_tOffset = offset;
		m_pChild = null;
		return true;
	}
}
