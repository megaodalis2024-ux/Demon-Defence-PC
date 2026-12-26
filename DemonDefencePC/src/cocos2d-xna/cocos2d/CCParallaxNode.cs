using System.Collections.Generic;

namespace cocos2d;

public class CCParallaxNode : CCNode
{
	protected List<CCPointObject> m_pParallaxArray;

	protected CCPoint m_tLastPosition;

	public List<CCPointObject> ParallaxArray
	{
		get
		{
			return m_pParallaxArray;
		}
		set
		{
			m_pParallaxArray = value;
		}
	}

	public CCParallaxNode()
	{
		m_pParallaxArray = new List<CCPointObject>();
		m_tLastPosition = new CCPoint(-100f, -100f);
	}

	public new static CCParallaxNode node()
	{
		return new CCParallaxNode();
	}

	public virtual void addChild(CCNode child, uint zOrder, int tag)
	{
	}

	public virtual void addChild(CCNode child, uint z, CCPoint parallaxRatio, CCPoint positionOffset)
	{
		CCPointObject cCPointObject = CCPointObject.pointWithCCPoint(parallaxRatio, positionOffset);
		cCPointObject.Child = child;
		CCPoint tPosition = m_tPosition;
		tPosition.x = tPosition.x * parallaxRatio.x + positionOffset.x;
		tPosition.y = tPosition.y * parallaxRatio.y + positionOffset.y;
		child.position = tPosition;
		base.addChild(child, (int)z, child.tag);
	}

	public new virtual void removeChild(CCNode child, bool cleanup)
	{
		for (int i = 0; i < m_pParallaxArray.Count; i++)
		{
			CCPointObject cCPointObject = m_pParallaxArray[i];
			if (cCPointObject.Child == child)
			{
				break;
			}
		}
		base.removeChild(child, cleanup);
	}

	public new virtual void removeAllChildrenWithCleanup(bool cleanup)
	{
		base.removeAllChildrenWithCleanup(cleanup);
	}

	public new virtual void visit()
	{
		CCPoint cCPoint = absolutePosition();
		if (!CCPoint.CCPointEqualToPoint(cCPoint, m_tLastPosition))
		{
			for (int i = 0; i < m_pParallaxArray.Count; i++)
			{
				CCPointObject cCPointObject = m_pParallaxArray[i];
				float x = 0f - cCPoint.x + cCPoint.x * cCPointObject.Ratio.x + cCPointObject.Offset.x;
				float y = 0f - cCPoint.y + cCPoint.y * cCPointObject.Ratio.y + cCPointObject.Offset.y;
				cCPointObject.Child.position = new CCPoint(x, y);
			}
			m_tLastPosition = cCPoint;
		}
		base.visit();
	}

	private CCPoint absolutePosition()
	{
		CCPoint cCPoint = m_tPosition;
		CCNode cCNode = this;
		while (cCNode.parent != null)
		{
			cCNode = cCNode.parent;
			cCPoint = new CCPoint(cCPoint.x + position.x, cCPoint.y + position.y);
		}
		return cCPoint;
	}
}
