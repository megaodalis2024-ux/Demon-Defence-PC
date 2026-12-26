namespace cocos2d;

public class CCFollow : CCAction
{
	protected CCNode m_pobFollowedNode;

	protected bool m_bBoundarySet;

	protected bool m_bBoundaryFullyCovered;

	protected CCPoint m_obHalfScreenSize;

	protected CCPoint m_obFullScreenSize;

	protected float m_fLeftBoundary;

	protected float m_fRightBoundary;

	protected float m_fTopBoundary;

	protected float m_fBottomBoundary;

	public bool boundarySet
	{
		get
		{
			return m_bBoundarySet;
		}
		set
		{
			m_bBoundarySet = value;
		}
	}

	~CCFollow()
	{
	}

	public bool initWithTarget(CCNode followedNode, CCRect rect)
	{
		m_pobFollowedNode = followedNode;
		m_bBoundarySet = true;
		m_bBoundaryFullyCovered = false;
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_obFullScreenSize = new CCPoint(winSize.width, winSize.height);
		m_obHalfScreenSize = CCPointExtension.ccpMult(m_obFullScreenSize, 0.5f);
		m_fLeftBoundary = 0f - (rect.origin.x + rect.size.width - m_obFullScreenSize.x);
		m_fRightBoundary = 0f - rect.origin.x;
		m_fLeftBoundary = 0f - rect.origin.y;
		m_fBottomBoundary = 0f - (rect.origin.y + rect.size.height - m_obFullScreenSize.y);
		if (m_fRightBoundary < m_fLeftBoundary)
		{
			m_fRightBoundary = (m_fLeftBoundary = (m_fLeftBoundary + m_fRightBoundary) / 2f);
		}
		if (m_fTopBoundary < m_fBottomBoundary)
		{
			m_fTopBoundary = (m_fBottomBoundary = (m_fTopBoundary + m_fBottomBoundary) / 2f);
		}
		if (m_fTopBoundary == m_fBottomBoundary && m_fLeftBoundary == m_fRightBoundary)
		{
			m_bBoundaryFullyCovered = true;
		}
		return true;
	}

	public bool initWithTarget(CCNode followedNode)
	{
		m_pobFollowedNode = followedNode;
		m_bBoundarySet = false;
		m_bBoundaryFullyCovered = false;
		CCSize winSize = CCDirector.sharedDirector().getWinSize();
		m_obFullScreenSize = new CCPoint(winSize.width, winSize.height);
		m_obHalfScreenSize = CCPointExtension.ccpMult(m_obFullScreenSize, 0.5f);
		return true;
	}

	public override CCObject copyWithZone(CCZone zone)
	{
		CCZone cCZone = zone;
		CCFollow cCFollow = null;
		if (cCZone != null && cCZone.m_pCopyObject != null)
		{
			cCFollow = (CCFollow)cCZone.m_pCopyObject;
		}
		else
		{
			cCFollow = new CCFollow();
			cCZone = new CCZone(cCFollow);
		}
		base.copyWithZone(cCZone);
		cCFollow.m_nTag = m_nTag;
		return cCFollow;
	}

	public override void step(float dt)
	{
		if (m_bBoundarySet)
		{
			if (!m_bBoundaryFullyCovered)
			{
				CCPoint cCPoint = CCPointExtension.ccpSub(m_obHalfScreenSize, m_pobFollowedNode.position);
				m_pTarget.position = CCPointExtension.ccp(CCPointExtension.clampf(cCPoint.x, m_fLeftBoundary, m_fRightBoundary), CCPointExtension.clampf(cCPoint.y, m_fBottomBoundary, m_fTopBoundary));
			}
		}
		else
		{
			m_pTarget.position = CCPointExtension.ccpSub(m_obHalfScreenSize, m_pobFollowedNode.position);
		}
	}

	public override bool isDone()
	{
		return !m_pobFollowedNode.isRunning;
	}

	public override void stop()
	{
		m_pTarget = null;
		base.stop();
	}

	public static CCFollow actionWithTarget(CCNode followedNode)
	{
		CCFollow cCFollow = new CCFollow();
		if (cCFollow != null && cCFollow.initWithTarget(followedNode))
		{
			return cCFollow;
		}
		return null;
	}

	public static CCFollow actionWithTarget(CCNode followedNode, CCRect rect)
	{
		CCFollow cCFollow = new CCFollow();
		if (cCFollow != null && cCFollow.initWithTarget(followedNode, rect))
		{
			return cCFollow;
		}
		return null;
	}
}
