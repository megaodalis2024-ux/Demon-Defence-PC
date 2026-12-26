using cocos2d;

namespace DemonDefence;

internal class TowerLz : Tower
{
	private const int superAttackLimit = 2;

	private const float readyForSuperTime = 10f;

	private const int tag_ex_base = 1000;

	private const int tag_ex_inner = 1001;

	private bool isSuperAttack;

	private int superAttackTimes;

	public new static TowerLz create()
	{
		TowerLz towerLz = new TowerLz();
		towerLz.init();
		return towerLz;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 3;
		base.init();
		superAttackTimes = 0;
		isSuperAttack = false;
		return true;
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		if (enemy == null)
		{
			stopAllActions();
			sprite.stopAllActions();
			setFirstFrame();
		}
		else
		{
			toFire(enemy, enemy.getTargetMiddlePosition());
		}
	}

	public override void createBullet(CCObject obj)
	{
		M3AudioManager.shareInstance().playTowerEffect(towerID);
		BulletLz bulletLz = BulletLz.create();
		bulletLz.setStartEndPoint(position, targetPos);
		if (isSuperAttack)
		{
			bulletLz.createSuperBullet(towerID, towerLevel, towerAttack);
			superAttackTimes++;
			if (superAttackTimes == 2)
			{
				isSuperAttack = false;
				superAttackTimes = 0;
				fullLevelAction();
			}
		}
		else
		{
			bulletLz.createSprite(towerID, towerLevel, towerAttack);
		}
		bulletLz.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletLz, zOrder - 1);
		bulletLz.runToTarget();
		bulletLz.scheduleUpdate();
		M3AudioManager.shareInstance().playTowerEffect(towerID);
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
		CCProgressFromTo cCProgressFromTo = CCProgressFromTo.actionWithDuration(10f, 0f, 100f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttack);
		CCSequence action = (CCSequence)CCSequence.actions(cCProgressFromTo, cCCallFunc);
		getChildByTag(1001).runAction(action);
	}

	private void superAttack()
	{
		removeChildByTag(1000, cleanup: true);
		removeChildByTag(1001, cleanup: true);
		isSuperAttack = true;
		superAttackTimes = 0;
	}

	public override void getTowerAttackRange()
	{
		attackRange = Constants.towerBaseRange[towerID - 1][towerLevel] * (float)BattleScene.CELL_WIDTH;
		int num = DataTools.loadDataByKey(400 + towerID);
		attackRange += (float)num * ((float)BattleScene.CELL_WIDTH * 0.2f);
	}
}
