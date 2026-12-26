using cocos2d;

namespace DemonDefence;

internal class TowerPiggy : Tower
{
	private const int cash_base_tag = 1000;

	private const int cash_value_tag = 1001;

	private const float time_add_cash = 15f;

	private int cash_add_count;

	private int cashMostLimit;

	private int currentTotalCash;

	public new static TowerPiggy create()
	{
		TowerPiggy towerPiggy = new TowerPiggy();
		towerPiggy.init();
		return towerPiggy;
	}

	public override bool init()
	{
		type = MapCell.TYPE_SPECIAL_TOWER;
		towerID = 9;
		base.init();
		cash_add_count = 10;
		currentTotalCash = 200;
		int num = DataTools.loadDataByKey(400 + towerID);
		cashMostLimit = 5000 + 500 * num;
		return true;
	}

	public override void createSprite()
	{
		posSelector = CCSprite.spriteWithSpriteFrameName("select0.png");
		posSelector.visible = false;
		addChild(posSelector, 10);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 2; i++)
		{
			string pszName = "select" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.2f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		posSelector.runAction(action2);
		sprite = CCSprite.spriteWithSpriteFrameName("tower_piggy.png");
		addChild(sprite, 5);
		CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(15f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, piggyAddCash);
		CCSequence action3 = (CCSequence)CCSequence.actions(cCDelayTime, cCCallFunc);
		CCRepeatForever action4 = CCRepeatForever.actionWithAction(action3);
		sprite.runAction(action4);
	}

	public void piggyAddCash()
	{
		if (currentTotalCash <= cashMostLimit)
		{
			int num = 0;
			num = ((cash_add_count >= 10) ? ((cash_add_count < 100) ? 1 : ((cash_add_count >= 1000) ? 3 : 2)) : 0);
			string pszSpriteFrameName = "m" + num + ".png";
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
			addChild(cCSprite, 6, 1000);
			CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString(cash_add_count.ToString(), "GameImages/money_text", 13, 20, '0');
			cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
			cCLabelAtlas.position = new CCPoint((0f - cCSprite.contentSize.width) / 2f + cCSprite.contentSize.height * 2f / 5f, cCSprite.position.y);
			addChild(cCLabelAtlas, 7, 1001);
			CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.5f, new CCPoint(0f, BattleScene.CELL_HEIGHT));
			CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, removeCashJump);
			CCSequence action = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFunc);
			cCSprite.runAction(action);
			cCLabelAtlas.runAction((CCAction)cCMoveBy.copy());
			cash_add_count += 4;
			currentTotalCash = ((currentTotalCash + cash_add_count <= cashMostLimit) ? (currentTotalCash + cash_add_count) : cashMostLimit);
		}
		if (currentTotalCash >= cashMostLimit)
		{
			currentTotalCash = cashMostLimit;
			sprite.stopAllActions();
			cash_add_count = 10;
		}
	}

	private void removeCashJump()
	{
		removeChildByTag(1000, cleanup: true);
		removeChildByTag(1001, cleanup: true);
	}

	public override void showWhatToDo()
	{
		posSelector.visible = true;
	}

	public override void hideWhatToDo()
	{
		posSelector.visible = false;
	}

	public override int getSellPrice()
	{
		return currentTotalCash;
	}
}
