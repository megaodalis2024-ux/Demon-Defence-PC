using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Microsoft.Phone.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.GamerServices;
using cocos2d;

namespace DemonDefence;

public class MainMenu : CCLayer
{
	private CCSize screenSize;

	private CCMenuItemToggle sound;

	private int TAG_MAIN_DUIHUAN_BG = 111100;

	private int TAG_MAIN_DUIHUAN_TITLE = 111101;

	private int TAG_MAIN_DUIHUAN_TEXT = 111102;

	private int TAG_MAIN_DUIHUAN_BTN = 111103;

	private int TAG_MAIN_DUIHUAN_BOX = 111104;

	private int TAG_MAIN_DUIHUAN_CLOSE = 111106;

	private int TAG_MAIN_DUIHUAN_INPUTBTN = 111107;

	private int TAG_MAIN_DUIHUAN_INPUTTEXT = 111108;

	private int TAG_MAIN_PROMO_BG = 121100;

	private int TAG_MAIN_PROMO_CLOSE = 121101;

	private int TAG_MAIN_PROMO_BTN = 121102;

	public static bool exchangeFlag;

	public static bool promoFlag;

	public override bool init()
	{
		SceneControl.inSceneId = SceneControl.ID_SCENE_MAIN;
		CCDirector.sharedDirector().deviceOrientation = ccDeviceOrientation.kCCDeviceOrientationLandscapeLeft;
		if (DataTools.loadDataByKey(5) == 0)
		{
			DataTools.saveDataByKeyValue(6, 1);
			DataTools.saveDataByKeyValue(5, 1);
			DataTools.saveDataByKeyValue(301, 1);
			DataTools.saveDataByKeyValue(302, 1);
			DataTools.saveDataByKeyValue(2, 30);
			DataTools.saveDataByKeyValue(100, 0);
			DataTools.saveDataByKeyValue(7, 0);
		}
		if (DataTools.loadDataByKey(10) == 0)
		{
			int num = DataTools.loadDataByKey(101);
			if (num == 9)
			{
				DataTools.saveDataByKeyValue(0, 2);
			}
			DataTools.saveDataByKeyValue(10, 1);
			for (int i = 0; i < 11; i++)
			{
				if (DataTools.loadDataByKey(300 + (i + 1)) == 1)
				{
					int num2 = DataTools.loadDataByKey(400 + (i + 1));
					num2 = ((num2 > 3) ? 3 : num2);
					DataTools.saveDataByKeyValue(400 + (i + 1), num2);
				}
			}
		}
		if (DataTools.loadDataByKey(11) == 0)
		{
			int num3 = DataTools.loadDataByKey(102);
			if (num3 == 9)
			{
				DataTools.saveDataByKeyValue(0, 3);
			}
			DataTools.saveDataByKeyValue(11, 1);
		}
		if (DataTools.loadDataByKey(12) == 0)
		{
			int num4 = DataTools.loadDataByKey(103);
			if (num4 == 9)
			{
				DataTools.saveDataByKeyValue(0, 4);
			}
			DataTools.saveDataByKeyValue(12, 1);
		}
		if (DataTools.loadDataByKey(13) == 0)
		{
			DataTools.saveDataByKeyValue(13, 1);
			DataTools.saveDataByKeyValue(50, 5);
			int num5 = DataTools.loadDataByKey(104);
			if (num5 == 9)
			{
				DataTools.saveDataByKeyValue(0, 5);
			}
		}
		if (DataTools.loadDataByKey(14) == 0)
		{
			DataTools.saveDataByKeyValue(14, 1);
			int num6 = DataTools.loadDataByKey(105);
			if (num6 == 9)
			{
				DataTools.saveDataByKeyValue(0, 6);
			}
			DataTools.saveDataByKeyValue(5001001, 0);
		}
		if (DataTools.loadDataByKey(15) == 0)
		{
			DataTools.saveDataByKeyValue(15, 1);
			int num7 = DataTools.loadDataByKey(106);
			if (num7 == 9)
			{
				DataTools.saveDataByKeyValue(0, 7);
			}
			DataTools.saveDataByKeyValue(5001001, 0);
		}
		if (DataTools.loadDataByKey(16) == 0)
		{
			DataTools.saveDataByKeyValue(16, 1);
			int num8 = DataTools.loadDataByKey(107);
			if (num8 == 9)
			{
				DataTools.saveDataByKeyValue(0, 8);
			}
		}
		if (DataTools.loadDataByKey(17) == 0)
		{
			DataTools.saveDataByKeyValue(17, 1);
			int num9 = DataTools.loadDataByKey(108);
			if (num9 == 9)
			{
				DataTools.saveDataByKeyValue(0, 9);
			}
		}
		exchangeFlag = false;
		promoFlag = false;
		return true;
	}

	public static CCScene scene()
	{
		CCScene cCScene = CCScene.node();
		CCLayer child = instance();
		cCScene.addChild(child);
		return cCScene;
	}

	public static CCLayer instance()
	{
		MainMenu mainMenu = new MainMenu();
		mainMenu.init();
		return mainMenu;
	}

	public override void onEnter()
	{
		base.onEnter();
		screenSize = CCDirector.sharedDirector().getWinSize();
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/mainMenu", "GameImages/images/mainMenu");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/duihuan", "GameImages/images/duihuan");
		CCSpriteFrameCache.sharedSpriteFrameCache().addSpriteFramesWithFile("GameImages/main_promo", "GameImages/images/main_promo");
		CCSprite cCSprite = null;
		cCSprite = ((!Constants.isChinese) ? CCSprite.spriteWithFile("GameImages/mainbg_en") : CCSprite.spriteWithFile("GameImages/mainbg_zh"));
		// La portada HD en ingles es 16:9: en el area 5:3 se recorta un 3 % por lado en vez de aplastarla.
		bool portada169 = !Constants.isChinese && DemonDefencePC.HdTextures.Enabled && DemonDefencePC.HdTextures.FindReplacement("GameImages/mainbg_en") != null
			&& DemonDefencePC.DisplayManager.Settings.AspectMode == DemonDefencePC.AspectMode.Original;
		cCSprite.scaleX = (portada169 ? screenSize.height * 16f / 9f : screenSize.width) / cCSprite.contentSize.width;
		cCSprite.scaleY = screenSize.height / cCSprite.contentSize.height;
		cCSprite.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		addChild(cCSprite, 0);
		string text = null;
		string text2 = null;
		string text3 = null;
		if (Constants.isChinese)
		{
			text = "main_play_zh.png";
			text2 = "main_help_zh.png";
			text3 = "free_zh.png";
		}
		else
		{
			text = "main_play_en.png";
			text2 = "main_help_en.png";
			text3 = "free_en.png";
		}
		CCMenuItemSprite cCMenuItemSprite = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text), CCSprite.spriteWithSpriteFrameName(text), this, menuStartCallback);
		CCMenuItemSprite cCMenuItemSprite2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text2), CCSprite.spriteWithSpriteFrameName(text2), this, menuHelpCallback);
		CCMenuItemSprite item = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(text3), CCSprite.spriteWithSpriteFrameName(text3), this, menuPromoCallback);
		CCMenuItemSprite cCMenuItemSprite3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("main_sound_on.png"), CCSprite.spriteWithSpriteFrameName("main_sound_on.png"), this, switchSound);
		CCMenuItemSprite cCMenuItemSprite4 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("main_sound_off.png"), CCSprite.spriteWithSpriteFrameName("main_sound_off.png"), this, switchSound);
		sound = CCMenuItemToggle.itemWithTarget(this, switchSound, cCMenuItemSprite3, cCMenuItemSprite4);
		if (DataTools.loadDataByKey(6) == 1)
		{
			sound.SelectedIndex = 0;
		}
		else
		{
			sound.SelectedIndex = 1;
		}
		sound.position = new CCPoint(0f, 0f);
		CCMenu cCMenu = CCMenu.menuWithItems(sound);
		cCMenu.position = new CCPoint(cCMenuItemSprite2.contentSize.width / 2f, screenSize.height / 8f);
		addChild(cCMenu, 2);
		CCMenu cCMenu2 = CCMenu.menuWithItem(cCMenuItemSprite);
		CCMenu cCMenu3 = CCMenu.menuWithItem(cCMenuItemSprite2);
		cCMenu3.visible = false;
		CCMenu cCMenu4 = CCMenu.menuWithItem(item);
		cCMenu2.position = new CCPoint(screenSize.width - cCMenuItemSprite.contentSize.width / 2f, screenSize.height / 8f);
		cCMenu3.position = new CCPoint(cCMenuItemSprite2.contentSize.width / 2f, screenSize.height / 8f);
		cCMenu4.position = new CCPoint(cCMenu2.position.x, screenSize.height / 8f + cCMenuItemSprite4.contentSize.height);
		addChild(cCMenu2, 2);
		addChild(cCMenu3, 2);
		string pszSpriteFrameName = "dh_btn_en.png";
		if (Constants.isChinese)
		{
			pszSpriteFrameName = "dh_btn_zh.png";
		}
		CCMenuItemSprite item2 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName), CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName), this, menuduiCallback);
		CCMenu cCMenu5 = CCMenu.menuWithItem(item2);
		cCMenu5.position = new CCPoint(cCMenu.position.x, screenSize.height / 8f + cCMenuItemSprite4.contentSize.height);
		addChild(cCMenu5, 2);
		// PC: el canje de codigos usaba un servidor que ya no existe (solo podia dar error): se oculta.
		cCMenu5.visible = false;
		DataTools.loadDataByKey(5001001);
		if (DataTools.loadDataByKey(6) == 1)
		{
			M3AudioManager.shareInstance().playBackground();
		}
		string pszSpriteFrameName2 = "main_promo_en.png";
		if (Constants.isChinese)
		{
			pszSpriteFrameName2 = "main_promo_zh.png";
		}
		CCSprite cCSprite2 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName2);
		cCSprite2.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		addChild(cCSprite2, 1000, TAG_MAIN_PROMO_BG);
		cCSprite2.visible = false;
		CCMenuItemSprite item3 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("main_promo_blank.png"), CCSprite.spriteWithSpriteFrameName("main_promo_blank.png"), this, gotoPromo);
		CCMenu cCMenu6 = CCMenu.menuWithItem(item3);
		cCMenu6.anchorPoint = new CCPoint(0.5f, 0.5f);
		cCMenu6.position = new CCPoint(screenSize.width * 0.5f, screenSize.height * 0.5f);
		addChild(cCMenu6, 1000, TAG_MAIN_PROMO_BTN);
		cCMenu6.visible = false;
		CCMenuItemSprite item4 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("dh_close.png"), CCSprite.spriteWithSpriteFrameName("dh_close.png"), this, closePromo);
		CCMenu cCMenu7 = CCMenu.menuWithItem(item4);
		cCMenu7.anchorPoint = new CCPoint(1f, 1f);
		cCMenu7.position = new CCPoint(cCSprite2.position.x + cCSprite2.contentSize.width / 2f - 40f, cCSprite2.position.y + cCSprite2.contentSize.height / 2f - 40f);
		addChild(cCMenu7, 1000, TAG_MAIN_PROMO_CLOSE);
		cCMenu7.visible = false;
		CCSprite cCSprite3 = CCSprite.spriteWithSpriteFrameName("dh_bg.png");
		cCSprite3.position = new CCPoint(screenSize.width / 2f, screenSize.height / 2f);
		addChild(cCSprite3, 1000, TAG_MAIN_DUIHUAN_BG);
		cCSprite3.visible = false;
		string pszSpriteFrameName3 = "dh_title_en.png";
		if (Constants.isChinese)
		{
			pszSpriteFrameName3 = "dh_title_zh.png";
		}
		CCSprite cCSprite4 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName3);
		cCSprite4.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite4.position = new CCPoint(screenSize.width * 0.2f, screenSize.height * 0.75f);
		addChild(cCSprite4, 1001, TAG_MAIN_DUIHUAN_TITLE);
		cCSprite4.visible = false;
		string pszSpriteFrameName4 = "dh_text_en.png";
		if (Constants.isChinese)
		{
			pszSpriteFrameName4 = "dh_text_zh.png";
		}
		CCSprite cCSprite5 = CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName4);
		cCSprite5.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite5.position = new CCPoint(screenSize.width * 0.2f, screenSize.height * 0.65f);
		addChild(cCSprite5, 1001, TAG_MAIN_DUIHUAN_TEXT);
		cCSprite5.visible = false;
		CCMenuItemSprite item5 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("dh_sr.png"), CCSprite.spriteWithSpriteFrameName("dh_sr.png"), this, showInput);
		CCMenu cCMenu8 = CCMenu.menuWithItem(item5);
		cCMenu8.anchorPoint = new CCPoint(0f, 0.5f);
		cCMenu8.position = new CCPoint(screenSize.width * 0.35f, screenSize.height * 0.5f);
		addChild(cCMenu8, 1000, TAG_MAIN_DUIHUAN_INPUTBTN);
		cCMenu8.visible = false;
		CCLabelTTF cCLabelTTF = CCLabelTTF.labelWithString("", "Arial", 24f);
		cCLabelTTF.anchorPoint = new CCPoint(0f, 0.5f);
		cCLabelTTF.position = new CCPoint(screenSize.width * 0.2f, screenSize.height * 0.5f);
		addChild(cCLabelTTF, 1003, TAG_MAIN_DUIHUAN_INPUTTEXT);
		CCSprite cCSprite6 = CCSprite.spriteWithSpriteFrameName("dh_sr.png");
		cCSprite6.anchorPoint = new CCPoint(0f, 0.5f);
		cCSprite6.position = new CCPoint(screenSize.width * 0.2f, screenSize.height * 0.5f);
		addChild(cCSprite6, 1001, TAG_MAIN_DUIHUAN_BOX);
		cCSprite6.visible = false;
		string pszSpriteFrameName5 = "dh_item_en.png";
		if (Constants.isChinese)
		{
			pszSpriteFrameName5 = "dh_item_zh.png";
		}
		CCMenuItemSprite item6 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName5), CCSprite.spriteWithSpriteFrameName(pszSpriteFrameName5), this, menuExchangeCode);
		CCMenu cCMenu9 = CCMenu.menuWithItem(item6);
		cCMenu9.position = new CCPoint(screenSize.width * 0.28f, screenSize.height * 0.3f);
		addChild(cCMenu9, 1002, TAG_MAIN_DUIHUAN_BTN);
		cCMenu9.visible = false;
		CCMenuItemSprite item7 = CCMenuItemSprite.itemFromNormalSprite(CCSprite.spriteWithSpriteFrameName("dh_close.png"), CCSprite.spriteWithSpriteFrameName("dh_close.png"), this, duihuanCloseCallback);
		CCMenu cCMenu10 = CCMenu.menuWithItem(item7);
		cCMenu10.position = new CCPoint(screenSize.width * 0.8f, screenSize.height * 0.79f);
		addChild(cCMenu10, 1002, TAG_MAIN_DUIHUAN_CLOSE);
		cCMenu10.visible = false;
	}

	public void gotoPromo(CCObject psender)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (DataTools.loadDataByKey(5001001) == 0)
		{
			DataTools.saveDataByKeyValue(5001001, 1);
			DataTools.saveDataByKeyValue(2, DataTools.loadDataByKey(2) + 10);
		}
		closePromo(null);
		MarketplaceDetailTask val = new MarketplaceDetailTask();
		val.ContentIdentifier = "50740e07-9c30-4ed7-828a-24f3ebab2bd8";
		val.Show();
	}

	public void showInput(CCObject obj)
	{
		Guide.BeginShowKeyboardInput((PlayerIndex)0, "Input Exchange Code", "", "", (AsyncCallback)((IAsyncResult e) =>
		{
			string text = Guide.EndShowKeyboardInput(e);
			CCLabelTTF cCLabelTTF = (CCLabelTTF)getChildByTag(TAG_MAIN_DUIHUAN_INPUTTEXT);
			cCLabelTTF.setString(text);
		}), (object)null);
	}

	public void menuduiCallback(CCObject obj)
	{
		if (!promoFlag)
		{
			Game1.exchangeBox = true;
			CCSprite cCSprite = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_BG);
			cCSprite.visible = true;
			CCSprite cCSprite2 = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_TITLE);
			cCSprite2.visible = true;
			CCSprite cCSprite3 = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_TEXT);
			cCSprite3.visible = true;
			CCSprite cCSprite4 = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_BOX);
			cCSprite4.visible = true;
			CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MAIN_DUIHUAN_BTN);
			cCMenu.visible = true;
			CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_MAIN_DUIHUAN_CLOSE);
			cCMenu2.visible = true;
			CCMenu cCMenu3 = (CCMenu)getChildByTag(TAG_MAIN_DUIHUAN_INPUTBTN);
			cCMenu3.visible = true;
			CCLabelTTF cCLabelTTF = (CCLabelTTF)getChildByTag(TAG_MAIN_DUIHUAN_INPUTTEXT);
			cCLabelTTF.visible = true;
		}
	}

	public void duihuanCloseCallback(CCObject obj)
	{
		Game1.exchangeBox = false;
		CCSprite cCSprite = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_BG);
		cCSprite.visible = false;
		CCSprite cCSprite2 = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_TITLE);
		cCSprite2.visible = false;
		CCSprite cCSprite3 = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_TEXT);
		cCSprite3.visible = false;
		CCSprite cCSprite4 = (CCSprite)getChildByTag(TAG_MAIN_DUIHUAN_BOX);
		cCSprite4.visible = false;
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MAIN_DUIHUAN_BTN);
		cCMenu.visible = false;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_MAIN_DUIHUAN_CLOSE);
		cCMenu2.visible = false;
		CCMenu cCMenu3 = (CCMenu)getChildByTag(TAG_MAIN_DUIHUAN_INPUTBTN);
		cCMenu3.visible = false;
		CCLabelTTF cCLabelTTF = (CCLabelTTF)getChildByTag(TAG_MAIN_DUIHUAN_INPUTTEXT);
		cCLabelTTF.visible = false;
		cCLabelTTF.setString("");
	}

	public void menuExchangeCode(CCObject obj)
	{
		CCLabelTTF cCLabelTTF = (CCLabelTTF)getChildByTag(TAG_MAIN_DUIHUAN_INPUTTEXT);
		string text = cCLabelTTF.getString();
		if (!text.Equals("") && !exchangeFlag)
		{
			exchangeFlag = true;
			ProcessHttp(text);
		}
	}

	public void menuStartCallback(CCObject obj)
	{
		if (!promoFlag)
		{
			M3AudioManager.shareInstance().playSound(0);
			removeAllChildrenWithCleanup(cleanup: true);
			CCSpriteFrameCache.purgeSharedSpriteFrameCache();
			CCDirector.sharedDirector().purgeCachedData();
			SceneControl.goToThemeChoose();
		}
	}

	public void menuHelpCallback(CCObject obj)
	{
		M3AudioManager.shareInstance().playSound(0);
		removeAllChildrenWithCleanup(cleanup: true);
		CCSpriteFrameCache.purgeSharedSpriteFrameCache();
		CCDirector.sharedDirector().purgeCachedData();
		SceneControl.goToHelp();
	}

	public void menuPromoCallback(CCObject obj)
	{
		Game1.exchangeBox = true;
		CCSprite cCSprite = (CCSprite)getChildByTag(TAG_MAIN_PROMO_BG);
		cCSprite.visible = true;
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MAIN_PROMO_BTN);
		cCMenu.visible = true;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_MAIN_PROMO_CLOSE);
		cCMenu2.visible = true;
		promoFlag = true;
	}

	public void closePromo(CCObject obj)
	{
		promoFlag = false;
		Game1.exchangeBox = false;
		CCSprite cCSprite = (CCSprite)getChildByTag(TAG_MAIN_PROMO_BG);
		cCSprite.visible = false;
		CCMenu cCMenu = (CCMenu)getChildByTag(TAG_MAIN_PROMO_BTN);
		cCMenu.visible = false;
		CCMenu cCMenu2 = (CCMenu)getChildByTag(TAG_MAIN_PROMO_CLOSE);
		cCMenu2.visible = false;
	}

	public void ratingGame(CCObject obj)
	{
	}

	private void switchSound(CCObject psender)
	{
		if (DataTools.loadDataByKey(6) == 1)
		{
			DataTools.saveDataByKeyValue(6, 0);
			M3AudioManager.shareInstance().stopBackground();
			sound.SelectedIndex = 1;
		}
		else
		{
			DataTools.saveDataByKeyValue(6, 1);
			M3AudioManager.shareInstance().playBackground();
			sound.SelectedIndex = 0;
		}
	}

	public void ProcessHttp(string code)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri("http://1.fgciosverify.sinaapp.com/exchange_code.php?exchange_code=" + code));
		httpWebRequest.BeginGetResponse(WebResponseCallback, httpWebRequest);
	}

	public void closeExchange(IAsyncResult ar)
	{
	}

	public void WebResponseCallback(IAsyncResult result)
	{
		exchangeFlag = false;
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)result.AsyncState;
			StreamReader streamReader = new StreamReader(httpWebRequest.EndGetResponse(result).GetResponseStream());
			string text = streamReader.ReadToEnd();
			if (text.Equals("100") || text.Equals("500") || text.Equals("1000") || text.Equals("2000") || text.Equals("3000") || text.Equals("5000"))
			{
				int num = Convert.ToInt32(text);
				DataTools.saveDataByKeyValue(2, DataTools.loadDataByKey(2) + num);
				List<string> list = new List<string>();
				list.Add("Yes");
				Guide.BeginShowMessageBox("Exchange", "You've got " + num + " Gems.", (IEnumerable<string>)list, 0, (MessageBoxIcon)3, (AsyncCallback)closeExchange, (object)null);
			}
			else
			{
				List<string> list2 = new List<string>();
				list2.Add("Yes");
				Guide.BeginShowMessageBox("Exchange", "Error Code", (IEnumerable<string>)list2, 0, (MessageBoxIcon)3, (AsyncCallback)closeExchange, (object)null);
			}
		}
		catch
		{
			CCLog.Log("get data error");
			List<string> list3 = new List<string>();
			list3.Add("Yes");
			Guide.BeginShowMessageBox("Exchange", "Error Code", (IEnumerable<string>)list3, 0, (MessageBoxIcon)3, (AsyncCallback)closeExchange, (object)null);
		}
		duihuanCloseCallback(null);
	}
}
