using System;

namespace cocos2d;

public class CCAffineTransform
{
	public float a;

	public float b;

	public float c;

	public float d;

	public float tx;

	public float ty;

	private CCAffineTransform()
	{
	}

	public static CCAffineTransform CCAffineTransformMakeIdentity()
	{
		return CCAffineTransformMake(1f, 0f, 0f, 1f, 0f, 0f);
	}

	public static CCAffineTransform CCAffineTransformMake(float a, float b, float c, float d, float tx, float ty)
	{
		CCAffineTransform cCAffineTransform = new CCAffineTransform();
		cCAffineTransform.a = a;
		cCAffineTransform.b = b;
		cCAffineTransform.c = c;
		cCAffineTransform.d = d;
		cCAffineTransform.tx = tx;
		cCAffineTransform.ty = ty;
		return cCAffineTransform;
	}

	public static CCPoint CCPointApplyAffineTransform(CCPoint point, CCAffineTransform t)
	{
		CCPoint cCPoint = new CCPoint();
		cCPoint.x = (float)((double)t.a * (double)point.x + (double)t.c * (double)point.y + (double)t.tx);
		cCPoint.y = (float)((double)t.b * (double)point.x + (double)t.d * (double)point.y + (double)t.ty);
		return cCPoint;
	}

	public static CCSize CCSizeApplyAffineTransform(CCSize size, CCAffineTransform t)
	{
		CCSize cCSize = new CCSize();
		cCSize.width = (float)((double)t.a * (double)size.width + (double)t.c * (double)size.height);
		cCSize.height = (float)((double)t.b * (double)size.width + (double)t.d * (double)size.height);
		return cCSize;
	}

	public static CCRect CCRectApplyAffineTransform(CCRect rect, CCAffineTransform anAffineTransform)
	{
		float y = CCRect.CCRectGetMinY(rect);
		float x = CCRect.CCRectGetMinX(rect);
		float x2 = CCRect.CCRectGetMaxX(rect);
		float y2 = CCRect.CCRectGetMaxY(rect);
		CCPoint cCPoint = CCPointApplyAffineTransform(new CCPoint(x, y), anAffineTransform);
		CCPoint cCPoint2 = CCPointApplyAffineTransform(new CCPoint(x2, y), anAffineTransform);
		CCPoint cCPoint3 = CCPointApplyAffineTransform(new CCPoint(x, y2), anAffineTransform);
		CCPoint cCPoint4 = CCPointApplyAffineTransform(new CCPoint(x2, y2), anAffineTransform);
		float num = Math.Min(Math.Min(cCPoint.x, cCPoint2.x), Math.Min(cCPoint3.x, cCPoint4.x));
		float num2 = Math.Max(Math.Max(cCPoint.x, cCPoint2.x), Math.Max(cCPoint3.x, cCPoint4.x));
		float num3 = Math.Min(Math.Min(cCPoint.y, cCPoint2.y), Math.Min(cCPoint3.y, cCPoint4.y));
		float num4 = Math.Max(Math.Max(cCPoint.y, cCPoint2.y), Math.Max(cCPoint3.y, cCPoint4.y));
		return new CCRect(num, num3, num2 - num, num4 - num3);
	}

	public static CCAffineTransform CCAffineTransformTranslate(CCAffineTransform t, float tx, float ty)
	{
		return CCAffineTransformMake(t.a, t.b, t.c, t.d, t.tx + t.a * tx + t.c * ty, t.ty + t.b * tx + t.d * ty);
	}

	public static CCAffineTransform CCAffineTransformRotate(CCAffineTransform t, float anAngle)
	{
		float num = (float)Math.Sin(anAngle);
		float num2 = (float)Math.Cos(anAngle);
		return CCAffineTransformMake(t.a * num2 + t.c * num, t.b * num2 + t.d * num, t.c * num2 - t.a * num, t.d * num2 - t.b * num, t.tx, t.ty);
	}

	public static CCAffineTransform CCAffineTransformScale(CCAffineTransform t, float sx, float sy)
	{
		return CCAffineTransformMake(t.a * sx, t.b * sx, t.c * sy, t.d * sy, t.tx, t.ty);
	}

	public static CCAffineTransform CCAffineTransformConcat(CCAffineTransform t1, CCAffineTransform t2)
	{
		return CCAffineTransformMake(t1.a * t2.a + t1.b * t2.c, t1.a * t2.b + t1.b * t2.d, t1.c * t2.a + t1.d * t2.c, t1.c * t2.b + t1.d * t2.d, t1.tx * t2.a + t1.ty * t2.c + t2.tx, t1.tx * t2.b + t1.ty * t2.d + t2.ty);
	}

	public static bool CCAffineTransformEqualToTransform(CCAffineTransform t1, CCAffineTransform t2)
	{
		if (t1.a == t2.a && t1.b == t2.b && t1.c == t2.c && t1.d == t2.d && t1.tx == t2.tx)
		{
			return t1.ty == t2.ty;
		}
		return false;
	}

	public static CCAffineTransform CCAffineTransformInvert(CCAffineTransform t)
	{
		float num = 1f / (t.a * t.d - t.b * t.c);
		return CCAffineTransformMake(num * t.d, (0f - num) * t.b, (0f - num) * t.c, num * t.a, num * (t.c * t.ty - t.d * t.tx), num * (t.b * t.tx - t.a * t.ty));
	}
}
