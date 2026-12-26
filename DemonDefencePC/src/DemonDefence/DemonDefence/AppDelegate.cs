using System.Globalization;
using Microsoft.Xna.Framework;
using cocos2d;

namespace DemonDefence;

public class AppDelegate : CCApplication
{
	public AppDelegate(Game game, GraphicsDeviceManager graphics)
		: base(game, graphics)
	{
		CCApplication.sm_pSharedApplication = this;
	}

	public override bool initInstance()
	{
		return base.initInstance();
	}

	public override bool applicationDidFinishLaunching()
	{
		CCDirector cCDirector = CCDirector.sharedDirector();
		cCDirector.setOpenGLView();
		cCDirector.DisplayFPS = true;
		cCDirector.animationInterval = 1.0 / 60.0;
		string name = CultureInfo.CurrentCulture.Name;
		if (name.Equals("zh-CN") || name.Equals("zh-TW"))
		{
			Constants.isChinese = true;
		}
		else
		{
			Constants.isChinese = false;
		}
		CCScene pScene = MainMenu.scene();
		cCDirector.runWithScene(pScene);
		return true;
	}

	public override void applicationDidEnterBackground()
	{
		CCDirector.sharedDirector().pause();
	}

	public override void applicationWillEnterForeground()
	{
		CCDirector.sharedDirector().resume();
	}
}
