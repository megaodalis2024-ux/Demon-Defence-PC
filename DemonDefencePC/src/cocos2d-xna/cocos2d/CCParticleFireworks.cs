namespace cocos2d;

public class CCParticleFireworks : CCParticleSystemQuad
{
	~CCParticleFireworks()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(1500u);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			Duration = -1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(0f, -90f);
			modeA.radialAccel = 0f;
			modeA.radialAccelVar = 0f;
			modeA.speed = 180f;
			modeA.speedVar = 50f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			Angle = 90f;
			AngleVar = 20f;
			Life = 3.5f;
			LifeVar = 1f;
			EmissionRate = (float)TotalParticles / Life;
			StartColor.r = 0.5f;
			StartColor.g = 0.5f;
			StartColor.b = 0.5f;
			StartColor.a = 1f;
			StartColorVar.r = 0.5f;
			StartColorVar.g = 0.5f;
			StartColorVar.b = 0.5f;
			StartColorVar.a = 0.1f;
			EndColor.r = 0.1f;
			EndColor.g = 0.1f;
			EndColor.b = 0.1f;
			EndColor.a = 0.2f;
			EndColorVar.r = 0.1f;
			EndColorVar.g = 0.1f;
			EndColorVar.b = 0.1f;
			EndColorVar.a = 0.2f;
			StartSize = 8f;
			StartSizeVar = 2f;
			EndSize = -1f;
			IsBlendAdditive = false;
			return true;
		}
		return false;
	}

	public new static CCParticleFireworks node()
	{
		CCParticleFireworks cCParticleFireworks = new CCParticleFireworks();
		if (cCParticleFireworks.init())
		{
			return cCParticleFireworks;
		}
		return null;
	}
}
