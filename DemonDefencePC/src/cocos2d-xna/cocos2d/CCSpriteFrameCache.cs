using System;
using System.Collections.Generic;
using System.Linq;

namespace cocos2d;

public class CCSpriteFrameCache
{
	protected Dictionary<string, CCSpriteFrame> m_pSpriteFrames;

	protected Dictionary<string, string> m_pSpriteFramesAliases;

	public static CCSpriteFrameCache pSharedSpriteFrameCache;

	private string valueForKey(string key, Dictionary<string, object> dict)
	{
		if (dict != null && dict.Keys.Contains(key))
		{
			string text = (string)dict[key];
			if (text == null)
			{
				return "";
			}
			return text;
		}
		return "";
	}

	public bool init()
	{
		m_pSpriteFrames = new Dictionary<string, CCSpriteFrame>();
		m_pSpriteFramesAliases = new Dictionary<string, string>();
		return true;
	}

	public void addSpriteFramesWithDictionary(Dictionary<string, object> pobDictionary, CCTexture2D pobTexture)
	{
		Dictionary<string, object> dictionary = null;
		if (pobDictionary.Keys.Contains("metadata"))
		{
			dictionary = (Dictionary<string, object>)pobDictionary["metadata"];
		}
		Dictionary<string, object> dictionary2 = null;
		if (pobDictionary.Keys.Contains("frames"))
		{
			dictionary2 = (Dictionary<string, object>)pobDictionary["frames"];
		}
		int num = 0;
		if (dictionary != null)
		{
			num = ccUtils.ccParseInt(dictionary["format"].ToString());
		}
		foreach (string key in dictionary2.Keys)
		{
			Dictionary<string, object> dictionary3 = dictionary2[key] as Dictionary<string, object>;
			CCSpriteFrame cCSpriteFrame = new CCSpriteFrame();
			switch (num)
			{
			case 0:
			{
				float x = ccUtils.ccParseFloat(dictionary3["x"].ToString());
				float y = ccUtils.ccParseFloat(dictionary3["y"].ToString());
				float width = ccUtils.ccParseFloat(dictionary3["width"].ToString());
				float height = ccUtils.ccParseFloat(dictionary3["height"].ToString());
				float x2 = ccUtils.ccParseFloat(dictionary3["offsetX"].ToString());
				float y2 = ccUtils.ccParseFloat(dictionary3["offsetY"].ToString());
				int num2 = ccUtils.ccParseInt(dictionary3["originalWidth"].ToString());
				int num3 = ccUtils.ccParseInt(dictionary3["originalHeight"].ToString());
				if (num2 == 0 || num3 == 0)
				{
					CCLog.Log("cocos2d: WARNING: originalWidth/Height not found on the CCSpriteFrame. AnchorPoint won't work as expected. Regenrate the .plist");
				}
				num2 = Math.Abs(num2);
				num3 = Math.Abs(num3);
				cCSpriteFrame = new CCSpriteFrame();
				cCSpriteFrame.initWithTexture(pobTexture, new CCRect(x, y, width, height), rotated: false, new CCPoint(x2, y2), new CCSize(num2, num3));
				break;
			}
			case 1:
			case 2:
			{
				CCRect rect = CCNS.CCRectFromString(dictionary3["frame"].ToString());
				bool rotated2 = false;
				if (num == 2 && dictionary3.Keys.Contains("rotated"))
				{
					rotated2 = ccUtils.ccParseInt(valueForKey("rotated", dictionary3)) != 0;
				}
				CCPoint offset2 = CCNS.CCPointFromString(valueForKey("offset", dictionary3));
				CCSize originalSize2 = CCNS.CCSizeFromString(valueForKey("sourceSize", dictionary3));
				cCSpriteFrame = new CCSpriteFrame();
				cCSpriteFrame.initWithTexture(pobTexture, rect, rotated2, offset2, originalSize2);
				break;
			}
			case 3:
			{
				CCSize cCSize = CCNS.CCSizeFromString(valueForKey("spriteSize", dictionary3));
				CCPoint offset = CCNS.CCPointFromString(valueForKey("spriteOffset", dictionary3));
				CCSize originalSize = CCNS.CCSizeFromString(valueForKey("spriteSourceSize", dictionary3));
				CCRect cCRect = CCNS.CCRectFromString(valueForKey("textureRect", dictionary3));
				bool rotated = false;
				if (dictionary3.Keys.Contains("textureRotated"))
				{
					rotated = ccUtils.ccParseInt(valueForKey("textureRotated", dictionary3)) != 0;
				}
				_ = dictionary3["aliases"];
				List<object> list = dictionary3["aliases"] as List<object>;
				string text = key;
				foreach (object item in list)
				{
					string text2 = item.ToString();
					if (m_pSpriteFramesAliases.Keys.Contains(text2) && m_pSpriteFramesAliases[text2] != null)
					{
						CCLog.Log("cocos2d: WARNING: an alias with name {0} already exists", text2);
					}
					if (!m_pSpriteFramesAliases.Keys.Contains(text))
					{
						m_pSpriteFramesAliases.Add(text, text2);
					}
				}
				cCSpriteFrame = new CCSpriteFrame();
				cCSpriteFrame.initWithTexture(pobTexture, new CCRect(cCRect.origin.x, cCRect.origin.y, cCSize.width, cCSize.height), rotated, offset, originalSize);
				break;
			}
			}
			if (!m_pSpriteFrames.Keys.Contains(key))
			{
				m_pSpriteFrames.Add(key, cCSpriteFrame);
			}
		}
	}

	public void addSpriteFramesWithFile(string pszPlist)
	{
		string text = CCFileUtils.fullPathFromRelativePath(pszPlist);
		Dictionary<string, object> dictionary = CCFileUtils.dictionaryWithContentsOfFile(text);
		string text2 = "";
		Dictionary<string, object> dictionary2 = (dictionary.Keys.Contains("metadata") ? ((Dictionary<string, object>)dictionary["metadata"]) : null);
		if (dictionary2 != null && dictionary2.Keys.Contains("textureFileName"))
		{
			text2 = valueForKey("textureFileName", dictionary2);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			text2 = CCFileUtils.fullPathFromRelativeFile(text2, text);
		}
		else
		{
			text2 = text;
			int num = text.IndexOf("/");
			if (num < 0)
			{
				num = text.IndexOf("\\");
			}
			if (num > 0)
			{
				text2 = text.Substring(0, num) + "/images" + text.Substring(num);
			}
			CCLog.Log("cocos2d: CCSpriteFrameCache: Trying to use file {0} as texture", text2);
		}
		CCTexture2D cCTexture2D = CCTextureCache.sharedTextureCache().addImage(text2);
		if (cCTexture2D != null)
		{
			addSpriteFramesWithDictionary(dictionary, cCTexture2D);
		}
		else
		{
			CCLog.Log("cocos2d: CCSpriteFrameCache: Couldn't load texture");
		}
	}

	public void addSpriteFramesWithFile(string plist, string textureFileName)
	{
		CCTexture2D cCTexture2D = CCTextureCache.sharedTextureCache().addImage(textureFileName);
		if (cCTexture2D != null)
		{
			addSpriteFramesWithFile(plist, cCTexture2D);
			return;
		}
		CCLog.Log("cocos2d: CCSpriteFrameCache: couldn't load texture file. File not found {0}", textureFileName);
	}

	public void addSpriteFramesWithFile(string pszPlist, CCTexture2D pobTexture)
	{
		string pFileName = CCFileUtils.fullPathFromRelativePath(pszPlist);
		Dictionary<string, object> pobDictionary = CCFileUtils.dictionaryWithContentsOfFile(pFileName);
		addSpriteFramesWithDictionary(pobDictionary, pobTexture);
	}

	public void addSpriteFrame(CCSpriteFrame pobFrame, string pszFrameName)
	{
		m_pSpriteFrames.Add(pszFrameName, pobFrame);
	}

	public void removeSpriteFrames()
	{
		m_pSpriteFrames.Clear();
		m_pSpriteFramesAliases.Clear();
	}

	public void removeUnusedSpriteFrames()
	{
	}

	public void removeSpriteFrameByName(string pszName)
	{
		if (!string.IsNullOrEmpty(pszName))
		{
			string text = m_pSpriteFramesAliases[pszName];
			if (!string.IsNullOrEmpty(text))
			{
				m_pSpriteFrames.Remove(text);
				m_pSpriteFramesAliases.Remove(text);
			}
			else
			{
				m_pSpriteFrames.Remove(pszName);
			}
		}
	}

	public void removeSpriteFramesFromFile(string plist)
	{
		string pFileName = CCFileUtils.fullPathFromRelativePath(plist);
		Dictionary<string, object> dictionary = CCFileUtils.dictionaryWithContentsOfFile(pFileName);
		removeSpriteFramesFromDictionary(dictionary);
	}

	public void removeSpriteFramesFromDictionary(Dictionary<string, object> dictionary)
	{
		Dictionary<string, object> dictionary2 = (Dictionary<string, object>)dictionary["frames"];
		List<string> list = new List<string>();
		foreach (string key in dictionary2.Keys)
		{
			if (m_pSpriteFrames.ContainsKey(key))
			{
				list.Remove(key);
			}
		}
		foreach (string item in list)
		{
			m_pSpriteFrames.Remove(item);
		}
	}

	public void removeSpriteFramesFromTexture(CCTexture2D texture)
	{
		List<string> list = new List<string>();
		foreach (string key in m_pSpriteFrames.Keys)
		{
			CCSpriteFrame cCSpriteFrame = m_pSpriteFrames[key];
			if (cCSpriteFrame != null && cCSpriteFrame.Texture.Name == texture.Name)
			{
				list.Add(key);
			}
		}
		foreach (string item in list)
		{
			m_pSpriteFrames.Remove(item);
		}
	}

	public CCSpriteFrame spriteFrameByName(string pszName)
	{
		CCSpriteFrame cCSpriteFrame = m_pSpriteFrames[pszName];
		if (cCSpriteFrame == null)
		{
			string text = m_pSpriteFramesAliases[pszName];
			if (text != null)
			{
				cCSpriteFrame = m_pSpriteFrames[text];
				if (cCSpriteFrame == null)
				{
					CCLog.Log("cocos2d: CCSpriteFrameCahce: Frame '{0}' not found", pszName);
				}
			}
		}
		return cCSpriteFrame;
	}

	public static CCSpriteFrameCache sharedSpriteFrameCache()
	{
		if (pSharedSpriteFrameCache == null)
		{
			pSharedSpriteFrameCache = new CCSpriteFrameCache();
			pSharedSpriteFrameCache.init();
		}
		return pSharedSpriteFrameCache;
	}

	public static void purgeSharedSpriteFrameCache()
	{
		pSharedSpriteFrameCache = null;
	}
}
