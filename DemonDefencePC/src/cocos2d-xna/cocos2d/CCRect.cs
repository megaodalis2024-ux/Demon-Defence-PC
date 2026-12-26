namespace cocos2d;

public class CCRect
{
	public CCPoint origin;

	public CCSize size;

	public CCRect()
		: this(0f, 0f, 0f, 0f)
	{
	}

	public CCRect(CCRect copy)
	{
		origin = new CCPoint(copy.origin.x, copy.origin.y);
		size = new CCSize(copy.size.width, copy.size.height);
	}

	public CCRect(float x, float y, float width, float height)
	{
		origin = new CCPoint();
		size = new CCSize();
		origin.x = x;
		origin.y = y;
		size.width = width;
		size.height = height;
	}

	public static float CCRectGetMinX(CCRect rect)
	{
		return rect.origin.x;
	}

	public static float CCRectGetMaxX(CCRect rect)
	{
		return rect.origin.x + rect.size.width;
	}

	public static float CCRectGetMidX(CCRect rect)
	{
		return rect.origin.x + rect.size.width / 2f;
	}

	public static float CCRectGetMinY(CCRect rect)
	{
		return rect.origin.y;
	}

	public static float CCRectGetMaxY(CCRect rect)
	{
		return rect.origin.y + rect.size.height;
	}

	public static float CCRectGetMidY(CCRect rect)
	{
		return rect.origin.y + rect.size.height / 2f;
	}

	public static bool CCRectEqualToRect(CCRect rect1, CCRect rect2)
	{
		if (rect1 == null || rect2 == null)
		{
			return false;
		}
		if (CCPoint.CCPointEqualToPoint(rect1.origin, rect2.origin))
		{
			return CCSize.CCSizeEqualToSize(rect1.size, rect2.size);
		}
		return false;
	}

	public static bool CCRectContainsPoint(CCRect rect, CCPoint point)
	{
		bool result = false;
		if (rect != null)
		{
			if (float.IsNaN(point.x))
			{
				point.x = 0f;
			}
			if (float.IsNaN(point.y))
			{
				point.y = 0f;
			}
			CCRectGetMinX(rect);
			CCRectGetMaxX(rect);
			CCRectGetMinY(rect);
			CCRectGetMaxY(rect);
			if (point.x >= CCRectGetMinX(rect) && point.x <= CCRectGetMaxX(rect) && point.y >= CCRectGetMinY(rect) && point.y <= CCRectGetMaxY(rect))
			{
				result = true;
			}
		}
		return result;
	}

	public static CCRect CCRectUnion(CCRect rectA, CCRect rectB)
	{
		float num = rectA.origin.x;
		float x = rectB.origin.x;
		float num2 = num + rectA.size.width;
		float num3 = x + rectB.size.width;
		if (x < num)
		{
			num = x;
		}
		if (num3 > num2)
		{
			num2 = num3;
		}
		float num4 = rectA.origin.y;
		float y = rectB.origin.y;
		float num5 = num4 + rectA.size.height;
		float num6 = y + rectB.size.height;
		if (y < num4)
		{
			num4 = y;
		}
		if (num6 > num5)
		{
			num5 = num6;
		}
		return new CCRect(num, num4, num2 - num, num5 - num4);
	}

	public static bool CCRectIntersetsRect(CCRect rectA, CCRect rectB)
	{
		bool result = false;
		if (rectA != null && rectB != null)
		{
			result = !(CCRectGetMaxX(rectA) < CCRectGetMinX(rectB)) && !(CCRectGetMaxX(rectB) < CCRectGetMinX(rectA)) && !(CCRectGetMaxY(rectA) < CCRectGetMinY(rectB)) && !(CCRectGetMaxY(rectB) < CCRectGetMinY(rectA));
		}
		return result;
	}
}
