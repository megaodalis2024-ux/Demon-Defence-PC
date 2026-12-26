using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class TowerEvil : Tower
{
	private ToBeatObject target;

	private int checkHurtEffect;

	private CCSprite towerEvilBullet;

	public override bool init()
	{
		type = MapCell.TYPE_SPECIAL_TOWER;
		towerID = 19;
		base.init();
		target = null;
		towerEvilBullet = null;
		checkHurtEffect = 0;
		return true;
	}

	public new static TowerEvil create()
	{
		TowerEvil towerEvil = new TowerEvil();
		towerEvil.init();
		return towerEvil;
	}

	private bool setTarget(ToBeatObject t)
	{
		if (target == null)
		{
			target = t;
			return true;
		}
		if (!target.Equals(t))
		{
			clearTarget();
			target = t;
			return true;
		}
		return false;
	}

	private void clearTarget()
	{
		target = null;
		checkHurtEffect = 0;
		unschedule(bulletCheckHurt);
		if (towerEvilBullet != null && towerEvilBullet.isRunning)
		{
			towerEvilBullet.stopAllActions();
			towerEvilBullet.removeFromParentAndCleanup(cleanup: true);
			towerEvilBullet = null;
		}
	}

	public new void checkAttack(float dt)
	{
		Enemy enemy = null;
		bool flag = false;
		if (BattleScene.instance().shootTarget != null && BattleScene.instance().shootTarget.isRunning && CCPoint.Distance(position, BattleScene.instance().shootTarget.getMinBeatPointByPoint(position)) <= attackRange)
		{
			attackLogic(BattleScene.instance().shootTarget);
		}
		else
		{
			if (BattleScene.instance().enemyArray == null)
			{
				return;
			}
			int num = -1;
			float num2 = 100000f;
			for (int i = 0; i < BattleScene.instance().enemyArray.Count; i++)
			{
				Enemy enemy2 = BattleScene.instance().enemyArray.ElementAt(i);
				if (!enemy2.isDead && enemy2.walkDis < num2)
				{
					num2 = enemy2.walkDis;
					num = i;
				}
			}
			if (num != -1)
			{
				flag = true;
				enemy = BattleScene.instance().enemyArray.ElementAt(num);
			}
			if (flag && enemy != null && enemy.isRunning)
			{
				attackLogic(enemy);
			}
			else
			{
				attackLogic(null);
			}
		}
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		if (enemy == null)
		{
			clearTarget();
			stopAllActions();
			sprite.stopAllActions();
			setFirstFrame();
		}
		else if (setTarget(enemy))
		{
			toFire(enemy);
		}
	}

	public void toFire(CCObject o)
	{
		sprite.stopAllActions();
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; (float)i < Constants.towerAttackFramesCount[towerID - 1]; i++)
		{
			string pszName = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		string pszName2 = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_" + 0 + ".png";
		CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
		cCAnimation.addFrame(pFrame2);
		cCAnimation.setDelay(0.1f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
		createBullet(1f);
	}

	private void createBullet(float f)
	{
		schedule(bulletCheckHurt, 0.05f);
	}

	private void bulletCheckHurt(float dt)
	{
		if (target != null && target.isRunning)
		{
			if (towerEvilBullet == null)
			{
				string pszSpriteFrameName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_0.png";
				towerEvilBullet = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
				CCAnimation cCAnimation = CCAnimation.animation();
				for (int i = 0; i < Constants.tower_bullet_frames[towerID - 1]; i++)
				{
					string pszName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_" + i + ".png";
					CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
					cCAnimation.addFrame(pFrame);
				}
				cCAnimation.setDelay(0.075f);
				CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
				CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
				towerEvilBullet.runAction(action2);
				towerEvilBullet.anchorPoint = new CCPoint(0f, 0.5f);
				towerEvilBullet.position = new CCPoint(position.x, position.y);
				BattleScene.instance().addChild(towerEvilBullet, zOrder + 1);
			}
			M3AudioManager.shareInstance().playTowerEffect(towerID);
			int angle = Constants.getAngle(towerEvilBullet.position, target.getTargetMiddlePosition());
			float num = CCPoint.Distance(towerEvilBullet.position, target.getTargetMiddlePosition());
			float num2 = num / towerEvilBullet.contentSize.width;
			towerEvilBullet.scaleX = num2;
			towerEvilBullet.scaleY = 0.7f;
			towerEvilBullet.rotation = angle;
			checkHurtEffect++;
			if (checkHurtEffect != Constants.tower_bullet_frames[towerID - 1])
			{
				return;
			}
			checkHurtEffect = 0;
			if (target.type == 1)
			{
				if (((Enemy)target).isBoss)
				{
					target.hurt(towerAttack / 10f);
				}
				else
				{
					target.hurt(((Enemy)target).maxHealth * 0.45f);
				}
			}
			else if (target.type == 2)
			{
				target.hurt(towerAttack / 10f);
			}
			clearTarget();
			stopAllActions();
			sprite.stopAllActions();
			setFirstFrame();
		}
		else
		{
			checkHurtEffect = 0;
			clearTarget();
			stopAllActions();
			sprite.stopAllActions();
			setFirstFrame();
		}
	}

	public new void getTowerAttackSpeed()
	{
		attackSpeed = Constants.towerBaseSpeed[towerID - 1][towerLevel];
		int num = DataTools.loadDataByKey(400 + towerID);
		attackSpeed -= (float)num * (attackSpeed * 0.1f);
	}

	public new void sell()
	{
		clearTarget();
	}
}
