using System;

namespace cocos2d;

public class CCParticleSystemPoint : CCParticleSystem
{
	public int CC_MAX_PARTICLE_SIZE = 64;

	private ccPointSprite[] m_pVertices;

	private uint m_uVerticesID;

	public CCParticleSystemPoint()
	{
		m_pVertices = null;
	}

	~CCParticleSystemPoint()
	{
	}

	public new static CCParticleSystemPoint particleWithFile(string plistFile)
	{
		CCParticleSystemPoint cCParticleSystemPoint = new CCParticleSystemPoint();
		if (cCParticleSystemPoint != null && cCParticleSystemPoint.initWithFile(plistFile))
		{
			return cCParticleSystemPoint;
		}
		return cCParticleSystemPoint;
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			m_pVertices = new ccPointSprite[TotalParticles];
			if (m_pVertices == null)
			{
				CCLog.Log("cocos2d: Particle system: not enough memory");
				return false;
			}
			for (int i = 0; i < TotalParticles; i++)
			{
				m_pVertices[i] = new ccPointSprite();
			}
			return true;
		}
		return false;
	}

	public override void updateQuadWithParticle(CCParticle particle, CCPoint newPosition)
	{
		m_pVertices[m_uParticleIdx].pos = ccTypes.vertex2(newPosition.x, newPosition.y);
		m_pVertices[m_uParticleIdx].size = particle.size;
		ccColor4B color = new ccColor4B((byte)(particle.color.r * 255f), (byte)(particle.color.g * 255f), (byte)(particle.color.b * 255f), (byte)(particle.color.a * 255f));
		m_pVertices[m_uParticleIdx].color = color;
	}

	public override void postStep()
	{
	}

	public override void draw()
	{
		throw new NotImplementedException();
	}
}
