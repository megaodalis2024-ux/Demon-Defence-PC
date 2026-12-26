using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCTexture2D : CCObject
{
	public static CCTexture2DPixelFormat g_defaultAlphaPixelFormat = CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGBA8888;

	private static Color g_MyBlack = new Color(0, 0, 0, 0);

	private static uint NameIndex = 1u;

	private bool m_bPVRHaveAlphaPremultiplied;

	private Texture2D texture2D;

	private CCTexture2DPixelFormat m_ePixelFormat;

	private int m_uPixelsWide;

	private int m_uPixelsHigh;

	private uint m_uName;

	private CCSize m_tContentSize;

	private float m_fMaxS;

	private float m_fMaxT;

	private bool m_bHasPremultipliedAlpha;

	public Texture2D Texture
	{
		get
		{
			return texture2D;
		}
		set
		{
			texture2D = value;
		}
	}

	public CCTexture2DPixelFormat PixelFormat
	{
		get
		{
			return m_ePixelFormat;
		}
		set
		{
			m_ePixelFormat = value;
		}
	}

	public int PixelsWide
	{
		get
		{
			return m_uPixelsWide;
		}
		set
		{
			m_uPixelsWide = value;
		}
	}

	public int PixelsHigh
	{
		get
		{
			return m_uPixelsHigh;
		}
		set
		{
			m_uPixelsHigh = value;
		}
	}

	public uint Name
	{
		get
		{
			return m_uName;
		}
		set
		{
			m_uName = value;
		}
	}

	public CCSize ContentSizeInPixels
	{
		get
		{
			return m_tContentSize;
		}
		set
		{
			m_tContentSize = value;
		}
	}

	public float MaxS
	{
		get
		{
			return m_fMaxS;
		}
		set
		{
			m_fMaxS = value;
		}
	}

	public float MaxT
	{
		get
		{
			return m_fMaxT;
		}
		set
		{
			m_fMaxT = value;
		}
	}

	public bool HasPremultipliedAlpha
	{
		get
		{
			return m_bHasPremultipliedAlpha;
		}
		set
		{
			m_bHasPremultipliedAlpha = value;
		}
	}

	public CCTexture2D()
	{
		m_uPixelsWide = 0;
		m_uPixelsHigh = 0;
		m_fMaxS = 0f;
		m_fMaxT = 0f;
		m_bHasPremultipliedAlpha = false;
		m_bPVRHaveAlphaPremultiplied = true;
		m_tContentSize = new CCSize();
		Name = NameIndex++;
	}

	public string description()
	{
		return "<CCTexture2D | Dimensions = " + m_uPixelsWide + " x " + m_uPixelsHigh + " | Coordinates = (" + m_fMaxS + ", " + m_fMaxT + ")>";
	}

	public void releaseData(object data)
	{
	}

	public bool initWithData(object data, CCTexture2DPixelFormat pixelFormat, uint pixelsWide, uint pixelsHigh, CCSize contentSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		SurfaceFormat val = (SurfaceFormat)0;
		switch (pixelFormat)
		{
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_A8:
			val = (SurfaceFormat)12;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_Automatic:
			val = (SurfaceFormat)0;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGBA8888:
			val = (SurfaceFormat)0;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_I8:
			val = (SurfaceFormat)13;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_PVRTC2:
			val = (SurfaceFormat)14;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_PVRTC4:
			val = (SurfaceFormat)15;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGB565:
			val = (SurfaceFormat)1;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGB5A1:
			val = (SurfaceFormat)2;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGB888:
			val = (SurfaceFormat)0;
			break;
		case CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGBA4444:
			val = (SurfaceFormat)3;
			break;
		}
		Texture2D val2 = new Texture2D(((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice, (int)pixelsWide, (int)pixelsHigh, false, val);
		if (data is byte[])
		{
			val2.SetData<byte>((byte[])data);
		}
		m_tContentSize = new CCSize(contentSize);
		m_uPixelsWide = (int)pixelsWide;
		m_uPixelsHigh = (int)pixelsHigh;
		m_ePixelFormat = pixelFormat;
		m_fMaxS = contentSize.width / (float)pixelsWide;
		m_fMaxT = contentSize.height / (float)pixelsHigh;
		m_bHasPremultipliedAlpha = false;
		texture2D = val2;
		return true;
	}

	public bool initWithString(string text, CCSize dimensions, CCTextAlignment alignment, string fontName, float fontSize)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return initWithString(text, dimensions, alignment, fontName, fontSize, Color.YellowGreen, g_MyBlack);
	}

	public bool initWithString(string text, CCSize dimensions, CCTextAlignment alignment, string fontName, float fontSize, Color fgColor, Color bgColor)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		if (dimensions.width < 0f || dimensions.height < 0f)
		{
			return false;
		}
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		SpriteFont val = null;
		try
		{
			val = CCApplication.sharedApplication().content.Load<SpriteFont>("fonts/" + fontName);
		}
		catch (Exception)
		{
			if (fontName.EndsWith(".spritefont", StringComparison.OrdinalIgnoreCase))
			{
				fontName = fontName.Substring(0, fontName.Length - 11);
				val = CCApplication.sharedApplication().content.Load<SpriteFont>("fonts/" + fontName);
			}
		}
		if (CCSize.CCSizeEqualToSize(dimensions, new CCSize()))
		{
			Vector2 val2 = val.MeasureString(text);
			dimensions.width = val2.X;
			dimensions.height = val2.Y;
		}
		Vector2 val3;
		if (CCTextAlignment.CCTextAlignmentRight == alignment)
		{
			val3 = new Vector2(0f - (dimensions.width - val.MeasureString(text).X), 0f);
		}
		else
		{
			val3 = ((CCTextAlignment.CCTextAlignmentCenter != alignment) ? new Vector2(0f, 0f) : new Vector2((0f - (dimensions.width - val.MeasureString(text).X)) / 2f, 0f));
		}
		float num = 1f;
		try
		{
			CCApplication cCApplication = CCApplication.sharedApplication();
			RenderTarget2D val4 = new RenderTarget2D(cCApplication.graphics.GraphicsDevice, (int)dimensions.width, (int)dimensions.height);
			cCApplication.graphics.GraphicsDevice.SetRenderTarget(val4);
			cCApplication.graphics.GraphicsDevice.Clear(bgColor);
			cCApplication.spriteBatch.Begin();
			cCApplication.spriteBatch.DrawString(val, text, new Vector2(0f, 0f), fgColor, 0f, val3, num, (SpriteEffects)0, 0f);
			cCApplication.spriteBatch.End();
			cCApplication.graphics.GraphicsDevice.SetRenderTarget(DemonDefencePC.DisplayManager.CurrentSceneTarget);
			cCApplication.graphics.GraphicsDevice.SamplerStates[0] = DemonDefencePC.DisplayManager.SceneSampler;
			Color[] array = new Color[((Texture2D)val4).Width * ((Texture2D)val4).Height];
			((Texture2D)val4).GetData<Color>(array);
			texture2D = new Texture2D(((DrawableGameComponent)cCApplication).GraphicsDevice, ((Texture2D)val4).Width, ((Texture2D)val4).Height);
			texture2D.SetData<Color>(array);
			return initWithTexture(texture2D);
		}
		catch (Exception)
		{
		}
		return false;
	}

	public bool initWithString(string text, string fontName, float fontSize, Color fgColor, Color bgColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return initWithString(text, new CCSize(0f, 0f), CCTextAlignment.CCTextAlignmentCenter, fontName, fontSize, fgColor, bgColor);
	}

	public bool initWithString(string text, string fontName, float fontSize)
	{
		return initWithString(text, new CCSize(0f, 0f), CCTextAlignment.CCTextAlignmentCenter, fontName, fontSize);
	}

	public bool initWithPVRFile(string file)
	{
		throw new NotImplementedException();
	}

	public bool initWithTexture(Texture2D texture, CCSize contentSize)
	{
		bool result = initWithTexture(texture);
		ContentSizeInPixels = contentSize;
		return result;
	}

	public bool initWithTexture(Texture2D texture)
	{
		if (texture == null)
		{
			return false;
		}
		long num = ccUtils.ccNextPOT(texture.Width);
		long num2 = ccUtils.ccNextPOT(texture.Height);
		int maxTextureSize = CCConfiguration.sharedConfiguration().MaxTextureSize;
		if (num2 > maxTextureSize || num > maxTextureSize)
		{
			CCLog.Log($"cocos2d: WARNING: Image ({num} x {num2}) is bigger than the supported {maxTextureSize} x {maxTextureSize}");
			return false;
		}
		return initPremultipliedATextureWithImage(texture, texture.Width, texture.Height);
	}

	public bool initTextureWithImage(Texture2D texture, int POTWide, int POTHigh)
	{
		texture2D = texture;
		m_tContentSize.width = texture2D.Width;
		m_tContentSize.height = texture2D.Height;
		m_uPixelsWide = POTWide;
		m_uPixelsHigh = POTHigh;
		m_fMaxS = m_tContentSize.width / (float)POTWide;
		m_fMaxT = m_tContentSize.height / (float)POTHigh;
		return true;
	}

	public bool initPremultipliedATextureWithImage(Texture2D texture, int POTWide, int POTHigh)
	{
		initTextureWithImage(texture, POTWide, POTHigh);
		m_bHasPremultipliedAlpha = true;
		return true;
	}

	/// <summary>PC: clave del cache de texturas de la que salio (para recargar HD/original).</summary>
	public string SourceKey { get; set; }

	/// <summary>PC: true si la textura de la GPU es un reemplazo HD de ContentHD.</summary>
	public bool IsHdReplacement { get; private set; }

	/// <summary>
	/// PC: inicializa con un reemplazo HD. La Texture2D de la GPU tiene la resolucion completa, pero
	/// PixelsWide/High y ContentSize se quedan en el tamano logico del XNB original, asi que las UV
	/// de los .plist y los tamanos de los sprites no cambian.
	/// </summary>
	public bool initWithHdTexture(Texture2D texture, int logicalWidth, int logicalHeight)
	{
		if (texture == null)
		{
			return false;
		}
		texture2D = texture;
		m_tContentSize.width = logicalWidth;
		m_tContentSize.height = logicalHeight;
		m_uPixelsWide = logicalWidth;
		m_uPixelsHigh = logicalHeight;
		m_fMaxS = 1f;
		m_fMaxT = 1f;
		m_bHasPremultipliedAlpha = true;
		IsHdReplacement = true;
		return true;
	}

	/// <summary>PC: cambia solo la textura de la GPU (HD &lt;-&gt; original) sin tocar tamanos logicos ni UV.</summary>
	public void ReplaceGpuTexture(Texture2D texture, bool isHd)
	{
		texture2D = texture;
		IsHdReplacement = isHd;
	}

	public bool initWithFile(string file)
	{
		throw new NotImplementedException();
	}

	public void SaveAsJpeg(Stream stream, int width, int height)
	{
		_ = texture2D;
	}

	public void SaveAsPng(Stream stream, int width, int height)
	{
		_ = texture2D;
	}

	public void setTexParameters(ccTexParams texParams)
	{
	}

	public void setAntiAliasTexParameters()
	{
	}

	public void setAliasTexParameters()
	{
		setTexParameters(default);
	}

	public void generateMipmap()
	{
	}

	public uint bitsPerPixelForFormat()
	{
		throw new NotImplementedException();
	}

	public void setPVRImagesHavePremultipliedAlpha(bool haveAlphaPremultiplied)
	{
		m_bPVRHaveAlphaPremultiplied = haveAlphaPremultiplied;
	}

	public static void setDefaultAlphaPixelFormat(CCTexture2DPixelFormat format)
	{
		throw new NotImplementedException();
	}

	public static CCTexture2DPixelFormat defaultAlphaPixelFormat()
	{
		throw new NotImplementedException();
	}

	public Texture2D getTexture2D()
	{
		return texture2D;
	}

	public CCSize getContentSize()
	{
		CCSize cCSize = new CCSize();
		cCSize.width = m_tContentSize.width / (float)ccMacros.CC_CONTENT_SCALE_FACTOR();
		cCSize.height = m_tContentSize.height / (float)ccMacros.CC_CONTENT_SCALE_FACTOR();
		return cCSize;
	}

	static CCTexture2D()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}
}
