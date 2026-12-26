using Microsoft.Xna.Framework;

namespace cocos2d;

public class ccColor4B
{
	public byte r;

	public byte g;

	public byte b;

	public byte a;

	public Color XNAColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return new Color((int)r, (int)g, (int)b, (int)a);
		}
	}

	public ccColor4B()
	{
		r = 0;
		g = 0;
		b = 0;
		a = 0;
	}

	public ccColor4B(ccColor4B copy)
	{
		r = copy.r;
		g = copy.g;
		b = copy.b;
		a = copy.a;
	}

	public ccColor4B(ccColor3B c3)
	{
		r = c3.r;
		g = c3.g;
		b = c3.b;
		a = byte.MaxValue;
	}

	public ccColor4B(byte inr, byte ing, byte inb, byte ina)
	{
		r = inr;
		g = ing;
		b = inb;
		a = ina;
	}

	public ccColor4B copy()
	{
		return new ccColor4B(r, g, b, a);
	}

	public ccColor4B(Color color)
	{
		r = color.R;
		g = color.G;
		b = color.B;
		a = color.A;
	}

	public new string ToString()
	{
		return $"{r},{g},{b},{a}";
	}

	public static ccColor4B Parse(string s)
	{
		string[] array = s.Split(',');
		return new ccColor4B(byte.Parse(array[0]), byte.Parse(array[1]), byte.Parse(array[2]), byte.Parse(array[3]));
	}
}
