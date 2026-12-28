using System;
using cocos2d;

namespace DemonDefence;

internal class Bullet : CCNode
{
	public int gameCount;

	public float attack;

	public float speed;

	public int towerID;

	public int towerLevel;

	public ToBeatObject target;

	public CCSprite sprite;

	public CCPoint startPoint;

	public CCPoint tarPos;

	// PC: solo para dibujar la estela de particulas; la logica del juego no los usa.
	internal Microsoft.Xna.Framework.Vector2 pcTrailPos;
	internal float pcTrailAcc;
	internal bool pcTrailReady;

	public virtual bool init()
	{
		sprite = null;
		target = null;
		attack = 0f;
		gameCount = 0;
		return true;
	}

	public static Bullet create()
	{
		Bullet bullet = new Bullet();
		bullet.init();
		return bullet;
	}

	/// <summary>PC: fogonazo, humo y destello de luz al salir el proyectil (particulas VFX).</summary>
	public override void onEnter()
	{
		base.onEnter();
		DemonDefencePC.VfxParticleSystem.OnBulletSpawned(this);
	}

	public virtual void setStartEndPoint(CCPoint start, ToBeatObject toBeat, CCPoint tarPos)
	{
		startPoint = start;
		target = toBeat;
		this.tarPos = new CCPoint(tarPos.x, tarPos.y);
	}

	public virtual void createSprite(int towerID, int towerLevel, float attackValue)
	{
		this.towerID = towerID;
		speed = Constants.tower_bullet_speed[towerID - 1];
		this.towerLevel = towerLevel;
		attack = attackValue;
		string pszSpriteFrameName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_0.png";
		sprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < Constants.tower_bullet_frames[towerID - 1]; i++)
		{
			string pszName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.15f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
		addChild(sprite);
	}

	public virtual void runToTarget()
	{
		float num = (rotation = Constants.getAngle2(position, tarPos));
		float num3 = num * ((float)Math.PI / 180f);
		float num4 = (float)(Math.Cos(num3) * (double)speed);
		float num5 = (float)((0.0 - Math.Sin(num3)) * (double)speed);
		CCMoveBy cCMoveBy = CCMoveBy.actionWithDuration(0.1f, new CCPoint(num4 * 0.1f, num5 * 0.1f));
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, bulletMoveCallBack);
		CCSequence action = (CCSequence)CCSequence.actions(cCMoveBy, cCCallFunc);
		runAction(action);
	}

	public virtual void bulletMoveCallBack()
	{
		if (target != null && target.isRunning && !target.isDead)
		{
			tarPos = target.getTargetMiddlePosition();
		}
		runToTarget();
	}

	public virtual CCPoint getMiddlePosition()
	{
		float x = sprite.position.x + (0.5f - sprite.anchorPoint.x) * sprite.contentSize.width;
		float y = sprite.position.y + (0.5f - sprite.anchorPoint.y) * sprite.contentSize.height;
		return convertToWorldSpace(new CCPoint(x, y));
	}

	public override void update(float delay)
	{
		gameCount++;
		if (gameCount++ == 5)
		{
			BattleScene.instance().reorderChild(this, zOrder + 5000);
		}
		if (CCPoint.Distance(getMiddlePosition(), tarPos) < (float)BattleScene.CELL_WIDTH * 0.75f)
		{
			if (target != null && target.isRunning && !target.isDead)
			{
				target.showHurtEffect(towerID, towerLevel);
				target.showDebuff(towerID, towerLevel);
				target.hurt(attack);
			}
			removeFromParentAndCleanup(cleanup: true);
		}
	}
}
