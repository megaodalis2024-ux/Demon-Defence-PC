using System.Collections.Generic;
using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class Tower : MapCell
{
	public static int effectTag = 2000;

	public static int updateTag = 3000;

	public static int effect_addAttack = 0;

	public static int effect_addSpeed = 1;

	public static int effect_addRange = 2;

	public int towerID;

	public int towerLevel;

	public float attackSpeed;

	public float attackRange;

	public float towerAttack;

	public CCSprite sprite;

	public CCSprite range;

	public CCSprite towerBase;

	public CCSpriteFrame firstFrame;

	public CCSprite updateAbel;

	public CCPoint targetPos;

	private bool isTAAEffect;

	private List<int> effectList;

	public override bool init()
	{
		range = null;
		sprite = null;
		towerLevel = 0;
		firstFrame = null;
		updateAbel = null;
		getTowerAttackPower();
		getTowerAttackRange();
		getTowerAttackSpeed();
		effectList = new List<int>();
		return true;
	}

	public virtual void createSprite(int id)
	{
		base.createSprite();
		towerID = id;
		range = CCSprite.spriteWithSpriteFrameName("range.png");
		range.visible = false;
		addChild(range, 0);
		string text = Constants.getTowerNameById(id) + "_0_0.png";
		sprite = CCSprite.spriteWithSpriteFrameName(text);
		addChild(sprite, 5);
		firstFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(text);
		string pszSpriteFrameName = Constants.getTowerNameById(id) + "_base_0.png";
		towerBase = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		addChild(towerBase, 4);
		listenEffect();
	}

	public void checkAroundEffectTower(int index)
	{
		if (index % 12 != 0)
		{
			int num = checkAroundTowerType(index - 1);
			if (num != -1)
			{
				addEffect(num);
			}
		}
		if (index % 12 != 11)
		{
			int num2 = checkAroundTowerType(index + 1);
			if (num2 != -1)
			{
				addEffect(num2);
			}
		}
		if (index / 12 != 1)
		{
			int num3 = checkAroundTowerType(index - 12);
			if (num3 != -1)
			{
				addEffect(num3);
			}
		}
		if (index / 12 != 7)
		{
			int num4 = checkAroundTowerType(index + 12);
			if (num4 != -1)
			{
				addEffect(num4);
			}
		}
	}

	public int checkAroundTowerType(int index)
	{
		// PC: en la fila superior e inferior falta un vecino; pedirlo cerraba el juego al construir ahi.
		if (index < 0 || index >= BattleScene.instance().tileStus.Count)
		{
			return -1;
		}
		MapCell mapCell = BattleScene.instance().tileStus.ElementAt(index);
		if (mapCell.type == MapCell.TYPE_SPECIAL_TOWER)
		{
			Tower tower = (Tower)mapCell;
			if (tower.towerID == 5)
			{
				TowerAddAttack towerAddAttack = (TowerAddAttack)mapCell;
				return towerAddAttack.effectID;
			}
		}
		return -1;
	}

	public override void showWhatToDo()
	{
		base.showWhatToDo();
		range.scale = (1f + (attackRange - 100f) / 100f) * 1.25f;
		range.visible = true;
	}

	public override void hideWhatToDo()
	{
		base.hideWhatToDo();
		range.visible = false;
	}

	public virtual void checkAttackStart()
	{
		schedule(checkAttack, attackSpeed);
	}

	public virtual void restartCheckAttack()
	{
		unschedule(checkAttack);
		checkAttackStart();
	}

	public void checkAttack(float dt)
	{
		Enemy enemy = null;
		bool flag = false;
		if (towerID == 17)
		{
			attackLogic(null);
		}
		else if (BattleScene.instance().shootTarget != null && BattleScene.instance().shootTarget.isRunning && ((towerID != 12 && towerID != 15) || BattleScene.instance().shootTarget.type == 1) && CCPoint.Distance(position, BattleScene.instance().shootTarget.getMinBeatPointByPoint(position)) <= attackRange)
		{
			attackLogic(BattleScene.instance().shootTarget);
		}
		else
		{
			if (BattleScene.instance().enemyArray == null)
			{
				return;
			}
			for (int i = 0; i < BattleScene.instance().enemyArray.Count; i++)
			{
				Enemy enemy2 = BattleScene.instance().enemyArray.ElementAt(i);
				if (!enemy2.isDead && CCPoint.Distance(position, enemy2.getMinBeatPointByPoint(position)) <= attackRange)
				{
					flag = true;
					enemy = enemy2;
					break;
				}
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

	public void setFirstFrame()
	{
		if (firstFrame != null)
		{
			sprite.DisplayFrame = firstFrame;
		}
	}

	public virtual void toFire(CCObject o, CCPoint tpos)
	{
		ToBeatObject pObject = (ToBeatObject)o;
		targetPos = tpos;
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; (float)i < Constants.towerAttackFramesCount[towerID - 1]; i++)
		{
			string pszName = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		string pszName2 = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_0.png";
		CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
		cCAnimation.addFrame(pFrame2);
		cCAnimation.setDelay(0.075f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFuncO cCCallFuncO = CCCallFuncO.actionWithTarget(this, createBullet, pObject);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncO);
		sprite.runAction(action);
	}

	public virtual void createBullet(CCObject o)
	{
		ToBeatObject toBeat = (ToBeatObject)o;
		Bullet bullet = Bullet.create();
		bullet.setStartEndPoint(position, toBeat, targetPos);
		bullet.createSprite(towerID, towerLevel, towerAttack);
		bullet.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bullet, zOrder - 1);
		bullet.runToTarget();
		bullet.scheduleUpdate();
	}

	public virtual void towerUpdate()
	{
		M3AudioManager.shareInstance().playSound(6);
		sprite.stopAllActions();
		if (towerLevel < Constants.TOWER_MAXLEVEL)
		{
			towerLevel++;
			getTowerAttackPower();
			getTowerAttackRange();
			getTowerAttackSpeed();
			string pszName = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_0.png";
			sprite.DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			firstFrame = null;
			firstFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			BattleScene.currentCash -= Constants.towerPrice[towerID - 1][towerLevel * 2];
			BattleScene.instance().updateCashInfo();
			if (towerLevel == Constants.TOWER_MAXLEVEL)
			{
				fullLevelAction();
			}
			checkEffect();
		}
		restartCheckAttack();
	}

	public void initTowerLevel(int level)
	{
		if (level <= Constants.TOWER_MAXLEVEL)
		{
			towerLevel = level;
			getTowerAttackPower();
			getTowerAttackRange();
			getTowerAttackSpeed();
			string pszName = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_0.png";
			sprite.DisplayFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			firstFrame = null;
			firstFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			if (towerLevel == Constants.TOWER_MAXLEVEL)
			{
				fullLevelAction();
			}
		}
	}

	public void addEffect(int effectID)
	{
		effectList.Add(effectID);
		checkEffect();
	}

	public void checkEffect()
	{
		getTowerAttackPower();
		getTowerAttackRange();
		getTowerAttackSpeed();
		bool flag = false;
		for (int i = 0; i < effectList.Count; i++)
		{
			int num = effectList.ElementAt(i);
			if (num == effect_addAttack)
			{
				flag = true;
			}
			else if (num != effect_addRange)
			{
				_ = effect_addSpeed;
			}
		}
		if (flag)
		{
			towerAttack *= TowerAddAttack.towerAddAttackAddAttackValue;
		}
	}

	public void removeEffect(int effectID)
	{
		for (int i = 0; i < effectList.Count; i++)
		{
			int num = effectList.ElementAt(i);
			if (num == effectID)
			{
				effectList.RemoveAt(i);
				break;
			}
		}
		checkEffect();
	}

	public void listenEffect()
	{
		int count = effectList.Count;
		if (count > 0)
		{
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("effect_0.png");
			cCSprite.visible = false;
			addChild(cCSprite, 20, effectTag);
			List<CCFiniteTimeAction> list = new List<CCFiniteTimeAction>();
			for (int i = 0; i < count; i++)
			{
				CCAnimation cCAnimation = CCAnimation.animation();
				int num = effectList.ElementAt(i);
				string pszName = "effect_" + num + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
				cCAnimation.setDelay(0.25f);
				CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
				CCFadeIn cCFadeIn = CCFadeIn.actionWithDuration(0.75f);
				CCFadeOut cCFadeOut = CCFadeOut.actionWithDuration(0.75f);
				CCSequence item = (CCSequence)CCSequence.actions(cCFadeIn, cCAnimate, cCFadeOut);
				list.Add(item);
			}
			CCCallFunc item2 = CCCallFunc.actionWithTarget(this, playEffectCallback);
			list.Add(item2);
			CCSequence action = (CCSequence)CCSequence.actionsWithArray(list.ToArray());
			cCSprite.runAction(action);
			cCSprite.visible = true;
		}
		else
		{
			schedule(playEffectCallBack, 0.25f);
		}
	}

	public void playEffectCallback()
	{
		playEffectCallBack(0f);
	}

	public void playEffectCallBack(float dt)
	{
		if (getChildByTag(effectTag) != null)
		{
			removeChildByTag(effectTag, cleanup: true);
		}
		unschedule(playEffectCallBack);
		listenEffect();
	}

	public virtual void attackLogic(ToBeatObject enemy)
	{
	}

	public virtual void fullLevelAction()
	{
	}

	public virtual void getTowerAttackPower()
	{
		towerAttack = Constants.towerBaseAttack[towerID - 1][towerLevel];
	}

	public virtual void getTowerAttackSpeed()
	{
		attackSpeed = Constants.towerBaseSpeed[towerID - 1][towerLevel];
	}

	public virtual void getTowerAttackRange()
	{
		attackRange = Constants.towerBaseRange[towerID - 1][towerLevel] * (float)BattleScene.CELL_WIDTH;
	}

	public virtual int getUpdatePrice()
	{
		return Constants.towerPrice[towerID - 1][(towerLevel + 1) * 2];
	}

	public virtual int getSellPrice()
	{
		return Constants.towerPrice[towerID - 1][towerLevel * 2 + 1];
	}

	public void checkUpdateAble(float dt)
	{
		if (updateAbel == null)
		{
			updateAbel = CCSprite.spriteWithSpriteFrameName("update_able_0.png");
			updateAbel.position = new CCPoint(0f, sprite.contentSize.height * 0.8f);
			addChild(updateAbel, 10, updateTag);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 3; i++)
			{
				string pszName = "update_able_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.4f);
			CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
			CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
			updateAbel.runAction(action2);
		}
		if (towerLevel == Constants.TOWER_MAXLEVEL)
		{
			updateAbel.visible = false;
			unschedule(checkUpdateAble);
		}
		else if (BattleScene.currentCash >= getUpdatePrice())
		{
			updateAbel.visible = true;
		}
		else
		{
			updateAbel.visible = false;
		}
	}

	public virtual void sell()
	{
	}
}
