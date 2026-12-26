namespace cocos2d;

public class CCParticleSpiral : CCParticleSystemQuad
{
	~CCParticleSpiral()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(500u);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			Duration = -1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(0f, 0f);
			modeA.speed = 150f;
			modeA.speedVar = 0f;
			modeA.radialAccel = -380f;
			modeA.radialAccelVar = 0f;
			modeA.tangentialAccel = 45f;
			modeA.tangentialAccelVar = 0f;
			Angle = 90f;
			AngleVar = 0f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			PosVar = new CCPoint(0f, 0f);
			Life = 12f;
			LifeVar = 0f;
			StartSize = 20f;
			StartSizeVar = 0f;
			EndSize = -1f;
			EmissionRate = (float)TotalParticles / Life;
			StartColor.r = 0.5f;
			StartColor.g = 0.5f;
			StartColor.b = 0.5f;
			StartColor.a = 1f;
			StartColorVar.r = 0.5f;
			StartColorVar.g = 0.5f;
			StartColorVar.b = 0.5f;
			StartColorVar.a = 0f;
			EndColor.r = 0.5f;
			EndColor.g = 0.5f;
			EndColor.b = 0.5f;
			EndColor.a = 1f;
			EndColorVar.r = 0.5f;
			EndColorVar.g = 0.5f;
			EndColorVar.b = 0.5f;
			EndColorVar.a = 0f;
			IsBlendAdditive = false;
			return true;
		}
		return false;
	}

	public new static CCParticleSpiral node()
	{
		CCParticleSpiral cCParticleSpiral = new CCParticleSpiral();
		if (cCParticleSpiral.init())
		{
			return cCParticleSpiral;
		}
		return null;
	}
}
