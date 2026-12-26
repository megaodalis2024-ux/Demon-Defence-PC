using System;

namespace cocos2d;

public class CCFlipX3D : CCGrid3DAction
{
	public new bool initWithDuration(float duration)
	{
		return initWithSize(new ccGridSize(1, 1), duration);
	}

	public new virtual bool initWithSize(ccGridSize gridSize, float duration)
	{
		if (gridSize.x != 1 || gridSize.y != 1)
		{
			return false;
		}
		return base.initWithSize(gridSize, duration);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCFlipX3D cCFlipX3D = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCFlipX3D = (CCFlipX3D)pZone.m_pCopyObject;
		}
		else
		{
			cCFlipX3D = new CCFlipX3D();
			pZone = new CCZone(cCFlipX3D);
		}
		base.copyWithZone(pZone);
		cCFlipX3D.initWithSize(m_sGridSize, m_fDuration);
		return cCFlipX3D;
	}

	public override void update(float time)
	{
		float num = (float)Math.PI * time;
		float num2 = (float)Math.Sin(num);
		num /= 2f;
		float num3 = (float)Math.Cos(num);
		ccVertex3F ccVertex3F2 = new ccVertex3F();
		ccVertex3F ccVertex3F3 = originalVertex(new ccGridSize(1, 1));
		ccVertex3F ccVertex3F4 = originalVertex(new ccGridSize(0, 0));
		float x = ccVertex3F3.x;
		float x2 = ccVertex3F4.x;
		ccGridSize pos;
		ccGridSize pos2;
		ccGridSize pos3;
		ccGridSize pos4;
		float num4;
		if (x > x2)
		{
			pos = new ccGridSize(0, 0);
			pos2 = new ccGridSize(0, 1);
			pos3 = new ccGridSize(1, 0);
			pos4 = new ccGridSize(1, 1);
			num4 = x;
		}
		else
		{
			pos3 = new ccGridSize(0, 0);
			pos4 = new ccGridSize(0, 1);
			pos = new ccGridSize(1, 0);
			pos2 = new ccGridSize(1, 1);
			num4 = x2;
		}
		ccVertex3F2.x = num4 - num4 * num3;
		ccVertex3F2.z = Math.Abs((float)Math.Floor(num4 * num2 / 4f));
		ccVertex3F ccVertex3F5 = originalVertex(pos);
		ccVertex3F5.x = ccVertex3F2.x;
		ccVertex3F5.z += ccVertex3F2.z;
		setVertex(pos, ccVertex3F5);
		ccVertex3F5 = originalVertex(pos2);
		ccVertex3F5.x = ccVertex3F2.x;
		ccVertex3F5.z += ccVertex3F2.z;
		setVertex(pos2, ccVertex3F5);
		ccVertex3F5 = originalVertex(pos3);
		ccVertex3F5.x -= ccVertex3F2.x;
		ccVertex3F5.z -= ccVertex3F2.z;
		setVertex(pos3, ccVertex3F5);
		ccVertex3F5 = originalVertex(pos4);
		ccVertex3F5.x -= ccVertex3F2.x;
		ccVertex3F5.z -= ccVertex3F2.z;
		setVertex(pos4, ccVertex3F5);
	}

	public new static CCFlipX3D actionWithDuration(float duration)
	{
		CCFlipX3D cCFlipX3D = new CCFlipX3D();
		if (cCFlipX3D.initWithSize(new ccGridSize(1, 1), duration))
		{
			return cCFlipX3D;
		}
		return null;
	}
}
