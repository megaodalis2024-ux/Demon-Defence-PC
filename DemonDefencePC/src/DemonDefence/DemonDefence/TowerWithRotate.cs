using System;
using cocos2d;

namespace DemonDefence;

internal class TowerWithRotate : Tower
{
	public ToBeatObject target;

	public float towerRotateSpeed;

	public override bool init()
	{
		base.init();
		return true;
	}

	public override void attackLogic(ToBeatObject enemy)
	{
		if (enemy == null)
		{
			stopAllActions();
			sprite.stopAllActions();
			clearTarget();
			setFirstFrame();
			return;
		}
		if (setTarget(enemy))
		{
			rotateFollowingTarget();
		}
		if (target != null && target.isRunning && !target.isDead)
		{
			int num = (int)sprite.rotation % 360;
			int angle = Constants.getAngle(position, target.getTargetMiddlePosition());
			if (num > 180)
			{
				num = -(360 - num);
			}
			else if (num < -180)
			{
				num = 360 + num;
			}
			float num2 = ((num * angle >= 0) ? ((float)Math.Abs(num - angle)) : ((float)((Math.Abs(num) + Math.Abs(angle) > 180) ? (360 - (Math.Abs(num) + Math.Abs(angle))) : (Math.Abs(num) + Math.Abs(angle)))));
			if (num2 <= towerRotateSpeed)
			{
				toFire(target, target.getTargetMiddlePosition());
			}
		}
	}

	public virtual bool setTarget(ToBeatObject t)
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

	public virtual void clearTarget()
	{
		target = null;
	}

	public override void towerUpdate()
	{
		base.towerUpdate();
		clearTarget();
	}

	private void rotateFollowingTarget()
	{
		if (target != null && target.isRunning && !target.isDead)
		{
			int num = (int)sprite.rotation % 360;
			int angle = Constants.getAngle(position, target.getTargetMiddlePosition());
			if (num > 180)
			{
				num = -(360 - num);
			}
			else if (num < -180)
			{
				num = 360 + num;
			}
			if ((float)Math.Abs(num - angle) <= towerRotateSpeed)
			{
				sprite.rotation = angle;
				CCDelayTime cCDelayTime = CCDelayTime.actionWithDuration(0.1f);
				CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, callBackRotateOver);
				CCSequence action = (CCSequence)CCSequence.actions(cCDelayTime, cCCallFunc);
				sprite.runAction(action);
				return;
			}
			int num2 = 0;
			int num3 = 0;
			if (num * angle < 0)
			{
				num2 = ((Math.Abs(num) + Math.Abs(angle) > 180) ? (360 - (Math.Abs(num) + Math.Abs(angle))) : (Math.Abs(num) + Math.Abs(angle)));
				if (Math.Abs(num) + Math.Abs(angle) > 180)
				{
					num3 = ((num <= 0) ? ((int)(0f - towerRotateSpeed)) : ((int)towerRotateSpeed));
				}
				else
				{
					num3 = ((num <= 0) ? ((int)((towerRotateSpeed < (float)num2) ? towerRotateSpeed : ((float)num2))) : ((int)(0f - ((towerRotateSpeed < (float)num2) ? towerRotateSpeed : ((float)num2)))));
				}
			}
			else
			{
				num2 = Math.Abs(num - angle);
				num3 = ((num <= angle) ? ((int)((towerRotateSpeed < (float)num2) ? towerRotateSpeed : ((float)num2))) : ((int)(0f - ((towerRotateSpeed < (float)num2) ? towerRotateSpeed : ((float)num2)))));
			}
			CCRotateBy cCRotateBy = CCRotateBy.actionWithDuration(0.1f, num3);
			CCCallFunc cCCallFunc2 = CCCallFunc.actionWithTarget(this, callBackRotateOver);
			CCSequence action2 = (CCSequence)CCSequence.actions(cCRotateBy, cCCallFunc2);
			sprite.runAction(action2);
		}
		else
		{
			clearTarget();
			stopAllActions();
			sprite.stopAllActions();
		}
	}

	private void callBackRotateOver()
	{
		if (target != null && target.isRunning && !target.isDead)
		{
			rotateFollowingTarget();
			return;
		}
		clearTarget();
		stopAllActions();
		sprite.stopAllActions();
	}

	public override void createSprite(int id)
	{
		base.createSprite(id);
		sprite.rotation = 270f;
	}
}
