using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class TowerBall : Tower
{
	public static int tag_ex_base = 1000;

	public static int tag_ex_inner = 1001;

	public static int tag_super_bullet = 1002;

	public static float attackAddPower = 1.5f;

	private ToBeatObject target;

	private int checkHurtEffect;

	private bool isInAttacking;

	private CCSprite towerBallBullet;

	public static float towerBallDizzyTime;

	private float superPercent;

	private bool checkAddPowerStart;

	public override bool init()
	{
		type = MapCell.TYPE_TOWER;
		towerID = 8;
		base.init();
		target = null;
		towerBallBullet = null;
		checkHurtEffect = 0;
		superPercent = 0f;
		checkAddPowerStart = false;
		int num = DataTools.loadDataByKey(400 + towerID);
		towerBallDizzyTime = 1f + 0.3f * (float)num;
		return true;
	}

	public new static TowerBall create()
	{
		TowerBall towerBall = new TowerBall();
		towerBall.init();
		return towerBall;
	}

	private bool setTarget(ToBeatObject t)
	{
		if (target == null)
		{
			target = t;
			return true;
		}
		if (!target.Equals(t))
		{
			clearTarget();
			target = t;
			return true;
		}
		return false;
	}

	private void clearTarget()
	{
		target = null;
		checkHurtEffect = 0;
		unschedule(bulletCheckHurt);
		if (towerBallBullet != null && towerBallBullet.isRunning)
		{
			towerBallBullet.stopAllActions();
			towerBallBullet.removeFromParentAndCleanup(cleanup: true);
			towerBallBullet = null;
		}
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		if (enemy == null)
		{
			clearTarget();
			stopAllActions();
			sprite.stopAllActions();
			setFirstFrame();
		}
		else if (setTarget(enemy))
		{
			toFire(enemy);
		}
	}

	public void toFire(CCObject o)
	{
		sprite.stopAllActions();
		ToBeatObject o2 = (ToBeatObject)o;
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; (float)i < Constants.towerAttackFramesCount[towerID - 1]; i++)
		{
			string pszName = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		string pszName2 = Constants.getTowerNameById(towerID) + "_" + towerLevel + "_" + 0 + ".png";
		CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
		cCAnimation.addFrame(pFrame2);
		cCAnimation.setDelay(0.075f);
		CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
		CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
		sprite.runAction(action2);
		createBullet(o2);
	}

	public override void createBullet(CCObject o)
	{
		schedule(bulletCheckHurt, 0.1f);
	}

	private DemonDefencePC.VfxParticleSystem.BeamState pcBeamVfx;

	private void bulletCheckHurt(float dt)
	{
		if (target == null || !target.isRunning)
		{
			return;
		}
		if (towerBallBullet == null)
		{
			string pszSpriteFrameName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_0.png";
			towerBallBullet = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < Constants.tower_bullet_frames[towerID - 1]; i++)
			{
				string pszName = Constants.getTowerNameById(towerID) + "_bullet_" + towerLevel + "_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.1f);
			CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
			CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
			towerBallBullet.runAction(action2);
			towerBallBullet.anchorPoint = new CCPoint(0f, 0.5f);
			towerBallBullet.position = new CCPoint(position.x, position.y);
			BattleScene.instance().addChild(towerBallBullet, zOrder + 1);
		}
		int angle = Constants.getAngle(towerBallBullet.position, target.getTargetMiddlePosition());
		float num = CCPoint.Distance(towerBallBullet.position, target.getTargetMiddlePosition());
		float num2 = num / towerBallBullet.contentSize.width;
		towerBallBullet.scaleX = num2;
		towerBallBullet.rotation = angle;
		if (target != null && target.isRunning)
		{
			// PC: rayo continuo -> chorro constante de chispas en el impacto y fogonazo en la boca de la torre.
			DemonDefencePC.VfxParticleSystem.OnBeamTick(ref pcBeamVfx, towerBallBullet.position, target, towerID, towerLevel, dt);
			if (checkHurtEffect % 10 == 0)
			{
				target.showHurtEffect(towerID, towerLevel);
			}
			target.hurt(towerAttack);
		}
		checkHurtEffect++;
		if (checkAddPowerStart)
		{
			if (superPercent < 100f)
			{
				superPercent += attackAddPower;
				superPercent = ((superPercent > 100f) ? 100f : superPercent);
				((CCProgressTimer)getChildByTag(tag_ex_inner)).Percentage = superPercent;
			}
			else if (superPercent >= 100f)
			{
				superPercent = 0f;
				removeChildByTag(tag_ex_base, cleanup: true);
				removeChildByTag(tag_ex_inner, cleanup: true);
				superAttack();
				fullLevelAction();
			}
		}
	}

	public override void towerUpdate()
	{
		clearTarget();
		base.towerUpdate();
	}

	public override void fullLevelAction()
	{
		checkAddPowerStart = true;
		float y = (0f - sprite.contentSize.height) * 0.5f;
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("outer.png");
		cCSprite.position = new CCPoint(0f, y);
		addChild(cCSprite, 0, tag_ex_base);
		CCProgressTimer cCProgressTimer = CCProgressTimer.progressWithFile("GameImages/inner");
		cCProgressTimer.Type = CCProgressTimerType.kCCProgressTimerTypeHorizontalBarLR;
		cCProgressTimer.Percentage = 0f;
		cCProgressTimer.position = new CCPoint(0f, y);
		addChild(cCProgressTimer, 1, tag_ex_inner);
		addChild(cCProgressTimer, 1, tag_ex_inner);
	}

	private void superAttack()
	{
		CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("tower_ball_super_bullet_0.png");
		CCAnimation cCAnimation = CCAnimation.animation();
		for (int i = 0; i < 4; i++)
		{
			string pszName = "tower_ball_super_bullet_" + i + ".png";
			CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
			cCAnimation.addFrame(pFrame);
		}
		cCAnimation.setDelay(0.1f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
		CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, superAttackOver);
		CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
		cCSprite.runAction(action);
		addChild(cCSprite, 1, tag_super_bullet);
		for (int j = 0; j < BattleScene.instance().enemyArray.Count; j++)
		{
			Enemy enemy = BattleScene.instance().enemyArray.ElementAt(j);
			if (enemy != null && enemy.isRunning)
			{
				CCRect spriteRect = Constants.getSpriteRect(cCSprite);
				spriteRect = new CCRect(spriteRect.origin.x, spriteRect.origin.y, spriteRect.size.width * 1.25f, spriteRect.size.height * 1.25f);
				CCPoint point = convertToNodeSpace(enemy.getTargetMiddlePosition());
				CCSize targetSize = enemy.getTargetSize();
				CCRect spriteRectBySizePosition = Constants.getSpriteRectBySizePosition(point, targetSize);
				if (CCRect.CCRectIntersetsRect(spriteRect, spriteRectBySizePosition))
				{
					enemy.showDebuff(towerID, towerLevel);
				}
			}
		}
		M3AudioManager.shareInstance().playBigSkill(towerID);
	}

	public void superAttackOver(CCObject obj)
	{
		removeChildByTag(tag_super_bullet, cleanup: true);
	}

	public override void sell()
	{
		clearTarget();
	}
}
