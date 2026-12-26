using System;

namespace cocos2d;

public class CCPointExtension
{
	public delegate float ccpCompOpDelegate(float a);

	public static CCPoint ccp(float x, float y)
	{
		return new CCPoint(x, y);
	}

	public static CCPoint ccpNeg(CCPoint v)
	{
		return ccp(0f - v.x, 0f - v.y);
	}

	public static CCPoint ccpAdd(CCPoint v1, CCPoint v2)
	{
		return ccp(v1.x + v2.x, v1.y + v2.y);
	}

	public static CCPoint ccpSub(CCPoint v1, CCPoint v2)
	{
		return ccp(v1.x - v2.x, v1.y - v2.y);
	}

	public static CCPoint ccpMult(CCPoint v, float s)
	{
		return ccp(v.x * s, v.y * s);
	}

	public static CCPoint ccpMidpoint(CCPoint v1, CCPoint v2)
	{
		return ccpMult(ccpAdd(v1, v2), 0.5f);
	}

	public static float ccpDot(CCPoint v1, CCPoint v2)
	{
		return v1.x * v2.x + v1.y * v2.y;
	}

	public static float ccpCross(CCPoint v1, CCPoint v2)
	{
		return v1.x * v2.y - v1.y * v2.x;
	}

	public static CCPoint ccpPerp(CCPoint v)
	{
		return ccp(0f - v.y, v.x);
	}

	public static CCPoint ccpRPerp(CCPoint v)
	{
		return ccp(v.y, 0f - v.x);
	}

	public static CCPoint ccpProject(CCPoint v1, CCPoint v2)
	{
		return ccpMult(v2, ccpDot(v1, v2) / ccpDot(v2, v2));
	}

	public static CCPoint ccpRotate(CCPoint v1, CCPoint v2)
	{
		return ccp(v1.x * v2.x - v1.y * v2.y, v1.x * v2.y + v1.y * v2.x);
	}

	public static CCPoint ccpUnrotate(CCPoint v1, CCPoint v2)
	{
		return ccp(v1.x * v2.x + v1.y * v2.y, v1.y * v2.x - v1.x * v2.y);
	}

	public static float ccpLengthSQ(CCPoint v)
	{
		return ccpDot(v, v);
	}

	public static float ccpLength(CCPoint v)
	{
		return (float)Math.Sqrt(ccpLengthSQ(v));
	}

	public static float ccpDistance(CCPoint v1, CCPoint v2)
	{
		return ccpLength(ccpSub(v1, v2));
	}

	public static CCPoint ccpNormalize(CCPoint v)
	{
		return ccpMult(v, 1f / ccpLength(v));
	}

	public static CCPoint ccpForAngle(float a)
	{
		return ccp((float)Math.Cos(a), (float)Math.Sin(a));
	}

	public static float ccpToAngle(CCPoint v)
	{
		return (float)Math.Atan2(v.y, v.x);
	}

	public static float clampf(float value, float min_inclusive, float max_inclusive)
	{
		if (min_inclusive > max_inclusive)
		{
			min_inclusive = max_inclusive;
			max_inclusive = min_inclusive;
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

	public static CCPoint ccpClamp(CCPoint p, CCPoint from, CCPoint to)
	{
		return ccp(clampf(p.x, from.x, to.x), clampf(p.y, from.y, to.y));
	}

	public static CCPoint ccpFromSize(CCSize s)
	{
		return ccp(s.width, s.height);
	}

	public static CCPoint ccpCompOp(CCPoint p, ccpCompOpDelegate del)
	{
		return ccp(del(p.x), del(p.y));
	}

	public static CCPoint ccpLerp(CCPoint a, CCPoint b, float alpha)
	{
		return ccpAdd(ccpMult(a, 1f - alpha), ccpMult(b, alpha));
	}

	public static bool ccpFuzzyEqual(CCPoint a, CCPoint b, float variance)
	{
		if (a.x - variance <= b.x && b.x <= a.x + variance && a.y - variance <= b.y && b.y <= a.y + variance)
		{
			return true;
		}
		return false;
	}

	public static CCPoint ccpCompMult(CCPoint a, CCPoint b)
	{
		return ccp(a.x * b.x, a.y * b.y);
	}

	public static float ccpAngleSigned(CCPoint a, CCPoint b)
	{
		CCPoint cCPoint = ccpNormalize(a);
		CCPoint cCPoint2 = ccpNormalize(b);
		float num = (float)Math.Atan2(cCPoint.x * cCPoint2.y - cCPoint.y * cCPoint2.x, ccpDot(cCPoint, cCPoint2));
		if (Math.Abs(num) < ccMacros.FLT_EPSILON)
		{
			return 0f;
		}
		return num;
	}

	public static float ccpAngle(CCPoint a, CCPoint b)
	{
		float num = (float)Math.Acos(ccpDot(ccpNormalize(a), ccpNormalize(b)));
		if (Math.Abs(num) < ccMacros.FLT_EPSILON)
		{
			return 0f;
		}
		return num;
	}

	public static CCPoint ccpRotateByAngle(CCPoint v, CCPoint pivot, float angle)
	{
		CCPoint cCPoint = ccpSub(v, pivot);
		float num = (float)Math.Cos(angle);
		float num2 = (float)Math.Sin(angle);
		float x = cCPoint.x;
		return ccp(x * num - cCPoint.y * num2 + pivot.x, x * num2 + cCPoint.y * num + pivot.y);
	}

	public static bool ccpLineIntersect(CCPoint A, CCPoint B, CCPoint C, CCPoint D, ref float S, ref float T)
	{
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

	public static bool ccpSegmentIntersect(CCPoint A, CCPoint B, CCPoint C, CCPoint D)
	{
		float S = 0f;
		float T = 0f;
		if (ccpLineIntersect(A, B, C, D, ref S, ref T) && S >= 0f && S <= 1f && T >= 0f && T <= 1f)
		{
			return true;
		}
		return false;
	}

	public static CCPoint ccpIntersectPoint(CCPoint A, CCPoint B, CCPoint C, CCPoint D)
	{
		float S = 0f;
		float T = 0f;
		if (ccpLineIntersect(A, B, C, D, ref S, ref T))
		{
			CCPoint cCPoint = new CCPoint();
			cCPoint.x = A.x + S * (B.x - A.x);
			cCPoint.y = A.y + S * (B.y - A.y);
			return cCPoint;
		}
		return new CCPoint();
	}
}
