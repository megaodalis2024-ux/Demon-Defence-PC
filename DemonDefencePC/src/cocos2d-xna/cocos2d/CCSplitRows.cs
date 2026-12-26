namespace cocos2d;

public class CCSplitRows : CCTiledGrid3DAction
{
	protected int m_nRows;

	protected CCSize m_winSize;

	public bool initWithRows(int nRows, float duration)
	{
		m_nRows = nRows;
		return base.initWithSize(new ccGridSize(1, nRows), duration);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCSplitRows cCSplitRows = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCSplitRows = (CCSplitRows)pZone.m_pCopyObject;
		}
		else
		{
			cCSplitRows = new CCSplitRows();
			pZone = new CCZone(cCSplitRows);
		}
		base.copyWithZone(pZone);
		cCSplitRows.initWithRows(m_nRows, m_fDuration);
		return cCSplitRows;
	}

	public override void update(float time)
	{
		for (int i = 0; i < m_sGridSize.y; i++)
		{
			ccQuad3 ccQuad4 = originalTile(0, i);
			if (ccQuad4 == null)
			{
				break;
			}
			float num = 1f;
			if (i % 2 == 0)
			{
				num = -1f;
			}
			ccQuad4.bl.x += num * m_winSize.width * time;
			ccQuad4.br.x += num * m_winSize.width * time;
			ccQuad4.tl.x += num * m_winSize.width * time;
			ccQuad4.tr.x += num * m_winSize.width * time;
			setTile(new ccGridSize(0, i), ccQuad4);
		}
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_winSize = CCDirector.sharedDirector().winSizeInPixels;
	}

	public static CCSplitRows actionWithRows(int nRows, float duration)
	{
		CCSplitRows cCSplitRows = new CCSplitRows();
		if (cCSplitRows.initWithRows(nRows, duration))
		{
			return cCSplitRows;
		}
		return null;
	}
}
