using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class Enemy : ToBeatObject
{
	private float moveSpeed;

	public int enemyID;

	private CCSpeed walkingAction;

	private bool isInShitEffectSlow;

	private bool isInSunFire;

	public bool isInSnowIce;

	public bool isInIceStarSlow;

	private bool isInDIzzy;

	private bool isInWeak;

	private float weakAddAttack;

	public float walkDis;

	public bool isBoss;

	private CCPoint lastPoint;

	private CCPoint thisPoint;

	private CCSprite shitE;

	private CCSprite starFireE;

	private CCSprite snowE;

	private CCSprite iceE;

	private CCSprite poisonE;

	private CCSprite dizzyE;

	private CCSprite transE;

	private CCSprite weakE;

	public float startPointX;

	public float startPointY;

	private int enemyDeadCash;

	public static Enemy create()
	{
		Enemy enemy = new Enemy();
		enemy.init();
		return enemy;
	}

	public override bool init()
	{
		base.init();
		sprite = null;
		type = 1;
		walkingAction = null;
		isInShitEffectSlow = false;
		isInSunFire = false;
		isInSnowIce = false;
		isInIceStarSlow = false;
		isInWeak = false;
		isInDIzzy = false;
		shitE = null;
		snowE = null;
		iceE = null;
		poisonE = null;
		dizzyE = null;
		weakE = null;
		return true;
	}

	public void createEnemy(int spriteID, int h, int m, int cash)
	{
		moveSpeed = m;
		maxHealth = h;
		currentHealth = maxHealth;
		enemyDeadCash = cash;
		enemyID = spriteID;
		isBoss = false;
		if (spriteID >= 100)
		{
			isBoss = true;
		}
		string pszSpriteFrameName = "enemy_" + spriteID + "_move_0.png";
		sprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		sprite.anchorPoint = new CCPoint(0.5f, 0.1f);
		addChild(sprite, 0);
		CCAnimation cCAnimation = CCAnimation.animation();
		int num = checkframeNum(spriteID);
		for (int i = 0; i < num; i++)
		{
			string pszName = "enemy_" + spriteID + "_move_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.15f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
		createLifeBar();
		walkDis = 0f;
		lastPoint = position;
		thisPoint = position;
		schedule(countWalkDis, 0.1f);
	}

	public void countWalkDis(float dt)
	{
		thisPoint = position;
		walkDis += CCPoint.Distance(thisPoint, lastPoint);
		lastPoint = thisPoint;
	}

	public void runInRoad()
	{
		List<CCPoint> list = BattleScene.instance().currentLevelPathArray.ElementAt(BattleScene.instance().currentWavePathId);
		List<CCFiniteTimeAction> list2 = new List<CCFiniteTimeAction>();
		for (int i = 1; i < list.Count; i++)
		{
			CCPoint cCPoint = list.ElementAt(i);
			CCPoint cCPoint2 = list.ElementAt(i - 1);
			if ((int)cCPoint.x == -1)
			{
				CCCallFunc item = CCCallFunc.actionWithTarget(this, spriteFlipX);
				list2.Add(item);
				continue;
			}
			float num = 0f;
			num = ((cCPoint2.x != -1f) ? CCPoint.Distance(cCPoint2, cCPoint) : CCPoint.Distance(list.ElementAt(i - 2), cCPoint));
			float duration = num / moveSpeed;
			CCMoveTo item2 = CCMoveTo.actionWithDuration(duration, list.ElementAt(i));
			list2.Add(item2);
		}
		CCCallFunc item3 = CCCallFunc.actionWithTarget(this, escape);
		list2.Add(item3);
		CCSequence action = (CCSequence)CCSequence.actionsWithArray(list2.ToArray());
		walkingAction = CCSpeed.actionWithAction(action, 1f);
		runAction(walkingAction);
	}

	public void escape()
	{
		BattleScene.instance().checkFishCrash(isBoss);
		removeEnemy();
	}

	public void removeEnemy()
	{
		isDead = true;
		if (isShowPointing)
		{
			BattleScene.instance().clearTarget();
		}
		schedule(delayRemove, 1.5f);
		visible = false;
		stopAllActions();
	}

	public void delayRemove(float dt)
	{
		unschedule(delayRemove);
		removeAllChildrenWithCleanup(cleanup: true);
		cleanup();
		BattleScene.instance().removeEnemy(this);
		BattleScene.instance().checkLoadNextWave();
	}

	public void spriteFlipX()
	{
		if (sprite.IsFlipX)
		{
			sprite.IsFlipX = false;
		}
		else
		{
			sprite.IsFlipX = true;
		}
	}

	public override void showHurtEffect(int towerID, int towerLevel)
	{
		base.showHurtEffect(towerID, towerLevel);
	}

	public override void showDebuff(int towerID, int towerLevel)
	{
		if (isDead)
		{
			return;
		}
		bool flag = true;
		if (enemyID == 20 || enemyID == 21 || enemyID == 107)
		{
			flag = false;
		}
		if (towerID == 2 && flag)
		{
			enemyBeShitDebuff(towerID, towerLevel);
			return;
		}
		if (towerID == 7 && flag)
		{
			enemyBeIceStarDebuff(towerLevel);
			return;
		}
		switch (towerID)
		{
		case 8:
			enemyBeBallDizzyDebuff(towerLevel);
			break;
		case 10:
			enemyBeStarFireDebuff(towerID, towerLevel);
			break;
		case 12:
			enemyBeUfoTransDebuff(0);
			break;
		case 16:
			enemyBeWeakDebuff(towerLevel);
			break;
		}
	}

	public void enemyBeWeakDebuff(int towerLevel)
	{
		weakAddAttack = 100f / (100f - TowerHip.towerHipDebuffReduce[towerLevel]);
		float interval = TowerHip.towerHipDebuffTime[towerLevel];
		if (walkingAction != null && !isDead)
		{
			schedule(setEnemyWeakResume, interval);
		}
		if (walkingAction != null && !isInWeak && !isDead)
		{
			isInWeak = true;
			weakE = CCSprite.spriteWithSpriteFrameName("tower_hippocampus_effect_0.png");
			weakE.anchorPoint = new CCPoint(0.5f, 0.1f);
			addChild(weakE, 5);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 3; i++)
			{
				string pszName = "tower_hippocampus_effect_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.2f);
			CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
			CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
			weakE.runAction(action2);
		}
	}

	private void enemyBeUfoTransDebuff(int towerLevel)
	{
		if (!isDead && walkingAction != null && !isDead)
		{
			walkingAction.speed = 0f;
			schedule(setEnemyTransBack, 0.5f);
		}
	}

	private void setEnemyTransBack(float dt)
	{
		unschedule(setEnemyTransBack);
		if (isDead)
		{
			return; // PC: murio mientras lo teletransportaban; no debe volver a andar por el camino
		}
		walkDis = 0f;
		stopAction(walkingAction);
		position = new CCPoint(startPointX, startPointY);
		sprite.IsFlipX = false;
		transE = CCSprite.spriteWithSpriteFrameName("enemy_trans_0.png");
		addChild(transE);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 4; i++)
		{
			string pszName = "enemy_trans_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.15f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeNode);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
		transE.runAction(action);
		runInRoad();
	}

	public void enemyBeShitDebuff(int towerId, int towerLevel)
	{
		if (isInSnowIce || isInDIzzy)
		{
			return;
		}
		float num = 1f - TowerShit.towerShitDebuffReduceSpeed[towerLevel] / 100f;
		float interval = TowerShit.towerShitDebuffLastTime[towerLevel];
		if (walkingAction != null && !isDead)
		{
			if (!(walkingAction.speed >= num))
			{
				return;
			}
			if (isInShitEffectSlow)
			{
				unschedule(setEnemySlowResume);
				setEnemySlowResume(0f);
			}
			if (isInIceStarSlow)
			{
				unschedule(setEnemyIceStarResume);
				setEnemyIceStarResume(0f);
			}
			walkingAction.speed = num;
			schedule(setEnemySlowResume, interval);
		}
		if (!isInShitEffectSlow && !isDead)
		{
			isInShitEffectSlow = true;
			shitE = CCSprite.spriteWithSpriteFrameName("tower_shit_effect_0.png");
			addChild(shitE, 5);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 2; i++)
			{
				string pszName = "tower_shit_effect_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.2f);
			CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
			CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
			shitE.runAction(action2);
		}
	}

	public void enemyBeStarFireDebuff(int towerId, int towerLevel)
	{
		if (!isDead)
		{
			if (starFireE != null)
			{
				starFireE.removeFromParentAndCleanup(cleanup: true);
				starFireE = null;
			}
			starFireE = CCSprite.spriteWithSpriteFrameName("tower_star_fire_0.png");
			addChild(starFireE, 5);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 4; i++)
			{
				string pszName = "tower_star_fire_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.25f);
			CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
			CCNode cCNode = CCNode.node();
			cCNode.userData = Constants.towerBaseAttack[towerId - 1][towerLevel];
			CCCallFuncO cCCallFuncO = CCCallFuncO.actionWithTarget(this, setEnemyStarFireDamage, cCNode);
			CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncO);
			CCRepeat cCRepeat = CCRepeat.actionWithAction(action, 12u);
			CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeStarFireEffect);
			CCSequence action2 = (CCSequence)CCSequence.actions(cCRepeat, cCCallFuncN);
			starFireE.runAction(action2);
		}
	}

	public void enemyBeSunFiretDebuff(int towerLevel)
	{
		if (!isInSunFire && !isDead)
		{
			isInSunFire = true;
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("tower_sun_effect_0.png");
			addChild(cCSprite, 5);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 6; i++)
			{
				string pszName = "tower_sun_effect_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.2f);
			CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
			CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeNode);
			CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
			cCSprite.runAction(action);
		}
	}

	public void enemyBeSnowDebuff(int towerLevel)
	{
		if (isInShitEffectSlow)
		{
			unschedule(setEnemySlowResume);
			setEnemySlowResume(0f);
		}
		if (isInIceStarSlow)
		{
			unschedule(setEnemyIceStarResume);
			setEnemyIceStarResume(0f);
		}
		if (isInDIzzy)
		{
			unschedule(setEnemyDizzyResume);
			setEnemyDizzyResume(0f);
		}
		if (isInSnowIce)
		{
			unschedule(setEnemySnowResume);
			setEnemySnowResume(0f);
		}
		if (!isDead)
		{
			isInSnowIce = true;
			snowE = CCSprite.spriteWithSpriteFrameName("tower_snow_blast_effect.png");
			addChild(snowE, 5);
			float interval = 1f;
			if (walkingAction != null && !isDead)
			{
				walkingAction.speed = 0f;
				schedule(setEnemySnowResume, interval);
			}
		}
	}

	public void enemyBeIceStarDebuff(int towerLevel)
	{
		if (isInSnowIce || isInDIzzy)
		{
			return;
		}
		float num = 1f - TowerIceStar.towerIceStarDebuffReduceSpeed[towerLevel] / 100f;
		float interval = TowerIceStar.towerIceStarDebuffLastTime[towerLevel];
		if (walkingAction.speed >= num)
		{
			if (isInShitEffectSlow)
			{
				unschedule(setEnemySlowResume);
				setEnemySlowResume(0f);
			}
			if (isInIceStarSlow)
			{
				unschedule(setEnemyIceStarResume);
				setEnemyIceStarResume(0f);
			}
			walkingAction.speed = num;
			schedule(setEnemyIceStarResume, interval);
			if (!isInIceStarSlow && !isDead)
			{
				isInIceStarSlow = true;
				iceE = CCSprite.spriteWithSpriteFrameName("tower_iceStar_effect_0.png");
				addChild(iceE, 5);
			}
		}
	}

	public void enemyBePoisonDebuff(int towerID, int towerLevel)
	{
		if (poisonE != null)
		{
			poisonE.removeFromParentAndCleanup(cleanup: true);
			poisonE = null;
		}
		poisonE = CCSprite.spriteWithSpriteFrameName("tower_pin_blast_0.png");
		poisonE.position = new CCPoint(0f, sprite.contentSize.height / 2f);
		addChild(poisonE, 5);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 4; i++)
		{
			string pszName = "tower_pin_blast_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.25f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCNode cCNode = CCNode.node();
		cCNode.userData = Constants.towerBaseAttack[towerID - 1][towerLevel];
		CCCallFuncO cCCallFuncO = CCCallFuncO.actionWithTarget(this, setEnemyPoisonDamage, cCNode);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncO);
		CCRepeat cCRepeat = CCRepeat.actionWithAction(action, 3u);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removePoisonEffect);
		CCSequence action2 = (CCSequence)CCSequence.actions(cCRepeat, cCCallFuncN);
		poisonE.runAction(action2);
	}

	public void enemyBeBallDizzyDebuff(int towerLevel)
	{
		if (isInShitEffectSlow)
		{
			unschedule(setEnemySlowResume);
			setEnemySlowResume(0f);
		}
		if (isInIceStarSlow)
		{
			unschedule(setEnemyIceStarResume);
			setEnemyIceStarResume(0f);
		}
		if (isInSnowIce)
		{
			unschedule(setEnemySnowResume);
			setEnemySnowResume(0f);
		}
		if (isInDIzzy)
		{
			unschedule(setEnemyDizzyResume);
			setEnemyDizzyResume(0f);
		}
		isInDIzzy = true;
		if (walkingAction != null && !isDead)
		{
			walkingAction.speed = 0f;
			schedule(setEnemyDizzyResume, TowerBall.towerBallDizzyTime);
		}
		dizzyE = CCSprite.spriteWithSpriteFrameName("tower_fish_dizzy_0.png");
		dizzyE.position = new CCPoint(0f, sprite.contentSize.height / 2f);
		addChild(dizzyE, 5);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 3; i++)
		{
			string pszName = "tower_fish_dizzy_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.15f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		dizzyE.runAction(action2);
	}

	public override void hurt(float damage)
	{
		if (!isDead)
		{
			if (isInWeak)
			{
				base.hurt(damage * weakAddAttack);
			}
			else
			{
				base.hurt(damage);
			}
			if (currentHealth == 0f)
			{
				M3AudioManager.shareInstance().playMonsterDeadEffect(Constants.getRandomInlimit(15));
				isDead = true;
				DemonDefencePC.VfxParticleSystem.OnEnemyDeath(this);
				BattleScene.instance().updateCashInfo();
				BattleScene.instance().createEnemyCloud(position.x, position.y, 0);
				BattleScene.instance().showGetCash(position.x, position.y, enemyDeadCash);
				BattleScene.instance().checkEnemyDropDiamond(new CCPoint(position.x, position.y));
				removeEnemy();
			}
		}
	}

	public void setEnemySlowResume(float dt)
	{
		unschedule(setEnemySlowResume);
		if (walkingAction != null && !isDead)
		{
			walkingAction.speed = 1f;
			isInShitEffectSlow = false;
			if (shitE != null && shitE.isRunning)
			{
				shitE.removeFromParentAndCleanup(cleanup: true);
				shitE = null;
			}
		}
	}

	private void setEnemyWeakResume(float dt)
	{
		if (walkingAction != null && !isDead)
		{
			isInWeak = false;
			if (weakE != null && weakE.isRunning)
			{
				weakE.removeFromParentAndCleanup(cleanup: true);
				weakE = null;
			}
		}
	}

	private void setEnemyIceStarResume(float dt)
	{
		if (walkingAction != null && !isDead)
		{
			walkingAction.speed = 1f;
			isInIceStarSlow = false;
			if (iceE != null && iceE.isRunning)
			{
				iceE.removeFromParentAndCleanup(cleanup: true);
				iceE = null;
			}
		}
	}

	public void setEnemySnowResume(float dt)
	{
		if (walkingAction != null && !isDead)
		{
			walkingAction.speed = 1f;
			isInSnowIce = false;
			if (snowE != null && snowE.isRunning)
			{
				snowE.removeFromParentAndCleanup(cleanup: true);
				snowE = null;
			}
		}
	}

	public void setEnemyDizzyResume(float dt)
	{
		if (walkingAction != null && !isDead)
		{
			walkingAction.speed = 1f;
			isInDIzzy = false;
			if (dizzyE != null && dizzyE.isRunning)
			{
				dizzyE.removeFromParentAndCleanup(cleanup: true);
				dizzyE = null;
			}
		}
	}

	public void setEnemyPoisonDamage(CCObject obj)
	{
		CCNode cCNode = (CCNode)obj;
		int num = (int)cCNode.userData;
		hurt(num);
	}

	public void setEnemyStarFireDamage(CCObject obj)
	{
		int num = (int)((CCNode)obj).userData;
		hurt((float)num * 0.25f);
	}

	public void removePoisonEffect(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
		poisonE = null;
	}

	public void removeStarFireEffect(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
		starFireE = null;
	}

	public void removeNode(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}

	public override void showPoint()
	{
		base.showPoint();
		CCNode childByTag = getChildByTag(6789);
		if (childByTag != null)
		{
			childByTag.position = new CCPoint(0f, sprite.contentSize.height * 0.25f);
		}
	}

	public int checkframeNum(int spriteId)
	{
		if (spriteId == 20 || spriteId == 21 || spriteId == 14 || spriteId == 15 || spriteId == 107 || spriteId == 108)
		{
			return 4;
		}
		return 2;
	}
}
