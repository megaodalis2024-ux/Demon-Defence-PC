namespace cocos2d;

public class CCObject : CCCopying
{
	public virtual CCObject copy()
	{
		return copyWithZone(null);
	}

	public virtual CCObject copyWithZone(CCZone zone)
	{
		return null;
	}
}
