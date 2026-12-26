using System;
using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletLz : Bullet
{
	private float xSpeed;

	private float ySpeed;

	private List<ToBeatObject> alreadyBeat;

	public new static BulletLz create()
	{
		BulletLz bulletLz = new BulletLz();
		bulletLz.init();
		return bulletLz;
	}

	public override bool init()
	{
		speed = Constants.tower_bullet_speed[3];
		sprite = null;
		target = null;
		attack = 0f;
		return true;
	}

	public void setStartEndPoint(CCPoint start, CCPoint tarPos)
	{
		startPoint = start;
		float num = Constants.getAngle2(startPoint, tarPos);
		float num2 = num * ((float)Math.PI / 180f);
		xSpeed = (float)(Math.Cos(num2) * (double)speed);
		ySpeed = (float)((0.0 - Math.Sin(num2)) * (double)speed);
		alreadyBeat = new List<ToBeatObject>();
	}

	public void createSuperBullet(int towerID, int towerLevel, float attackValue)
	{
		base.towerID = towerID;
		speed = Constants.tower_bullet_speed[towerID - 1];
		base.towerLevel = towerLevel;
		attack = attackValue * 1.5f;
		sprite = CCSprite.spriteWithSpriteFrameName("tower_lz_super_bullet_0.png");
		addChild(sprite);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 2; i++)
		{
			string pszName = "tower_lz_super_bullet_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.15f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
		M3AudioManager.shareInstance().playBigSkill(4);
	}

	public override void runToTarget()
	{
		CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.5f, new CCPoint(xSpeed * 0.5f, ySpeed * 0.5f));
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, bulletMoveCallBack);
		CCSequence action = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFunc);
		runAction(action);
	}

	public override void bulletMoveCallBack()
	{
		runToTarget();
	}

	public override void update(float dt)
	{
		gameCount++;
		if (gameCount++ == 5)
		{
			BattleScene.instance().reorderChild(this, zOrder + 5000);
		}
		if (position.x < 0f || position.x > BattleScene.instance().screenSize.width || position.y < 0f || position.y > BattleScene.instance().screenSize.height)
		{
			unscheduleUpdate();
			alreadyBeat.Clear();
			removeFromParentAndCleanup(cleanup: true);
			return;
		}
		if (BattleScene.instance().enemyArray != null)
		{
			for (int i = 0; i < BattleScene.instance().enemyArray.Count; i++)
			{
				Enemy enemy = BattleScene.instance().enemyArray.ElementAt(i);
				if (enemy != null && enemy.isRunning && !enemy.isDead && !alreadyBeat.Contains(enemy))
				{
					CCPoint point = convertToNodeSpace(enemy.getTargetMiddlePosition());
					CCSize targetSize = enemy.getTargetSize();
					CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(point, targetSize);
					CCRect spriteRectBySizePosition2 = Constants.getSpriteRectBySizePosition(sprite.position, sprite.contentSize);
					if (CCRect.CCRectIntersetsRect(spriteRectBySizePosition, spriteRectBySizePosition2))
					{
						enemy.showHurtEffect(towerID, towerLevel);
						enemy.hurt(attack);
						alreadyBeat.Add(enemy);
						break;
					}
				}
			}
		}
		if (BattleScene.instance().currentLevelObject == null)
		{
			return;
		}
		for (int j = 0; j < BattleScene.instance().currentLevelObject.Count; j++)
		{
			GameMapObject gameMapObject = BattleScene.instance().currentLevelObject.ElementAt(j);
			if (gameMapObject == null || !gameMapObject.isRunning || alreadyBeat.Contains(gameMapObject))
			{
				continue;
			}
			CCPoint point2 = convertToNodeSpace(gameMapObject.getTargetMiddlePosition());
			CCSize targetSize2 = gameMapObject.getTargetSize();
			CCRect spriteRectBySizePosition3 = Constants.getSpriteRectBySizePosition(point2, targetSize2);
			if (CCRect.CCRectContainsPoint(spriteRectBySizePosition3, sprite.position))
			{
				gameMapObject.showHurtEffect(towerID, towerLevel);
				gameMapObject.hurt(attack);
				alreadyBeat.Add(gameMapObject);
				if (BattleScene.instance().shootTarget != null && BattleScene.instance().shootTarget.isRunning && gameMapObject.Equals(BattleScene.instance().shootTarget))
				{
					unscheduleUpdate();
					alreadyBeat.Clear();
					removeFromParentAndCleanup(cleanup: true);
				}
				break;
			}
		}
	}
}
