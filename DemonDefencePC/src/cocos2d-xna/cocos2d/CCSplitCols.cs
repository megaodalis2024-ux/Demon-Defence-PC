namespace cocos2d;

public class CCSplitCols : CCTiledGrid3DAction
{
	protected int m_nCols;

	protected CCSize m_winSize;

	public bool initWithCols(int nCols, float duration)
	{
		m_nCols = nCols;
		return base.initWithSize(new ccGridSize(nCols, 1), duration);
	}

	public override CCObject copyWithZone(CCZone pZone)
	{
		CCSplitCols cCSplitCols = null;
		if (pZone != null && pZone.m_pCopyObject != null)
		{
			cCSplitCols = (CCSplitCols)pZone.m_pCopyObject;
		}
		else
		{
			cCSplitCols = new CCSplitCols();
			pZone = new CCZone(cCSplitCols);
		}
		base.copyWithZone(pZone);
		cCSplitCols.initWithCols(m_nCols, m_fDuration);
		return cCSplitCols;
	}

	public override void update(float time)
	{
		for (int i = 0; i < m_sGridSize.x; i++)
		{
			ccQuad3 ccQuad4 = originalTile(i, 0);
			if (ccQuad4 == null)
			{
				break;
			}
			float num = 1f;
			if (i % 2 == 0)
			{
				num = -1f;
			}
			ccQuad4.bl.y += num * m_winSize.height * time;
			ccQuad4.br.y += num * m_winSize.height * time;
			ccQuad4.tl.y += num * m_winSize.height * time;
			ccQuad4.tr.y += num * m_winSize.height * time;
			setTile(new ccGridSize(i, 0), ccQuad4);
		}
	}

	public override void startWithTarget(CCNode pTarget)
	{
		base.startWithTarget(pTarget);
		m_winSize = CCDirector.sharedDirector().winSizeInPixels;
	}

	public static CCSplitCols actionWithCols(int nCols, float duration)
	{
		CCSplitCols cCSplitCols = new CCSplitCols();
		if (cCSplitCols.initWithCols(nCols, duration))
		{
			return cCSplitCols;
		}
		return null;
	}
}
