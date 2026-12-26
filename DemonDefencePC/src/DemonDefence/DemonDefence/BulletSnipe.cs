using cocos2d;

namespace DemonDefence;

internal class BulletSnipe : Bullet
{
	public new static BulletSnipe create()
	{
		BulletSnipe bulletSnipe = new BulletSnipe();
		bulletSnipe.init();
		return bulletSnipe;
	}

	public override bool init()
	{
		base.init();
		return true;
	}

	public void createSuperBullet(int towerID, int towerLevel, float attackValue)
	{
		base.towerID = towerID;
		speed = Constants.tower_bullet_speed[towerID - 1];
		base.towerLevel = towerLevel;
		attack = attackValue * 6f;
		sprite = CCSprite.spriteWithSpriteFrameName("tower_snip_bullet_super.png");
		addChild(sprite);
	}
}
