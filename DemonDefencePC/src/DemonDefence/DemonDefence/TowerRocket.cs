using System;
using cocos2d;

namespace DemonDefence;

internal class TowerRocket : TowerWithRotate
{
	private const int tag_ex_base = 1000;

	private const int tag_ex_inner = 1001;

	private float attackDisTime;

	private bool isSuperAttack;

	public new static TowerRocket create()
	{
		TowerRocket towerRocket = new TowerRocket();
		towerRocket.init();
		return towerRocket;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 13;
		towerRotateSpeed = 35f;
		base.init();
		int num = DataTools.loadDataByKey(400 + towerID);
		attackDisTime = 18f * (1f - 0.15f * (float)num);
		return true;
	}

	public override void createBullet(CCObject o)
	{
		M3AudioManager.shareInstance().playTowerEffect(towerID);
		if (isSuperAttack)
		{
			for (int i = 0; i < 3; i++)
			{
				BulletRocket bulletRocket = BulletRocket.create();
				bulletRocket.createSprite(towerID, towerLevel, towerAttack);
				bulletRocket.position = new CCPoint(getSuperBulletPositionX(i, position, targetPos), getSuperBulletPositionY(i, position, targetPos));
				bulletRocket.setStartEndPoint(new CCPoint(getSuperBulletPositionX(i, position, targetPos), getSuperBulletPositionY(i, position, targetPos)), targetPos);
				BattleScene.instance().addChild(bulletRocket, zOrder - 1);
				bulletRocket.runToTarget();
				bulletRocket.scheduleUpdate();
			}
			isSuperAttack = false;
			fullLevelAction();
		}
		else
		{
			BulletRocket bulletRocket2 = BulletRocket.create();
			bulletRocket2.createSprite(towerID, towerLevel, towerAttack);
			bulletRocket2.setStartEndPoint(new CCPoint(position.x, position.y), targetPos);
			bulletRocket2.position = new CCPoint(position.x, position.y);
			BattleScene.instance().addChild(bulletRocket2, zOrder - 1);
			bulletRocket2.runToTarget();
			bulletRocket2.scheduleUpdate();
		}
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
		isSuperAttack = true;
	}

	private float getSuperBulletPositionX(int id, CCPoint start, CCPoint end)
	{
		float num = Constants.getAngle2(position, end);
		float num2 = num * ((float)Math.PI / 180f);
		float num3 = (float)Math.Sin(num2) * 60f;
		return id switch
		{
			0 => start.x, 
			1 => start.x + num3, 
			_ => start.x - num3, 
		};
	}

	private float getSuperBulletPositionY(int id, CCPoint start, CCPoint end)
	{
		float num = Constants.getAngle2(position, end);
		float num2 = num * ((float)Math.PI / 180f);
		float num3 = (float)Math.Cos(num2) * 60f;
		return id switch
		{
			0 => start.y, 
			1 => start.y + num3, 
			_ => start.y - num3, 
		};
	}
}
