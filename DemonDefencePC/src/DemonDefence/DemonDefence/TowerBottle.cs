using cocos2d;

namespace DemonDefence;

internal class TowerBottle : TowerWithRotate
{
	public static int tag_ex_base = 1000;

	public static int tag_ex_inner = 1001;

	public static int tag_super_attack = 1002;

	public static uint superAttackLastTime = 3u;

	public static float attackAddPower = 5f;

	public bool checkAddPowerStart;

	public float superPercent;

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 1;
		base.init();
		target = null;
		towerRotateSpeed = 35f;
		checkAddPowerStart = false;
		superPercent = 0f;
		return true;
	}

	public new static TowerBottle create()
	{
		TowerBottle towerBottle = new TowerBottle();
		towerBottle.init();
		return towerBottle;
	}

	public override void createBullet(CCObject o)
	{
		base.createBullet(o);
		if (checkAddPowerStart)
		{
			if (superPercent < 100f)
			{
				superPercent += attackAddPower;
				superPercent = ((superPercent > 100f) ? 100f : superPercent);
				timerForSuperAttack();
			}
			else if (superPercent >= 100f)
			{
				superPercent = 0f;
				checkAddPowerStart = false;
				superAttack();
			}
		}
		M3AudioManager.shareInstance().playTowerEffect(towerID);
	}

	private void superAttack()
	{
		removeChildByTag(tag_ex_base, cleanup: true);
		removeChildByTag(tag_ex_inner, cleanup: true);
		attackSpeed /= 4f;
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
		CCRepeat cCRepeat = CCRepeat.actionWithAction(action, superAttackLastTime * 2);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttackOver);
		CCSequence action2 = (CCSequence)CCSequence.actions(cCRepeat, cCCallFunc);
		cCSprite.runAction(action2);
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

	private void superAttackOver()
	{
		removeChildByTag(tag_super_attack, cleanup: true);
		attackSpeed *= 4f;
		restartCheckAttack();
		fullLevelAction();
	}

	public override void getTowerAttackPower()
	{
		towerAttack = Constants.towerBaseAttack[towerID - 1][towerLevel];
		int num = DataTools.loadDataByKey(400 + towerID);
		towerAttack *= 1f + 0.2f * (float)num;
	}
}
