using cocos2d;

namespace DemonDefence;

internal class TowerHip : Tower
{
	private static float readyForSuperTime = 20f;

	private static int rewardGold = 50;

	private static int tag_ex_base = 1000;

	private static int tag_ex_inner = 1001;

	private static int sRewardTag = 1002;

	public static float[] towerHipDebuffReduce = new float[4] { 25f, 30f, 35f, 40f };

	public static float[] towerHipDebuffTime = new float[4] { 8f, 8f, 8f, 8f };

	public new static TowerHip create()
	{
		TowerHip towerHip = new TowerHip();
		towerHip.init();
		return towerHip;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 16;
		base.init();
		int num = DataTools.loadDataByKey(400 + towerID);
		float[] array = new float[4] { 25f, 30f, 35f, 40f };
		float[] array2 = new float[4] { 8f, 8f, 8f, 8f };
		for (int i = 0; i < 4; i++)
		{
			towerHipDebuffReduce[i] = array[i];
			towerHipDebuffTime[i] = array2[i] * (1f + (float)num * 0.2f);
		}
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
		ToBeatObject toBeat = (ToBeatObject)obj;
		BulletHip bulletHip = BulletHip.create();
		bulletHip.setStartEndPoint(position, toBeat, targetPos);
		bulletHip.createSprite(towerID, towerLevel, towerAttack);
		bulletHip.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletHip, zOrder - 1);
		bulletHip.runToTarget();
		bulletHip.scheduleUpdate();
		M3AudioManager.shareInstance().playTowerEffect(towerID);
	}

	public void superAttack()
	{
		removeChildByTag(tag_ex_base, cleanup: true);
		removeChildByTag(tag_ex_inner, cleanup: true);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("m1.png");
		addChild(cCSprite, 10, sRewardTag);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("", "GameImages/money_text", 13, 20, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		float x = cCSprite.contentSize.height * 2f / 5f;
		cCLabelAtlas.position = new CCPoint(x, cCSprite.contentSize.height / 2f);
		cCSprite.addChild(cCLabelAtlas);
		cCLabelAtlas.setString(rewardGold.ToString());
		CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.5f, new CCPoint(0f, BattleScene.CELL_HEIGHT));
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttackOver);
		CCSequence action = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFunc);
		cCSprite.runAction(action);
		BattleScene.currentCash += rewardGold;
		BattleScene.instance().updateCashInfo();
	}

	public override void fullLevelAction()
	{
		float y = (0f - sprite.contentSize.height) * 0.55f;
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

	private void timerForSuperAttack()
	{
		CCProgressFromTo cCProgressFromTo = CCProgressFromTo.actionWithDuration(readyForSuperTime, 0f, 100f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttack);
		CCSequence action = (CCSequence)CCSequence.actions(cCProgressFromTo, cCCallFunc);
		getChildByTag(tag_ex_inner).runAction(action);
	}

	private void superAttackOver()
	{
		removeChildByTag(sRewardTag, cleanup: true);
		fullLevelAction();
	}
}
