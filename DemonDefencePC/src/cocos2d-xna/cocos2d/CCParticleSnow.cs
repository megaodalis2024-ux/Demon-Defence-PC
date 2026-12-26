namespace cocos2d;

public class CCParticleSnow : CCParticleSystemQuad
{
	~CCParticleSnow()
	{
	}

	public bool init()
	{
		return initWithTotalParticles(700u);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			Duration = -1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(0f, -1f);
			modeA.speed = 5f;
			modeA.speedVar = 1f;
			modeA.radialAccel = 0f;
			modeA.radialAccelVar = 1f;
			modeA.tangentialAccel = 0f;
			modeA.tangentialAccelVar = 1f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height + 10f);
			PosVar = new CCPoint(winSize.width / 2f, 0f);
			Angle = -90f;
			AngleVar = 5f;
			Life = 45f;
			LifeVar = 15f;
			StartSize = 10f;
			StartSizeVar = 5f;
			EndSize = -1f;
			EmissionRate = 10f;
			StartColor.r = 1f;
			StartColor.g = 1f;
			StartColor.b = 1f;
			StartColor.a = 1f;
			StartColorVar.r = 0f;
			StartColorVar.g = 0f;
			StartColorVar.b = 0f;
			StartColorVar.a = 0f;
			EndColor.r = 1f;
			EndColor.g = 1f;
			EndColor.b = 1f;
			EndColor.a = 0f;
			EndColorVar.r = 0f;
			EndColorVar.g = 0f;
			EndColorVar.b = 0f;
			EndColorVar.a = 0f;
			IsBlendAdditive = false;
			return true;
		}
		return false;
	}

	public new static CCParticleSnow node()
	{
		CCParticleSnow cCParticleSnow = new CCParticleSnow();
		if (cCParticleSnow.init())
		{
			return cCParticleSnow;
		}
		return null;
	}
}
