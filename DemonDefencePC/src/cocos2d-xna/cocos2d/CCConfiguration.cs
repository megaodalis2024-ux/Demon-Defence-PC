using System;

namespace cocos2d;

public class CCConfiguration
{
	protected int m_nMaxTextureSize = 3379;

	protected int m_nMaxModelviewStackDepth;

	protected bool m_bSupportsPVRTC;

	protected bool m_bSupportsNPOT;

	protected bool m_bSupportsBGRA8888;

	protected bool m_bSupportsDiscardFramebuffer;

	protected bool m_bInited;

	protected uint m_uOSVersion;

	protected int m_nMaxSamplesAllowed;

	protected string m_pGlExtensions;

	private static CCConfiguration m_sharedConfiguration = new CCConfiguration();

	public int MaxTextureSize => m_nMaxTextureSize;

	public int MaxModelviewStackDepth => m_nMaxModelviewStackDepth;

	public bool IsSupportsNPOT => m_bSupportsNPOT;

	public bool IsSupportsPVRTC => m_bSupportsPVRTC;

	public bool IsSupportsBGRA8888 => m_bSupportsBGRA8888;

	public bool IsSupportsDiscardFramebuffer => m_bSupportsDiscardFramebuffer;

	public uint OSVersion => m_uOSVersion;

	private CCConfiguration()
	{
	}

	public CCGlesVersion getGlesVersion()
	{
		return CCGlesVersion.GLES_VER_2_0;
	}

	public bool checkForGLExtension(string searchName)
	{
		throw new NotImplementedException();
	}

	public bool init()
	{
		return true;
	}

	public static CCConfiguration sharedConfiguration()
	{
		if (!m_sharedConfiguration.m_bInited)
		{
			m_sharedConfiguration.init();
			m_sharedConfiguration.m_bInited = true;
		}
		return m_sharedConfiguration;
	}
}
