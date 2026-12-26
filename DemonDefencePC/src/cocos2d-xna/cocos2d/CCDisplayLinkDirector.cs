using Microsoft.Xna.Framework;

namespace cocos2d;

public class CCDisplayLinkDirector : CCDirector
{
	private bool m_bInvalid;

	public override double animationInterval
	{
		get
		{
			return base.animationInterval;
		}
		set
		{
			m_dAnimationInterval = value;
			if (!m_bInvalid)
			{
				stopAnimation();
				startAnimation();
			}
		}
	}

	public override void stopAnimation()
	{
		m_bInvalid = true;
	}

	public override void startAnimation()
	{
		m_bInvalid = false;
	}

	public override void mainLoop(GameTime gameTime)
	{
		if (m_bPurgeDirecotorInNextLoop)
		{
			purgeDirector();
			m_bPurgeDirecotorInNextLoop = false;
		}
		else if (!m_bInvalid)
		{
			drawScene(gameTime);
		}
	}
}
