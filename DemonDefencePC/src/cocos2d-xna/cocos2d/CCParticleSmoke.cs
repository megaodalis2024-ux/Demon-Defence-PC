namespace cocos2d;

public class CCParticleSmoke : CCParticleSystemQuad
{
	~CCParticleSmoke()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(200u);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			Duration = -1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(0f, 0f);
			modeA.radialAccel = 0f;
			modeA.radialAccelVar = 0f;
			modeA.speed = 25f;
			modeA.speedVar = 10f;
			Angle = 90f;
			AngleVar = 5f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, 0f);
			PosVar = new CCPoint(20f, 0f);
			Life = 4f;
			LifeVar = 1f;
			StartSize = 60f;
			StartSizeVar = 10f;
			EndSize = -1f;
			EmissionRate = (float)TotalParticles / Life;
			StartColor.r = 0.8f;
			StartColor.g = 0.8f;
			StartColor.b = 0.8f;
			StartColor.a = 1f;
			StartColorVar.r = 0.02f;
			StartColorVar.g = 0.02f;
			StartColorVar.b = 0.02f;
			StartColorVar.a = 0f;
			EndColor.r = 0f;
			EndColor.g = 0f;
			EndColor.b = 0f;
			EndColor.a = 1f;
			EndColorVar.r = 0f;
			EndColorVar.g = 0f;
			EndColorVar.b = 0f;
			EndColorVar.a = 0f;
			IsBlendAdditive = false;
			return true;
		}
		return false;
	}

	public new static CCParticleSmoke node()
	{
		CCParticleSmoke cCParticleSmoke = new CCParticleSmoke();
		if (cCParticleSmoke.init())
		{
			return cCParticleSmoke;
		}
		return null;
	}
}
