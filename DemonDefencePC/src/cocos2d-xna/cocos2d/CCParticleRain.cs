namespace cocos2d;

public class CCParticleRain : CCParticleSystemQuad
{
	~CCParticleRain()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(1000u);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			Duration = -1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(10f, -10f);
			modeA.radialAccel = 0f;
			modeA.radialAccelVar = 1f;
			modeA.tangentialAccel = 0f;
			modeA.tangentialAccelVar = 1f;
			modeA.speed = 130f;
			modeA.speedVar = 30f;
			Angle = -90f;
			AngleVar = 5f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height);
			PosVar = new CCPoint(winSize.width / 2f, 0f);
			Life = 4.5f;
			LifeVar = 0f;
			StartSize = 4f;
			StartSizeVar = 2f;
			EndSize = -1f;
			EmissionRate = 20f;
			StartColor.r = 0.7f;
			StartColor.g = 0.8f;
			StartColor.b = 1f;
			StartColor.a = 1f;
			StartColorVar.r = 0f;
			StartColorVar.g = 0f;
			StartColorVar.b = 0f;
			StartColorVar.a = 0f;
			EndColor.r = 0.7f;
			EndColor.g = 0.8f;
			EndColor.b = 1f;
			EndColor.a = 0.5f;
			EndColorVar.r = 0f;
			EndColorVar.g = 0f;
			EndColorVar.b = 0f;
			EndColorVar.a = 0f;
			IsBlendAdditive = false;
			return true;
		}
		return false;
	}

	public new static CCParticleRain node()
	{
		CCParticleRain cCParticleRain = new CCParticleRain();
		if (cCParticleRain.init())
		{
			return cCParticleRain;
		}
		return null;
	}
}
