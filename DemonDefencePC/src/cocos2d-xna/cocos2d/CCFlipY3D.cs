using System;

namespace cocos2d;

public class CCFlipY3D : CCFlipX3D
{
	public override void update(float time)
	{
		float num = (float)Math.PI * time;
		float num2 = (float)Math.Sin(num);
		num /= 2f;
		float num3 = (float)Math.Cos(num);
		ccVertex3F ccVertex3F2 = new ccVertex3F();
		ccVertex3F ccVertex3F3 = originalVertex(new ccGridSize(1, 1));
		ccVertex3F ccVertex3F4 = originalVertex(new ccGridSize(0, 0));
		float y = ccVertex3F3.y;
		float y2 = ccVertex3F4.y;
		ccGridSize pos;
		ccGridSize pos2;
		ccGridSize pos3;
		ccGridSize pos4;
		float num4;
		if (y > y2)
		{
			pos = new ccGridSize(0, 0);
			pos2 = new ccGridSize(0, 1);
			pos3 = new ccGridSize(1, 0);
			pos4 = new ccGridSize(1, 1);
			num4 = y;
		}
		else
		{
			pos2 = new ccGridSize(0, 0);
			pos = new ccGridSize(0, 1);
			pos4 = new ccGridSize(1, 0);
			pos3 = new ccGridSize(1, 1);
			num4 = y2;
		}
		ccVertex3F2.y = num4 - num4 * num3;
		ccVertex3F2.z = Math.Abs((float)Math.Floor(num4 * num2 / 4f));
		ccVertex3F ccVertex3F5 = originalVertex(pos);
		ccVertex3F5.y = ccVertex3F2.y;
		ccVertex3F5.z += ccVertex3F2.z;
		setVertex(pos, ccVertex3F5);
		ccVertex3F5 = originalVertex(pos2);
		ccVertex3F5.y -= ccVertex3F2.y;
		ccVertex3F5.z -= ccVertex3F2.z;
		setVertex(pos2, ccVertex3F5);
		ccVertex3F5 = originalVertex(pos3);
		ccVertex3F5.y = ccVertex3F2.y;
		ccVertex3F5.z += ccVertex3F2.z;
		setVertex(pos3, ccVertex3F5);
		ccVertex3F5 = originalVertex(pos4);
		ccVertex3F5.y -= ccVertex3F2.y;
		ccVertex3F5.z -= ccVertex3F2.z;
		setVertex(pos4, ccVertex3F5);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCFlipY3D cCFlipY3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCFlipY3D = (CCFlipY3D)pZone.m_pCopyObject;
		}
		else
		{
			cCFlipY3D = new CCFlipY3D();
			pZone = new CCZone(cCFlipY3D);
		}
		copyWithZone(pZone);
		cCFlipY3D.initWithSize(m_sGridSize, m_fDuration);
		return cCFlipY3D;
	}

	public new static CCFlipY3D actionWithDuration(float duration)
	{
		CCFlipY3D cCFlipY3D = new CCFlipY3D();
		cCFlipY3D?.initWithSize(new ccGridSize(1, 1), duration);
		return cCFlipY3D;
	}
}
