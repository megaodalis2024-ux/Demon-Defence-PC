using cocos2d;

namespace DemonDefence;

internal class TowerMushRoom : Tower
{
	private const int tag_ex_base = 1000;

	private const int tag_ex_inner = 1001;

	private const float attackAddPower = 10f;

	public float baseAttack;

	public float superPercent;

	public float attackGrowthPercent;

	public bool checkAddPowerStart;

	public ToBeatObject lastTarget;

	public new static TowerMushRoom create()
	{
		TowerMushRoom towerMushRoom = new TowerMushRoom();
		towerMushRoom.init();
		return towerMushRoom;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 14;
		base.init();
		superPercent = 0f;
		baseAttack = Constants.towerBaseAttack[towerID - 1][3];
		int num = DataTools.loadDataByKey(400 + towerID);
		attackGrowthPercent = 0.25f + (float)num * 0.05f;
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
		base.createBullet(o);
		if (checkAddPowerStart)
		{
			if (CompareTarget((ToBeatObject)o))
			{
				if (superPercent < 100f)
				{
					superPercent += 10f;
					superPercent = ((superPercent > 100f) ? 100f : superPercent);
				}
				else if (superPercent >= 100f)
				{
					superPercent = 100f;
				}
			}
			else
			{
				superPercent = 0f;
			}
			towerAttack = baseAttack + superPercent / 10f * attackGrowthPercent * baseAttack;
			timerForSuperAttack();
		}
		M3AudioManager.shareInstance().playTowerEffect(towerID);
	}

	public override void fullLevelAction()
	{
		checkAddPowerStart = true;
		float y = (0f - sprite.contentSize.height) * 0.55f;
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

	public bool CompareTarget(ToBeatObject t)
	{
		if (lastTarget == null)
		{
			lastTarget = t;
			return false;
		}
		if (lastTarget != t)
		{
			lastTarget = null;
			lastTarget = t;
			return false;
		}
		return true;
	}
}
