using System;
using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletRocket : Bullet
{
	private float xSpeed;

	private float ySpeed;

	private List<ToBeatObject> alreadyBeat;

	private List<ToBeatObject> alreadyBlast;

	private float flyAngle;

	private bool isSettingAngle;

	public new static BulletRocket create()
	{
		BulletRocket bulletRocket = new BulletRocket();
		bulletRocket.init();
		return bulletRocket;
	}

	public override bool init()
	{
		speed = Constants.tower_bullet_speed[12];
		sprite = null;
		target = null;
		attack = 0f;
		isSettingAngle = false;
		return true;
	}

	public void setStartEndPoint(CCPoint start, CCPoint tarPos)
	{
		startPoint = start;
		float num = Constants.getAngle2(startPoint, tarPos);
		float num2 = num * ((float)Math.PI / 180f);
		xSpeed = (float)(Math.Cos(num2) * (double)speed);
		ySpeed = (float)((0.0 - Math.Sin(num2)) * (double)speed);
		flyAngle = num;
		alreadyBeat = new List<ToBeatObject>();
		alreadyBlast = new List<ToBeatObject>();
	}

	public override void runToTarget()
	{
		if (!isSettingAngle)
		{
			isSettingAngle = true;
			sprite.rotation = flyAngle;
		}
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
				if (enemy == null || !enemy.isRunning || enemy.isDead || alreadyBeat.Contains(enemy))
				{
					continue;
				}
				CCPoint point = convertToNodeSpace(enemy.getTargetMiddlePosition());
				CCSize targetSize = enemy.getTargetSize();
				CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(point, targetSize);
				CCRect spriteRectBySizePosition2 = Constants.getSpriteRectBySizePosition(sprite.position, sprite.contentSize);
				if (CCRect.CCRectIntersetsRect(spriteRectBySizePosition, spriteRectBySizePosition2))
				{
					enemy.showHurtEffect(towerID, towerLevel);
					enemy.hurt(attack);
					alreadyBeat.Add(enemy);
					CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("tower_roket_blast_effect_0.png");
					cCSprite.position = new CCPoint(position.x, position.y);
					BattleScene.instance().addChild(cCSprite, zOrder);
					CCAnimation cCAnimation = CCAnimation.animation();
					for (int j = 0; j < 6; j++)
					{
						string pszName = "tower_roket_blast_effect_" + j + ".png";
						CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
						cCAnimation.addFrame(pFrame);
					}
					cCAnimation.setDelay(0.15f);
					CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
					CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeBulletBlast);
					CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
					cCSprite.runAction(action);
					break;
				}
			}
		}
		if (BattleScene.instance().currentLevelObject == null)
		{
			return;
		}
		for (int k = 0; k < BattleScene.instance().currentLevelObject.Count; k++)
		{
			GameMapObject gameMapObject = BattleScene.instance().currentLevelObject.ElementAt(k);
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

	public void removeBulletBlast(CCNode node)
	{
		_ = (CCSprite)node;
		for (int i = 0; i < BattleScene.instance().enemyArray.Count; i++)
		{
			Enemy enemy = BattleScene.instance().enemyArray.ElementAt(i);
			if (enemy != null && enemy.isRunning && !enemy.isDead && !alreadyBlast.Contains(enemy))
			{
				CCPoint point = convertToNodeSpace(enemy.getTargetMiddlePosition());
				CCSize targetSize = enemy.getTargetSize();
				CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(point, targetSize);
				CCRect spriteRectBySizePosition2 = Constants.getSpriteRectBySizePosition(sprite.position, sprite.contentSize);
				if (CCRect.CCRectIntersetsRect(spriteRectBySizePosition, spriteRectBySizePosition2))
				{
					enemy.hurt(attack * 0.3f);
					alreadyBlast.Add(enemy);
				}
			}
		}
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
