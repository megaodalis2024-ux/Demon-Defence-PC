using System;

namespace cocos2d;

public class TGAlib
{
	public static bool tgaLoadHeader(byte[] Buffer, ulong bufSize, tImageTGA psInfo)
	{
		return false;
	}

	public static bool tgaLoadImageData(byte[] Buffer, ulong bufSize, tImageTGA psInfo)
	{
		return false;
	}

	public static tImageTGA tgaLoad(string pszFilename)
	{
		tImageTGA result = null;
		CCFileData cCFileData = new CCFileData(pszFilename, "rb");
		_ = cCFileData.Size;
		_ = cCFileData.Buffer;
		return result;
	}

	public static void tgaRGBtogreyscale(tImageTGA psInfo)
	{
		throw new NotImplementedException();
	}

	public static void tgaDestroy(tImageTGA psInfo)
	{
		if (psInfo != null)
		{
			if (psInfo.imageData != null)
			{
				psInfo.imageData = null;
			}
			psInfo = null;
		}
	}

	private bool tgaLoadRLEImageData(byte[] Buffer, ulong bufSize, tImageTGA psInfo)
	{
		throw new NotImplementedException();
	}
}
