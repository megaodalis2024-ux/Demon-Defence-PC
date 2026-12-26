namespace cocos2d;

public class CCScene : CCNode
{
	protected ccSceneFlag m_eSceneType;

	public ccSceneFlag SceneType => m_eSceneType;

	public CCScene()
	{
		isRelativeAnchorPoint = false;
		anchorPoint = CCPointExtension.ccp(0.5f, 0.5f);
		m_eSceneType = ccSceneFlag.ccNormalScene;
	}

	public bool init()
	{
		bool result = false;
		CCDirector cCDirector = CCDirector.sharedDirector();
		if (cCDirector != null)
		{
			contentSize = cCDirector.getWinSize();
			result = true;
		}
		return result;
	}

	public new static CCScene node()
	{
		CCScene cCScene = new CCScene();
		if (cCScene.init())
		{
			return cCScene;
		}
		return null;
	}
}
