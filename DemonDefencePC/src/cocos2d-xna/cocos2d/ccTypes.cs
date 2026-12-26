namespace cocos2d;

public class ccTypes
{
	public static readonly ccColor3B ccWHITE = new ccColor3B(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public static readonly ccColor3B ccYELLOW = new ccColor3B(byte.MaxValue, byte.MaxValue, 0);

	public static readonly ccColor3B ccBLUE = new ccColor3B(0, 0, byte.MaxValue);

	public static readonly ccColor3B ccGREEN = new ccColor3B(0, byte.MaxValue, 0);

	public static readonly ccColor3B ccRED = new ccColor3B(byte.MaxValue, 0, 0);

	public static readonly ccColor3B ccMAGENTA = new ccColor3B(byte.MaxValue, 0, byte.MaxValue);

	public static readonly ccColor3B ccBLACK = new ccColor3B(0, 0, 0);

	public static readonly ccColor3B ccORANGE = new ccColor3B(byte.MaxValue, 127, 0);

	public static readonly ccColor3B ccGRAY = new ccColor3B(166, 166, 166);

	public static ccColor3B ccc3(byte r, byte g, byte b)
	{
		return new ccColor3B(r, g, b);
	}

	public static ccColor4B ccc4(byte r, byte g, byte b, byte o)
	{
		return new ccColor4B(r, g, b, o);
	}

	public static ccColor4F ccc4FFromccc3B(ccColor3B c)
	{
		return new ccColor4F((float)(int)c.r / 255f, (float)(int)c.g / 255f, (float)(int)c.b / 255f, 1f);
	}

	public static ccColor4F ccc4FFromccc4B(ccColor4B c)
	{
		return new ccColor4F((float)(int)c.r / 255f, (float)(int)c.g / 255f, (float)(int)c.b / 255f, (float)(int)c.a / 255f);
	}

	public static bool ccc4FEqual(ccColor4F a, ccColor4F b)
	{
		if (a.r == b.r && a.g == b.g && a.b == b.b)
		{
			return a.a == b.a;
		}
		return false;
	}

	public static ccVertex2F vertex2(float x, float y)
	{
		return new ccVertex2F(x, y);
	}

	public static ccVertex3F vertex3(float x, float y, float z)
	{
		return new ccVertex3F(x, y, z);
	}

	public static ccTex2F tex2(float u, float v)
	{
		return new ccTex2F(u, v);
	}

	public static ccGridSize ccg(int x, int y)
	{
		return new ccGridSize(x, y);
	}
}
