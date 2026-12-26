using cocos2d;

namespace DemonDefence;

internal class TopBar : CCNode
{
	private CCSize screenSize;

	private CCSprite baseBar;

	private CCLabelAtlas cashInfo;

	private CCLabelAtlas wavePre;

	public static TopBar create()
	{
		return new TopBar();
	}

	public void createTopBar()
	{
		screenSize = CCDirector.sharedDirector().getWinSize();
		baseBar = CCSprite.spriteWithSpriteFrameName("menu_bg.png");
		baseBar.anchorPoint = new CCPoint(0.5f, 1f);
		// La franja azul no se dibuja: tapaba la parte alta del mapa. Solo se conserva como medida del HUD.
		baseBar.visible = false;
		addChild(baseBar, 0);
		CCLabelAtlas cCLabelAtlas = CCLabelAtlas.labelWithString("/", "GameImages/monster_number", 20, 40, '/');
		cCLabelAtlas.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCLabelAtlas.position = new CCPoint((0f - baseBar.contentSize.width) * 0.08f, (0f - baseBar.contentSize.height) * 0.5f);
		addChild(cCLabelAtlas, 1);
		wavePre = CCLabelAtlas.labelWithString("0", "GameImages/monster_number", 20, 40, '/');
		wavePre.anchorPoint = new CCPoint(0.5f, 0.5f);
		wavePre.position = new CCPoint(cCLabelAtlas.position.x - cCLabelAtlas.contentSize.width * 1.5f, cCLabelAtlas.position.y);
		addChild(wavePre, 1);
		CCLabelAtlas cCLabelAtlas2 = CCLabelAtlas.labelWithString(BattleScene.instance().totalWaveCount.ToString(), "GameImages/monster_number", 20, 40, '/');
		cCLabelAtlas2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCLabelAtlas2.position = new CCPoint(cCLabelAtlas.position.x + cCLabelAtlas.contentSize.width * 1.5f, cCLabelAtlas.position.y);
		addChild(cCLabelAtlas2, 1);
		CCSprite cCSprite = null;
		cCSprite = ((!Constants.isChinese) ? CCSprite.spriteWithSpriteFrameName("monster_test_en.png") : CCSprite.spriteWithSpriteFrameName("monster_test_zh.png"));
		cCSprite.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite.position = new CCPoint(cCLabelAtlas2.position.x + cCLabelAtlas2.contentSize.width, cCLabelAtlas2.position.y);
		addChild(cCSprite, 1);
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName("game_money.png");
		cCSprite2.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCSprite2.position = new CCPoint((0f - screenSize.width) * 0.3f, (0f - baseBar.contentSize.height) * 0.5f);
		addChild(cCSprite2, 0);
		cashInfo = CCLabelAtlas.labelWithString("", "GameImages/store_diamond_text", 15, 29, '0');
		cashInfo.anchorPoint = new CCPoint(0.5f, 0.5f);
		cashInfo.position = new CCPoint((0f - screenSize.width) * 0.3f + cCSprite2.contentSize.width * 1.2f, (0f - baseBar.contentSize.height) * 0.5f);
		addChild(cashInfo, 1);
		cashInfo.setString(BattleScene.currentCash.ToString());
	}

	public void updateWaveInfo()
	{
		wavePre.setString(BattleScene.instance().topBarShowCurrentWaveID.ToString());
	}

	public void updateCashInfo()
	{
		cashInfo.setString(BattleScene.currentCash.ToString());
	}

	public float getHeight()
	{
		return baseBar.contentSize.height;
	}
}
