using System;
using System.Collections.Generic;
using System.Linq;

namespace cocos2d;

public class CCLabelBMFont : CCSpriteBatchNode, ICCLabelProtocol, ICCRGBAProtocol
{
	private const uint kCCBMFontMaxChars = 2048u;

	public static Dictionary<string, CCBMFontConfiguration> configurations;

	private byte m_cOpacity;

	private ccColor3B m_tColor;

	private bool m_bIsOpacityModifyRGB;

	protected string m_sString = "";

	protected CCBMFontConfiguration m_pConfiguration;

	public byte Opacity
	{
		get
		{
			return m_cOpacity;
		}
		set
		{
			m_cOpacity = value;
		}
	}

	public ccColor3B Color
	{
		get
		{
			return m_tColor;
		}
		set
		{
			m_tColor.r = value.r;
			m_tColor.g = value.g;
			m_tColor.b = value.b;
			createFontChars();
		}
	}

	public bool IsOpacityModifyRGB
	{
		get
		{
			return m_bIsOpacityModifyRGB;
		}
		set
		{
			m_bIsOpacityModifyRGB = value;
		}
	}

	public override CCPoint anchorPoint
	{
		get
		{
			return base.anchorPoint;
		}
		set
		{
			if (!CCPoint.CCPointEqualToPoint(value, m_tAnchorPoint))
			{
				base.anchorPoint = value;
				createFontChars();
			}
		}
	}

	public static CCLabelBMFont labelWithString(string str, string fntFile)
	{
		CCLabelBMFont cCLabelBMFont = new CCLabelBMFont();
		if (cCLabelBMFont.initWithString(str, fntFile))
		{
			return cCLabelBMFont;
		}
		return null;
	}

	public bool initWithString(string theString, string fntFile)
	{
		m_pConfiguration = FNTConfigLoadFile(fntFile);
		if (initWithFile(m_pConfiguration.m_sAtlasName, theString.Length))
		{
			m_cOpacity = byte.MaxValue;
			m_tColor = new ccColor3B(byte.MaxValue, byte.MaxValue, byte.MaxValue);
			m_tContentSize = new CCSize(0f, 0f);
			m_bIsOpacityModifyRGB = m_pobTextureAtlas.Texture.HasPremultipliedAlpha;
			anchorPoint = new CCPoint(0.5f, 0.5f);
			setString(theString);
			return true;
		}
		return false;
	}

	public virtual void setString(string label)
	{
		m_sString = label;
		if (m_pChildren != null && m_pChildren.Count != 0)
		{
			for (int i = 0; i < m_pChildren.Count; i++)
			{
				CCNode cCNode = m_pChildren[i];
				if (cCNode != null)
				{
					cCNode.visible = false;
				}
			}
		}
		createFontChars();
	}

	public virtual string getString()
	{
		return m_sString;
	}

	public void createFontChars()
	{
		int num = 0;
		int num2 = 0;
		int first = -1;
		int num3 = 0;
		CCSize cCSize = new CCSize(0f, 0f);
		int num4 = 0;
		int num5 = 0;
		int num6 = 1;
		int length = m_sString.Length;
		if (length == 0)
		{
			return;
		}
		for (int i = 0; i < length - 1; i++)
		{
			ushort num7 = m_sString[i];
			if (num7 == 10)
			{
				num6++;
			}
		}
		num5 = m_pConfiguration.m_uCommonHeight * num6;
		num2 = -(m_pConfiguration.m_uCommonHeight - m_pConfiguration.m_uCommonHeight * num6);
		for (int j = 0; j < length; j++)
		{
			int num8 = m_sString[j];
			if ((long)num8 >= 2048L)
			{
				throw new ArgumentException("LabelBMFont: character " + m_sString[j] + " outside of max font characters, which is " + 2048u);
			}
			if (num8 == 10)
			{
				num = 0;
				num2 -= m_pConfiguration.m_uCommonHeight;
				continue;
			}
			num3 = kerningAmountForFirst(first, num8);
			if (!m_pConfiguration.m_pBitmapFontArray.ContainsKey(num8))
			{
				throw new ArgumentException("Character " + num8 + " in LabelBMFont is not in the font definition.");
			}
			ccBMFontDef ccBMFontDef2 = m_pConfiguration.m_pBitmapFontArray[num8];
			CCRect rect = ccBMFontDef2.rect;
			CCSprite cCSprite = (CCSprite)getChildByTag(j);
			if (cCSprite == null)
			{
				cCSprite = new CCSprite();
				cCSprite.initWithBatchNodeRectInPixels(this, rect);
				addChild(cCSprite, 0, j);
			}
			else
			{
				cCSprite.setTextureRectInPixels(rect, rotated: false, rect.size);
				cCSprite.visible = true;
				cCSprite.Opacity = byte.MaxValue;
			}
			float num9 = m_pConfiguration.m_uCommonHeight - ccBMFontDef2.yOffset;
			cCSprite.positionInPixels = new CCPoint((float)(num + ccBMFontDef2.xOffset) + ccBMFontDef2.rect.size.width / 2f + (float)num3, (float)num2 + num9 - rect.size.height / 2f);
			num += m_pConfiguration.m_pBitmapFontArray[num8].xAdvance + num3;
			first = num8;
			cCSprite.IsOpacityModifyRGB = m_bIsOpacityModifyRGB;
			cCSprite.Color = m_tColor;
			if (m_cOpacity != byte.MaxValue)
			{
				cCSprite.Opacity = m_cOpacity;
			}
			if (num4 < num)
			{
				num4 = num;
			}
		}
		cCSize.width = num4;
		cCSize.height = num5;
		contentSizeInPixels = cCSize;
	}

	public virtual ICCRGBAProtocol convertToRGBAProtocol()
	{
		return this;
	}

	public virtual ICCLabelProtocol convertToLabelProtocol()
	{
		return this;
	}

	private char atlasNameFromFntFile(string fntFile)
	{
		throw new NotImplementedException();
	}

	private int kerningAmountForFirst(int first, int second)
	{
		int result = 0;
		int key = (first << 16) | (second & 0xFFFF);
		if (m_pConfiguration.m_pKerningDictionary != null && m_pConfiguration.m_pKerningDictionary.ContainsKey(key))
		{
			tKerningHashElement tKerningHashElement2 = m_pConfiguration.m_pKerningDictionary[key];
			if (tKerningHashElement2 != null)
			{
				result = tKerningHashElement2.amount;
			}
		}
		return result;
	}

	private static CCBMFontConfiguration FNTConfigLoadFile(string file)
	{
		CCBMFontConfiguration cCBMFontConfiguration = null;
		if (configurations == null)
		{
			configurations = new Dictionary<string, CCBMFontConfiguration>();
		}
		if (!configurations.Keys.Contains(file))
		{
			cCBMFontConfiguration = CCBMFontConfiguration.configurationWithFNTFile(file);
			configurations.Add(file, cCBMFontConfiguration);
		}
		else
		{
			cCBMFontConfiguration = configurations[file];
		}
		return cCBMFontConfiguration;
	}

	public static void FNTConfigRemoveCache()
	{
		throw new NotImplementedException();
	}

	public static void purgeCachedData()
	{
		FNTConfigRemoveCache();
	}
}
