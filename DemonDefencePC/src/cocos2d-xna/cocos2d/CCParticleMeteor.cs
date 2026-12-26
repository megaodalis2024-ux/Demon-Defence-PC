namespace cocos2d;

public class CCParticleMeteor : CCParticleSystemQuad
{
	~CCParticleMeteor()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(150u);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			Duration = -1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(-200f, 200f);
			modeA.speed = 15f;
			modeA.speedVar = 5f;
			modeA.radialAccel = 0f;
			modeA.radialAccelVar = 0f;
			modeA.tangentialAccel = 0f;
			modeA.tangentialAccelVar = 0f;
			Angle = 90f;
			AngleVar = 360f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			PosVar = new CCPoint(0f, 0f);
			Life = 2f;
			LifeVar = 1f;
			StartSize = 60f;
			StartSizeVar = 10f;
			EndSize = -1f;
			EmissionRate = (float)TotalParticles / Life;
			StartColor.r = 0.2f;
			StartColor.g = 0.4f;
			StartColor.b = 0.7f;
			StartColor.a = 1f;
			StartColorVar.r = 0f;
			StartColorVar.g = 0f;
			StartColorVar.b = 0.2f;
			StartColorVar.a = 0.1f;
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

	public new static CCParticleMeteor node()
	{
		CCParticleMeteor cCParticleMeteor = new CCParticleMeteor();
		if (cCParticleMeteor.init())
		{
			return cCParticleMeteor;
		}
		return null;
	}
}
