using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class BulletCuttle : Bullet
{
	private float xSpeed;

	private float ySpeed;

	private List<ToBeatObject> alreadyBeat;

	private bool isReach;

	public new static BulletCuttle create()
	{
		BulletCuttle bulletCuttle = new BulletCuttle();
		bulletCuttle.init();
		return bulletCuttle;
	}

	public override bool init()
	{
		speed = Constants.tower_bullet_speed[19];
		sprite = null;
		target = null;
		attack = 0f;
		alreadyBeat = new List<ToBeatObject>();
		return true;
	}

	public override void createSprite(int towerID, int towerLevel, float attackValue)
	{
		base.towerID = towerID;
		base.towerLevel = towerLevel;
		attack = attackValue;
		sprite = CCSprite.spriteWithSpriteFrameName("tower_cuttle_bullet_" + base.towerLevel + "_0.png");
		addChild(sprite);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < Constants.tower_bullet_frames[towerID - 1]; i++)
		{
			string pszName = "tower_cuttle_bullet_" + base.towerLevel + "_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.1f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
	}

	public override void update(float dt)
	{
		if (!(CCPoint.Distance(getMiddlePosition(), tarPos) <= (float)BattleScene.CELL_WIDTH * 0.5f))
		{
			return;
		}
		CCSprite cCSprite = null;
		CCSprite cCSprite2 = null;
		CCSprite cCSprite3 = null;
		CCSprite cCSprite4 = null;
		cCSprite = CCSprite.spriteWithSpriteFrameName("tower_cuttle_sp_0.png");
		cCSprite.rotation = 90f;
		cCSprite.position = new CCPoint(tarPos.x, tarPos.y + cCSprite.contentSize.width / 2f);
		BattleScene.instance().addChild(cCSprite, BattleScene.zOrderEnemyAdjust + 1);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 4; i++)
		{
			string pszName = "tower_cuttle_sp_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.15f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeLight);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
		cCSprite.runAction(action);
		cCSprite2 = CCSprite.spriteWithSpriteFrameName("tower_cuttle_sp_0.png");
		cCSprite2.rotation = 270f;
		cCSprite2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCSprite2.position = new CCPoint(tarPos.x, tarPos.y - cCSprite2.contentSize.width / 2f);
		BattleScene.instance().addChild(cCSprite2, BattleScene.zOrderEnemyAdjust + 1);
		CCAnimation cCAnimation2 = CCAnimation.animation();
		for (int j = 0; j < 4; j++)
		{
			string pszName2 = "tower_cuttle_sp_" + j + ".png";
			CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
			cCAnimation2.addFrame(pFrame2);
		}
		cCAnimation2.setDelay(0.15f);
		CCAnimate cCAnimate2 = CCAnimate.actionWithAnimation(cCAnimation2);
		CCCallFuncN cCCallFuncN2 = CCCallFuncN.actionWithTarget(this, removeLight);
		CCSequence action2 = (CCSequence)CCSequence.actions(cCAnimate2, cCCallFuncN2);
		cCSprite2.runAction(action2);
		cCSprite3 = CCSprite.spriteWithSpriteFrameName("tower_cuttle_sp_0.png");
		cCSprite3.rotation = 0f;
		cCSprite3.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCSprite3.position = new CCPoint(tarPos.x - cCSprite.contentSize.width / 2f, tarPos.y);
		BattleScene.instance().addChild(cCSprite3, BattleScene.zOrderEnemyAdjust + 1);
		CCAnimation cCAnimation3 = CCAnimation.animation();
		for (int k = 0; k < 4; k++)
		{
			string pszName3 = "tower_cuttle_sp_" + k + ".png";
			CCSpriteFrame pFrame3 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName3);
			cCAnimation3.addFrame(pFrame3);
		}
		cCAnimation3.setDelay(0.15f);
		CCAnimate cCAnimate3 = CCAnimate.actionWithAnimation(cCAnimation3);
		CCCallFuncN cCCallFuncN3 = CCCallFuncN.actionWithTarget(this, removeLight);
		CCSequence action3 = (CCSequence)CCSequence.actions(cCAnimate3, cCCallFuncN3);
		cCSprite3.runAction(action3);
		cCSprite4 = CCSprite.spriteWithSpriteFrameName("tower_cuttle_sp_0.png");
		cCSprite4.rotation = 180f;
		cCSprite4.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCSprite4.position = new CCPoint(tarPos.x + cCSprite.contentSize.width / 2f, tarPos.y);
		BattleScene.instance().addChild(cCSprite4, BattleScene.zOrderEnemyAdjust + 1);
		CCAnimation cCAnimation4 = CCAnimation.animation();
		for (int l = 0; l < 4; l++)
		{
			string pszName4 = "tower_cuttle_sp_" + l + ".png";
			CCSpriteFrame pFrame4 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName4);
			cCAnimation4.addFrame(pFrame4);
		}
		cCAnimation4.setDelay(0.15f);
		CCAnimate cCAnimate4 = CCAnimate.actionWithAnimation(cCAnimation4);
		CCCallFuncN cCCallFuncN4 = CCCallFuncN.actionWithTarget(this, removeLight);
		CCSequence action4 = (CCSequence)CCSequence.actions(cCAnimate4, cCCallFuncN4);
		cCSprite4.runAction(action4);
		CCRect spriteTextureRectRotate = getSpriteTextureRectRotate(cCSprite, isRotate: true);
		CCRect spriteTextureRectRotate2 = getSpriteTextureRectRotate(cCSprite2, isRotate: true);
		CCRect spriteTextureRectRotate3 = getSpriteTextureRectRotate(cCSprite3, isRotate: false);
		CCRect spriteTextureRectRotate4 = getSpriteTextureRectRotate(cCSprite4, isRotate: false);
		if (BattleScene.instance().enemyArray != null)
		{
			for (int m = 0; m < BattleScene.instance().enemyArray.Count; m++)
			{
				Enemy enemy = BattleScene.instance().enemyArray.ElementAt(m);
				if (enemy == null || enemy.isDead || !enemy.isRunning || alreadyBeat.Contains(enemy))
				{
					continue;
				}
				CCPoint targetMiddlePosition = enemy.getTargetMiddlePosition();
				CCSize targetSize = enemy.getTargetSize();
				CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(targetMiddlePosition, targetSize);
				if (CCRect.CCRectIntersetsRect(spriteTextureRectRotate, spriteRectBySizePosition) || CCRect.CCRectIntersetsRect(spriteTextureRectRotate2, spriteRectBySizePosition) || CCRect.CCRectIntersetsRect(spriteTextureRectRotate3, spriteRectBySizePosition) || CCRect.CCRectIntersetsRect(spriteTextureRectRotate4, spriteRectBySizePosition))
				{
					enemy.showHurtEffect(towerID, towerLevel);
					if (enemy.isInIceStarSlow || enemy.isInSnowIce)
					{
						enemy.hurt(attack * 0.4f);
					}
					else
					{
						enemy.hurt(attack);
					}
					alreadyBeat.Add(enemy);
				}
			}
		}
		if (BattleScene.instance().currentLevelObject != null)
		{
			for (int n = 0; n < BattleScene.instance().currentLevelObject.Count; n++)
			{
				GameMapObject gameMapObject = BattleScene.instance().currentLevelObject.ElementAt(n);
				if (gameMapObject != null && gameMapObject.isRunning && !alreadyBeat.Contains(gameMapObject))
				{
					CCPoint targetMiddlePosition2 = gameMapObject.getTargetMiddlePosition();
					CCSize targetSize2 = gameMapObject.getTargetSize();
					CCRect spriteRectBySizePosition2 = Constants.getSpriteRectBySizePosition(targetMiddlePosition2, targetSize2);
					if (CCRect.CCRectIntersetsRect(spriteTextureRectRotate, spriteRectBySizePosition2) || CCRect.CCRectIntersetsRect(spriteTextureRectRotate2, spriteRectBySizePosition2) || CCRect.CCRectIntersetsRect(spriteTextureRectRotate3, spriteRectBySizePosition2) || CCRect.CCRectIntersetsRect(spriteTextureRectRotate4, spriteRectBySizePosition2))
					{
						gameMapObject.showHurtEffect(towerID, towerLevel);
						gameMapObject.hurt(attack);
						alreadyBeat.Add(gameMapObject);
					}
				}
			}
		}
		removeFromParentAndCleanup(cleanup: true);
	}

	private CCRect getSpriteTextureRectRotate(CCSprite sprite, bool isRotate)
	{
		CCSize cCSize = (isRotate ? new CCSize(sprite.textureRect.size.height, sprite.textureRect.size.width) : sprite.textureRect.size);
		CCPoint cCPoint = sprite.anchorPoint;
		CCPoint cCPoint2 = new CCPoint(sprite.position.x - cCPoint.x * cCSize.width, sprite.position.y - cCPoint.y * cCSize.height);
		return new CCRect(cCPoint2.x, cCPoint2.y, cCSize.width, cCSize.height);
	}

	private void removeLight(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}
}
