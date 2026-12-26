using Microsoft.Xna.Framework;

namespace cocos2d;

public class ccColor3B
{
	public byte r;

	public byte g;

	public byte b;

	public Color XNAColor
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			return new Color((int)r, (int)g, (int)b, 255);
		}
	}

	public ccColor3B()
	{
		r = 0;
		g = 0;
		b = 0;
	}

	public ccColor3B(ccColor3B copy)
	{
		r = copy.r;
		g = copy.g;
		b = copy.b;
	}

	public ccColor3B(byte inr, byte ing, byte inb)
	{
		r = inr;
		g = ing;
		b = inb;
	}

	public ccColor3B copy()
	{
		return new ccColor3B(r, g, b);
	}

	public ccColor3B(Color color)
	{
		r = color.R;
		g = color.G;
		b = color.B;
	}
}
