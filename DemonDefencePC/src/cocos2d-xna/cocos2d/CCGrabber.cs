using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCGrabber : CCObject
{
	protected uint m_fbo;

	protected int m_oldFBO;

	protected CCGlesVersion m_eGlesVersion;

	protected RenderTarget2D m_RenderTarget2D;

	public CCGrabber()
	{
		m_eGlesVersion = CCConfiguration.sharedConfiguration().getGlesVersion();
		_ = m_eGlesVersion;
		_ = 1;
	}

	public void grab(ref CCTexture2D pTexture)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		if (m_eGlesVersion > CCGlesVersion.GLES_VER_1_0)
		{
			m_RenderTarget2D = new RenderTarget2D(((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice, (int)pTexture.ContentSizeInPixels.width, (int)pTexture.ContentSizeInPixels.height);
			pTexture.Texture = (Texture2D)(object)m_RenderTarget2D;
		}
	}

	public void beforeRender(ref CCTexture2D pTexture)
	{
		if (m_eGlesVersion > CCGlesVersion.GLES_VER_1_0)
		{
			((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.SetRenderTarget(m_RenderTarget2D);
		}
	}

	public void afterRender(ref CCTexture2D pTexture)
	{
		if (m_eGlesVersion > CCGlesVersion.GLES_VER_1_0)
		{
			((DrawableGameComponent)CCApplication.sharedApplication()).GraphicsDevice.SetRenderTarget(DemonDefencePC.DisplayManager.CurrentSceneTarget);
			pTexture.Texture = (Texture2D)(object)m_RenderTarget2D;
		}
	}
}
