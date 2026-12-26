using Microsoft.Xna.Framework;

namespace cocos2d;

public class ccVertex2F
{
	public float x;

	public float y;

	public ccVertex2F()
	{
		x = 0f;
		y = 0f;
	}

	public ccVertex2F(float inx, float iny)
	{
		x = inx;
		y = iny;
	}

	public ccVertex2F(ccVertex2F copy)
	{
		x = copy.x;
		y = copy.y;
	}

	public ccVertex2F copy()
	{
		return new ccVertex2F(this);
	}

	public Vector3 ToVector3()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(x, y, 0f);
	}
}
