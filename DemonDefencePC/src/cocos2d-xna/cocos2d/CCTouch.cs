namespace cocos2d;

public class CCTouch : CCObject
{
	private int m_nViewId;

	private CCPoint m_point;

	private CCPoint m_prevPoint;

	public CCTouch()
		: this(0, 0f, 0f)
	{
	}

	public CCTouch(int nViewId, float x, float y)
	{
		m_nViewId = nViewId;
		m_point = new CCPoint(x, y);
		m_prevPoint = new CCPoint(x, y);
	}

	/// <summary>PC 2.5D: nodo que esta atendiendo el toque ahora (lo fija CCTouchDispatcher).</summary>
	public static object CurrentHandler;

	public CCPoint locationInView(int nViewId)
	{
		return DemonDefencePC.Camera25D.MapTouch(m_point, CurrentHandler);
	}

	public CCPoint previousLocationInView(int nViewId)
	{
		return DemonDefencePC.Camera25D.MapTouch(m_prevPoint, CurrentHandler);
	}

	public int view()
	{
		return m_nViewId;
	}

	public void SetTouchInfo(int nViewId, float x, float y)
	{
		m_nViewId = nViewId;
		m_prevPoint = new CCPoint(m_point.x, m_point.y);
		m_point.x = x;
		m_point.y = y;
	}
}
