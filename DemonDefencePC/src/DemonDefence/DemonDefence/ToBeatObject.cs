using cocos2d;

namespace DemonDefence;

internal class ToBeatObject : CCNode
{
	public const int TO_BEAT_TYPE_ENEMY = 1;

	public const int TO_BEAT_TYPE_OBJECT = 2;

	public const int point_tag = 6789;

	public int type;

	public float maxHealth;

	public float currentHealth;

	public bool isDead;

	public CCSprite sprite;

	public LifeBar lifeBar;

	public bool isShowPointing;

	public virtual bool init()
	{
		isShowPointing = false;
		isDead = false;
		return true;
	}

	public CCPoint getTargetAnchorPoint()
	{
		return sprite.anchorPoint;
	}

	public CCPoint getTargetMiddlePosition()
	{
		float x = sprite.position.x + (0.5f - sprite.anchorPoint.x) * sprite.contentSize.width;
		float y = sprite.position.y + (0.5f - sprite.anchorPoint.y) * sprite.contentSize.height;
		return convertToWorldSpace(new CCPoint(x, y));
	}

	public CCSize getTargetSize()
	{
		return sprite.contentSize;
	}

	public virtual void createLifeBar()
	{
		lifeBar = LifeBar.create();
		lifeBar.createSpirte();
		lifeBar.position = new CCPoint(0f, sprite.contentSize.height);
		addChild(lifeBar, 1);
	}

	private void updateLifeBar()
	{
		int percent = (int)(currentHealth * 100f / maxHealth);
		lifeBar.runProgress(percent);
	}

	/// <summary>PC: torre que golpeo por ultima vez (elige la rampa de color de la rafaga de muerte).</summary>
	internal int pcLastTowerId;

	public virtual void showHurtEffect(int towerID, int towerLevel)
	{
		pcLastTowerId = towerID;
		if (!isDead)
		{
			// PC: impacto con particulas fisicas (nucleo, onda expansiva, chispas, humo y destello de luz).
			DemonDefencePC.VfxParticleSystem.OnHit(this, towerID, towerLevel);
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName(Constants.getTowerNameById(towerID) + "_blast_0.png");
			cCSprite.position = new CCPoint(convertToNodeSpace(getTargetMiddlePosition()));
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < Constants.tower_bullet_effect_frames[towerID - 1]; i++)
			{
				string pszName = Constants.getTowerNameById(towerID) + "_blast_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			if (Constants.tower_bullet_effect_frames[towerID - 1] != 0)
			{
				cCAnimation.setDelay(0.3f / (float)Constants.tower_bullet_effect_frames[towerID - 1]);
			}
			CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation);
			CCCallFuncN cCCallFuncN = CCCallFuncN.actionWithTarget(this, removeEffect);
			CCSequence action = (CCSequence)CCSequence.actions(cCAnimate, cCCallFuncN);
			cCSprite.runAction(action);
			addChild(cCSprite, 1);
		}
	}

	public virtual void removeEffect(CCNode node)
	{
		node.removeFromParentAndCleanup(cleanup: true);
	}

	public virtual void hurt(float damage)
	{
		currentHealth = ((currentHealth - damage < 0f) ? 0f : (currentHealth - damage));
		updateLifeBar();
	}

	public CCRect getSpriteRect()
	{
		CCSize cCSize = sprite.contentSize;
		float x = position.x - cCSize.width / 2f;
		float y = position.y;
		return new CCRect(x, y, cCSize.width, cCSize.height);
	}

	public virtual void showPoint()
	{
		if (!isShowPointing)
		{
			isShowPointing = true;
			CCSprite cCSprite = CCSprite.spriteWithSpriteFrameName("point_0.png");
			addChild(cCSprite, 2, 6789);
			CCAnimation cCAnimation = CCAnimation.animation();
			for (int i = 0; i < 3; i++)
			{
				string pszName = "point_" + i + ".png";
				CCSpriteFrame pFrame = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName);
				cCAnimation.addFrame(pFrame);
			}
			cCAnimation.setDelay(0.2f);
			CCAnimate action = CCAnimate.actionWithAnimation(cCAnimation);
			CCRepeatForever action2 = CCRepeatForever.actionWithAction(action);
			cCSprite.runAction(action2);
		}
	}

	public void removePoint()
	{
		CCNode childByTag = getChildByTag(6789);
		if (childByTag != null && childByTag.isRunning)
		{
			removeChildByTag(6789, cleanup: true);
			childByTag = null;
			isShowPointing = false;
		}
	}

	public CCPoint getMinBeatPointByPoint(CCPoint p)
	{
		CCPoint cCPoint = convertToNodeSpace(p);
		float num = 0f;
		float num2 = 0f;
		float num3 = sprite.position.y - sprite.anchorPoint.y * sprite.contentSize.height * 0.6f;
		float num4 = num3 + sprite.contentSize.height / 2f;
		float num5 = sprite.position.y + (1f - sprite.anchorPoint.y) * sprite.contentSize.height * 0.6f;
		if (cCPoint.y != num4)
		{
			num2 = ((cCPoint.y < num4) ? num3 : num5);
		}
		else
		{
			num2 = num4;
		}
		if (cCPoint.x < sprite.position.x)
		{
			num = sprite.position.x - sprite.contentSize.width * 0.3f;
		}
		else
		{
			num = ((cCPoint.x != sprite.position.x) ? (sprite.position.x + sprite.contentSize.width * 0.3f) : sprite.position.x);
		}
		return convertToWorldSpace(new CCPoint(num, num2));
	}

	public virtual void showDebuff(int towerID, int towerLevel)
	{
	}
}
