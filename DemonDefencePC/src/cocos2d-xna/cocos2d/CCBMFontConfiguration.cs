using System;
using System.Collections.Generic;
using cocos2d.Framework;

namespace cocos2d;

public class CCBMFontConfiguration : CCObject
{
	public Dictionary<int, ccBMFontDef> m_pBitmapFontArray = new Dictionary<int, ccBMFontDef>();

	public int m_uCommonHeight;

	public ccBMFontPadding m_tPadding = new ccBMFontPadding();

	public string m_sAtlasName;

	public Dictionary<int, tKerningHashElement> m_pKerningDictionary = new Dictionary<int, tKerningHashElement>();

	public string Description
	{
		get
		{
			string[] array = new string[100];
			return array.ToString();
		}
	}

	public CCBMFontConfiguration()
	{
		purgeKerningDictionary();
		m_sAtlasName = "";
	}

	public static CCBMFontConfiguration configurationWithFNTFile(string FNTfile)
	{
		CCBMFontConfiguration cCBMFontConfiguration = new CCBMFontConfiguration();
		if (cCBMFontConfiguration.initWithFNTfile(FNTfile))
		{
			return cCBMFontConfiguration;
		}
		return null;
	}

	public bool initWithFNTfile(string FNTfile)
	{
		m_pKerningDictionary = new Dictionary<int, tKerningHashElement>();
		parseConfigFile(FNTfile);
		return true;
	}

	private void parseConfigFile(string controlFile)
	{
		CCContent cCContent = CCApplication.sharedApplication().content.Load<CCContent>(controlFile);
		string content = cCContent.Content;
		_ = cCContent.Content.Length;
		if (string.IsNullOrEmpty(content))
		{
			return;
		}
		string text = content;
		if (text.StartsWith("<?xml"))
		{
			throw new ArgumentException("FNT control file is XML, expecting it to be plain text.");
		}
		while (text.Length > 0)
		{
			int num = text.IndexOf('\n');
			string text2;
			if (num != -1)
			{
				text2 = text.Substring(0, num);
				text = text.Substring(num + 1);
			}
			else
			{
				text2 = text;
				text = null;
			}
			if (text2.StartsWith("info face"))
			{
				parseInfoArguments(text2);
			}
			if (text2.StartsWith("common lineHeight"))
			{
				parseCommonArguments(text2);
			}
			if (text2.StartsWith("page id"))
			{
				parseImageFileName(text2, controlFile);
			}
			if (!text2.StartsWith("chars c"))
			{
				if (text2.StartsWith("char"))
				{
					ccBMFontDef ccBMFontDef2 = new ccBMFontDef();
					parseCharacterDefinition(text2, ccBMFontDef2);
					m_pBitmapFontArray.Add(ccBMFontDef2.charID, ccBMFontDef2);
				}
				if (text2.StartsWith("kernings count"))
				{
					parseKerningCapacity(text2);
				}
				if (text2.StartsWith("kerning first"))
				{
					parseKerningEntry(text2);
				}
			}
		}
	}

	private void parseCharacterDefinition(string line, ccBMFontDef characterDefinition)
	{
		int num = line.IndexOf("id=");
		int num2 = line.IndexOf(' ', num);
		string text = line.Substring(num, num2 - num);
		characterDefinition.charID = ccUtils.ccParseInt(text.Replace("id=", ""));
		num = line.IndexOf("x=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		characterDefinition.rect.origin.x = ccUtils.ccParseFloat(text.Replace("x=", ""));
		num = line.IndexOf("y=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		characterDefinition.rect.origin.y = ccUtils.ccParseFloat(text.Replace("y=", ""));
		num = line.IndexOf("width=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		characterDefinition.rect.size.width = ccUtils.ccParseFloat(text.Replace("width=", ""));
		num = line.IndexOf("height=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		characterDefinition.rect.size.height = ccUtils.ccParseFloat(text.Replace("height=", ""));
		num = line.IndexOf("xoffset=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		characterDefinition.xOffset = ccUtils.ccParseInt(text.Replace("xoffset=", ""));
		num = line.IndexOf("yoffset=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		characterDefinition.yOffset = ccUtils.ccParseInt(text.Replace("yoffset=", ""));
		num = line.IndexOf("xadvance=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		characterDefinition.xAdvance = ccUtils.ccParseInt(text.Replace("xadvance=", ""));
	}

	private void parseInfoArguments(string line)
	{
		int num = line.IndexOf("padding=");
		int num2 = line.IndexOf(' ', num);
		string text = line.Substring(num, num2 - num);
		text = text.Replace("padding=", "");
		string[] array = text.Split(',');
		m_tPadding.top = ccUtils.ccParseInt(array[0]);
		m_tPadding.right = ccUtils.ccParseInt(array[1]);
		m_tPadding.bottom = ccUtils.ccParseInt(array[2]);
		m_tPadding.left = ccUtils.ccParseInt(array[3]);
	}

	private void parseCommonArguments(string line)
	{
		int num = line.IndexOf("lineHeight=");
		int num2 = line.IndexOf(' ', num);
		string text = line.Substring(num, num2 - num);
		m_uCommonHeight = ccUtils.ccParseInt(text.Replace("lineHeight=", ""));
		num = line.IndexOf("scaleW=") + "scaleW=".Length;
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		num = line.IndexOf("scaleH=") + "scaleH=".Length;
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		num = line.IndexOf("pages=") + "pages=".Length;
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
	}

	private void parseImageFileName(string line, string fntFile)
	{
		int num = line.IndexOf('=') + 1;
		int num2 = line.IndexOf(' ', num);
		string text = line.Substring(num, num2 - num);
		num = line.IndexOf('"') + 1;
		num2 = line.IndexOf('"', num);
		text = line.Substring(num, num2 - num);
		string text2 = text.Substring(0, text.LastIndexOf('.'));
		m_sAtlasName = fntFile.Substring(0, fntFile.LastIndexOf("/")) + "/images/" + text2;
	}

	private void parseKerningCapacity(string line)
	{
	}

	private void parseKerningEntry(string line)
	{
		int num = line.IndexOf("first=");
		int num2 = line.IndexOf(' ', num);
		string text = line.Substring(num, num2 - num);
		int num3 = ccUtils.ccParseInt(text.Replace("first=", ""));
		num = line.IndexOf("second=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num, num2 - num);
		int num4 = ccUtils.ccParseInt(text.Replace("second=", ""));
		num = line.IndexOf("amount=");
		num2 = line.IndexOf(' ', num);
		text = line.Substring(num);
		int amount = ccUtils.ccParseInt(text.Replace("amount=", ""));
		tKerningHashElement tKerningHashElement2 = new tKerningHashElement();
		tKerningHashElement2.amount = amount;
		tKerningHashElement2.key = (num3 << 16) | (num4 & 0xFFFF);
		m_pKerningDictionary.Add(tKerningHashElement2.key, tKerningHashElement2);
	}

	private void purgeKerningDictionary()
	{
		m_pKerningDictionary.Clear();
	}
}
