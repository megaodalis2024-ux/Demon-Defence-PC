using System;
using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletLantern : Bullet
{
	private float xSpeed;

	private float ySpeed;

	private List<ToBeatObject> alreadyBeat;

	public new static BulletLantern create()
	{
		BulletLantern bulletLantern = new BulletLantern();
		bulletLantern.init();
		return bulletLantern;
	}

	public override bool init()
	{
		speed = Constants.tower_bullet_speed[16];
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
			if (gameMapObject != null && gameMapObject.isRunning && !alreadyBeat.Contains(gameMapObject))
			{
				CCPoint point2 = convertToNodeSpace(gameMapObject.getTargetMiddlePosition());
				CCSize targetSize2 = gameMapObject.getTargetSize();
				CCRect spriteRectBySizePosition3 = Constants.getSpriteRectBySizePosition(point2, targetSize2);
				if (CCRect.CCRectContainsPoint(spriteRectBySizePosition3, sprite.position))
				{
					gameMapObject.showHurtEffect(towerID, towerLevel);
					gameMapObject.hurt(attack);
					alreadyBeat.Add(gameMapObject);
					break;
				}
			}
		}
	}
}
