using cocos2d;

namespace DemonDefence;

internal class TowerLantern : Tower
{
	public static int tag_ex_base = 1000;

	public static int tag_ex_inner = 1001;

	public static int tag_super_attack = 1002;

	public uint superAttackTimes;

	public bool isSuperAttack;

	public static uint superAttackLastTime = 4u;

	public static float readyForSuperTime = 15f;

	public new static TowerLantern create()
	{
		TowerLantern towerLantern = new TowerLantern();
		towerLantern.init();
		return towerLantern;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 17;
		base.init();
		superAttackTimes = 0u;
		isSuperAttack = false;
		return true;
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		toFire(null, new CCPoint(position.x, position.y));
	}

	public void superAttack()
	{
		removeChildByTag(tag_ex_base, cleanup: true);
		removeChildByTag(tag_ex_inner, cleanup: true);
		attackSpeed /= 3f;
		restartCheckAttack();
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("tower_lantern_super_0.png");
		addChild(cCSprite, 10, tag_super_attack);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 4; i++)
		{
			string pszName = "tower_lantern_super_" + i + ".png";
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

	public override void fullLevelAction()
	{
		float y = (0f - sprite.contentSize.height) * 0.5f;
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
		M3AudioManager.shareInstance().playTowerEffect(towerID);
		BulletLantern bulletLantern = BulletLantern.create();
		BulletLantern bulletLantern2 = BulletLantern.create();
		BulletLantern bulletLantern3 = BulletLantern.create();
		BulletLantern bulletLantern4 = BulletLantern.create();
		bulletLantern.setStartEndPoint(new CCPoint(position.x, position.y), new CCPoint(position.x + (float)BattleScene.CELL_WIDTH, position.y));
		bulletLantern2.setStartEndPoint(new CCPoint(position.x, position.y), new CCPoint(position.x - (float)BattleScene.CELL_WIDTH, position.y));
		bulletLantern3.setStartEndPoint(new CCPoint(position.x, position.y), new CCPoint(position.x, position.y + (float)BattleScene.CELL_WIDTH));
		bulletLantern4.setStartEndPoint(new CCPoint(position.x, position.y), new CCPoint(position.x, position.y - (float)BattleScene.CELL_WIDTH));
		bulletLantern.createSprite(towerID, towerLevel, towerAttack);
		bulletLantern2.createSprite(towerID, towerLevel, towerAttack);
		bulletLantern3.createSprite(towerID, towerLevel, towerAttack);
		bulletLantern4.createSprite(towerID, towerLevel, towerAttack);
		bulletLantern.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletLantern, zOrder - 1);
		bulletLantern.runToTarget();
		bulletLantern.scheduleUpdate();
		bulletLantern2.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletLantern2, zOrder - 1);
		bulletLantern2.runToTarget();
		bulletLantern2.scheduleUpdate();
		bulletLantern3.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletLantern3, zOrder - 1);
		bulletLantern3.runToTarget();
		bulletLantern3.scheduleUpdate();
		bulletLantern4.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletLantern4, zOrder - 1);
		bulletLantern4.runToTarget();
		bulletLantern4.scheduleUpdate();
	}

	private void timerForSuperAttack()
	{
		CCProgressFromTo cCProgressFromTo = CCProgressFromTo.actionWithDuration(readyForSuperTime, 0f, 100f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttack);
		CCSequence action = (CCSequence)CCSequence.actions(cCProgressFromTo, cCCallFunc);
		getChildByTag(tag_ex_inner).runAction(action);
	}
}
