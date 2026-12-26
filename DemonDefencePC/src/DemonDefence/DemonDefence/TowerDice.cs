using cocos2d;

namespace DemonDefence;

internal class TowerDice : Tower
{
	private static int two_chance = 25;

	private static int five_chance = 20;

	private static int six_chance = 25;

	private static int three_chance = 20;

	private static int four_chance = 25;

	private int towerValue;

	public new static TowerDice create()
	{
		TowerDice towerDice = new TowerDice();
		towerDice.init();
		return towerDice;
	}

	public override bool init()
	{
		type = MapCell.TYPE_SPECIAL_TOWER;
		towerID = 11;
		towerValue = getRandomAttack();
		base.init();
		return true;
	}

	public override void createSprite()
	{
		posSelector = CCSprite.spriteWithSpriteFrameName("select0.png");
		posSelector.visible = false;
		addChild(posSelector, 10);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 2; i++)
		{
			string pszName = "select" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.2f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		posSelector.runAction(action2);
		range = CCSprite.spriteWithSpriteFrameName("range.png");
		range.visible = false;
		addChild(range, 0);
		string pszSpriteFrameName = "tower_dice_" + towerValue + ".png";
		sprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		addChild(sprite, 5);
		listenEffect();
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		if (enemy == null)
		{
			stopAllActions();
			sprite.stopAllActions();
		}
		else
		{
			toFire(enemy, enemy.getTargetMiddlePosition());
		}
	}

	public override void toFire(CCObject e, CCPoint ePos)
	{
		ToBeatObject pObject = (ToBeatObject)e;
		targetPos = ePos;
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; (float)i < Constants.towerAttackFramesCount[towerID - 1]; i++)
		{
			string pszName = Constants.getTowerNameById(towerID) + "_" + towerValue + "_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		string pszName2 = Constants.getTowerNameById(towerID) + "_" + towerValue + "_0.png";
		CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
		cCAnimation.addFrame(pFrame2);
		cCAnimation.setDelay(0.075f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFuncO cCCallFuncO = CCCallFuncO.actionWithTarget(this, createBullet, pObject);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncO);
		sprite.runAction(action);
	}

	public override void createBullet(CCObject obj)
	{
		ToBeatObject toBeat = (ToBeatObject)obj;
		BulletDice bulletDice = BulletDice.create();
		bulletDice.setStartEndPoint(position, toBeat, targetPos);
		bulletDice.createSprite(towerID, towerLevel, towerAttack, towerValue);
		bulletDice.position = new CCPoint(position.x, position.y);
		BattleScene.instance().addChild(bulletDice, zOrder - 1);
		bulletDice.runToTarget();
		bulletDice.scheduleUpdate();
		M3AudioManager.shareInstance().playTowerEffect(towerID);
	}

	private int getRandomAttack()
	{
		if (Constants.isLucky(two_chance))
		{
			return 2;
		}
		if (Constants.isLucky(five_chance))
		{
			return 5;
		}
		if (Constants.isLucky(six_chance))
		{
			return 6;
		}
		if (Constants.isLucky(three_chance))
		{
			return 3;
		}
		if (Constants.isLucky(four_chance))
		{
			return 4;
		}
		return 1;
	}
}
