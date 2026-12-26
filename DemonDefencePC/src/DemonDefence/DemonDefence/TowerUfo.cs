using cocos2d;

namespace DemonDefence;

internal class TowerUfo : Tower
{
	private const int tag_ex_base = 1000;

	private const int tag_ex_inner = 1001;

	private float attackDisTime;

	private bool readyAttack;

	public new static TowerUfo create()
	{
		TowerUfo towerUfo = new TowerUfo();
		towerUfo.init();
		return towerUfo;
	}

	public override bool init()
	{
		type = MapCell.TYPE_SPECIAL_TOWER;
		readyAttack = false;
		towerID = 12;
		base.init();
		int num = DataTools.loadDataByKey(400 + towerID);
		attackDisTime = 180f * (1f - 0.15f * (float)num);
		return true;
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		if (readyAttack)
		{
			if (enemy == null)
			{
				stopAllActions();
				sprite.stopAllActions();
			}
			else if (readyAttack)
			{
				toFire(enemy, enemy.getTargetMiddlePosition());
				attackDisTime += 20f;
				readyAttack = false;
				fullLevelAction();
				M3AudioManager.shareInstance().playTowerEffect(towerID);
			}
		}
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
		range = CCSprite.spriteWithSpriteFrameName("range.png");
		range.visible = false;
		addChild(range, 0);
		string pszSpriteFrameName = "tower_ufo_0_0.png";
		sprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		addChild(sprite, 5);
	}

	public override void fullLevelAction()
	{
		float y = (0f - sprite.contentSize.height) * 0.55f;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("outer.png");
		cCSprite.position = new CCPoint(0f, y);
		addChild(cCSprite, 0, 1000);
		CCProgressTimer cCProgressTimer = CCProgressTimer.progressWithFile("GameImages/inner");
		cCProgressTimer.Type = CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR;
		cCProgressTimer.Percentage = 0f;
		cCProgressTimer.position = new CCPoint(0f, y);
		addChild(cCProgressTimer, 1, 1001);
		timerForSuperAttack();
	}

	private void timerForSuperAttack()
	{
		CCProgressFromTo cCProgressFromTo = CCProgressFromTo.actionWithDuration(attackDisTime, 0f, 100f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttack);
		CCSequence action = (CCSequence)CCSequence.actions(cCProgressFromTo, cCCallFunc);
		getChildByTag(1001).runAction(action);
	}

	private void superAttack()
	{
		removeChildByTag(1000, cleanup: true);
		removeChildByTag(1001, cleanup: true);
		readyAttack = true;
	}

	public override void toFire(CCObject o, CCPoint tpos)
	{
		ToBeatObject toBeatObject = (ToBeatObject)o;
		toBeatObject.showDebuff(towerID, 0);
	}
}
