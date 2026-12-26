using cocos2d;

namespace DemonDefence;

internal class TowerArrow : Tower
{
	private const int tag_ex_base = 1000;

	private const int tag_ex_inner = 1001;

	private static float attackAddPower = 6.6666665f;

	private float superPercent;

	private bool checkAddPowerStart;

	public new static TowerArrow create()
	{
		TowerArrow towerArrow = new TowerArrow();
		towerArrow.init();
		return towerArrow;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 6;
		base.init();
		checkAddPowerStart = false;
		superPercent = 0f;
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

	public override void createBullet(CCObject o)
	{
		M3AudioManager.shareInstance().playTowerEffect(towerID);
		if (checkAddPowerStart)
		{
			if (superPercent < 100f)
			{
				superPercent += attackAddPower;
				superPercent = ((superPercent > 100f) ? 100f : superPercent);
				timerForSuperAttack();
				int num = towerLevel + 2;
				for (int i = 0; i < num; i++)
				{
					BulletArrow bulletArrow = BulletArrow.create();
					bulletArrow.setStartEndPoint(i, towerLevel, position, targetPos);
					bulletArrow.createSprite(towerID, towerLevel, towerAttack);
					bulletArrow.position = new CCPoint(position.x, position.y);
					BattleScene.instance().addChild(bulletArrow, zOrder - 1);
					bulletArrow.runToTarget();
					bulletArrow.scheduleUpdate();
				}
			}
			else if (superPercent >= 100f)
			{
				superPercent = 0f;
				removeChildByTag(1000, cleanup: true);
				removeChildByTag(1001, cleanup: true);
				createSuperBullet();
				fullLevelAction();
			}
		}
		else
		{
			int num2 = towerLevel + 2;
			for (int j = 0; j < num2; j++)
			{
				BulletArrow bulletArrow2 = BulletArrow.create();
				bulletArrow2.setStartEndPoint(j, towerLevel, position, targetPos);
				bulletArrow2.createSprite(towerID, towerLevel, towerAttack);
				bulletArrow2.position = new CCPoint(position.x, position.y);
				BattleScene.instance().addChild(bulletArrow2, zOrder - 1);
				bulletArrow2.runToTarget();
				bulletArrow2.scheduleUpdate();
			}
		}
	}

	public void createSuperBullet()
	{
		BulletArrow bulletArrow = BulletArrow.create();
		bulletArrow.createSuper(towerID, towerLevel, towerAttack, position, targetPos);
		bulletArrow.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletArrow, zOrder - 1);
		bulletArrow.runToTarget();
		bulletArrow.scheduleUpdate();
		M3AudioManager.shareInstance().playBigSkill(towerID);
	}

	private void timerForSuperAttack()
	{
		((CCProgressTimer)getChildByTag(1001)).Percentage = superPercent;
	}

	public override void fullLevelAction()
	{
		checkAddPowerStart = true;
		float y = (0f - sprite.contentSize.height) * 0.5f;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("outer.png");
		cCSprite.position = new CCPoint(0f, y);
		addChild(cCSprite, 0, 1000);
		CCProgressTimer cCProgressTimer = CCProgressTimer.progressWithFile("GameImages/inner");
		cCProgressTimer.Type = CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR;
		cCProgressTimer.Percentage = 0f;
		cCProgressTimer.position = new CCPoint(0f, y);
		addChild(cCProgressTimer, 1, 1001);
	}

	public override void getTowerAttackSpeed()
	{
		attackSpeed = Constants.towerBaseSpeed[towerID - 1][towerLevel];
		int num = DataTools.loadDataByKey(400 + towerID);
		attackSpeed = (float)((double)attackSpeed * (1.0 - (double)num * 0.05));
	}
}
