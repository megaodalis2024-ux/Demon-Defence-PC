using System.Linq;
using cocos2d;

namespace DemonDefence;

internal class TowerAddAttack : Tower
{
	public static float towerAddAttackAddAttackValue;

	public int effectID;

	public int inMapIndex;

	public new static TowerAddAttack create()
	{
		TowerAddAttack towerAddAttack = new TowerAddAttack();
		towerAddAttack.init();
		return towerAddAttack;
	}

	public override bool init()
	{
		type = MapCell.TYPE_SPECIAL_TOWER;
		towerID = 5;
		base.init();
		int num = DataTools.loadDataByKey(400 + towerID);
		float num2 = 1.45f;
		towerAddAttackAddAttackValue = num2 + 0.05f * (float)num;
		return true;
	}

	public override void createSprite(int id)
	{
		effectID = id;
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
		string pszSpriteFrameName = "TAA_" + effectID + "_0.png";
		sprite = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName);
		addChild(sprite, 5);
		CCAnimation cCAnimation2 = CCAnimation.animation();
		for (int j = 0; j < 2; j++)
		{
			string pszName2 = "TAA_" + effectID + "_" + j + ".png";
			CCSpriteFrame pFrame2 = CCSpriteFrameCache.sharedSpriteFrameCache().spriteFrameByName(pszName2);
			cCAnimation2.addFrame(pFrame2);
		}
		cCAnimation2.setDelay(1f);
		CCAnimate cCAnimate = CCAnimate.actionWithAnimation(cCAnimation2);
		CCCallFunc cCCallFunc = CCCallFunc.actionWithTarget(this, playTowerEffect);
		CCSequence action3 = (CCSequence)CCSequence.actions(cCAnimate, cCCallFunc);
		CCRepeatForever action4 = CCRepeatForever.actionWithAction(action3);
		sprite.runAction(action4);
	}

	public void playTowerEffect()
	{
		M3AudioManager.shareInstance().playTowerEffect(towerID);
	}

	public override void showWhatToDo()
	{
		posSelector.visible = true;
	}

	public override void hideWhatToDo()
	{
		posSelector.visible = false;
	}

	public void makeEffect(int index)
	{
		inMapIndex = index;
		if (index % 12 != 0)
		{
			makeTheTowerEffect(index - 1);
		}
		if (index % 12 != 11)
		{
			makeTheTowerEffect(index + 1);
		}
		if (index / 12 != 1)
		{
			makeTheTowerEffect(index - 12);
		}
		if (index / 12 != 7)
		{
			makeTheTowerEffect(index + 12);
		}
	}

	public void deleteEffect()
	{
		if (inMapIndex % 12 != 0)
		{
			removeTheTowerEffect(inMapIndex - 1);
		}
		if (inMapIndex % 12 != 11)
		{
			removeTheTowerEffect(inMapIndex + 1);
		}
		if (inMapIndex / 12 != 1)
		{
			removeTheTowerEffect(inMapIndex - 12);
		}
		if (inMapIndex / 12 != 7)
		{
			removeTheTowerEffect(inMapIndex + 12);
		}
	}

	public void makeTheTowerEffect(int index)
	{
		if (index < 0 || index >= BattleScene.instance().tileStus.Count)
		{
			return; // PC: borde del mapa, no hay casilla vecina
		}
		MapCell mapCell = BattleScene.instance().tileStus.ElementAt(index);
		if (mapCell.type == MapCell.TYPE_TOWER)
		{
			Tower tower = (Tower)mapCell;
			tower.addEffect(effectID);
		}
		if (mapCell.type == MapCell.TYPE_SPECIAL_TOWER)
		{
			Tower tower2 = (Tower)mapCell;
			if (tower2.towerID == 11)
			{
				tower2.addEffect(effectID);
			}
		}
	}

	public void removeTheTowerEffect(int index)
	{
		if (index < 0 || index >= BattleScene.instance().tileStus.Count)
		{
			return; // PC: borde del mapa, no hay casilla vecina
		}
		MapCell mapCell = BattleScene.instance().tileStus.ElementAt(index);
		if (mapCell.type == MapCell.TYPE_TOWER)
		{
			Tower tower = (Tower)mapCell;
			tower.removeEffect(effectID);
		}
	}
}
