using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCMotionStreak : CCNode, ICCTextureProtocol, ICCBlendProtocol, ICCRGBAProtocol
{
	protected bool m_bFastMode;

	protected bool m_bStartingPositionInitialized;

	private CCTexture2D m_pTexture;

	private ccBlendFunc m_tBlendFunc;

	private CCPoint m_tPositionR;

	private ccColor3B m_tColor;

	private float m_fStroke;

	private float m_fFadeDelta;

	private float m_fMinSeg;

	private int m_uMaxPoints;

	private int m_uNuPoints;

	private int m_uPreviousNuPoints;

	private CCPoint[] m_pPointVertexes;

	private float[] m_pPointState;

	private ccVertex2F[] m_pVertices;

	private ccColor4B[] m_pColor;

	private ccTex2F[] m_pTexCoords;

	private byte m_tOpacity;

	private VertexPositionColorTexture[] m_pVerticesPCT;

	public override CCPoint position
	{
		set
		{
			m_bStartingPositionInitialized = true;
			base.position = value;
			m_tPositionR = value;
		}
	}

	public CCTexture2D Texture
	{
		get
		{
			return m_pTexture;
		}
		set
		{
			if (m_pTexture != value)
			{
				m_pTexture = value;
			}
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

	public ccColor3B Color
	{
		get
		{
			return m_tColor.copy();
		}
		set
		{
			m_tColor = value.copy();
		}
	}

	public byte Opacity
	{
		get
		{
			return m_tOpacity;
		}
		set
		{
			m_tOpacity = value;
		}
	}

	public bool IsOpacityModifyRGB
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool isFastMode()
	{
		return m_bFastMode;
	}

	public void setFastMode(bool bFastMode)
	{
		m_bFastMode = bFastMode;
	}

	public bool isStartingPositionInitialized()
	{
		return m_bStartingPositionInitialized;
	}

	public void setStartingPositionInitialized(bool bStartingPositionInitialized)
	{
		m_bStartingPositionInitialized = bStartingPositionInitialized;
	}

	public CCMotionStreak()
	{
		m_tBlendFunc = new ccBlendFunc();
		m_tBlendFunc.src = 0;
		m_tBlendFunc.dst = 771;
		m_tOpacity = byte.MaxValue;
	}

	public static CCMotionStreak streakWithFade(float fade, float minSeg, float stroke, ccColor3B color, string path)
	{
		return create(fade, minSeg, stroke, color, path);
	}

	public static CCMotionStreak create(float fade, float minSeg, float stroke, ccColor3B color, string path)
	{
		CCMotionStreak cCMotionStreak = new CCMotionStreak();
		if (cCMotionStreak.initWithFade(fade, minSeg, stroke, color, path))
		{
			return cCMotionStreak;
		}
		return null;
	}

	public static CCMotionStreak streakWithFade(float fade, float minSeg, float stroke, ccColor3B color, CCTexture2D texture)
	{
		return create(fade, minSeg, stroke, color, texture);
	}

	public static CCMotionStreak create(float fade, float minSeg, float stroke, ccColor3B color, CCTexture2D texture)
	{
		CCMotionStreak cCMotionStreak = new CCMotionStreak();
		if (cCMotionStreak.initWithFade(fade, minSeg, stroke, color, texture))
		{
			return cCMotionStreak;
		}
		return null;
	}

	public bool initWithFade(float fade, float minSeg, float stroke, ccColor3B color, string path)
	{
		if (path == null)
		{
			throw new ArgumentNullException(path, "Path is required to create the texture2d.");
		}
		CCTexture2D texture = CCTextureCache.sharedTextureCache().addImage(path);
		return initWithFade(fade, minSeg, stroke, color, texture);
	}

	public bool initWithFade(float fade, float minSeg, float stroke, ccColor3B color, CCTexture2D texture)
	{
		position = CCPoint.CCPointZero;
		anchorPoint = CCPoint.CCPointZero;
		isRelativeAnchorPoint = false;
		m_bStartingPositionInitialized = false;
		m_tPositionR = CCPoint.CCPointZero;
		m_bFastMode = true;
		m_fMinSeg = ((minSeg == -1f) ? (stroke / 5f) : minSeg);
		m_fMinSeg *= m_fMinSeg;
		m_fStroke = stroke;
		m_fFadeDelta = 1f / fade;
		m_uMaxPoints = (int)(fade * 60f) + 2;
		m_uNuPoints = 0;
		m_pPointState = new float[m_uMaxPoints];
		m_pPointVertexes = new CCPoint[m_uMaxPoints];
		m_pVertices = new ccVertex2F[m_uMaxPoints * 2];
		m_pTexCoords = new ccTex2F[m_uMaxPoints * 2];
		m_pColor = new ccColor4B[m_uMaxPoints * 2];
		m_tBlendFunc.src = 770;
		m_tBlendFunc.dst = 771;
		Texture = texture;
		Color = color;
		schedule(update);
		return true;
	}

	public void tintWithColor(ccColor3B colors)
	{
		Color = colors;
		for (int i = 0; i < m_uNuPoints * 2; i++)
		{
			m_pColor[i] = new ccColor4B(colors);
		}
	}

	public override void update(float delta)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		if (!m_bStartingPositionInitialized)
		{
			return;
		}
		if (m_pVerticesPCT == null)
		{
			m_pVerticesPCT = new VertexPositionColorTexture[(m_uNuPoints + 1) * 2];
		}
		if (m_uNuPoints * 2 > m_pVerticesPCT.Length)
		{
			VertexPositionColorTexture[] array = new VertexPositionColorTexture[(m_uNuPoints + 1) * 2];
			m_pVerticesPCT.CopyTo(array, 0);
			m_pVerticesPCT = array;
		}
		delta *= m_fFadeDelta;
		int num = 0;
		for (int i = 0; i < m_uNuPoints; i++)
		{
			_ = m_pVerticesPCT[i];
			_ = m_pVerticesPCT[i * 2];
			m_pPointState[i] -= delta;
			if (m_pPointState[i] <= 0f)
			{
				num++;
				continue;
			}
			int num2 = i - num;
			int num4;
			if (num > 0)
			{
				m_pPointState[num2] = m_pPointState[i];
				m_pPointVertexes[num2] = new CCPoint(m_pPointVertexes[i]);
				int num3 = i * 2;
				num4 = num2 * 2;
				m_pVertices[num4] = new ccVertex2F(m_pVertices[num3]);
				m_pVertices[num4 + 1] = new ccVertex2F(m_pVertices[num3 + 1]);
				m_pColor[num4] = new ccColor4B(m_pColor[num3]);
				m_pColor[num4 + 1] = new ccColor4B(m_pColor[num3 + 1]);
				ref VertexPositionColorTexture reference = ref m_pVerticesPCT[num4];
				reference = m_pVerticesPCT[num3];
				ref VertexPositionColorTexture reference2 = ref m_pVerticesPCT[num4 + 1];
				reference2 = m_pVerticesPCT[num3 + 1];
			}
			else
			{
				num4 = num2 * 2;
			}
			byte a = (byte)(m_pPointState[num2] * 255f);
			m_pColor[num4].a = a;
			m_pColor[num4 + 1].a = a;
			if (m_pVertices[num4] != null)
			{
				VertexPositionColorTexture val = new VertexPositionColorTexture(m_pVertices[num4].ToVector3(), m_pColor[num4].XNAColor, m_pTexCoords[num4].ToVector2());
				m_pVerticesPCT[num4] = val;
			}
			if (m_pVertices[num4 + 1] != null)
			{
				VertexPositionColorTexture val = new VertexPositionColorTexture(m_pVertices[num4 + 1].ToVector3(), m_pColor[num4 + 1].XNAColor, m_pTexCoords[num4 + 1].ToVector2());
				m_pVerticesPCT[num4 + 1] = val;
			}
		}
		m_uNuPoints -= num;
		bool flag = true;
		if (m_uNuPoints >= m_uMaxPoints)
		{
			flag = false;
		}
		else if (m_uNuPoints > 0)
		{
			bool flag2 = m_pPointVertexes[m_uNuPoints - 1].DistanceSQ(m_tPositionR) < m_fMinSeg;
			bool flag3 = m_uNuPoints != 1 && m_pPointVertexes[m_uNuPoints - 2].DistanceSQ(m_tPositionR) < m_fMinSeg * 2f;
			if (flag2 || flag3)
			{
				flag = false;
			}
		}
		if (flag)
		{
			m_pPointVertexes[m_uNuPoints] = new CCPoint(m_tPositionR);
			m_pPointState[m_uNuPoints] = 1f;
			int num5 = m_uNuPoints * 2;
			m_pColor[num5] = new ccColor4B(m_tColor);
			m_pColor[num5 + 1] = new ccColor4B(m_tColor);
			m_pColor[num5].a = byte.MaxValue;
			m_pColor[num5 + 1].a = byte.MaxValue;
			if (m_uNuPoints > 0 && m_bFastMode)
			{
				if (m_uNuPoints > 1)
				{
					CCVertex.LineToPolygon(m_pPointVertexes, m_fStroke, m_pVertices, m_uNuPoints, 1);
				}
				else
				{
					CCVertex.LineToPolygon(m_pPointVertexes, m_fStroke, m_pVertices, 0, 2);
				}
			}
			m_uNuPoints++;
		}
		if (!m_bFastMode)
		{
			CCVertex.LineToPolygon(m_pPointVertexes, m_fStroke, m_pVertices, 0, m_uNuPoints);
		}
		if (m_uPreviousNuPoints == m_uNuPoints)
		{
			return;
		}
		if (m_uNuPoints > m_uPreviousNuPoints)
		{
			int num6 = (m_uNuPoints + 1) * 2;
			if (num6 < m_pVerticesPCT.Length)
			{
				num6 = m_pVerticesPCT.Length;
			}
			VertexPositionColorTexture[] array2 = new VertexPositionColorTexture[num6];
			m_pVerticesPCT.CopyTo(array2, 0);
			m_pVerticesPCT = array2;
		}
		float num7 = 1f / (float)m_uNuPoints;
		for (int i = 0; i < m_uNuPoints; i++)
		{
			m_pTexCoords[i * 2] = new ccTex2F(0f, num7 * (float)i);
			m_pTexCoords[i * 2 + 1] = new ccTex2F(1f, num7 * (float)i);
			if (m_pVertices[i * 2] != null)
			{
				VertexPositionColorTexture val2 = new VertexPositionColorTexture(m_pVertices[i * 2].ToVector3(), m_pColor[i * 2].XNAColor, m_pTexCoords[i * 2].ToVector2());
				m_pVerticesPCT[i * 2] = val2;
			}
			if (m_pVertices[i * 2 + 1] != null)
			{
				VertexPositionColorTexture val2 = new VertexPositionColorTexture(m_pVertices[i * 2 + 1].ToVector3(), m_pColor[i * 2 + 1].XNAColor, m_pTexCoords[i * 2 + 1].ToVector2());
				m_pVerticesPCT[i * 2 + 1] = val2;
			}
		}
		m_uPreviousNuPoints = m_uNuPoints;
	}

	private void reset()
	{
		m_uNuPoints = 0;
	}

	public override void draw()
	{
		base.draw();
		if (m_uNuPoints <= 1)
		{
			return;
		}
		CCApplication cCApplication = CCApplication.sharedApplication();
		float alpha = cCApplication.basicEffect.Alpha;
		CCDirector.sharedDirector().getWinSize();
		cCApplication.basicEffect.VertexColorEnabled = true;
		cCApplication.basicEffect.TextureEnabled = true;
		cCApplication.basicEffect.Alpha = (float)(int)Opacity / 255f;
		cCApplication.basicEffect.Texture = Texture.Texture;
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserPrimitives<VertexPositionColorTexture>((PrimitiveType)1, m_pVerticesPCT, 0, m_uNuPoints * 2);
		}
		cCApplication.basicEffect.Alpha = alpha;
	}
}
