using System;

namespace cocos2d;

public class CCBezierBy : CCActionInterval
{
	protected ccBezierConfig m_sConfig;

	protected CCPoint m_startPosition;

	public bool initWithDuration(float t, ccBezierConfig c)
	{
		if (initWithDuration(t))
		{
			m_sConfig = c;
			return true;
		}
		return false;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCBezierBy cCBezierBy = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCBezierBy = cCZone.m_pCopyObject as CCBezierBy;
			if (cCBezierBy == null)
			{
				return null;
			}
		}
		else
		{
			cCBezierBy = new CCBezierBy();
			cCZone = new CCZone(cCBezierBy);
		}
		base.copyWithZone(cCZone);
		cCBezierBy.initWithDuration(m_fDuration, m_sConfig);
		return cCBezierBy;
	}

	public override void startWithTarget(CCNode target)
	{
		base.startWithTarget(target);
		m_startPosition = target.position;
	}

	public override void update(float dt)
	{
		if (m_pTarget != null)
		{
			float a = 0f;
			float x = m_sConfig.controlPoint_1.x;
			float x2 = m_sConfig.controlPoint_2.x;
			float x3 = m_sConfig.endPosition.x;
			float a2 = 0f;
			float y = m_sConfig.controlPoint_1.y;
			float y2 = m_sConfig.controlPoint_2.y;
			float y3 = m_sConfig.endPosition.y;
			float x4 = bezierat(a, x, x2, x3, dt);
			float y4 = bezierat(a2, y, y2, y3, dt);
			m_pTarget.position = CCPointExtension.ccpAdd(m_startPosition, CCPointExtension.ccp(x4, y4));
		}
	}

	public override CCFiniteTimeAction reverse()
	{
		ccBezierConfig c = default;
		c.endPosition = CCPointExtension.ccpNeg(m_sConfig.endPosition);
		c.controlPoint_1 = CCPointExtension.ccpAdd(m_sConfig.controlPoint_2, CCPointExtension.ccpNeg(m_sConfig.endPosition));
		c.controlPoint_2 = CCPointExtension.ccpAdd(m_sConfig.controlPoint_1, CCPointExtension.ccpNeg(m_sConfig.endPosition));
		return actionWithDuration(m_fDuration, c);
	}

	public static CCBezierBy actionWithDuration(float t, ccBezierConfig c)
	{
		CCBezierBy cCBezierBy = new CCBezierBy();
		cCBezierBy.initWithDuration(t, c);
		return cCBezierBy;
	}

	protected float bezierat(float a, float b, float c, float d, float t)
	{
		return (float)(Math.Pow(1f - t, 3.0) * (double)a + (double)(3f * t) * Math.Pow(1f - t, 2.0) * (double)b + 3.0 * Math.Pow(t, 2.0) * (double)(1f - t) * (double)c + Math.Pow(t, 3.0) * (double)d);
	}
}
