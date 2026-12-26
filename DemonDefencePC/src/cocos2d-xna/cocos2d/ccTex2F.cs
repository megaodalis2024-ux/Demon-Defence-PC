using Microsoft.Xna.Framework;

namespace cocos2d;

public class ccTex2F
{
	public float u;

	public float v;

	public ccTex2F()
	{
		u = 0f;
		v = 0f;
	}

	public ccTex2F(float inu, float inv)
	{
		u = inu;
		v = inv;
	}

	public Vector2 ToVector2()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(u, v);
	}
}
