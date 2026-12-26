using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletHip : Bullet
{
	public new static BulletHip create()
	{
		BulletHip bulletHip = new BulletHip();
		bulletHip.init();
		return bulletHip;
	}

	public override bool init()
	{
		speed = Constants.tower_bullet_speed[15];
		sprite = null;
		target = null;
		attack = 0f;
		return true;
	}

	public override void update(float dt)
	{
		if (!(CCPoint.Distance(getMiddlePosition(), tarPos) < (float)BattleScene.CELL_WIDTH * 0.75f))
		{
			return;
		}
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("tower_hippocampus_blast_effect_0.png");
		cCSprite.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(cCSprite, BattleScene.zOrderEnemyAdjust + 1);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 3; i++)
		{
			string pszName = "tower_hippocampus_blast_effect_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.15f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeBulletHip);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
		cCSprite.runAction(action);
		if (target != null && (object)target.GetType() == typeof(Enemy))
		{
			for (int j = 0; j < BattleScene.instance().enemyArray.Count; j++)
			{
				Enemy enemy = BattleScene.instance().enemyArray.ElementAt(j);
				if (!enemy.isDead)
				{
					CCRect spriteRect = Constants.getSpriteRect(cCSprite);
					CCPoint targetMiddlePosition = enemy.getTargetMiddlePosition();
					CCSize targetSize = enemy.getTargetSize();
					CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(targetMiddlePosition, targetSize);
					if (CCRect.CCRectIntersetsRect(spriteRect, spriteRectBySizePosition))
					{
						enemy.showHurtEffect(towerID, towerLevel);
						enemy.showDebuff(towerID, towerLevel);
						enemy.hurt(attack);
					}
				}
			}
		}
		if (BattleScene.instance().shootTarget != null && BattleScene.instance().shootTarget.isRunning && (object)BattleScene.instance().shootTarget.GetType() == typeof(GameMapObject) && target != null && (object)target.GetType() == typeof(GameMapObject))
		{
			for (int k = 0; k < BattleScene.instance().currentLevelObject.Count; k++)
			{
				GameMapObject gameMapObject = BattleScene.instance().currentLevelObject.ElementAt(k);
				CCRect spriteRect2 = Constants.getSpriteRect(cCSprite);
				CCPoint targetMiddlePosition2 = gameMapObject.getTargetMiddlePosition();
				CCSize targetSize2 = gameMapObject.getTargetSize();
				CCRect spriteRectBySizePosition2 = Constants.getSpriteRectBySizePosition(targetMiddlePosition2, targetSize2);
				if (CCRect.CCRectIntersetsRect(spriteRect2, spriteRectBySizePosition2))
				{
					gameMapObject.showHurtEffect(towerID, towerLevel);
					gameMapObject.hurt(attack);
				}
			}
		}
		removeFromParentAndCleanup(cleanup: true);
	}

	private void removeBulletHip(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
