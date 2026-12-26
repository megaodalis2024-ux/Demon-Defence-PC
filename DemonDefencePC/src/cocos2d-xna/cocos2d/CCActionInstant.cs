namespace cocos2d;

public class CCActionInstant : CCFiniteTimeAction
{
	~CCActionInstant()
	{
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCActionInstant cCActionInstant = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCActionInstant = (CCActionInstant)cCZone.m_pCopyObject;
		}
		else
		{
			cCActionInstant = new CCActionInstant();
			cCZone = new CCZone(cCActionInstant);
		}
		base.copyWithZone(cCZone);
		return cCActionInstant;
	}

	public override bool isDone()
	{
		return true;
	}

	public override void step(float dt)
	{
		update(1f);
	}

	public override void update(float dt)
	{
	}

	public override CCFiniteTimeAction reverse()
	{
		return (CCFiniteTimeAction)copy();
	}
}
