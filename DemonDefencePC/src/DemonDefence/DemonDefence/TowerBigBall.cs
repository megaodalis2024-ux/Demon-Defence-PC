using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class TowerBigBall : Tower
{
	public static int tag_ex_base = 1000;

	public static int tag_ex_inner = 1001;

	public static float attackAddPower = 10f;

	private bool isSuper;

	public float superPercent;

	public bool checkAddPowerStart;

	public new static TowerBigBall create()
	{
		TowerBigBall towerBigBall = new TowerBigBall();
		towerBigBall.init();
		return towerBigBall;
	}

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 18;
		isSuper = false;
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

	private void timerForSuperAttack()
	{
		((CCProgressTimer)getChildByTag(tag_ex_inner)).Percentage = superPercent;
	}

	private void remove(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}

	public override void createBullet(CCObject o)
	{
		ToBeatObject toBeatObject = (ToBeatObject)o;
		CCSprite cCSprite = null;
		if (checkAddPowerStart)
		{
			if (superPercent < 100f)
			{
				isSuper = false;
				superPercent += attackAddPower;
				superPercent = ((superPercent > 100f) ? 100f : superPercent);
				timerForSuperAttack();
				string pszSpriteFrameName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_0.png";
				cCSprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
				CCAnimation cCAnimation = CCAnimation.animation();
				for (int i = 0; i < Constants.tower_bullet_frames[towerID - 1]; i++)
				{
					string pszName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_" + i + ".png";
					CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
					cCAnimation.addFrame(pFrame);
				}
				cCAnimation.setDelay(0.1f);
				CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
				CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, remove);
				CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
				cCSprite.runAction(action);
				cCSprite.scale = attackRange * 2f / 100f;
				addChild(cCSprite, BattleScene.zOrderEnemyAdjust + 1);
			}
			else if (superPercent >= 100f)
			{
				isSuper = true;
				superPercent = 0f;
				removeChildByTag(tag_ex_base, cleanup: true);
				removeChildByTag(tag_ex_inner, cleanup: true);
				string pszSpriteFrameName2 = Constants.getTowerNameById(towerID) + "_bullet_super_" + towerLevel + "_0.png";
				cCSprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName2);
				CCAnimation cCAnimation2 = CCAnimation.animation();
				for (int j = 0; j < Constants.tower_bullet_frames[towerID - 1]; j++)
				{
					string pszName2 = Constants.getTowerNameById(towerID) + "_bullet_super_" + towerLevel + "_" + j + ".png";
					CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
					cCAnimation2.addFrame(pFrame2);
				}
				cCAnimation2.setDelay(0.1f);
				CCAnimate cCAnimate2 = CCAnimate.actionWithAnimation(cCAnimation2);
				CCCallFuncN cCCallFuncN2 = CCCallFuncN.actionWithTarget(this, remove);
				CCSequence action2 = (CCSequence)CCSequence.actions(cCAnimate2, cCCallFuncN2);
				cCSprite.runAction(action2);
				cCSprite.scale = attackRange * 2f / 100f;
				addChild(cCSprite, BattleScene.zOrderEnemyAdjust + 1);
				fullLevelAction();
			}
		}
		else
		{
			string pszSpriteFrameName3 = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_0.png";
			cCSprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName3);
			CCAnimation cCAnimation3 = CCAnimation.animation();
			for (int k = 0; k < Constants.tower_bullet_frames[towerID - 1]; k++)
			{
				string pszName3 = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_" + k + ".png";
				CCSpriteFrame pFrame3 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName3);
				cCAnimation3.addFrame(pFrame3);
			}
			cCAnimation3.setDelay(0.1f);
			CCAnimate cCAnimate3 = CCAnimate.actionWithAnimation(cCAnimation3);
			CCCallFuncN cCCallFuncN3 = CCCallFuncN.actionWithTarget(this, remove);
			CCSequence action3 = (CCSequence)CCSequence.actions(cCAnimate3, cCCallFuncN3);
			cCSprite.runAction(action3);
			cCSprite.scale = attackRange * 2f / 100f;
			addChild(cCSprite, BattleScene.zOrderEnemyAdjust + 1);
		}
		for (int l = 0; l < BattleScene.instance().enemyArray.Count; l++)
		{
			Enemy enemy = BattleScene.instance().enemyArray.ElementAt(l);
			if (!enemy.isDead && CCPoint.Distance(new CCPoint(position.x, position.y), enemy.getMinBeatPointByPoint(new CCPoint(position.x, position.y))) <= attackRange)
			{
				enemy.showHurtEffect(towerID, towerLevel);
				float num = 1f;
				if (enemy.currentHealth < enemy.maxHealth * 0.3f)
				{
					num = 8f;
				}
				else if (enemy.currentHealth < enemy.maxHealth * 0.5f)
				{
					num = 4f;
				}
				else
				{
					num = ((!(enemy.currentHealth < enemy.maxHealth * 0.7f)) ? 1f : 2f);
				}
				if (isSuper)
				{
					num *= 2f;
				}
				enemy.hurt(towerAttack * num);
			}
		}
		if (BattleScene.instance().shootTarget != null && BattleScene.instance().shootTarget.isRunning && (object)BattleScene.instance().shootTarget.GetType() == typeof(GameMapObject) && toBeatObject != null && (object)toBeatObject.GetType() == typeof(GameMapObject))
		{
			for (int m = 0; m < BattleScene.instance().currentLevelObject.Count; m++)
			{
				GameMapObject gameMapObject = BattleScene.instance().currentLevelObject.ElementAt(m);
				if (CCPoint.Distance(new CCPoint(position.x, position.y), gameMapObject.getMinBeatPointByPoint(new CCPoint(position.x, position.y))) <= attackRange)
				{
					gameMapObject.showHurtEffect(towerID, towerLevel);
					gameMapObject.hurt(towerAttack);
				}
			}
		}
		M3AudioManager.shareInstance().playTowerEffect(towerID);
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

	public override void getTowerAttackRange()
	{
		attackRange = Constants.towerBaseRange[towerID - 1][towerLevel] * (float)BattleScene.CELL_WIDTH;
		int num = DataTools.loadDataByKey(400 + towerID);
		attackRange += (float)num * (attackRange * 0.1f);
	}
}
