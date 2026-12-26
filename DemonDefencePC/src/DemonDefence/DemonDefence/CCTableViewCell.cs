using cocos2d;

namespace DemonDefence;

internal class CCTableViewCell : CCNode
{
	private CCSize screenSize;

	public void setSize(CCSize size)
	{
		screenSize = CCDirector.sharedDirector().getWinSize();
		contentSize = new CCSize(size.width, size.height);
	}
}
