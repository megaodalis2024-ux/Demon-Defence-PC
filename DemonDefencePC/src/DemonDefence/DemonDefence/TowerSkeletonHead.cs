using cocos2d;

namespace DemonDefence;

internal class TowerSkeletonHead : Tower
{
	private int attackTimes;

	private int junxianLevel;

	public override bool init()
	{
		type = MapCell.TYPE_SPECIAL_TOWER;
		towerID = 21;
		attackTimes = 0;
		junxianLevel = DataTools.loadDataByKey(400 + towerID);
		base.init();
		return true;
	}

	public new static TowerSkeletonHead create()
	{
		TowerSkeletonHead towerSkeletonHead = new TowerSkeletonHead();
		towerSkeletonHead.init();
		return towerSkeletonHead;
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
		base.createBullet(o);
		M3AudioManager.shareInstance().playTowerEffect(towerID);
		attackTimes++;
		if (attackTimes == 5)
		{
			towerAttack += (junxianLevel + 2) * 2;
			attackTimes = 0;
		}
		CCLog.Log("attack: " + towerAttack);
	}
}
