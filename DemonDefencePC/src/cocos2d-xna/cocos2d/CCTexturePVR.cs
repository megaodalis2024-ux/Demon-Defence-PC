using System;
using System.Collections.Generic;

namespace cocos2d;

public class CCTexturePVR
{
	private const int CC_PVRMIPMAP_MAX = 16;

	protected ulong m_uName;

	protected uint m_uWidth;

	protected uint m_uHeight;

	protected CCTexture2DPixelFormat m_eFormat;

	protected bool m_bHasAlpha;

	protected bool m_bRetainName;

	private uint m_uTableFormatIndex;

	private uint m_uNumberOfMipmaps;

	private List<CCPVRMipmap> m_asMipmaps;

	public ulong Name => m_uName;

	public uint Width => m_uWidth;

	public uint Height => m_uHeight;

	public CCTexture2DPixelFormat Format => m_eFormat;

	public bool HasAlpha => m_bHasAlpha;

	public bool RetainName
	{
		get
		{
			return m_bRetainName;
		}
		set
		{
			m_bRetainName = value;
		}
	}

	public bool initWithContentsOfFile(string path)
	{
		throw new NotImplementedException();
	}

	public static CCTexturePVR pvrTextureWithContentsOfFile(string path)
	{
		throw new NotImplementedException();
	}

	protected bool unpackPVRData(string data, uint len)
	{
		throw new NotImplementedException();
	}

	protected bool createGLTexture()
	{
		throw new NotImplementedException();
	}
}
