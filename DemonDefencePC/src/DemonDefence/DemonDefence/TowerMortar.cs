using cocos2d;

namespace DemonDefence;

internal class TowerMortar : TowerWithRotate
{
	private static int tag_ex_base = 1000;

	private static int tag_ex_inner = 1001;

	private bool checkAddPowerStart;

	private float superPercent;

	private static float attackAddPower = 5f;

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 15;
		towerRotateSpeed = 35f;
		base.init();
		return true;
	}

	public new static TowerMortar create()
	{
		TowerMortar towerMortar = new TowerMortar();
		towerMortar.init();
		return towerMortar;
	}

	public override void createBullet(CCObject o)
	{
		ToBeatObject toBeat = (ToBeatObject)o;
		M3AudioManager.shareInstance().playTowerEffect(towerID);
		if (checkAddPowerStart)
		{
			if (superPercent < 100f)
			{
				superPercent += attackAddPower;
				superPercent = ((superPercent > 100f) ? 100f : superPercent);
				timerForSuperAttack();
				BulletMortar bulletMortar = BulletMortar.create();
				bulletMortar.setStartEndPoint(position, toBeat, targetPos);
				bulletMortar.createSprite(towerID, towerLevel, towerAttack);
				bulletMortar.position = new CCPoint(position.x, position.y);
				BattleScene.instance().addChild(bulletMortar, zOrder - 1);
				bulletMortar.runToTarget();
				bulletMortar.scheduleUpdate();
			}
			else if (superPercent >= 100f)
			{
				superPercent = 0f;
				removeChildByTag(tag_ex_base, cleanup: true);
				removeChildByTag(tag_ex_inner, cleanup: true);
				BulletMortar bulletMortar2 = BulletMortar.create();
				bulletMortar2.setStartEndPoint(position, toBeat, targetPos);
				bulletMortar2.createSuperBullet(towerID, towerLevel, towerAttack);
				bulletMortar2.position = new CCPoint(position.x, position.y);
				BattleScene.instance().addChild(bulletMortar2, zOrder - 1);
				bulletMortar2.runToTarget();
				bulletMortar2.scheduleUpdate();
				fullLevelAction();
			}
		}
		else
		{
			BulletMortar bulletMortar3 = BulletMortar.create();
			bulletMortar3.setStartEndPoint(position, toBeat, targetPos);
			bulletMortar3.createSprite(towerID, towerLevel, towerAttack);
			bulletMortar3.position = new CCPoint(position.x, position.y);
			BattleScene.instance().addChild(bulletMortar3, zOrder - 1);
			bulletMortar3.runToTarget();
			bulletMortar3.scheduleUpdate();
		}
	}

	public override void fullLevelAction()
	{
		checkAddPowerStart = true;
		float y = (0f - sprite.contentSize.height) * 0.5f;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("outer.png");
		cCSprite.position = new CCPoint(0f, y);
		addChild(cCSprite, 0, tag_ex_base);
		CCProgressTimer cCProgressTimer = CCProgressTimer.progressWithFile("GameImages/inner");
		cCProgressTimer.Type = CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR;
		cCProgressTimer.Percentage = 0f;
		cCProgressTimer.position = new CCPoint(0f, y);
		addChild(cCProgressTimer, 1, tag_ex_inner);
	}

	private void timerForSuperAttack()
	{
		((CCProgressTimer)getChildByTag(tag_ex_inner)).Percentage = superPercent;
	}

	public override void getTowerAttackPower()
	{
		towerAttack = Constants.towerBaseAttack[towerID - 1][towerLevel];
		int num = DataTools.loadDataByKey(400 + towerID);
		towerAttack *= 1f + 0.15f * (float)num;
	}
}
