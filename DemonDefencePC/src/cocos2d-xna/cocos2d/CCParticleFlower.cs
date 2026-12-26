namespace cocos2d;

public class CCParticleFlower : CCParticleSystemQuad
{
	~CCParticleFlower()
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
			modeA.speed = 80f;
			modeA.speedVar = 10f;
			modeA.radialAccel = -60f;
			modeA.radialAccelVar = 0f;
			modeA.tangentialAccel = 15f;
			modeA.tangentialAccelVar = 0f;
			Angle = 90f;
			AngleVar = 360f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			PosVar = new CCPoint(0f, 0f);
			Life = 4f;
			LifeVar = 1f;
			StartSize = 30f;
			StartSizeVar = 10f;
			EndSize = -1f;
			EmissionRate = (float)TotalParticles / Life;
			StartColor.r = 0.5f;
			StartColor.g = 0.5f;
			StartColor.b = 0.5f;
			StartColor.a = 1f;
			StartColorVar.r = 0.5f;
			StartColorVar.g = 0.5f;
			StartColorVar.b = 0.5f;
			StartColorVar.a = 0.5f;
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

	public new static CCParticleFlower node()
	{
		CCParticleFlower cCParticleFlower = new CCParticleFlower();
		if (cCParticleFlower.init())
		{
			return cCParticleFlower;
		}
		return null;
	}
}
