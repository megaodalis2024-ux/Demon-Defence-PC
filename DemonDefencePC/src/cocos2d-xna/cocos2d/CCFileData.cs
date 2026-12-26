namespace cocos2d;

public class CCFileData
{
	protected byte[] m_pBuffer;

	protected ulong m_uSize;

	public byte[] Buffer => m_pBuffer;

	public ulong Size => m_uSize;

	public CCFileData(string pszFileName, string pszMode)
	{
	}

	public bool reset(string pszFileName, string pszMode)
	{
		m_pBuffer = null;
		m_uSize = 0uL;
		if (m_pBuffer == null)
		{
			return false;
		}
		return true;
	}
}
