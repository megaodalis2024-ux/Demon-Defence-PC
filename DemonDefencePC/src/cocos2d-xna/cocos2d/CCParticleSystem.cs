using System;
using System.Collections.Generic;
using System.Globalization;

namespace cocos2d;

public class CCParticleSystem : CCNode, ICCTextureProtocol, ICCBlendProtocol
{
	public class sModeA
	{
		public CCPoint gravity;

		public float speed;

		public float speedVar;

		public float tangentialAccel;

		public float tangentialAccelVar;

		public float radialAccel;

		public float radialAccelVar;
	}

	public class sModeB
	{
		public float startRadius;

		public float startRadiusVar;

		public float endRadius;

		public float endRadiusVar;

		public float rotatePerSecond;

		public float rotatePerSecondVar;
	}

	public string m_sPlistFile;

	public float m_fElapsed;

	public sModeA modeA;

	public sModeB modeB;

	public CCParticle[] m_pParticles;

	public float m_fEmitCounter;

	public uint m_uParticleIdx;

	private bool m_bIsActive;

	private uint m_uParticleCount;

	private float m_fDuration;

	private CCPoint m_tSourcePosition;

	private CCPoint m_tPosVar;

	private float m_fLife;

	private float m_fLifeVar;

	private float m_fAngle;

	private float m_fAngleVar;

	private float m_fStartSize;

	private float m_fStartSizeVar;

	private float m_fEndSize;

	private float m_fEndSizeVar;

	private ccColor4F m_tStartColor = new ccColor4F();

	private ccColor4F m_tStartColorVar = new ccColor4F();

	private ccColor4F m_tEndColor = new ccColor4F();

	private ccColor4F m_tEndColorVar = new ccColor4F();

	private float m_fStartSpin;

	private float m_fStartSpinVar;

	private float m_fEndSpin;

	private float m_fEndSpinVar;

	private float m_fEmissionRate;

	private uint m_uTotalParticles;

	private CCTexture2D m_pTexture;

	private ccBlendFunc m_tBlendFunc = new ccBlendFunc();

	private bool m_bIsBlendAdditive;

	private eParticlePositionType m_ePositionType;

	private bool m_bIsAutoRemoveOnFinish;

	private int m_nEmitterMode;

	public bool IsActive => m_bIsActive;

	public uint ParticleCount => m_uParticleCount;

	public float Duration
	{
		get
		{
			return m_fDuration;
		}
		set
		{
			m_fDuration = value;
		}
	}

	public virtual CCPoint SourcePosition
	{
		get
		{
			return m_tSourcePosition;
		}
		set
		{
			m_tSourcePosition = value;
		}
	}

	public virtual CCPoint PosVar
	{
		get
		{
			return m_tPosVar;
		}
		set
		{
			m_tPosVar = value;
		}
	}

	public float Life
	{
		get
		{
			return m_fLife;
		}
		set
		{
			m_fLife = value;
		}
	}

	public float LifeVar
	{
		get
		{
			return m_fLifeVar;
		}
		set
		{
			m_fLifeVar = value;
		}
	}

	public float Angle
	{
		get
		{
			return m_fAngle;
		}
		set
		{
			m_fAngle = value;
		}
	}

	public float AngleVar
	{
		get
		{
			return m_fAngleVar;
		}
		set
		{
			m_fAngleVar = value;
		}
	}

	public float StartSize
	{
		get
		{
			return m_fStartSize;
		}
		set
		{
			m_fStartSize = value;
		}
	}

	public float StartSizeVar
	{
		get
		{
			return m_fStartSizeVar;
		}
		set
		{
			m_fStartSizeVar = value;
		}
	}

	public float EndSize
	{
		get
		{
			return m_fEndSize;
		}
		set
		{
			m_fEndSize = value;
		}
	}

	public float EndSizeVar
	{
		get
		{
			return m_fEndSizeVar;
		}
		set
		{
			m_fEndSizeVar = value;
		}
	}

	public ccColor4F StartColor
	{
		get
		{
			return m_tStartColor;
		}
		set
		{
			m_tStartColor = value;
		}
	}

	public ccColor4F StartColorVar
	{
		get
		{
			return m_tStartColorVar;
		}
		set
		{
			m_tStartColorVar = value;
		}
	}

	public ccColor4F EndColor
	{
		get
		{
			return m_tEndColor;
		}
		set
		{
			m_tEndColor = value;
		}
	}

	public ccColor4F EndColorVar
	{
		get
		{
			return m_tEndColorVar;
		}
		set
		{
			m_tEndColorVar = value;
		}
	}

	public float StartSpin
	{
		get
		{
			return m_fStartSpin;
		}
		set
		{
			m_fStartSpin = value;
		}
	}

	public float StartSpinVar
	{
		get
		{
			return m_fStartSpinVar;
		}
		set
		{
			m_fStartSpinVar = value;
		}
	}

	public float EndSpin
	{
		get
		{
			return m_fEndSpin;
		}
		set
		{
			m_fEndSpin = value;
		}
	}

	public float EndSpinVar
	{
		get
		{
			return m_fEndSpinVar;
		}
		set
		{
			m_fEndSpinVar = value;
		}
	}

	public float EmissionRate
	{
		get
		{
			return m_fEmissionRate;
		}
		set
		{
			m_fEmissionRate = value;
		}
	}

	public uint TotalParticles
	{
		get
		{
			return m_uTotalParticles;
		}
		set
		{
			m_uTotalParticles = value;
		}
	}

	public virtual CCTexture2D Texture
	{
		get
		{
			return m_pTexture;
		}
		set
		{
			m_pTexture = value;
		}
	}

	public ccBlendFunc BlendFunc
	{
		get
		{
			return m_tBlendFunc;
		}
		set
		{
			m_tBlendFunc = value;
		}
	}

	public bool IsBlendAdditive
	{
		get
		{
			return m_bIsBlendAdditive;
		}
		set
		{
			m_bIsBlendAdditive = value;
		}
	}

	public eParticlePositionType PositionType
	{
		get
		{
			return m_ePositionType;
		}
		set
		{
			m_ePositionType = value;
		}
	}

	public bool IsAutoRemoveOnFinish
	{
		get
		{
			return m_bIsAutoRemoveOnFinish;
		}
		set
		{
			m_bIsAutoRemoveOnFinish = value;
		}
	}

	public int EmitterMode
	{
		get
		{
			return m_nEmitterMode;
		}
		set
		{
			m_nEmitterMode = value;
		}
	}

	public void setTangentialAccel(float t)
	{
		modeA.tangentialAccel = t;
	}

	public float getTangentialAccel()
	{
		return modeA.tangentialAccel;
	}

	public void setTangentialAccelVar(float t)
	{
		modeA.tangentialAccelVar = t;
	}

	public float getTangentialAccelVar()
	{
		return modeA.tangentialAccelVar;
	}

	public void setRadialAccel(float t)
	{
		modeA.radialAccel = t;
	}

	public float getRadialAccel()
	{
		return modeA.radialAccel;
	}

	public void setRadialAccelVar(float t)
	{
		modeA.radialAccelVar = t;
	}

	public float getRadialAccelVar()
	{
		return modeA.radialAccelVar;
	}

	public void setGravity(CCPoint g)
	{
		modeA.gravity = g;
	}

	public CCPoint getGravity()
	{
		return modeA.gravity;
	}

	public void setSpeed(float speed)
	{
		modeA.speed = speed;
	}

	public float getSpeed()
	{
		return modeA.speed;
	}

	public void setSpeedVar(float speedVar)
	{
		modeA.speedVar = speedVar;
	}

	public float getSpeedVar()
	{
		return modeA.speedVar;
	}

	public void setStartRadius(float startRadius)
	{
		modeB.startRadius = startRadius;
	}

	public float getStartRadius()
	{
		return modeB.startRadius;
	}

	public void setStartRadiusVar(float startRadiusVar)
	{
		modeB.startRadiusVar = startRadiusVar;
	}

	public float getStartRadiusVar()
	{
		return modeB.startRadiusVar;
	}

	public void setEndRadius(float endRadius)
	{
		modeB.endRadius = endRadius;
	}

	public float getEndRadius()
	{
		return modeB.endRadius;
	}

	public void setEndRadiusVar(float endRadiusVar)
	{
		modeB.endRadiusVar = endRadiusVar;
	}

	public float getEndRadiusVar()
	{
		return modeB.endRadiusVar;
	}

	public void setRotatePerSecond(float degrees)
	{
		modeB.rotatePerSecond = degrees;
	}

	public float getRotatePerSecond()
	{
		return modeB.rotatePerSecond;
	}

	public void setRotatePerSecondVar(float degrees)
	{
		modeB.rotatePerSecondVar = degrees;
	}

	public float getRotatePerSecondVar()
	{
		return modeB.rotatePerSecondVar;
	}

	public CCParticleSystem()
	{
		m_sPlistFile = "";
		m_fElapsed = 0f;
		m_pParticles = null;
		m_fEmitCounter = 0f;
		m_uParticleIdx = 0u;
		m_bIsActive = true;
		m_uParticleCount = 0u;
		m_fDuration = 0f;
		m_tSourcePosition = new CCPoint(0f, 0f);
		m_tPosVar = new CCPoint(0f, 0f);
		m_fLife = 0f;
		m_fLifeVar = 0f;
		m_fAngle = 0f;
		m_fAngleVar = 0f;
		m_fStartSize = 0f;
		m_fStartSizeVar = 0f;
		m_fEndSize = 0f;
		m_fEndSizeVar = 0f;
		m_fStartSpin = 0f;
		m_fStartSpinVar = 0f;
		m_fEndSpin = 0f;
		m_fEndSpinVar = 0f;
		m_fEmissionRate = 0f;
		m_uTotalParticles = 0u;
		m_pTexture = null;
		m_bIsBlendAdditive = false;
		m_ePositionType = eParticlePositionType.kCCPositionTypeFree;
		m_bIsAutoRemoveOnFinish = false;
		m_nEmitterMode = 0;
		modeA = new sModeA();
		modeA.gravity = new CCPoint(0f, 0f);
		modeA.speed = 0f;
		modeA.speedVar = 0f;
		modeA.tangentialAccel = 0f;
		modeA.tangentialAccelVar = 0f;
		modeA.radialAccel = 0f;
		modeA.radialAccelVar = 0f;
		modeB = new sModeB();
		modeB.startRadius = 0f;
		modeB.startRadiusVar = 0f;
		modeB.endRadius = 0f;
		modeB.endRadiusVar = 0f;
		modeB.rotatePerSecond = 0f;
		modeB.rotatePerSecondVar = 0f;
		m_tBlendFunc = new ccBlendFunc();
		m_tBlendFunc.src = 0;
		m_tBlendFunc.dst = 771;
	}

	~CCParticleSystem()
	{
	}

	public static CCParticleSystem particleWithFile(string plistFile)
	{
		CCParticleSystem cCParticleSystem = new CCParticleSystem();
		if (cCParticleSystem != null && cCParticleSystem.initWithFile(plistFile))
		{
			return cCParticleSystem;
		}
		return cCParticleSystem;
	}

	public bool initWithFile(string plistFile)
	{
		m_sPlistFile = CCFileUtils.fullPathFromRelativePath(plistFile);
		Dictionary<string, object> dictionary = CCFileUtils.dictionaryWithContentsOfFile(m_sPlistFile);
		return initWithDictionary(dictionary);
	}

	private bool initWithDictionary(Dictionary<string, object> dictionary)
	{
		bool result = false;
		int numberOfParticles = ccUtils.ccParseInt(ChangeToZeroIfNull(valueForKey("maxParticles", dictionary)));
		if (initWithTotalParticles((uint)numberOfParticles))
		{
			m_fAngle = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("angle", dictionary)));
			m_fAngleVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("angleVariance", dictionary)));
			m_fDuration = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("duration", dictionary)));
			m_tBlendFunc.src = ccUtils.ccParseInt(ChangeToZeroIfNull(valueForKey("blendFuncSource", dictionary)));
			m_tBlendFunc.dst = ccUtils.ccParseInt(ChangeToZeroIfNull(valueForKey("blendFuncDestination", dictionary)));
			m_tStartColor.r = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorRed", dictionary)));
			m_tStartColor.g = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorGreen", dictionary)));
			m_tStartColor.b = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorBlue", dictionary)));
			m_tStartColor.a = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorAlpha", dictionary)));
			m_tStartColorVar.r = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorVarianceRed", dictionary)));
			m_tStartColorVar.g = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorVarianceGreen", dictionary)));
			m_tStartColorVar.b = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorVarianceBlue", dictionary)));
			m_tStartColorVar.a = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startColorVarianceAlpha", dictionary)));
			m_tEndColor.r = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorRed", dictionary)));
			m_tEndColor.g = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorGreen", dictionary)));
			m_tEndColor.b = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorBlue", dictionary)));
			m_tEndColor.a = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorAlpha", dictionary)));
			m_tEndColorVar.r = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorVarianceRed", dictionary)));
			m_tEndColorVar.g = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorVarianceGreen", dictionary)));
			m_tEndColorVar.b = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorVarianceBlue", dictionary)));
			m_tEndColorVar.a = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishColorVarianceAlpha", dictionary)));
			m_fStartSize = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startParticleSize", dictionary)));
			m_fStartSizeVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("startParticleSizeVariance", dictionary)));
			m_fEndSize = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishParticleSize", dictionary)));
			m_fEndSizeVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("finishParticleSizeVariance", dictionary)));
			float x = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("sourcePositionx", dictionary)));
			float y = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("sourcePositiony", dictionary)));
			position = new CCPoint(x, y);
			m_tPosVar.x = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("sourcePositionVariancex", dictionary)));
			m_tPosVar.y = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("sourcePositionVariancey", dictionary)));
			m_fStartSpin = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("rotationStart", dictionary)));
			m_fStartSpinVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("rotationStartVariance", dictionary)));
			m_fEndSpin = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("rotationEnd", dictionary)));
			m_fEndSpinVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("rotationEndVariance", dictionary)));
			m_nEmitterMode = ccUtils.ccParseInt(ChangeToZeroIfNull(valueForKey("emitterType", dictionary)), NumberStyles.AllowDecimalPoint);
			if (m_nEmitterMode == 0)
			{
				modeA.gravity.x = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("gravityx", dictionary)));
				modeA.gravity.y = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("gravityy", dictionary)));
				modeA.speed = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("speed", dictionary)));
				modeA.speedVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("speedVariance", dictionary)));
				string text = valueForKey("radialAcceleration", dictionary);
				modeA.radialAccel = ((text != null) ? ccUtils.ccParseFloat(ChangeToZeroIfNull(text)) : 0f);
				text = valueForKey("radialAccelVariance", dictionary);
				modeA.radialAccelVar = ((text != null) ? ccUtils.ccParseFloat(ChangeToZeroIfNull(text)) : 0f);
				text = valueForKey("tangentialAcceleration", dictionary);
				modeA.tangentialAccel = ((text != null) ? ccUtils.ccParseFloat(ChangeToZeroIfNull(text)) : 0f);
				text = valueForKey("tangentialAccelVariance", dictionary);
				modeA.tangentialAccelVar = ((text != null) ? ccUtils.ccParseFloat(ChangeToZeroIfNull(text)) : 0f);
			}
			else
			{
				if (m_nEmitterMode != 1)
				{
					goto IL_074e;
				}
				modeB.startRadius = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("maxRadius", dictionary)));
				modeB.startRadiusVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("maxRadiusVariance", dictionary)));
				modeB.endRadius = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("minRadius", dictionary)));
				modeB.endRadiusVar = 0f;
				modeB.rotatePerSecond = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("rotatePerSecond", dictionary)));
				modeB.rotatePerSecondVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("rotatePerSecondVariance", dictionary)));
			}
			m_fLife = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("particleLifespan", dictionary)));
			m_fLifeVar = ccUtils.ccParseFloat(ChangeToZeroIfNull(valueForKey("particleLifespanVariance", dictionary)));
			m_fEmissionRate = (float)m_uTotalParticles / m_fLife;
			string text2 = valueForKey("textureFileName", dictionary);
			string fileimage = CCFileUtils.fullPathFromRelativeFile(text2, m_sPlistFile);
			CCTexture2D cCTexture2D = null;
			if (text2.Length > 0)
			{
				bool isPopupNotify = CCFileUtils.IsPopupNotify;
				CCFileUtils.IsPopupNotify = false;
				cCTexture2D = CCTextureCache.sharedTextureCache().addImage(fileimage);
				CCFileUtils.IsPopupNotify = isPopupNotify;
			}
			if (cCTexture2D == null)
			{
				throw new NotImplementedException();
			}
			m_pTexture = cCTexture2D;
			if (m_pTexture != null)
			{
				result = true;
			}
		}
		goto IL_074e;
		IL_074e:
		return result;
	}

	public virtual bool initWithTotalParticles(uint numberOfParticles)
	{
		m_uTotalParticles = numberOfParticles;
		m_pParticles = new CCParticle[m_uTotalParticles];
		if (m_pParticles == null)
		{
			CCLog.Log("Particle system: not enough memory");
			return false;
		}
		for (int i = 0; i < m_uTotalParticles; i++)
		{
			m_pParticles[i] = new CCParticle();
		}
		m_bIsActive = true;
		m_tBlendFunc.src = 1;
		m_tBlendFunc.dst = 771;
		m_ePositionType = eParticlePositionType.kCCPositionTypeFree;
		m_nEmitterMode = 0;
		m_bIsAutoRemoveOnFinish = false;
		scheduleUpdateWithPriority(1);
		return true;
	}

	public bool addParticle()
	{
		if (isFull())
		{
			return false;
		}
		CCParticle particle = m_pParticles[m_uParticleCount];
		initParticle(particle);
		m_uParticleCount++;
		return true;
	}

	public void initParticle(CCParticle particle)
	{
		particle.timeToLive = m_fLife + m_fLifeVar * ccMacros.CCRANDOM_MINUS1_1();
		particle.timeToLive = ((0f > particle.timeToLive) ? 0f : particle.timeToLive);
		particle.pos.x = m_tSourcePosition.x + m_tPosVar.x * ccMacros.CCRANDOM_MINUS1_1();
		particle.pos.x *= CCDirector.sharedDirector().ContentScaleFactor;
		particle.pos.y = m_tSourcePosition.y + m_tPosVar.y * ccMacros.CCRANDOM_MINUS1_1();
		particle.pos.y *= CCDirector.sharedDirector().ContentScaleFactor;
		ccColor4F ccColor4F2 = new ccColor4F();
		ccColor4F2.r = CCPointExtension.clampf(m_tStartColor.r + m_tStartColorVar.r * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		ccColor4F2.g = CCPointExtension.clampf(m_tStartColor.g + m_tStartColorVar.g * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		ccColor4F2.b = CCPointExtension.clampf(m_tStartColor.b + m_tStartColorVar.b * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		ccColor4F2.a = CCPointExtension.clampf(m_tStartColor.a + m_tStartColorVar.a * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		ccColor4F ccColor4F3 = new ccColor4F();
		ccColor4F3.r = CCPointExtension.clampf(m_tEndColor.r + m_tEndColorVar.r * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		ccColor4F3.g = CCPointExtension.clampf(m_tEndColor.g + m_tEndColorVar.g * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		ccColor4F3.b = CCPointExtension.clampf(m_tEndColor.b + m_tEndColorVar.b * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		ccColor4F3.a = CCPointExtension.clampf(m_tEndColor.a + m_tEndColorVar.a * ccMacros.CCRANDOM_MINUS1_1(), 0f, 1f);
		particle.color = ccColor4F2;
		particle.deltaColor.r = (ccColor4F3.r - ccColor4F2.r) / particle.timeToLive;
		particle.deltaColor.g = (ccColor4F3.g - ccColor4F2.g) / particle.timeToLive;
		particle.deltaColor.b = (ccColor4F3.b - ccColor4F2.b) / particle.timeToLive;
		particle.deltaColor.a = (ccColor4F3.a - ccColor4F2.a) / particle.timeToLive;
		float num = m_fStartSize + m_fStartSizeVar * ccMacros.CCRANDOM_MINUS1_1();
		num = ((0f > num) ? 0f : num);
		num = (particle.size = num * CCDirector.sharedDirector().ContentScaleFactor);
		if (m_fEndSize == -1f)
		{
			particle.deltaSize = 0f;
		}
		else
		{
			float num2 = m_fEndSize + m_fEndSizeVar * ccMacros.CCRANDOM_MINUS1_1();
			num2 = ((0f > num2) ? 0f : num2);
			num2 *= CCDirector.sharedDirector().ContentScaleFactor;
			particle.deltaSize = (num2 - num) / particle.timeToLive;
		}
		float num3 = m_fStartSpin + m_fStartSpinVar * ccMacros.CCRANDOM_MINUS1_1();
		float num4 = m_fEndSpin + m_fEndSpinVar * ccMacros.CCRANDOM_MINUS1_1();
		particle.rotation = num3;
		particle.deltaRotation = (num4 - num3) / particle.timeToLive;
		if (m_ePositionType == eParticlePositionType.kCCPositionTypeFree)
		{
			CCPoint v = convertToWorldSpace(new CCPoint(0f, 0f));
			particle.startPos = CCPointExtension.ccpMult(v, CCDirector.sharedDirector().ContentScaleFactor);
		}
		else if (m_ePositionType == eParticlePositionType.kCCPositionTypeRelative)
		{
			particle.startPos = CCPointExtension.ccpMult(m_tPosition, CCDirector.sharedDirector().ContentScaleFactor);
		}
		float num5 = ccMacros.CC_DEGREES_TO_RADIANS(m_fAngle + m_fAngleVar * ccMacros.CCRANDOM_MINUS1_1());
		if (m_nEmitterMode == 0)
		{
			CCPoint v2 = new CCPoint((float)Math.Cos(num5), (float)Math.Sin(num5));
			float num6 = modeA.speed + modeA.speedVar * ccMacros.CCRANDOM_MINUS1_1();
			num6 *= CCDirector.sharedDirector().ContentScaleFactor;
			particle.modeA.dir = CCPointExtension.ccpMult(v2, num6);
			particle.modeA.radialAccel = modeA.radialAccel + modeA.radialAccelVar * ccMacros.CCRANDOM_MINUS1_1();
			particle.modeA.radialAccel *= CCDirector.sharedDirector().ContentScaleFactor;
			particle.modeA.tangentialAccel = modeA.tangentialAccel + modeA.tangentialAccelVar * ccMacros.CCRANDOM_MINUS1_1();
			particle.modeA.tangentialAccel *= CCDirector.sharedDirector().ContentScaleFactor;
			return;
		}
		float num7 = modeB.startRadius + modeB.startRadiusVar * ccMacros.CCRANDOM_MINUS1_1();
		float num8 = modeB.endRadius + modeB.endRadiusVar * ccMacros.CCRANDOM_MINUS1_1();
		num7 *= CCDirector.sharedDirector().ContentScaleFactor;
		num8 *= CCDirector.sharedDirector().ContentScaleFactor;
		particle.modeB.radius = num7;
		if (modeB.endRadius == -1f)
		{
			particle.modeB.deltaRadius = 0f;
		}
		else
		{
			particle.modeB.deltaRadius = (num8 - num7) / particle.timeToLive;
		}
		particle.modeB.angle = num5;
		particle.modeB.degreesPerSecond = ccMacros.CC_DEGREES_TO_RADIANS(modeB.rotatePerSecond + modeB.rotatePerSecondVar * ccMacros.CCRANDOM_MINUS1_1());
	}

	public void stopSystem()
	{
		m_bIsActive = false;
		m_fElapsed = m_fDuration;
		m_fEmitCounter = 0f;
	}

	public void resetSystem()
	{
		m_bIsActive = true;
		m_fElapsed = 0f;
		for (m_uParticleIdx = 0u; m_uParticleIdx < m_uParticleCount; m_uParticleIdx++)
		{
			CCParticle cCParticle = m_pParticles[m_uParticleIdx];
			cCParticle.timeToLive = 0f;
		}
	}

	public bool isFull()
	{
		return m_uParticleCount == m_uTotalParticles;
	}

	public virtual void updateQuadWithParticle(CCParticle particle, CCPoint newPosition)
	{
	}

	public virtual void postStep()
	{
	}

	public override void update(float dt)
	{
		if (m_bIsActive && m_fEmissionRate != 0f)
		{
			float num = 1f / m_fEmissionRate;
			m_fEmitCounter += dt;
			while (m_uParticleCount < m_uTotalParticles && m_fEmitCounter > num)
			{
				addParticle();
				m_fEmitCounter -= num;
			}
			m_fElapsed += dt;
			if (m_fDuration != -1f && m_fDuration < m_fElapsed)
			{
				stopSystem();
			}
		}
		m_uParticleIdx = 0u;
		CCPoint cCPoint = new CCPoint(0f, 0f);
		if (m_ePositionType == eParticlePositionType.kCCPositionTypeFree)
		{
			cCPoint = convertToWorldSpace(new CCPoint(0f, 0f));
			cCPoint.x *= CCDirector.sharedDirector().ContentScaleFactor;
			cCPoint.y *= CCDirector.sharedDirector().ContentScaleFactor;
		}
		else if (m_ePositionType == eParticlePositionType.kCCPositionTypeRelative)
		{
			cCPoint = m_tPosition;
			cCPoint.x *= CCDirector.sharedDirector().ContentScaleFactor;
			cCPoint.y *= CCDirector.sharedDirector().ContentScaleFactor;
		}
		while (m_uParticleIdx < m_uParticleCount)
		{
			CCParticle cCParticle = m_pParticles[m_uParticleIdx];
			cCParticle.timeToLive -= dt;
			if (cCParticle.timeToLive > 0f)
			{
				if (m_nEmitterMode == 0)
				{
					CCPoint cCPoint2 = new CCPoint(0f, 0f);
					if (cCParticle.pos.x != 0f || cCParticle.pos.y != 0f)
					{
						cCPoint2 = CCPointExtension.ccpNormalize(cCParticle.pos);
					}
					CCPoint cCPoint3 = cCPoint2;
					cCPoint2 = CCPointExtension.ccpMult(cCPoint2, cCParticle.modeA.radialAccel);
					float x = cCPoint3.x;
					cCPoint3.x = 0f - cCPoint3.y;
					cCPoint3.y = x;
					cCPoint3 = CCPointExtension.ccpMult(cCPoint3, cCParticle.modeA.tangentialAccel);
					CCPoint v = CCPointExtension.ccpAdd(CCPointExtension.ccpAdd(cCPoint2, cCPoint3), modeA.gravity);
					v = CCPointExtension.ccpMult(v, dt);
					cCParticle.modeA.dir = CCPointExtension.ccpAdd(cCParticle.modeA.dir, v);
					v = CCPointExtension.ccpMult(cCParticle.modeA.dir, dt);
					cCParticle.pos = CCPointExtension.ccpAdd(cCParticle.pos, v);
				}
				else
				{
					cCParticle.modeB.angle += cCParticle.modeB.degreesPerSecond * dt;
					cCParticle.modeB.radius += cCParticle.modeB.deltaRadius * dt;
					cCParticle.pos.x = (0f - (float)Math.Cos(cCParticle.modeB.angle)) * cCParticle.modeB.radius;
					cCParticle.pos.y = (0f - (float)Math.Sin(cCParticle.modeB.angle)) * cCParticle.modeB.radius;
				}
				cCParticle.color.r += cCParticle.deltaColor.r * dt;
				cCParticle.color.g += cCParticle.deltaColor.g * dt;
				cCParticle.color.b += cCParticle.deltaColor.b * dt;
				cCParticle.color.a += cCParticle.deltaColor.a * dt;
				cCParticle.size += cCParticle.deltaSize * dt;
				cCParticle.size = ((0f > cCParticle.size) ? 0f : cCParticle.size);
				cCParticle.rotation += cCParticle.deltaRotation * dt;
				CCPoint newPosition;
				if (m_ePositionType == eParticlePositionType.kCCPositionTypeFree || m_ePositionType == eParticlePositionType.kCCPositionTypeRelative)
				{
					CCPoint v2 = CCPointExtension.ccpSub(cCPoint, cCParticle.startPos);
					newPosition = CCPointExtension.ccpSub(cCParticle.pos, v2);
				}
				else
				{
					newPosition = cCParticle.pos;
				}
				updateQuadWithParticle(cCParticle, newPosition);
				m_uParticleIdx++;
			}
			else
			{
				if (m_uParticleIdx != m_uParticleCount - 1)
				{
					m_pParticles[m_uParticleIdx].copy(m_pParticles[m_uParticleCount - 1]);
				}
				m_uParticleCount--;
				if (m_uParticleCount == 0 && m_bIsAutoRemoveOnFinish)
				{
					unscheduleUpdate();
					m_pParent.removeChild(this, cleanup: true);
					return;
				}
			}
		}
		postStep();
	}

	private string valueForKey(string key, Dictionary<string, object> dict)
	{
		if (dict != null)
		{
			object value = new object();
			if (!dict.TryGetValue(key, out value))
			{
				return "";
			}
			return value as string;
		}
		return "";
	}

	private string ChangeToZeroIfNull(string str)
	{
		if ("" == str)
		{
			str = "0";
		}
		return str;
	}
}
