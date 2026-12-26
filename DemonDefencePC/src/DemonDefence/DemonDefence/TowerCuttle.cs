using cocos2d;

namespace DemonDefence;

internal class TowerCuttle : Tower
{
	public static int tag_ex_base = 1000;

	public static int tag_ex_inner = 1001;

	public static int tag_super_attack = 1002;

	public static uint superAttackLastTime = 4u;

	public static float readyForSuperTime = 30f;

	public new static TowerCuttle create()
	{
		TowerCuttle towerCuttle = new TowerCuttle();
		towerCuttle.init();
		return towerCuttle;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 20;
		base.init();
		return true;
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		if (enemy == null)
		{
			stopAllActions();
			sprite.stopAllActions();
		}
		else
		{
			toFire(enemy, enemy.getTargetMiddlePosition());
		}
	}

	public override void fullLevelAction()
	{
		float y = (0f - sprite.contentSize.height) * 0.55f;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("outer.png");
		cCSprite.position = new CCPoint(0f, y);
		addChild(cCSprite, 0, tag_ex_base);
		CCProgressTimer cCProgressTimer = CCProgressTimer.progressWithFile("GameImages/inner");
		cCProgressTimer.Type = CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR;
		cCProgressTimer.Percentage = 0f;
		cCProgressTimer.position = new CCPoint(0f, y);
		addChild(cCProgressTimer, 1, tag_ex_inner);
		timerForSuperAttack();
	}

	public override void createBullet(CCObject obj)
	{
		ToBeatObject toBeat = (ToBeatObject)obj;
		BulletCuttle bulletCuttle = BulletCuttle.create();
		bulletCuttle.createSprite(towerID, towerLevel, towerAttack);
		bulletCuttle.setStartEndPoint(position, toBeat, targetPos);
		bulletCuttle.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletCuttle, zOrder + 1);
		bulletCuttle.runToTarget();
		bulletCuttle.scheduleUpdate();
		M3AudioManager.shareInstance().playTowerEffect(towerID);
	}

	private void timerForSuperAttack()
	{
		CCProgressFromTo cCProgressFromTo = CCProgressFromTo.actionWithDuration(readyForSuperTime, 0f, 100f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttack);
		CCSequence action = (CCSequence)CCSequence.actions(cCProgressFromTo, cCCallFunc);
		getChildByTag(tag_ex_inner).runAction(action);
	}

	public void superAttack()
	{
		removeChildByTag(tag_ex_base, cleanup: true);
		removeChildByTag(tag_ex_inner, cleanup: true);
		attackSpeed /= 3f;
		restartCheckAttack();
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("leiting_0.png");
		addChild(cCSprite, 10, tag_super_attack);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 5; i++)
		{
			string pszName = "leiting_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.1f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeat cCRepeat = CCRepeat.actionWithAction(action, superAttackLastTime);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttackOver);
		CCSequence action2 = (CCSequence)CCSequence.actions(cCRepeat, cCCallFunc);
		cCSprite.runAction(action2);
	}

	public void superAttackOver()
	{
		removeChildByTag(tag_super_attack, cleanup: true);
		attackSpeed *= 3f;
		restartCheckAttack();
		fullLevelAction();
	}

	public override void getTowerAttackPower()
	{
		towerAttack = Constants.towerBaseAttack[towerID - 1][towerLevel];
		int num = DataTools.loadDataByKey(400 + towerID);
		towerAttack *= 1f + 0.1f * (float)num;
	}
}
