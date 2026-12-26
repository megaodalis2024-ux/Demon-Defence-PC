namespace cocos2d;

public class CCParticleExplosion : CCParticleSystemQuad
{
	~CCParticleExplosion()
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
			Duration = 0.1f;
			EmitterMode = 0;
			modeA.gravity = new CCPoint(0f, 0f);
			modeA.speed = 70f;
			modeA.speedVar = 40f;
			modeA.radialAccel = 0f;
			modeA.radialAccelVar = 0f;
			modeA.tangentialAccel = 0f;
			modeA.tangentialAccelVar = 0f;
			Angle = 90f;
			AngleVar = 360f;
			CCSize winSize = CCDirector.sharedDirector().getWinSize();
			position = new CCPoint(winSize.width / 2f, winSize.height / 2f);
			PosVar = new CCPoint(0f, 0f);
			Life = 5f;
			LifeVar = 2f;
			StartSize = 15f;
			StartSizeVar = 10f;
			EndSize = -1f;
			EmissionRate = (float)TotalParticles / Duration;
			StartColor.r = 0.7f;
			StartColor.g = 0.1f;
			StartColor.b = 0.2f;
			StartColor.a = 1f;
			StartColorVar.r = 0.5f;
			StartColorVar.g = 0.5f;
			StartColorVar.b = 0.5f;
			StartColorVar.a = 0f;
			EndColor.r = 0.5f;
			EndColor.g = 0.5f;
			EndColor.b = 0.5f;
			EndColor.a = 0f;
			EndColorVar.r = 0.5f;
			EndColorVar.g = 0.5f;
			EndColorVar.b = 0.5f;
			EndColorVar.a = 0f;
			IsBlendAdditive = false;
			return true;
		}
		return false;
	}

	public new static CCParticleExplosion node()
	{
		CCParticleExplosion cCParticleExplosion = new CCParticleExplosion();
		if (cCParticleExplosion.init())
		{
			return cCParticleExplosion;
		}
		return null;
	}
}
