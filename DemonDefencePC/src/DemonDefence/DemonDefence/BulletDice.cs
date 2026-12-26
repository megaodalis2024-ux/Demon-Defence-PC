using cocos2d;

namespace DemonDefence;

internal class BulletDice : Bullet
{
	public new static BulletDice create()
	{
		BulletDice bulletDice = new BulletDice();
		bulletDice.init();
		return bulletDice;
	}

	public override bool init()
	{
		base.init();
		return true;
	}

	public virtual void createSprite(int towerID, int towerLevel, float attackValue, int diceNumber)
	{
		base.towerID = towerID;
		speed = Constants.tower_bullet_speed[towerID - 1];
		base.towerLevel = towerLevel;
		attack = attackValue * (float)diceNumber;
		string pszSpriteFrameName = "bullet_dice_" + diceNumber + ".png";
		sprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		addChild(sprite);
	}
}
