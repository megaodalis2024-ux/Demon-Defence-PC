using System;

namespace cocos2d;

public abstract class CCVertex
{
	public static void LineToPolygon(CCPoint[] points, float stroke, ccVertex2F[] vertices, int offset, int nuPoints)
	{
		nuPoints += offset;
		if (nuPoints <= 1)
		{
			return;
		}
		stroke *= 0.5f;
		int num = nuPoints - 1;
		for (int i = offset; i < nuPoints; i++)
		{
			int num2 = i * 2;
			CCPoint cCPoint = points[i];
			CCPoint v;
			if (i == 0)
			{
				v = CCPointExtension.ccpPerp(CCPointExtension.ccpNormalize(CCPointExtension.ccpSub(cCPoint, points[i + 1])));
			}
			else if (i == num)
			{
				v = CCPointExtension.ccpPerp(CCPointExtension.ccpNormalize(CCPointExtension.ccpSub(points[i - 1], cCPoint)));
			}
			else
			{
				CCPoint v2 = points[i + 1];
				CCPoint cCPoint2 = points[i - 1];
				CCPoint v3 = CCPointExtension.ccpNormalize(CCPointExtension.ccpSub(v2, cCPoint));
				CCPoint v4 = CCPointExtension.ccpNormalize(CCPointExtension.ccpSub(cCPoint2, cCPoint));
				float num3 = (float)Math.Acos(CCPointExtension.ccpDot(v3, v4));
				if (num3 < ccMacros.CC_DEGREES_TO_RADIANS(70f))
				{
					v = CCPointExtension.ccpPerp(CCPointExtension.ccpNormalize(CCPointExtension.ccpMidpoint(v3, v4)));
				}
				else
				{
					v = ((!(num3 < ccMacros.CC_DEGREES_TO_RADIANS(170f))) ? CCPointExtension.ccpPerp(CCPointExtension.ccpNormalize(CCPointExtension.ccpSub(v2, cCPoint2))) : CCPointExtension.ccpNormalize(CCPointExtension.ccpMidpoint(v3, v4)));
				}
			}
			v = CCPointExtension.ccpMult(v, stroke);
			vertices[num2] = new ccVertex2F(cCPoint.x + v.x, cCPoint.y + v.y);
			vertices[num2 + 1] = new ccVertex2F(cCPoint.x - v.x, cCPoint.y - v.y);
		}
		offset = ((offset != 0) ? (offset - 1) : 0);
		for (int j = offset; j < num; j++)
		{
			int num2 = j * 2;
			int num4 = num2 + 2;
			ccVertex2F ccVertex2F2 = vertices[num2];
			ccVertex2F ccVertex2F3 = vertices[num2 + 1];
			ccVertex2F ccVertex2F4 = vertices[num4];
			ccVertex2F ccVertex2F5 = vertices[num4 + 1];
			float T = 0f;
			bool flag = !LineIntersect(ccVertex2F2.x, ccVertex2F2.y, ccVertex2F5.x, ccVertex2F5.y, ccVertex2F3.x, ccVertex2F3.y, ccVertex2F4.x, ccVertex2F4.y, out T);
			if (!flag && (T < 0f || T > 1f))
			{
				flag = true;
			}
			if (flag)
			{
				vertices[num4] = ccVertex2F5;
				vertices[num4 + 1] = ccVertex2F4;
			}
		}
	}

	public static bool LineIntersect(float Ax, float Ay, float Bx, float By, float Cx, float Cy, float Dx, float Dy, out float T)
	{
		T = 0f;
		if ((Ax == Bx && Ay == By) || (Cx == Dx && Cy == Dy))
		{
			return false;
		}
		Bx -= Ax;
		By -= Ay;
		Cx -= Ax;
		Cy -= Ay;
		Dx -= Ax;
		Dy -= Ay;
		float num = (float)Math.Sqrt(Bx * Bx + By * By);
		float num2 = Bx / num;
		float num3 = By / num;
		float num4 = Cx * num2 + Cy * num3;
		Cy = Cy * num2 - Cx * num3;
		Cx = num4;
		num4 = Dx * num2 + Dy * num3;
		Dy = Dy * num2 - Dx * num3;
		Dx = num4;
		if (Cy == Dy)
		{
			return false;
		}
		T = (Dx + (Cx - Dx) * Dy / (Dy - Cy)) / num;
		return true;
	}
}
