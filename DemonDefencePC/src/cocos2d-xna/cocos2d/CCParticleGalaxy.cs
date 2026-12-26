namespace cocos2d;

public class CCParticleGalaxy : CCParticleSystemQuad
{
	~CCParticleGalaxy()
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
			modeA.speed = 60f;
			modeA.speedVar = 10f;
			modeA.radialAccel = -80f;
			modeA.radialAccelVar = 0f;
			modeA.tangentialAccel = 80f;
			modeA.tangentialAccelVar = 0f;
			Angle = 90f;
			AngleVar = 360f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			PosVar = new CCPoint(0f, 0f);
			Life = 4f;
			LifeVar = 1f;
			StartSize = 37f;
			StartSizeVar = 10f;
			EndSize = -1f;
			EmissionRate = (float)TotalParticles / Life;
			StartColor.r = 0.12f;
			StartColor.g = 0.25f;
			StartColor.b = 0.76f;
			StartColor.a = 1f;
			StartColorVar.r = 0f;
			StartColorVar.g = 0f;
			StartColorVar.b = 0f;
			StartColorVar.a = 0f;
			EndColor.r = 0f;
			EndColor.g = 0f;
			EndColor.b = 0f;
			EndColor.a = 1f;
			EndColorVar.r = 0f;
			EndColorVar.g = 0f;
			EndColorVar.b = 0f;
			EndColorVar.a = 0f;
			IsBlendAdditive = true;
			return true;
		}
		return false;
	}

	public new static CCParticleGalaxy node()
	{
		CCParticleGalaxy cCParticleGalaxy = new CCParticleGalaxy();
		if (cCParticleGalaxy.init())
		{
			return cCParticleGalaxy;
		}
		return null;
	}
}
