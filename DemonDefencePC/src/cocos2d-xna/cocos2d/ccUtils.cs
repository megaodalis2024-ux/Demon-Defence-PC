using System.Globalization;

namespace cocos2d;

public class ccUtils
{
	public static CCPoint ccCardinalSplineAt(CCPoint p0, CCPoint p1, CCPoint p2, CCPoint p3, float tension, float t)
	{
		float num = t * t;
		float num2 = num * t;
		float num3 = (1f - tension) / 2f;
		float num4 = num3 * (0f - num2 + 2f * num - t);
		float num5 = num3 * (0f - num2 + num) + (2f * num2 - 3f * num + 1f);
		float num6 = num3 * (num2 - 2f * num + t) + (-2f * num2 + 3f * num);
		float num7 = num3 * (num2 - num);
		float x = p0.x * num4 + p1.x * num5 + p2.x * num6 + p3.x * num7;
		float y = p0.y * num4 + p1.y * num5 + p2.y * num6 + p3.y * num7;
		return new CCPoint(x, y);
	}

	public static int ccParseInt(string toParse)
	{
		return int.Parse(toParse, CultureInfo.InvariantCulture);
	}

	public static int ccParseInt(string toParse, NumberStyles ns)
	{
		return int.Parse(toParse, ns, CultureInfo.InvariantCulture);
	}

	public static float ccParseFloat(string toParse)
	{
		return float.Parse(toParse, CultureInfo.InvariantCulture);
	}

	public static float ccParseFloat(string toParse, NumberStyles ns)
	{
		return float.Parse(toParse, ns, CultureInfo.InvariantCulture);
	}

	public static long ccNextPOT(long x)
	{
		x--;
		x |= x >> 1;
		x |= x >> 2;
		x |= x >> 4;
		x |= x >> 8;
		x |= x >> 16;
		return x + 1;
	}
}
