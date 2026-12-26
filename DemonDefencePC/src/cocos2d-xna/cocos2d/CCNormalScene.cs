namespace cocos2d;

public class CCNormalScene : CCScene
{
	~CCNormalScene()
	{
	}

	public new static CCNormalScene node()
	{
		CCNormalScene cCNormalScene = new CCNormalScene();
		if (cCNormalScene.init())
		{
			return cCNormalScene;
		}
		return null;
	}
}
