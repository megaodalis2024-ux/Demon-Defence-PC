namespace cocos2d;

public class CCTMXTilesetInfo : CCObject
{
	public string m_sName;

	public int m_uFirstGid;

	public CCSize m_tTileSize;

	public int m_uSpacing;

	public int m_uMargin;

	public string m_sSourceImage;

	public CCSize m_tImageSize;

	public CCRect rectForGID(int gid)
	{
		CCRect cCRect = new CCRect();
		cCRect.size = m_tTileSize;
		gid -= m_uFirstGid;
		int num = (int)((m_tImageSize.width - (float)(m_uMargin * 2) + (float)m_uSpacing) / (m_tTileSize.width + (float)m_uSpacing));
		cCRect.origin.x = (float)(gid % num) * (m_tTileSize.width + (float)m_uSpacing) + (float)m_uMargin;
		cCRect.origin.y = (float)(gid / num) * (m_tTileSize.height + (float)m_uSpacing) + (float)m_uMargin;
		return cCRect;
	}
}
