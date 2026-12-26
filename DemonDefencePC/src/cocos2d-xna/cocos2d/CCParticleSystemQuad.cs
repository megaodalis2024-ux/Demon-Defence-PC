using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCParticleSystemQuad : CCParticleSystem
{
	private ccV2F_C4B_T2F_Quad[] m_pQuads;

	private uint[] m_pIndices;

	private uint m_uQuadsID;

	public override CCTexture2D Texture
	{
		get
		{
			return base.Texture;
		}
		set
		{
			CCSize cCSize = value.getContentSize();
			setTextureWithRect(value, new CCRect(0f, 0f, cCSize.width, cCSize.height));
		}
	}

	public CCParticleSystemQuad()
	{
		m_pQuads = null;
		m_pIndices = null;
	}

	~CCParticleSystemQuad()
	{
	}

	public new static CCParticleSystemQuad particleWithFile(string plistFile)
	{
		CCParticleSystemQuad cCParticleSystemQuad = new CCParticleSystemQuad();
		if (cCParticleSystemQuad != null && cCParticleSystemQuad.initWithFile(plistFile))
		{
			return cCParticleSystemQuad;
		}
		return cCParticleSystemQuad;
	}

	public void initIndices()
	{
		for (uint num = 0u; num < TotalParticles; num++)
		{
			uint num2 = num * 6;
			uint num3 = num * 4;
			m_pIndices[num2] = num3;
			m_pIndices[num2 + 1] = num3 + 1;
			m_pIndices[num2 + 2] = num3 + 2;
			m_pIndices[num2 + 5] = num3 + 1;
			m_pIndices[num2 + 4] = num3 + 2;
			m_pIndices[num2 + 3] = num3 + 3;
		}
	}

	public void initTexCoordsWithRect(CCRect pointRect)
	{
		CCRect cCRect = new CCRect(pointRect.origin.x * CCDirector.sharedDirector().ContentScaleFactor, pointRect.origin.y * CCDirector.sharedDirector().ContentScaleFactor, pointRect.size.width * CCDirector.sharedDirector().ContentScaleFactor, pointRect.size.height * CCDirector.sharedDirector().ContentScaleFactor);
		float num = pointRect.size.width;
		float num2 = pointRect.size.height;
		if (Texture != null)
		{
			num = Texture.PixelsWide;
			num2 = Texture.PixelsHigh;
		}
		float num3 = cCRect.origin.x / num;
		float y = cCRect.origin.y / num2;
		float u = num3 + cCRect.size.width / num;
		float x = y + cCRect.size.height / num2;
		ccMacros.CC_SWAP(ref x, ref y);
		for (uint num4 = 0u; num4 < TotalParticles; num4++)
		{
			m_pQuads[num4] = new ccV2F_C4B_T2F_Quad();
			m_pQuads[num4].bl.texCoords.u = num3;
			m_pQuads[num4].bl.texCoords.v = y;
			m_pQuads[num4].br.texCoords.u = u;
			m_pQuads[num4].br.texCoords.v = y;
			m_pQuads[num4].tl.texCoords.u = num3;
			m_pQuads[num4].tl.texCoords.v = x;
			m_pQuads[num4].tr.texCoords.u = u;
			m_pQuads[num4].tr.texCoords.v = x;
		}
	}

	public void setDisplayFrame(CCSpriteFrame spriteFrame)
	{
		if (Texture == null || spriteFrame.Texture.Name != Texture.Name)
		{
			Texture = spriteFrame.Texture;
		}
	}

	public void setTextureWithRect(CCTexture2D texture, CCRect rect)
	{
		if (Texture == null || texture.Name != Texture.Name)
		{
			base.Texture = texture;
		}
		initTexCoordsWithRect(rect);
	}

	public override bool initWithTotalParticles(uint numberOfParticles)
	{
		if (base.initWithTotalParticles(numberOfParticles))
		{
			m_pQuads = new ccV2F_C4B_T2F_Quad[TotalParticles];
			m_pIndices = new uint[TotalParticles * 6];
			if (m_pQuads == null || m_pIndices == null)
			{
				CCLog.Log("cocos2d: Particle system: not enough memory");
				return false;
			}
			if (Texture != null)
			{
				initTexCoordsWithRect(new CCRect(0f, 0f, Texture.PixelsWide, Texture.PixelsHigh));
			}
			else
			{
				initTexCoordsWithRect(new CCRect(0f, 0f, 1f, 1f));
			}
			initIndices();
			return true;
		}
		return false;
	}

	public override void updateQuadWithParticle(CCParticle particle, CCPoint newPosition)
	{
		ccV2F_C4B_T2F_Quad ccV2F_C4B_T2F_Quad2 = m_pQuads[m_uParticleIdx];
		ccColor4B colors = new ccColor4B((byte)(particle.color.r * 255f), (byte)(particle.color.g * 255f), (byte)(particle.color.b * 255f), (byte)(particle.color.a * 255f));
		ccV2F_C4B_T2F_Quad2.bl.colors = colors;
		ccV2F_C4B_T2F_Quad2.br.colors = colors;
		ccV2F_C4B_T2F_Quad2.tl.colors = colors;
		ccV2F_C4B_T2F_Quad2.tr.colors = colors;
		float num = particle.size / 2f;
		if (particle.rotation != 0f)
		{
			float num2 = 0f - num;
			float num3 = 0f - num;
			float num4 = num;
			float num5 = num;
			float x = newPosition.x;
			float y = newPosition.y;
			float num6 = 0f - ccMacros.CC_DEGREES_TO_RADIANS(particle.rotation);
			float num7 = (float)Math.Cos(num6);
			float num8 = (float)Math.Sin(num6);
			float x2 = num2 * num7 - num3 * num8 + x;
			float y2 = num2 * num8 + num3 * num7 + y;
			float x3 = num4 * num7 - num3 * num8 + x;
			float y3 = num4 * num8 + num3 * num7 + y;
			float x4 = num4 * num7 - num5 * num8 + x;
			float y4 = num4 * num8 + num5 * num7 + y;
			float x5 = num2 * num7 - num5 * num8 + x;
			float y5 = num2 * num8 + num5 * num7 + y;
			ccV2F_C4B_T2F_Quad2.bl.vertices.x = x2;
			ccV2F_C4B_T2F_Quad2.bl.vertices.y = y2;
			ccV2F_C4B_T2F_Quad2.br.vertices.x = x3;
			ccV2F_C4B_T2F_Quad2.br.vertices.y = y3;
			ccV2F_C4B_T2F_Quad2.tl.vertices.x = x5;
			ccV2F_C4B_T2F_Quad2.tl.vertices.y = y5;
			ccV2F_C4B_T2F_Quad2.tr.vertices.x = x4;
			ccV2F_C4B_T2F_Quad2.tr.vertices.y = y4;
		}
		else
		{
			ccV2F_C4B_T2F_Quad2.bl.vertices.x = newPosition.x - num;
			ccV2F_C4B_T2F_Quad2.bl.vertices.y = newPosition.y - num;
			ccV2F_C4B_T2F_Quad2.br.vertices.x = newPosition.x + num;
			ccV2F_C4B_T2F_Quad2.br.vertices.y = newPosition.y - num;
			ccV2F_C4B_T2F_Quad2.tl.vertices.x = newPosition.x - num;
			ccV2F_C4B_T2F_Quad2.tl.vertices.y = newPosition.y + num;
			ccV2F_C4B_T2F_Quad2.tr.vertices.x = newPosition.x + num;
			ccV2F_C4B_T2F_Quad2.tr.vertices.y = newPosition.y + num;
		}
	}

	public override void postStep()
	{
	}

	public override void draw()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		base.draw();
		BlendState blendState = ((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.BlendState;
		BlendState val = BlendState.AlphaBlend;
		if (IsBlendAdditive)
		{
			val = BlendState.Additive;
		}
		CCApplication.sharedApplication().spriteBatch.Begin((SpriteSortMode)0, val, DemonDefencePC.DisplayManager.SceneSampler, null, null, null, DemonDefencePC.DisplayManager.LogicalToTarget);
		for (int i = 0; i < ParticleCount; i++)
		{
			CCParticle cCParticle = m_pParticles[i];
			CCPoint v = CCAffineTransform.CCPointApplyAffineTransform(new CCPoint(), nodeToWorldTransform());
			v = CCPointExtension.ccpAdd(v, new CCPoint(m_pQuads[i].bl.vertices.x, m_pQuads[i].bl.vertices.y));
			if (DemonDefencePC.Camera25D.CurrentlyTilted)
			{
				// PC 2.5D: las particulas del tablero siguen a la camara inclinada.
				Microsoft.Xna.Framework.Vector2 sp = DemonDefencePC.Camera25D.BoardToScreen(new Microsoft.Xna.Framework.Vector2(v.x, v.y));
				v = new CCPoint(sp.X, sp.Y);
			}
			else
			{
				v = CCDirector.sharedDirector().convertToUI(v);
			}
			Vector2 val2 = new Vector2(v.x, v.y);
			Color val3 = new Color(cCParticle.color.r, cCParticle.color.g, cCParticle.color.b, cCParticle.color.a);
			float num = 1f;
			num = ((Texture.getTexture2D().Width <= Texture.getTexture2D().Height) ? (cCParticle.size / (float)Texture.getTexture2D().Width) : (cCParticle.size / (float)Texture.getTexture2D().Height));
			float num2 = cCParticle.rotation;
			Vector2 val4 = new Vector2((float)(Texture.getTexture2D().Width / 2), (float)(Texture.getTexture2D().Height / 2));
			CCApplication.sharedApplication().spriteBatch.Draw(Texture.getTexture2D(), val2, (Rectangle?)null, val3, num2, val4, num, (SpriteEffects)0, 0f);
		}
		CCApplication.sharedApplication().spriteBatch.End();
		((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.BlendState = blendState;
		((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.SamplerStates[0] = DemonDefencePC.DisplayManager.SceneSampler;
	}
}
