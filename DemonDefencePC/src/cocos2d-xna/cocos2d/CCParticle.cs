namespace cocos2d;

public class CCParticle
{
	public class sModeA
	{
		public CCPoint dir;

		public float radialAccel;

		public float tangentialAccel;

		public sModeA()
		{
			dir = new CCPoint();
		}
	}

	public class sModeB
	{
		public float angle;

		public float degreesPerSecond;

		public float radius;

		public float deltaRadius;
	}

	public CCPoint pos;

	public CCPoint startPos;

	public ccColor4F color;

	public ccColor4F deltaColor;

	public float size;

	public float deltaSize;

	public float rotation;

	public float deltaRotation;

	public float timeToLive;

	public sModeA modeA;

	public sModeB modeB;

	public CCParticle()
	{
		pos = new CCPoint();
		startPos = new CCPoint();
		color = new ccColor4F();
		deltaColor = new ccColor4F();
		modeA = new sModeA();
		modeB = new sModeB();
	}

	public void copy(CCParticle particleCopied)
	{
		pos.x = particleCopied.pos.x;
		pos.y = particleCopied.pos.y;
		startPos.x = particleCopied.startPos.x;
		startPos.y = particleCopied.startPos.y;
		color.r = particleCopied.color.r;
		color.g = particleCopied.color.g;
		color.b = particleCopied.color.b;
		color.a = particleCopied.color.a;
		deltaColor.r = particleCopied.deltaColor.r;
		deltaColor.g = particleCopied.deltaColor.g;
		deltaColor.b = particleCopied.deltaColor.b;
		deltaColor.a = particleCopied.deltaColor.a;
		size = particleCopied.size;
		deltaSize = particleCopied.deltaSize;
		rotation = particleCopied.rotation;
		deltaRotation = particleCopied.deltaRotation;
		timeToLive = particleCopied.timeToLive;
		modeA.dir.x = particleCopied.modeA.dir.x;
		modeA.dir.y = particleCopied.modeA.dir.y;
		modeA.radialAccel = particleCopied.modeA.radialAccel;
		modeA.tangentialAccel = particleCopied.modeA.tangentialAccel;
		modeB.angle = particleCopied.modeB.angle;
		modeB.degreesPerSecond = particleCopied.modeB.degreesPerSecond;
		modeB.radius = particleCopied.modeB.radius;
		modeB.deltaRadius = particleCopied.modeB.deltaRadius;
	}
}
