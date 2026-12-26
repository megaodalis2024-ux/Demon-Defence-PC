namespace cocos2d;

public class CCTransitionSplitRows : CCTransitionSplitCols
{
	public override CCActionInterval action()
	{
		return CCSplitRows.actionWithRows(3, m_fDuration / 2f);
	}

	public new static CCTransitionSplitRows transitionWithDuration(float t, CCScene scene)
	{
		CCTransitionSplitRows cCTransitionSplitRows = new CCTransitionSplitRows();
		if (cCTransitionSplitRows.initWithDuration(t, scene))
		{
			return cCTransitionSplitRows;
		}
		return null;
	}
}
