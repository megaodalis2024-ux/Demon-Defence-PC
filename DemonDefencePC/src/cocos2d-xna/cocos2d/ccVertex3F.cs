using Microsoft.Xna.Framework;

namespace cocos2d;

public class ccVertex3F
{
	public float x;

	public float y;

	public float z;

	public ccVertex3F()
	{
		x = 0f;
		y = 0f;
		z = 0f;
	}

	public ccVertex3F(float inx, float iny, float inz)
	{
		x = inx;
		y = iny;
		z = inz;
	}

	public Vector3 ToVector3()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(x, y, z);
	}
}
