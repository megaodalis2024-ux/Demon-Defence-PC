using cocos2d;

namespace DemonDefence;

internal class TowerSnipe : Tower
{
	private const float superAttack = 10f;

	public new static TowerSnipe create()
	{
		TowerSnipe towerSnipe = new TowerSnipe();
		towerSnipe.init();
		return towerSnipe;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 4;
		base.init();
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

	public override void createBullet(CCObject o)
	{
		M3AudioManager.shareInstance().playTowerEffect(towerID);
		ToBeatObject toBeat = (ToBeatObject)o;
		BulletSnipe bulletSnipe = BulletSnipe.create();
		bulletSnipe.setStartEndPoint(position, toBeat, targetPos);
		if (towerLevel == Constants.TOWER_MAXLEVEL && Constants.isLucky(10f))
		{
			bulletSnipe.createSuperBullet(towerID, towerLevel, towerAttack);
			M3AudioManager.shareInstance().playBigSkill(towerID);
		}
		else
		{
			bulletSnipe.createSprite(towerID, towerLevel, towerAttack);
		}
		bulletSnipe.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletSnipe, zOrder - 1);
		bulletSnipe.runToTarget();
		bulletSnipe.scheduleUpdate();
	}

	public override void getTowerAttackSpeed()
	{
		attackSpeed = Constants.towerBaseSpeed[towerID - 1][towerLevel];
		int num = DataTools.loadDataByKey(400 + towerID);
		attackSpeed -= (float)num * 0.1f;
	}
}
