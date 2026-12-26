using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCRenderTexture : CCNode
{
	protected CCSprite m_pSprite;

	protected int m_uFBO;

	protected int m_nOldFBO;

	protected CCTexture2D m_pTexture;

	protected int m_ePixelFormat;

	private RenderTarget2D m_RenderTarget2D;

	public CCSprite Sprite
	{
		get
		{
			return m_pSprite;
		}
		set
		{
			m_pSprite = value;
		}
	}

	public CCRenderTexture()
	{
		m_ePixelFormat = 1;
	}

	public static CCRenderTexture renderTextureWithWidthAndHeight(int w, int h, CCTexture2DPixelFormat eFormat)
	{
		CCRenderTexture cCRenderTexture = new CCRenderTexture();
		if (cCRenderTexture.initWithWidthAndHeight(w, h, eFormat))
		{
			return cCRenderTexture;
		}
		return null;
	}

	public static CCRenderTexture renderTextureWithWidthAndHeight(int w, int h)
	{
		CCRenderTexture cCRenderTexture = new CCRenderTexture();
		if (cCRenderTexture.initWithWidthAndHeight(w, h, CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGBA8888))
		{
			return cCRenderTexture;
		}
		return null;
	}

	public bool initWithWidthAndHeight(int w, int h, CCTexture2DPixelFormat eFormat)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (CCConfiguration.sharedConfiguration().getGlesVersion() <= CCGlesVersion.GLES_VER_1_0)
		{
			return false;
		}
		bool flag = false;
		w *= (int)CCDirector.sharedDirector().ContentScaleFactor;
		h *= (int)CCDirector.sharedDirector().ContentScaleFactor;
		ccUtils.ccNextPOT(w);
		ccUtils.ccNextPOT(h);
		m_pTexture = new CCTexture2D();
		CCApplication cCApplication = CCApplication.sharedApplication();
		m_RenderTarget2D = new RenderTarget2D(((DrawableGameComponent)cCApplication).GraphicsDevice, w, h);
		((DrawableGameComponent)cCApplication).GraphicsDevice.SetRenderTarget(m_RenderTarget2D);
		((DrawableGameComponent)cCApplication).GraphicsDevice.Clear(new Color(0, 0, 0, 0));
		m_pTexture.initWithTexture((Texture2D)(object)m_RenderTarget2D);
		m_pSprite = CCSprite.spriteWithTexture(m_pTexture);
		addChild(m_pSprite);
		ccBlendFunc ccBlendFunc2 = new ccBlendFunc();
		ccBlendFunc2.src = 1;
		ccBlendFunc2.dst = 771;
		ccBlendFunc blendFunc = ccBlendFunc2;
		m_pSprite.BlendFunc = blendFunc;
		return true;
	}

	public void begin()
	{
		CCSize cCSize = m_pTexture.ContentSizeInPixels;
		CCSize displaySizeInPixels = CCDirector.sharedDirector().displaySizeInPixels;
		_ = displaySizeInPixels.width / cCSize.width;
		_ = displaySizeInPixels.height / cCSize.height;
		((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.SetRenderTarget(m_RenderTarget2D);
	}

	public void beginWithClear(float r, float g, float b, float a)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		begin();
		((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.Clear(new Color(r, g, b, a));
	}

	public void endToLua()
	{
		end();
	}

	public void end(bool bIsTOCacheTexture)
	{
	}

	public void end()
	{
		((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.SetRenderTarget(DemonDefencePC.DisplayManager.CurrentSceneTarget);
	}

	public void clear(float r, float g, float b, float a)
	{
		beginWithClear(r, g, b, a);
		end();
	}

	public bool saveBuffer(string szFilePath, int x, int y, int nWidth, int nHeight)
	{
		throw new NotFiniteNumberException();
	}

	public bool saveBuffer(int format, string name, int x, int y, int nWidth, int nHeight)
	{
		throw new NotFiniteNumberException();
	}

	public CCData getUIImageAsDataFromBuffer(int format)
	{
		return null;
	}

	public bool getUIImageFromBuffer(CCTexture2D pImage, int x, int y, int nWidth, int nHeight)
	{
		if (pImage == null || m_pTexture == null)
		{
			return false;
		}
		CCSize cCSize = m_pTexture.ContentSizeInPixels;
		int num = (int)cCSize.width;
		int num2 = (int)cCSize.height;
		if (x < 0 || x >= num || y < 0 || y >= num2)
		{
			return false;
		}
		if (nWidth < 0 || nHeight < 0 || (nWidth == 0 && nHeight != 0) || (nHeight == 0 && nWidth != 0))
		{
			return false;
		}
		int num3 = nWidth;
		int num4 = nHeight;
		if (nWidth == 0)
		{
			num3 = num;
		}
		if (nHeight == 0)
		{
			num4 = num2;
		}
		num3 = ((x + num3 > num) ? (num - x) : num3);
		num4 = ((y + num4 > num2) ? (num2 - y) : num4);
		bool result = false;
		while (new byte[num3 * num4 * 4] != null)
		{
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			num5 = (int)ccUtils.ccNextPOT(num);
			num6 = (int)ccUtils.ccNextPOT(num2);
			if (num5 == 0 || num6 == 0 || num5 > num7 || num6 > num7 || new byte[num5 * num6 * 4] == null)
			{
				break;
			}
			begin();
			end(bIsTOCacheTexture: false);
		}
		return result;
	}
}
