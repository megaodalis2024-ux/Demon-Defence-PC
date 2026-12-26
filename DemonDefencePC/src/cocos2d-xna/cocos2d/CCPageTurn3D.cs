using System;

namespace cocos2d;

public class CCPageTurn3D : CCGrid3DAction
{
	public override void update(float time)
	{
		float num = Math.Max(0f, time - 0.25f);
		float num2 = num * num * 500f;
		float num3 = -100f - num2;
		float num4 = -(float)Math.PI / 2f * (float)Math.Sqrt(time);
		float num5 = (float)Math.PI / 2f + num4;
		float num6 = (float)Math.Sin(num5);
		float num7 = (float)Math.Cos(num5);
		for (int i = 0; i <= m_sGridSize.x; i++)
		{
			for (int j = 0; j <= m_sGridSize.y; j++)
			{
				ccVertex3F ccVertex3F2 = originalVertex(new ccGridSize(i, j));
				float num8 = (float)Math.Sqrt(ccVertex3F2.x * ccVertex3F2.x + (ccVertex3F2.y - num3) * (ccVertex3F2.y - num3));
				float num9 = num8 * num6;
				float num10 = (float)Math.Asin(ccVertex3F2.x / num8);
				float num11 = num10 / num6;
				float num12 = (float)Math.Cos(num11);
				if ((double)num11 <= Math.PI)
				{
					ccVertex3F2.x = num9 * (float)Math.Sin(num11);
				}
				else
				{
					ccVertex3F2.x = 0f;
				}
				ccVertex3F2.y = num8 + num3 - num9 * (1f - num12) * num6;
				ccVertex3F2.z = num9 * (1f - num12) * num7 / 7f;
				if (ccVertex3F2.z < 0.5f)
				{
					ccVertex3F2.z = 0.5f;
				}
				setVertex(new ccGridSize(i, j), ccVertex3F2);
			}
		}
	}

	public new static CCPageTurn3D actionWithSize(ccGridSize gridSize, float time)
	{
		CCPageTurn3D cCPageTurn3D = new CCPageTurn3D();
		if (cCPageTurn3D.initWithSize(gridSize, time))
		{
			return cCPageTurn3D;
		}
		return null;
	}
}
