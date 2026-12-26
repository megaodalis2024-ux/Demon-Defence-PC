using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCTextureCache : CCObject
{
	protected Dictionary<string, CCTexture2D> m_pTextures;

	private object m_pDictLock;

	private object m_pContextLock;

	private static CCTextureCache g_sharedTextureCache;

	private CCTextureCache()
	{
		m_pTextures = new Dictionary<string, CCTexture2D>();
		m_pDictLock = new object();
		m_pContextLock = new object();
	}

	~CCTextureCache()
	{
		CCLog.Log("cocos2d: deallocing CCTextureCache.");
		m_pTextures.Clear();
	}

	public static CCTextureCache sharedTextureCache()
	{
		if (g_sharedTextureCache == null)
		{
			g_sharedTextureCache = new CCTextureCache();
		}
		return g_sharedTextureCache;
	}

	public static void purgeSharedTextureCache()
	{
		g_sharedTextureCache = null;
	}

	public CCTexture2D addImage(string fileimage)
	{
		CCTexture2D value;
		lock (m_pDictLock)
		{
			if (!m_pTextures.TryGetValue(fileimage, out value))
			{
				// PC: reemplazo HD desde ContentHD/ si existe y esta activado; si no, el XNB original.
				Texture2D texture = DemonDefencePC.HdTextures.Load(fileimage, out bool isHd, out int logicalWidth, out int logicalHeight);
				value = new CCTexture2D();
				if (!(isHd ? value.initWithHdTexture(texture, logicalWidth, logicalHeight) : value.initWithTexture(texture)))
				{
					return null;
				}
				value.SourceKey = fileimage;
				DemonDefencePC.HdTextures.Track(value);
				m_pTextures.Add(fileimage, value);
			}
		}
		return value;
	}

	public CCTexture2D textureForKey(string key)
	{
		CCTexture2D value = null;
		try
		{
			m_pTextures.TryGetValue(key, out value);
		}
		catch (ArgumentNullException)
		{
			CCLog.Log("Texture of key {0} is not exist.", key);
		}
		return value;
	}

	public void removeAllTextures()
	{
		m_pTextures.Clear();
	}

	public void removeUnusedTextures()
	{
	}

	public void removeTexture(CCTexture2D texture)
	{
		if (texture == null)
		{
			return;
		}
		string text = null;
		foreach (KeyValuePair<string, CCTexture2D> pTexture in m_pTextures)
		{
			if (pTexture.Value == texture)
			{
				text = pTexture.Key;
				break;
			}
		}
		if (text != null)
		{
			m_pTextures.Remove(text);
		}
	}

	public void removeTextureForKey(string textureKeyName)
	{
		if (textureKeyName != null)
		{
			m_pTextures.Remove(textureKeyName);
		}
	}

	public void dumpCachedTextureInfo()
	{
	}

	public CCTexture2D addPVRImage(string filename)
	{
		throw new NotImplementedException();
	}
}
