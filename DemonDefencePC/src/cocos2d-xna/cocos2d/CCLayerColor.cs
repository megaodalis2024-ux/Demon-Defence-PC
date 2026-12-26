using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCLayerColor : CCLayer, ICCRGBAProtocol, ICCBlendProtocol
{
	protected ccVertex2F[] m_pSquareVertices = new ccVertex2F[4];

	protected ccColor4B[] m_pSquareColors = new ccColor4B[4];

	protected VertexPositionColor[] vertices = new VertexPositionColor[4];

	private short[] indexes = new short[6];

	protected byte m_cOpacity;

	protected ccColor3B m_tColor;

	protected ccBlendFunc m_tBlendFunc;

	public override CCSize contentSize
	{
		get
		{
			return base.contentSize;
		}
		set
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			float contentScaleFactor = CCDirector.sharedDirector().ContentScaleFactor;
			m_pSquareVertices[1].x = value.width * contentScaleFactor;
			m_pSquareVertices[2].y = value.height * contentScaleFactor;
			m_pSquareVertices[3].x = value.width * contentScaleFactor;
			m_pSquareVertices[3].y = value.height * contentScaleFactor;
			vertices[0].Position = new Vector3(0f, value.height * contentScaleFactor, 0f);
			vertices[1].Position = new Vector3(value.width * contentScaleFactor, value.height * contentScaleFactor, 0f);
			vertices[2].Position = new Vector3(0f, 0f, 0f);
			vertices[3].Position = new Vector3(value.width * contentScaleFactor, 0f, 0f);
			base.contentSize = value;
		}
	}

	public virtual byte Opacity
	{
		get
		{
			return m_cOpacity;
		}
		set
		{
			m_cOpacity = value;
			updateColor();
		}
	}

	public virtual ccColor3B Color
	{
		get
		{
			return m_tColor;
		}
		set
		{
			m_tColor = value;
			updateColor();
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

	public virtual ccBlendFunc BlendFunc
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

	public CCLayerColor()
	{
		m_cOpacity = 0;
		m_tColor = new ccColor3B(0, 0, 0);
		m_tBlendFunc = new ccBlendFunc();
		m_tBlendFunc.src = 1;
		m_tBlendFunc.dst = 771;
	}

	public new static CCLayerColor node()
	{
		CCLayerColor cCLayerColor = new CCLayerColor();
		if (cCLayerColor.init())
		{
			return cCLayerColor;
		}
		return null;
	}

	public override void draw()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		base.draw();
		CCApplication cCApplication = CCApplication.sharedApplication();
		CCDirector.sharedDirector().getWinSize();
		cCApplication.basicEffect.VertexColorEnabled = true;
		cCApplication.basicEffect.TextureEnabled = false;
		cCApplication.basicEffect.Alpha = (float)(int)m_cOpacity / 255f;
		new VertexDeclaration(new VertexElement[2]
		{
			new VertexElement(0, (VertexElementFormat)2, (VertexElementUsage)0, 0),
			new VertexElement(12, (VertexElementFormat)3, (VertexElementUsage)1, 0)
		});
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserPrimitives<VertexPositionColor>((PrimitiveType)1, vertices, 0, 2);
		}
		cCApplication.basicEffect.Alpha = 1f;
	}

	public static CCLayerColor layerWithColorWidthHeight(ccColor4B color, float width, float height)
	{
		CCLayerColor cCLayerColor = new CCLayerColor();
		if (cCLayerColor.initWithColorWidthHeight(color, width, height))
		{
			return cCLayerColor;
		}
		return null;
	}

	public static CCLayerColor layerWithColor(ccColor4B color)
	{
		CCLayerColor cCLayerColor = new CCLayerColor();
		if (cCLayerColor.initWithColor(color))
		{
			return cCLayerColor;
		}
		return null;
	}

	public virtual bool initWithColorWidthHeight(ccColor4B color, float width, float height)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		m_tBlendFunc.src = 1;
		m_tBlendFunc.dst = 771;
		m_tColor.r = color.r;
		m_tColor.g = color.g;
		m_tColor.b = color.b;
		m_cOpacity = color.a;
		for (int i = 0; i < m_pSquareVertices.Length; i++)
		{
			m_pSquareVertices[i] = new ccVertex2F();
			m_pSquareVertices[i].x = 0f;
			m_pSquareVertices[i].y = 0f;
			vertices[i] = default;
		}
		indexes[0] = 0;
		indexes[0] = 1;
		indexes[0] = 2;
		indexes[0] = 2;
		indexes[0] = 1;
		indexes[0] = 3;
		updateColor();
		contentSize = new CCSize(width, height);
		return true;
	}

	public virtual bool initWithColor(ccColor4B color)
	{
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		initWithColorWidthHeight(color, winSize.width, winSize.height);
		return true;
	}

	public void changeWidth(float w)
	{
		contentSize = new CCSize(w, m_tContentSize.height);
	}

	public void changeHeight(float h)
	{
		contentSize = new CCSize(m_tContentSize.width, h);
	}

	public void changeWidthAndHeight(float w, float h)
	{
		contentSize = new CCSize(w, h);
	}

	public virtual ICCRGBAProtocol convertToRGBAProtocol()
	{
		return this;
	}

	protected virtual void updateColor()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 4; i++)
		{
			m_pSquareColors[i] = new ccColor4B();
			m_pSquareColors[i].r = m_tColor.r;
			m_pSquareColors[i].g = m_tColor.g;
			m_pSquareColors[i].b = m_tColor.b;
			m_pSquareColors[i].a = m_cOpacity;
			vertices[i].Color = new Color((int)m_tColor.r, (int)m_tColor.g, (int)m_tColor.b, (int)m_cOpacity);
		}
	}
}
