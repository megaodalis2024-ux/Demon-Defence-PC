using cocos2d;

namespace DemonDefence;

internal class MapCellBlock : MapCell
{
	public new static MapCellBlock create()
	{
		MapCellBlock mapCellBlock = new MapCellBlock();
		mapCellBlock.init();
		return mapCellBlock;
	}

	public override bool init()
	{
		type = MapCell.TYPE_BLOCK;
		return true;
	}

	public override void showWhatToDo()
	{
		M3AudioManager.shareInstance().playSound(11);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("forbidden.png");
		addChild(cCSprite);
		CCFadeOut cCFadeOut = CCFadeOut.actionWithDuration(0.75f);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeForbidden);
		CCSequence action = (CCSequence)CCSequence.actions(cCFadeOut, cCCallFuncN);
		cCSprite.runAction(action);
	}

	private void removeForbidden(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
