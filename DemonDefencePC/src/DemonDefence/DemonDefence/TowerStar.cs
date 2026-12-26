using cocos2d;

namespace DemonDefence;

internal class TowerStar : Tower
{
	private const int tag_ex_base = 1000;

	private const int tag_ex_inner = 1001;

	private const float attackAddPower = 6.6666665f;

	public float superPercent;

	public bool checkAddPowerStart;

	public new static TowerStar create()
	{
		TowerStar towerStar = new TowerStar();
		towerStar.init();
		return towerStar;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 10;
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

	public override void createBullet(CCObject obj)
	{
		ToBeatObject toBeat = (ToBeatObject)obj;
		if (checkAddPowerStart)
		{
			if (superPercent < 100f)
			{
				superPercent += 6.6666665f;
				superPercent = ((superPercent > 100f) ? 100f : superPercent);
				timerForSuperAttack();
				BulletStar bulletStar = BulletStar.create();
				bulletStar.setStartEndPoint(position, toBeat, targetPos);
				bulletStar.createSprite(towerID, towerLevel, towerAttack);
				bulletStar.position = new CCPoint(position.x, position.y);
				BattleScene.instance().addChild(bulletStar, zOrder - 1);
				bulletStar.runToTarget();
				bulletStar.scheduleUpdate();
			}
			else if (superPercent >= 100f)
			{
				superPercent = 0f;
				removeChildByTag(1000, cleanup: true);
				removeChildByTag(1001, cleanup: true);
				BulletStar bulletStar2 = BulletStar.create();
				bulletStar2.setStartEndPoint(position, toBeat, targetPos);
				bulletStar2.createSuperBullet(towerID, towerLevel, towerAttack);
				bulletStar2.position = new CCPoint(position.x, position.y);
				BattleScene.instance().addChild(bulletStar2, zOrder - 1);
				bulletStar2.runToTarget();
				bulletStar2.scheduleUpdate();
				fullLevelAction();
			}
		}
		else
		{
			BulletStar bulletStar3 = BulletStar.create();
			bulletStar3.setStartEndPoint(position, toBeat, targetPos);
			bulletStar3.createSprite(towerID, towerLevel, towerAttack);
			bulletStar3.position = new CCPoint(position.x, position.y);
			BattleScene.instance().addChild(bulletStar3, zOrder - 1);
			bulletStar3.runToTarget();
			bulletStar3.scheduleUpdate();
		}
		M3AudioManager.shareInstance().playTowerEffect(towerID);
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

	private void timerForSuperAttack()
	{
		((CCProgressTimer)getChildByTag(1001)).Percentage = superPercent;
	}
}
