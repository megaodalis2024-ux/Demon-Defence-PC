using System;

namespace cocos2d;

public class CCPoint
{
	private float _x;

	private float _y;

	public static readonly CCPoint CCPointZero = new CCPoint(0f, 0f);

	public float x
	{
		get
		{
			return _x;
		}
		set
		{
			_x = value;
		}
	}

	public float y
	{
		get
		{
			return _y;
		}
		set
		{
			_y = value;
		}
	}

	public bool IsZero
	{
		get
		{
			if (_x == 0f)
			{
				return _y == 0f;
			}
			return false;
		}
	}

	public static CCPoint Zero => new CCPoint(0f, 0f);

	public CCPoint()
	{
		_x = 0f;
		_y = 0f;
	}

	public CCPoint(CCPoint copy)
	{
		_x = copy.x;
		_y = copy.y;
	}

	public CCPoint(float x, float y)
	{
		_x = x;
		_y = y;
	}

	public CCPoint Add(CCPoint pt)
	{
		return new CCPoint(x + pt.x, y + pt.y);
	}

	public CCPoint Neg()
	{
		return ccp(0f - x, 0f - y);
	}

	public CCPoint ccp(float x, float y)
	{
		return new CCPoint(x, y);
	}

	public CCPoint Sub(CCPoint v2)
	{
		return ccp(x - v2.x, y - v2.y);
	}

	public CCPoint Mult(float s)
	{
		return ccp(x * s, y * s);
	}

	public CCPoint Midpoint(CCPoint v2)
	{
		return Add(v2).Mult(0.5f);
	}

	public float Dot(CCPoint v2)
	{
		return x * v2.x + y * v2.y;
	}

	public float Cross(CCPoint v2)
	{
		return x * v2.y - y * v2.x;
	}

	public CCPoint Perp()
	{
		return ccp(0f - y, x);
	}

	public CCPoint RPerp()
	{
		return ccp(y, 0f - x);
	}

	public CCPoint Project(CCPoint v2)
	{
		return v2.Mult(Dot(v2) / v2.Dot(v2));
	}

	public CCPoint Rotate(CCPoint v2)
	{
		return ccp(x * v2.x - y * v2.y, x * v2.y + y * v2.x);
	}

	public CCPoint Unrotate(CCPoint v2)
	{
		return ccp(x * v2.x + y * v2.y, y * v2.x - x * v2.y);
	}

	public float LengthSQ()
	{
		return Dot(this);
	}

	[Obsolete("Use DistanceSQ instead. This method was a typograhpic error.")]
	public float DistanceCQ(CCPoint v2)
	{
		return DistanceSQ(v2);
	}

	public float DistanceSQ(CCPoint v2)
	{
		return Sub(v2).LengthSQ();
	}

	public static float Length(CCPoint v)
	{
		return (float)Math.Sqrt(v.LengthSQ());
	}

	public static float Distance(CCPoint v1, CCPoint v2)
	{
		return Length(v1.Sub(v2));
	}

	public static CCPoint Normalize(CCPoint v)
	{
		return v.Mult(1f / Length(v));
	}

	public static CCPoint ForAngle(float a)
	{
		return new CCPoint((float)Math.Cos(a), (float)Math.Sin(a));
	}

	public static float ToAngle(CCPoint v)
	{
		return (float)Math.Atan2(v.y, v.x);
	}

	public static CCPoint Lerp(CCPoint a, CCPoint b, float alpha)
	{
		return a.Mult(1f - alpha).Add(b.Mult(alpha));
	}

	public static float clampf(float value, float min_inclusive, float max_inclusive)
	{
		if (min_inclusive > max_inclusive)
		{
			ccMacros.CC_SWAP(ref min_inclusive, ref max_inclusive);
		}
		if (!(value < min_inclusive))
		{
			if (!(value < max_inclusive))
			{
				return max_inclusive;
			}
			return value;
		}
		return min_inclusive;
	}

	public CCPoint Clamp(CCPoint p, CCPoint min_inclusive, CCPoint max_inclusive)
	{
		return new CCPoint(clampf(p.x, min_inclusive.x, max_inclusive.x), clampf(p.y, min_inclusive.y, max_inclusive.y));
	}

	public static CCPoint FromSize(CCSize s)
	{
		return new CCPoint(s.width, s.height);
	}

	public static bool FuzzyEqual(CCPoint a, CCPoint b, float var)
	{
		if (a.x - var <= b.x && b.x <= a.x + var && a.y - var <= b.y && b.y <= a.y + var)
		{
			return true;
		}
		return false;
	}

	public static CCPoint CompMult(CCPoint a, CCPoint b)
	{
		return new CCPoint(a.x * b.x, a.y * b.y);
	}

	public static float AngleSigned(CCPoint a, CCPoint b)
	{
		CCPoint cCPoint = Normalize(a);
		CCPoint cCPoint2 = Normalize(b);
		float num = (float)Math.Atan2(cCPoint.x * cCPoint2.y - cCPoint.y * cCPoint2.x, cCPoint.Dot(cCPoint2));
		if (Math.Abs(num) < ccMacros.FLT_EPSILON)
		{
			return 0f;
		}
		return num;
	}

	public static CCPoint RotateByAngle(CCPoint v, CCPoint pivot, float angle)
	{
		CCPoint cCPoint = v.Sub(pivot);
		float num = (float)Math.Cos(angle);
		float num2 = (float)Math.Sin(angle);
		float num3 = cCPoint.x;
		cCPoint.x = num3 * num - cCPoint.y * num2 + pivot.x;
		cCPoint.y = num3 * num2 + cCPoint.y * num + pivot.y;
		return cCPoint;
	}

	public static bool SegmentIntersect(CCPoint A, CCPoint B, CCPoint C, CCPoint D)
	{
		if (LineIntersect(A, B, C, D, out var S, out var T) && S >= 0f && S <= 1f && T >= 0f && T <= 1f)
		{
			return true;
		}
		return false;
	}

	public static CCPoint IntersectPoint(CCPoint A, CCPoint B, CCPoint C, CCPoint D)
	{
		if (LineIntersect(A, B, C, D, out var S, out var _))
		{
			CCPoint cCPoint = new CCPoint();
			cCPoint.x = A.x + S * (B.x - A.x);
			cCPoint.y = A.y + S * (B.y - A.y);
			return cCPoint;
		}
		return CCPointZero;
	}

	public static bool LineIntersect(CCPoint A, CCPoint B, CCPoint C, CCPoint D, out float S, out float T)
	{
		S = 0f;
		T = 0f;
		if ((A.x == B.x && A.y == B.y) || (C.x == D.x && C.y == D.y))
		{
			return false;
		}
		float num = B.x - A.x;
		float num2 = B.y - A.y;
		float num3 = D.x - C.x;
		float num4 = D.y - C.y;
		float num5 = A.x - C.x;
		float num6 = A.y - C.y;
		float num7 = num4 * num - num3 * num2;
		S = num3 * num6 - num4 * num5;
		T = num * num6 - num2 * num5;
		if (num7 == 0f)
		{
			if (S == 0f || T == 0f)
			{
				return true;
			}
			return false;
		}
		S /= num7;
		T /= num7;
		return true;
	}

	public float Angle(CCPoint b)
	{
		float num = (float)Math.Acos(Normalize(this).Dot(Normalize(b)));
		if (Math.Abs(num) < ccMacros.FLT_EPSILON)
		{
			return 0f;
		}
		return num;
	}

	public static bool CCPointEqualToPoint(CCPoint point1, CCPoint point2)
	{
		if (point1.x == point2.x)
		{
			return point1.y == point2.y;
		}
		return false;
	}
}
