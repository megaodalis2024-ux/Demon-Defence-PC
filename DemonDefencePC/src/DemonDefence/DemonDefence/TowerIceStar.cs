using cocos2d;

namespace DemonDefence;

internal class TowerIceStar : Tower
{
	public static float readyForSuperTime = 15f;

	public static int rewardGold = 20;

	public static int tag_ex_base = 1000;

	public static int tag_ex_inner = 1001;

	public static int sRewardTag = 1002;

	public static float[] towerIceStarDebuffReduceSpeed = new float[4] { 30f, 40f, 50f, 60f };

	public static float[] towerIceStarDebuffLastTime = new float[4] { 2f, 3f, 4f, 5f };

	public new static TowerIceStar create()
	{
		TowerIceStar towerIceStar = new TowerIceStar();
		towerIceStar.init();
		return towerIceStar;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 7;
		base.init();
		int num = DataTools.loadDataByKey(400 + towerID);
		float[] array = new float[4] { 30f, 40f, 50f, 60f };
		float[] array2 = new float[4] { 2f, 3f, 4f, 5f };
		for (int i = 0; i < 4; i++)
		{
			towerIceStarDebuffReduceSpeed[i] = array[i] + (float)(num * 3);
			towerIceStarDebuffLastTime[i] = array2[i] + array2[i] * ((float)num * 0.1f);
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
		BulletIceStar bulletIceStar = BulletIceStar.create();
		bulletIceStar.setStartEndPoint(position, toBeat, targetPos);
		bulletIceStar.createSprite(towerID, towerLevel, towerAttack);
		bulletIceStar.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletIceStar, zOrder - 1);
		bulletIceStar.runToTarget();
		bulletIceStar.scheduleUpdate();
		M3AudioManager.shareInstance().playTowerEffect(towerID);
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
		CCProgressFromTo cCProgressFromTo = CCProgressFromTo.actionWithDuration(readyForSuperTime, 0f, 100f);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, superAttack);
		CCSequence action = (CCSequence)CCSequence.actions(cCProgressFromTo, cCCallFunc);
		cCProgressTimer.runAction(action);
	}

	public void superAttack()
	{
		removeChildByTag(tag_ex_base, cleanup: true);
		removeChildByTag(tag_ex_inner, cleanup: true);
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("m1.png");
		addChild(cCSprite, 10, sRewardTag);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("", "GameImages/money_text", 13, 20, '0');
		cCLabelAtlas.anchorPoint = new CCPoint(0f, 0.5f);
		float x = cCSprite.contentSize.height * 0.4f;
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

	private void superAttackOver()
	{
		removeChildByTag(sRewardTag, cleanup: true);
		fullLevelAction();
	}
}
