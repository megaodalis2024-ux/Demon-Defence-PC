using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletIceStar : Bullet
{
	public override bool init()
	{
		speed = Constants.tower_bullet_speed[3];
		sprite = null;
		target = null;
		attack = 0f;
		return true;
	}

	public new static BulletIceStar create()
	{
		BulletIceStar bulletIceStar = new BulletIceStar();
		bulletIceStar.init();
		return bulletIceStar;
	}

	public override void createSprite(int towerID, int towerLevel, float attackValue)
	{
		base.createSprite(towerID, towerLevel, attackValue);
		CCRotateBy action = CCRotateBy.actionWithDuration(0.5f, 360f);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
	}

	public override void update(float delay)
	{
		gameCount++;
		if (gameCount++ == 5)
		{
			BattleScene.instance().reorderChild(this, zOrder + 5000);
		}
		if (!(CCPoint.Distance(getMiddlePosition(), tarPos) < (float)BattleScene.CELL_WIDTH * 0.75f))
		{
			return;
		}
		if (target != null && target.isRunning && !target.isDead)
		{
			target.showHurtEffect(towerID, towerLevel);
			target.showDebuff(towerID, towerLevel);
			target.hurt(attack);
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("tower_iceStar_blast_effect_0.png");
			cCSprite.position = new CCPoint(position.x, position.y);
			BattleScene.instance().addChild(cCSprite, zOrder);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 6; i++)
			{
				string pszName = "tower_iceStar_blast_effect_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.15f);
			CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
			CCFadeOut cCFadeOut = CCFadeOut.actionWithDuration(1f);
			CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeMultStar);
			CCSequence cCSequence = (CCSequence)CCSequence.actions(cCFadeOut, cCCallFuncN);
			CCRotateBy cCRotateBy = CCRotateBy.actionWithDuration(1f, 180f);
			CCSpawn action = (CCSpawn)CCSpawn.actions(cCAnimate, cCRotateBy, cCSequence);
			cCSprite.runAction(action);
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
						enemy.hurt(attack * 0.25f);
					}
				}
			}
		}
		removeFromParentAndCleanup(cleanup: true);
	}

	public void removeMultStar(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
