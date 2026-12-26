using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCProgressTimer : CCNode
{
	private const int kProgressTextureCoordsCount = 4;

	private const int kProgressTextureCoords = 30;

	protected CCProgressTimerType m_eType;

	protected float m_fPercentage;

	protected CCSprite m_pSprite;

	protected int m_nVertexDataCount;

	protected ccV2F_C4B_T2F[] m_pVertexData;

	protected VertexPositionColorTexture[] vertices;

	protected short[] indexes;

	public CCProgressTimerType Type
	{
		get
		{
			return m_eType;
		}
		set
		{
			if (value != m_eType)
			{
				if (m_pVertexData == null)
				{
					m_pVertexData = null;
					m_nVertexDataCount = 0;
				}
				m_eType = value;
			}
		}
	}

	public float Percentage
	{
		get
		{
			return m_fPercentage;
		}
		set
		{
			if (m_fPercentage != value)
			{
				m_fPercentage = CCPointExtension.clampf(value, 0f, 100f);
				updateProgress();
			}
		}
	}

	public CCSprite Sprite
	{
		get
		{
			return m_pSprite;
		}
		set
		{
			if (m_pSprite != value)
			{
				m_pSprite = value;
				contentSize = m_pSprite.contentSize;
				if (m_pVertexData != null)
				{
					m_pVertexData = null;
					m_nVertexDataCount = 0;
				}
			}
		}
	}

	public static CCProgressTimer progressWithFile(string pszFileName)
	{
		CCProgressTimer cCProgressTimer = new CCProgressTimer();
		if (cCProgressTimer.initWithFile(pszFileName))
		{
			return cCProgressTimer;
		}
		return null;
	}

	public static CCProgressTimer progressWithTexture(CCTexture2D pTexture)
	{
		CCProgressTimer cCProgressTimer = new CCProgressTimer();
		if (cCProgressTimer.initWithTexture(pTexture))
		{
			return cCProgressTimer;
		}
		return null;
	}

	public bool initWithFile(string pszFileName)
	{
		return initWithTexture(CCTextureCache.sharedTextureCache().addImage(pszFileName));
	}

	public bool initWithTexture(CCTexture2D pTexture)
	{
		m_pSprite = CCSprite.spriteWithTexture(pTexture);
		m_fPercentage = 0f;
		m_pVertexData = null;
		m_nVertexDataCount = 0;
		anchorPoint = new CCPoint(0.5f, 0.5f);
		contentSize = m_pSprite.contentSize;
		m_eType = CCProgressTimerType.kCCProgressTimerTypeRadialCCW;
		return true;
	}

	private void getIndexes()
	{
		if (indexes == null)
		{
			switch (m_eType)
			{
			case CCProgressTimerType.kCCProgressTimerTypeRadialCCW:
				indexes = new short[15];
				indexes[0] = 1;
				indexes[1] = 0;
				indexes[2] = 2;
				indexes[3] = 2;
				indexes[4] = 0;
				indexes[5] = 3;
				indexes[6] = 3;
				indexes[7] = 0;
				indexes[8] = 4;
				indexes[9] = 4;
				indexes[10] = 0;
				indexes[11] = 5;
				indexes[12] = 5;
				indexes[13] = 0;
				indexes[14] = 6;
				break;
			case CCProgressTimerType.kCCProgressTimerTypeRadialCW:
				indexes = new short[15];
				indexes[0] = 0;
				indexes[1] = 1;
				indexes[2] = 2;
				indexes[3] = 0;
				indexes[4] = 2;
				indexes[5] = 3;
				indexes[6] = 0;
				indexes[7] = 3;
				indexes[8] = 4;
				indexes[9] = 0;
				indexes[10] = 4;
				indexes[11] = 5;
				indexes[12] = 0;
				indexes[13] = 5;
				indexes[14] = 6;
				break;
			case CCProgressTimerType.kCCProgressTimerTypeHorizontalBarRL:
				indexes = new short[6];
				indexes[0] = 0;
				indexes[1] = 1;
				indexes[2] = 2;
				indexes[3] = 2;
				indexes[4] = 1;
				indexes[5] = 3;
				break;
			case CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR:
				indexes = new short[6];
				indexes[0] = 1;
				indexes[1] = 0;
				indexes[2] = 2;
				indexes[3] = 1;
				indexes[4] = 2;
				indexes[5] = 3;
				break;
			case CCProgressTimerType.kCCProgressTimerTypeVerticalBarBT:
				indexes = new short[6];
				indexes[0] = 1;
				indexes[1] = 0;
				indexes[2] = 2;
				indexes[3] = 1;
				indexes[4] = 2;
				indexes[5] = 3;
				break;
			case CCProgressTimerType.kCCProgressTimerTypeVerticalBarTB:
				indexes = new short[6];
				indexes[0] = 1;
				indexes[1] = 0;
				indexes[2] = 2;
				indexes[3] = 1;
				indexes[4] = 2;
				indexes[5] = 3;
				break;
			}
		}
	}

	public override void draw()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		base.draw();
		if (m_pVertexData == null || m_pSprite == null)
		{
			return;
		}
		vertices = new VertexPositionColorTexture[m_pVertexData.Length];
		getIndexes();
		for (int i = 0; i < m_pVertexData.Length; i++)
		{
			ccV2F_C4B_T2F ccV2F_C4B_T2F2 = m_pVertexData[i];
			ref VertexPositionColorTexture reference = ref vertices[i];
			reference = new VertexPositionColorTexture(new Vector3(ccV2F_C4B_T2F2.vertices.x, ccV2F_C4B_T2F2.vertices.y, 0f), new Color((int)ccV2F_C4B_T2F2.colors.r, (int)ccV2F_C4B_T2F2.colors.g, (int)ccV2F_C4B_T2F2.colors.b, (int)ccV2F_C4B_T2F2.colors.a), new Vector2(ccV2F_C4B_T2F2.texCoords.u, ccV2F_C4B_T2F2.texCoords.v));
		}
		CCApplication cCApplication = CCApplication.sharedApplication();
		cCApplication.basicEffect.Texture = m_pSprite.Texture.getTexture2D();
		cCApplication.basicEffect.TextureEnabled = true;
		new VertexDeclaration(new VertexElement[3]
		{
			new VertexElement(0, (VertexElementFormat)2, (VertexElementUsage)0, 0),
			new VertexElement(12, (VertexElementFormat)2, (VertexElementUsage)1, 0),
			new VertexElement(24, (VertexElementFormat)1, (VertexElementUsage)2, 0)
		});
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>((PrimitiveType)0, vertices, 0, m_nVertexDataCount, indexes, 0, m_nVertexDataCount - 2);
		}
	}

	protected ccVertex2F vertexFromTexCoord(CCPoint texCoord)
	{
		ccVertex2F ccVertex2F2 = new ccVertex2F();
		CCTexture2D texture = m_pSprite.Texture;
		CCPoint cCPoint3;
		if (texture != null)
		{
			float x = Math.Max(m_pSprite.quad.br.texCoords.u, m_pSprite.quad.bl.texCoords.u);
			float x2 = Math.Min(m_pSprite.quad.br.texCoords.u, m_pSprite.quad.bl.texCoords.u);
			float y = Math.Max(m_pSprite.quad.tl.texCoords.v, m_pSprite.quad.bl.texCoords.v);
			float y2 = Math.Min(m_pSprite.quad.tl.texCoords.v, m_pSprite.quad.bl.texCoords.v);
			CCPoint cCPoint = new CCPoint(x, y);
			CCPoint cCPoint2 = new CCPoint(x2, y2);
			CCSize cCSize = new CCSize(m_pSprite.quad.br.vertices.x - m_pSprite.quad.bl.vertices.x, m_pSprite.quad.tl.vertices.y - m_pSprite.quad.bl.vertices.y);
			cCPoint3 = new CCPoint(cCSize.width * (texCoord.x - cCPoint2.x) / (cCPoint.x - cCPoint2.x), cCSize.height * (1f - (texCoord.y - cCPoint2.y) / (cCPoint.y - cCPoint2.y)));
		}
		else
		{
			cCPoint3 = new CCPoint(0f, 0f);
		}
		ccVertex2F2.x = cCPoint3.x;
		ccVertex2F2.y = cCPoint3.y;
		return ccVertex2F2;
	}

	protected void updateProgress()
	{
		switch (m_eType)
		{
		case CCProgressTimerType.kCCProgressTimerTypeRadialCCW:
		case CCProgressTimerType.kCCProgressTimerTypeRadialCW:
			updateRadial();
			break;
		case CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR:
		case CCProgressTimerType.kCCProgressTimerTypeHorizontalBarRL:
		case CCProgressTimerType.kCCProgressTimerTypeVerticalBarBT:
		case CCProgressTimerType.kCCProgressTimerTypeVerticalBarTB:
			updateBar();
			break;
		}
	}

	protected void updateBar()
	{
		float num = m_fPercentage / 100f;
		float x = Math.Max(m_pSprite.quad.br.texCoords.u, m_pSprite.quad.bl.texCoords.u);
		float x2 = Math.Min(m_pSprite.quad.br.texCoords.u, m_pSprite.quad.bl.texCoords.u);
		float y = Math.Max(m_pSprite.quad.tl.texCoords.v, m_pSprite.quad.bl.texCoords.v);
		float y2 = Math.Min(m_pSprite.quad.tl.texCoords.v, m_pSprite.quad.bl.texCoords.v);
		CCPoint cCPoint = new CCPoint(x, y);
		CCPoint cCPoint2 = new CCPoint(x2, y2);
		int[] array = new int[2];
		int[] array2 = array;
		int num2 = 0;
		if (m_pVertexData == null)
		{
			m_nVertexDataCount = 4;
			m_pVertexData = new ccV2F_C4B_T2F[m_nVertexDataCount];
			for (int i = 0; i < m_nVertexDataCount; i++)
			{
				m_pVertexData[i] = new ccV2F_C4B_T2F();
			}
			if (m_eType == CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR)
			{
				m_pVertexData[array2[0] = 0].texCoords = new ccTex2F(cCPoint2.x, cCPoint2.y);
				m_pVertexData[array2[1] = 1].texCoords = new ccTex2F(cCPoint2.x, cCPoint.y);
			}
			else if (m_eType == CCProgressTimerType.kCCProgressTimerTypeHorizontalBarRL)
			{
				m_pVertexData[array2[0] = 2].texCoords = new ccTex2F(cCPoint.x, cCPoint.y);
				m_pVertexData[array2[1] = 3].texCoords = new ccTex2F(cCPoint.x, cCPoint2.y);
			}
			else if (m_eType == CCProgressTimerType.kCCProgressTimerTypeVerticalBarBT)
			{
				m_pVertexData[array2[0] = 1].texCoords = new ccTex2F(cCPoint2.x, cCPoint.y);
				m_pVertexData[array2[1] = 3].texCoords = new ccTex2F(cCPoint.x, cCPoint.y);
			}
			else if (m_eType == CCProgressTimerType.kCCProgressTimerTypeVerticalBarTB)
			{
				m_pVertexData[array2[0] = 0].texCoords = new ccTex2F(cCPoint2.x, cCPoint2.y);
				m_pVertexData[array2[1] = 2].texCoords = new ccTex2F(cCPoint.x, cCPoint2.y);
			}
			num2 = array2[0];
			m_pVertexData[num2].vertices = vertexFromTexCoord(new CCPoint(m_pVertexData[num2].texCoords.u, m_pVertexData[num2].texCoords.v));
			num2 = array2[1];
			m_pVertexData[num2].vertices = vertexFromTexCoord(new CCPoint(m_pVertexData[num2].texCoords.u, m_pVertexData[num2].texCoords.v));
			if (m_pSprite.IsFlipY || m_pSprite.IsFlipX)
			{
				if (m_pSprite.IsFlipX)
				{
					num2 = array2[0];
					m_pVertexData[num2].texCoords.u = cCPoint2.x + cCPoint.x - m_pVertexData[num2].texCoords.u;
					num2 = array2[1];
					m_pVertexData[num2].texCoords.u = cCPoint2.x + cCPoint.x - m_pVertexData[num2].texCoords.u;
				}
				if (m_pSprite.IsFlipY)
				{
					num2 = array2[0];
					m_pVertexData[num2].texCoords.v = cCPoint2.y + cCPoint.y - m_pVertexData[num2].texCoords.v;
					num2 = array2[1];
					m_pVertexData[num2].texCoords.v = cCPoint2.y + cCPoint.y - m_pVertexData[num2].texCoords.v;
				}
			}
			updateColor();
		}
		if (m_eType == CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR)
		{
			m_pVertexData[array2[0] = 3].texCoords = new ccTex2F(cCPoint2.x + (cCPoint.x - cCPoint2.x) * num, cCPoint.y);
			m_pVertexData[array2[1] = 2].texCoords = new ccTex2F(cCPoint2.x + (cCPoint.x - cCPoint2.x) * num, cCPoint2.y);
		}
		else if (m_eType == CCProgressTimerType.kCCProgressTimerTypeHorizontalBarRL)
		{
			m_pVertexData[array2[0] = 1].texCoords = new ccTex2F(cCPoint2.x + (cCPoint.x - cCPoint2.x) * (1f - num), cCPoint2.y);
			m_pVertexData[array2[1] = 0].texCoords = new ccTex2F(cCPoint2.x + (cCPoint.x - cCPoint2.x) * (1f - num), cCPoint.y);
		}
		else if (m_eType == CCProgressTimerType.kCCProgressTimerTypeVerticalBarBT)
		{
			m_pVertexData[array2[0] = 0].texCoords = new ccTex2F(cCPoint2.x, cCPoint2.y + (cCPoint.y - cCPoint2.y) * (1f - num));
			m_pVertexData[array2[1] = 2].texCoords = new ccTex2F(cCPoint.x, cCPoint2.y + (cCPoint.y - cCPoint2.y) * (1f - num));
		}
		else if (m_eType == CCProgressTimerType.kCCProgressTimerTypeVerticalBarTB)
		{
			m_pVertexData[array2[0] = 1].texCoords = new ccTex2F(cCPoint2.x, cCPoint2.y + (cCPoint.y - cCPoint2.y) * num);
			m_pVertexData[array2[1] = 3].texCoords = new ccTex2F(cCPoint.x, cCPoint2.y + (cCPoint.y - cCPoint2.y) * num);
		}
		num2 = array2[0];
		m_pVertexData[num2].vertices = vertexFromTexCoord(new CCPoint(m_pVertexData[num2].texCoords.u, m_pVertexData[num2].texCoords.v));
		num2 = array2[1];
		m_pVertexData[num2].vertices = vertexFromTexCoord(new CCPoint(m_pVertexData[num2].texCoords.u, m_pVertexData[num2].texCoords.v));
		if (m_pSprite.IsFlipY || m_pSprite.IsFlipX)
		{
			if (m_pSprite.IsFlipX)
			{
				num2 = array2[0];
				m_pVertexData[num2].texCoords.u = cCPoint2.x + cCPoint.x - m_pVertexData[num2].texCoords.u;
				num2 = array2[1];
				m_pVertexData[num2].texCoords.u = cCPoint2.x + cCPoint.x - m_pVertexData[num2].texCoords.u;
			}
			if (m_pSprite.IsFlipY)
			{
				num2 = array2[0];
				m_pVertexData[num2].texCoords.v = cCPoint2.y + cCPoint.y - m_pVertexData[num2].texCoords.v;
				num2 = array2[1];
				m_pVertexData[num2].texCoords.v = cCPoint2.y + cCPoint.y - m_pVertexData[num2].texCoords.v;
			}
		}
	}

	protected void updateRadial()
	{
		float x = Math.Max(m_pSprite.quad.br.texCoords.u, m_pSprite.quad.bl.texCoords.u);
		float x2 = Math.Min(m_pSprite.quad.br.texCoords.u, m_pSprite.quad.bl.texCoords.u);
		float y = Math.Max(m_pSprite.quad.tl.texCoords.v, m_pSprite.quad.bl.texCoords.v);
		float y2 = Math.Min(m_pSprite.quad.tl.texCoords.v, m_pSprite.quad.bl.texCoords.v);
		CCPoint cCPoint = new CCPoint(x, y);
		CCPoint cCPoint2 = new CCPoint(x2, y2);
		CCPoint cCPoint3 = CCPointExtension.ccpAdd(cCPoint2, CCPointExtension.ccpCompMult(m_tAnchorPoint, CCPointExtension.ccpSub(cCPoint, cCPoint2)));
		float num = m_fPercentage / 100f;
		float angle = (float)Math.PI * 2f * ((m_eType == CCProgressTimerType.kCCProgressTimerTypeRadialCW) ? num : (1f - num));
		CCPoint cCPoint4 = new CCPoint(cCPoint3.x, cCPoint2.y);
		CCPoint cCPoint5 = CCPointExtension.ccpRotateByAngle(cCPoint4, cCPoint3, angle);
		int num2 = 0;
		CCPoint cCPoint6 = new CCPoint();
		if (num == 0f)
		{
			cCPoint6 = cCPoint4;
			num2 = 0;
		}
		else if (num == 1f)
		{
			cCPoint6 = cCPoint4;
			num2 = 4;
		}
		else
		{
			float num3 = float.MaxValue;
			for (int i = 0; i <= 4; i++)
			{
				int index = (i + 3) % 4;
				CCPoint a = CCPointExtension.ccpAdd(cCPoint2, CCPointExtension.ccpCompMult(boundaryTexCoord(i % 4), CCPointExtension.ccpSub(cCPoint, cCPoint2)));
				CCPoint b = CCPointExtension.ccpAdd(cCPoint2, CCPointExtension.ccpCompMult(boundaryTexCoord(index), CCPointExtension.ccpSub(cCPoint, cCPoint2)));
				switch (i)
				{
				case 0:
					b = CCPointExtension.ccpLerp(a, b, 0.5f);
					break;
				case 4:
					a = CCPointExtension.ccpLerp(a, b, 0.5f);
					break;
				}
				float S = 0f;
				float T = 0f;
				if (CCPointExtension.ccpLineIntersect(a, b, cCPoint3, cCPoint5, ref S, ref T) && ((i != 0 && i != 4) || (0f <= S && S <= 1f)) && T >= 0f && T < num3)
				{
					num3 = T;
					num2 = i;
				}
			}
			cCPoint6 = CCPointExtension.ccpAdd(cCPoint3, CCPointExtension.ccpMult(CCPointExtension.ccpSub(cCPoint5, cCPoint3), num3));
		}
		bool flag = true;
		if (m_nVertexDataCount != num2 + 3)
		{
			flag = false;
			if (m_pVertexData != null)
			{
				m_pVertexData = null;
				m_nVertexDataCount = 0;
			}
		}
		if (m_pVertexData == null)
		{
			m_nVertexDataCount = num2 + 3;
			m_pVertexData = new ccV2F_C4B_T2F[m_nVertexDataCount];
			for (int j = 0; j < m_nVertexDataCount; j++)
			{
				m_pVertexData[j] = new ccV2F_C4B_T2F();
			}
			updateColor();
		}
		if (!flag)
		{
			m_pVertexData[0].texCoords = new ccTex2F(cCPoint3.x, cCPoint3.y);
			m_pVertexData[0].vertices = vertexFromTexCoord(cCPoint3);
			m_pVertexData[1].texCoords = new ccTex2F(cCPoint3.x, cCPoint2.y);
			m_pVertexData[1].vertices = vertexFromTexCoord(new CCPoint(cCPoint3.x, cCPoint2.y));
			for (int k = 0; k < num2; k++)
			{
				CCPoint cCPoint7 = CCPointExtension.ccpAdd(cCPoint2, CCPointExtension.ccpCompMult(boundaryTexCoord(k), CCPointExtension.ccpSub(cCPoint, cCPoint2)));
				m_pVertexData[k + 2].texCoords = new ccTex2F(cCPoint7.x, cCPoint7.y);
				m_pVertexData[k + 2].vertices = vertexFromTexCoord(cCPoint7);
			}
			if (m_pSprite.IsFlipX || m_pSprite.IsFlipY)
			{
				for (int l = 0; l < m_nVertexDataCount - 1; l++)
				{
					if (m_pSprite.IsFlipX)
					{
						m_pVertexData[l].texCoords.u = cCPoint2.x + cCPoint.x - m_pVertexData[l].texCoords.u;
					}
					if (m_pSprite.IsFlipY)
					{
						m_pVertexData[l].texCoords.v = cCPoint2.y + cCPoint.y - m_pVertexData[l].texCoords.v;
					}
				}
			}
		}
		m_pVertexData[m_nVertexDataCount - 1].texCoords = new ccTex2F(cCPoint6.x, cCPoint6.y);
		m_pVertexData[m_nVertexDataCount - 1].vertices = vertexFromTexCoord(cCPoint6);
		if (m_pSprite.IsFlipX || m_pSprite.IsFlipY)
		{
			if (m_pSprite.IsFlipX)
			{
				m_pVertexData[m_nVertexDataCount - 1].texCoords.u = cCPoint2.x + cCPoint.x - m_pVertexData[m_nVertexDataCount - 1].texCoords.u;
			}
			if (m_pSprite.IsFlipY)
			{
				m_pVertexData[m_nVertexDataCount - 1].texCoords.v = cCPoint2.y + cCPoint.y - m_pVertexData[m_nVertexDataCount - 1].texCoords.v;
			}
		}
	}

	protected void updateColor()
	{
		byte opacity = m_pSprite.Opacity;
		ccColor3B color = m_pSprite.Color;
		ccColor4B ccColor4B2 = new ccColor4B();
		ccColor4B2.r = color.r;
		ccColor4B2.g = color.g;
		ccColor4B2.b = color.b;
		ccColor4B2.a = opacity;
		ccColor4B ccColor4B3 = ccColor4B2;
		if (m_pSprite.Texture.HasPremultipliedAlpha)
		{
			ccColor4B3.r *= (byte)(opacity / 255);
			ccColor4B3.g *= (byte)(opacity / 255);
			ccColor4B3.b *= (byte)(opacity / 255);
		}
		if (m_pVertexData != null)
		{
			for (int i = 0; i < m_nVertexDataCount; i++)
			{
				m_pVertexData[i].colors = ccColor4B3;
			}
		}
	}

	protected CCPoint boundaryTexCoord(int index)
	{
		if (index < 4)
		{
			switch (m_eType)
			{
			case CCProgressTimerType.kCCProgressTimerTypeRadialCW:
				return new CCPoint((30 >> (index << 1) + 1) & 1, (30 >> (index << 1)) & 1);
			case CCProgressTimerType.kCCProgressTimerTypeRadialCCW:
				return new CCPoint((30 >> 7 - (index << 1)) & 1, (30 >> 7 - ((index << 1) + 1)) & 1);
			}
		}
		return new CCPoint(0f, 0f);
	}
}
