using System;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletArrow : Bullet
{
	private bool superBullet;

	private float xSpeed;

	private float ySpeed;

	private float bulletAngle;

	public new static BulletArrow create()
	{
		BulletArrow bulletArrow = new BulletArrow();
		bulletArrow.init();
		return bulletArrow;
	}

	public override bool init()
	{
		speed = Constants.tower_bullet_speed[5];
		sprite = null;
		target = null;
		attack = 0f;
		superBullet = false;
		return true;
	}

	public void setStartEndPoint(int index, int level, CCPoint start, CCPoint tarPos)
	{
		float num = 18f;
		float num2 = Constants.getAngle2(start, tarPos);
		float num3 = ((level % 2 != 0) ? (num2 + num + (float)(level / 2) * num) : (num2 + (float)(level / 2) * num + num / 2f));
		bulletAngle = num3 - (float)index * num;
		float num4 = bulletAngle * ((float)Math.PI / 180f);
		xSpeed = (float)(Math.Cos(num4) * (double)speed);
		ySpeed = (float)((0.0 - Math.Sin(num4)) * (double)speed);
	}

	public override void createSprite(int towerID, int towerLevel, float attack)
	{
		superBullet = false;
		base.createSprite(towerID, towerLevel, attack);
		CCRotateBy action = CCRotateBy.actionWithDuration(0.5f, 360f);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
	}

	public void createSuper(int towerID, int towerLevel, float attackValue, CCPoint startPos, CCPoint tarPos)
	{
		superBullet = true;
		float num = Constants.getAngle2(startPos, tarPos);
		float num2 = num * ((float)Math.PI / 180f);
		xSpeed = (float)(Math.Cos(num2) * (double)speed);
		ySpeed = (float)((0.0 - Math.Sin(num2)) * (double)speed);
		base.towerID = towerID;
		speed = Constants.tower_bullet_speed[towerID - 1];
		base.towerLevel = towerLevel;
		attack = attackValue * 0.15f;
		sprite = CCSprite.spriteWithSpriteFrameName("tower_arrow_super_bullet_0.png");
		sprite.rotation = num;
		addChild(sprite);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 2; i++)
		{
			string pszName = "tower_arrow_super_bullet_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.2f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
	}

	public override void runToTarget()
	{
		CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.5f, new CCPoint(xSpeed * 0.5f, ySpeed * 0.5f));
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, runToTarget);
		CCSequence action = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFunc);
		runAction(action);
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
			removeFromParentAndCleanup(cleanup: true);
			return;
		}
		if (BattleScene.instance().enemyArray != null)
		{
			for (int i = 0; i < BattleScene.instance().enemyArray.Count; i++)
			{
				Enemy enemy = BattleScene.instance().enemyArray.ElementAt(i);
				if (enemy == null || enemy.isDead || !enemy.isRunning)
				{
					continue;
				}
				CCPoint point = convertToNodeSpace(enemy.getTargetMiddlePosition());
				CCSize targetSize = enemy.getTargetSize();
				CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(point, targetSize);
				CCRect spriteRectBySizePosition2 = Constants.getSpriteRectBySizePosition(sprite.position, sprite.contentSize);
				if (CCRect.CCRectIntersetsRect(spriteRectBySizePosition2, spriteRectBySizePosition))
				{
					enemy.showHurtEffect(towerID, towerLevel);
					enemy.hurt(attack);
					if (!superBullet)
					{
						unscheduleUpdate();
						BattleScene.instance().removeChild(this, cleanup: true);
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
			if (gameMapObject == null || !gameMapObject.isRunning)
			{
				continue;
			}
			CCPoint point2 = convertToNodeSpace(gameMapObject.getTargetMiddlePosition());
			CCSize targetSize2 = gameMapObject.getTargetSize();
			CCRect spriteRectBySizePosition3 = Constants.getSpriteRectBySizePosition(point2, targetSize2);
			CCRect spriteRectBySizePosition4 = Constants.getSpriteRectBySizePosition(sprite.position, sprite.contentSize);
			if (CCRect.CCRectIntersetsRect(spriteRectBySizePosition4, spriteRectBySizePosition3))
			{
				gameMapObject.showHurtEffect(towerID, towerLevel);
				gameMapObject.hurt(attack);
				if (!superBullet)
				{
					unscheduleUpdate();
					BattleScene.instance().removeChild(this, cleanup: true);
					break;
				}
			}
		}
	}
}
