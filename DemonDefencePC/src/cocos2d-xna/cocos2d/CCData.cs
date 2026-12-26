namespace cocos2d;

public class CCData : CCObject
{
	private byte[] m_pData;

	public byte[] bytes()
	{
		return m_pData;
	}

	public static CCData dataWithBytes(byte[] pBytes, int size)
	{
		return null;
	}

	public static CCData dataWithContentsOfFile(string strPath)
	{
		CCFileData cCFileData = new CCFileData(strPath, "rb");
		_ = cCFileData.Size;
		byte[] buffer = cCFileData.Buffer;
		if (buffer == null)
		{
			return null;
		}
		CCData cCData = new CCData();
		cCData.m_pData = buffer;
		return cCData;
	}
}
