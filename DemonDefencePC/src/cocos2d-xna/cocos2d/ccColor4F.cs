namespace cocos2d;

public class ccColor4F
{
	public float r;

	public float g;

	public float b;

	public float a;

	public ccColor4F()
	{
		r = 0f;
		g = 0f;
		b = 0f;
		a = 0f;
	}

	public ccColor4F(float inr, float ing, float inb, float ina)
	{
		r = inr;
		g = ing;
		b = inb;
		a = ina;
	}

	public ccColor4F copy()
	{
		return new ccColor4F(r, g, b, a);
	}

	public new string ToString()
	{
		return $"{r},{g},{b},{a}";
	}

	public static ccColor4F Parse(string s)
	{
		string[] array = s.Split(',');
		return new ccColor4F(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
	}
}
