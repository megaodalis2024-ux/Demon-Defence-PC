namespace cocos2d;

public class CCParticleSun : CCParticleSystemQuad
{
	~CCParticleSun()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(350u);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			IsBlendAdditive = true;
			Duration = -1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(0f, 0f);
			modeA.radialAccel = 0f;
			modeA.radialAccelVar = 0f;
			modeA.speed = 20f;
			modeA.speedVar = 5f;
			Angle = 90f;
			AngleVar = 360f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			PosVar = new CCPoint(0f, 0f);
			Life = 1f;
			LifeVar = 0.5f;
			StartSize = 30f;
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
			return true;
		}
		return false;
	}

	public new static CCParticleSun node()
	{
		CCParticleSun cCParticleSun = new CCParticleSun();
		if (cCParticleSun.init())
		{
			return cCParticleSun;
		}
		return null;
	}
}
