namespace cocos2d;

public class CCParticleFire : CCParticleSystemQuad
{
	~CCParticleFire()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(250u);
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
			modeA.speed = 60f;
			modeA.speedVar = 20f;
			Angle = 90f;
			AngleVar = 10f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, 60f);
			PosVar = new CCPoint(40f, 20f);
			Life = 3f;
			LifeVar = 0.25f;
			StartSize = 54f;
			StartSizeVar = 10f;
			EndSize = -1f;
			EmissionRate = (float)TotalParticles / Life;
			StartColor.r = 0.76f;
			StartColor.g = 0.25f;
			StartColor.b = 0.12f;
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

	public new static CCParticleFire node()
	{
		CCParticleFire cCParticleFire = new CCParticleFire();
		if (cCParticleFire.init())
		{
			return cCParticleFire;
		}
		return null;
	}
}
