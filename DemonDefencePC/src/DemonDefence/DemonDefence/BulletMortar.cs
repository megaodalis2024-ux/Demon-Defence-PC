using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletMortar : Bullet
{
	public bool isSuper;

	public new static BulletMortar create()
	{
		BulletMortar bulletMortar = new BulletMortar();
		bulletMortar.init();
		return bulletMortar;
	}

	public override bool init()
	{
		speed = Constants.tower_bullet_speed[14];
		sprite = null;
		target = null;
		attack = 0f;
		return true;
	}

	public override void createSprite(int towerID, int towerLevel, float attackValue)
	{
		isSuper = false;
		base.createSprite(towerID, towerLevel, attackValue);
		CCRotateBy action = CCRotateBy.actionWithDuration(2f, 360f);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
	}

	public void createSuperBullet(int towerId, int towerLevel, float attack)
	{
		isSuper = true;
		towerID = towerId;
		speed = Constants.tower_bullet_speed[towerID - 1];
		base.towerLevel = towerLevel;
		base.attack = attack;
		sprite = CCSprite.spriteWithSpriteFrameName("tower_mortar_superBullet.png");
		addChild(sprite);
	}

	public override void update(float delay)
	{
		if (!(CCPoint.Distance(getMiddlePosition(), tarPos) <= (float)BattleScene.CELL_WIDTH * 0.5f))
		{
			return;
		}
		CCSprite cCSprite = null;
		if (isSuper)
		{
			cCSprite = CCSprite.spriteWithSpriteFrameName("tower_mortar_super_blast_0.png");
			cCSprite.position = new CCPoint(position.x, position.y);
			BattleScene.instance().addChild(cCSprite, BattleScene.zOrderEnemyAdjust + 1);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 4; i++)
			{
				string pszName = "tower_mortar_super_blast_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.15f);
			CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
			CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeMultStar);
			CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
			M3AudioManager.shareInstance().playBigSkill(10);
			cCSprite.runAction(action);
		}
		else
		{
			cCSprite = CCSprite.spriteWithSpriteFrameName("tower_mortar_bullet_blast_0.png");
			cCSprite.position = new CCPoint(position.x, position.y);
			BattleScene.instance().addChild(cCSprite, BattleScene.zOrderEnemyAdjust + 1);
			CCAnimation cCAnimation2 = CCAnimation.animation();
			for (int j = 0; j < 3; j++)
			{
				string pszName2 = "tower_mortar_bullet_blast_" + j + ".png";
				CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
				cCAnimation2.addFrame(pFrame2);
			}
			cCAnimation2.setDelay(0.15f);
			CCAnimate cCAnimate2 = CCAnimate.actionWithAnimation(cCAnimation2);
			CCCallFuncN cCCallFuncN2 = CCCallFuncN.actionWithTarget(this, removeMultStar);
			CCSequence action2 = (CCSequence)CCSequence.actions(cCAnimate2, cCCallFuncN2);
			cCSprite.runAction(action2);
		}
		float num = CCPoint.Distance(startPoint, tarPos);
		float num2 = 0f;
		num2 = ((!(num <= 350f)) ? ((num - 350f) / 100f + 1f) : (num / 350f));
		if (target != null && (object)target.GetType() == typeof(Enemy))
		{
			for (int k = 0; k < BattleScene.instance().enemyArray.Count; k++)
			{
				Enemy enemy = BattleScene.instance().enemyArray.ElementAt(k);
				if (enemy.isDead)
				{
					continue;
				}
				CCRect spriteRect = Constants.getSpriteRect(cCSprite);
				CCPoint targetMiddlePosition = enemy.getTargetMiddlePosition();
				CCSize targetSize = enemy.getTargetSize();
				CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(targetMiddlePosition, targetSize);
				if (CCRect.CCRectIntersetsRect(spriteRect, spriteRectBySizePosition))
				{
					enemy.showHurtEffect(towerID, towerLevel);
					if (isSuper)
					{
						enemy.hurt(attack * num2 * 3f);
					}
					else
					{
						enemy.hurt(attack * num2 * 2f);
					}
				}
			}
		}
		if (BattleScene.instance().shootTarget != null && BattleScene.instance().shootTarget.isRunning && (object)BattleScene.instance().shootTarget.GetType() == typeof(GameMapObject) && target != null && (object)target.GetType() == typeof(GameMapObject))
		{
			for (int l = 0; l < BattleScene.instance().currentLevelObject.Count; l++)
			{
				GameMapObject gameMapObject = BattleScene.instance().currentLevelObject.ElementAt(l);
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

	public void removeMultStar(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
