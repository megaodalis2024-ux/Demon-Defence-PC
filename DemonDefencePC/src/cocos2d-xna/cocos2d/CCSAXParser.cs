using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using cocos2d.Framework;

namespace cocos2d;

public class CCSAXParser
{
	private ICCSAXDelegator m_pDelegator;

	public bool init(string pszEncoding)
	{
		return true;
	}

	public bool parse(string pszFile)
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
		Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
		CCContent cCContent = CCApplication.sharedApplication().content.Load<CCContent>(pszFile);
		string content = cCContent.Content;
		if (cCContent == null)
		{
			return false;
		}
		TextReader input = new StringReader(content);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.DtdProcessing = DtdProcessing.Ignore;
		XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (xmlReader.Read())
		{
			string name = xmlReader.Name;
			switch (xmlReader.NodeType)
			{
			case XmlNodeType.Element:
			{
				string[] array = null;
				if (name == "map")
				{
					num2 = ccUtils.ccParseInt(xmlReader.GetAttribute("width"));
					num3 = ccUtils.ccParseInt(xmlReader.GetAttribute("height"));
				}
				if (xmlReader.HasAttributes)
				{
					array = new string[xmlReader.AttributeCount * 2];
					xmlReader.MoveToFirstAttribute();
					int num4 = 0;
					array[0] = xmlReader.Name;
					array[1] = xmlReader.Value;
					num4 += 2;
					while (xmlReader.MoveToNextAttribute())
					{
						array[num4] = xmlReader.Name;
						array[num4 + 1] = xmlReader.Value;
						num4 += 2;
					}
					xmlReader.MoveToElement();
				}
				startElement(this, name, array);
				byte[] array2 = null;
				switch (name)
				{
				case "data":
					if (array != null)
					{
						string text = "";
						for (int i = 0; i < array.Length; i++)
						{
							if (array[i] == "encoding")
							{
								text = array[i + 1];
							}
						}
						if (text == "base64")
						{
							int num5 = num2 * num3 * 4 + 1024;
							array2 = new byte[num5];
							xmlReader.ReadElementContentAsBase64(array2, 0, num5);
						}
						else
						{
							string s2 = xmlReader.ReadElementContentAsString();
							array2 = Encoding.UTF8.GetBytes(s2);
						}
					}
					textHandler(this, array2, array2.Length);
					endElement(this, name);
					break;
				case "key":
				case "integer":
				case "real":
				case "string":
				case "true":
				case "false":
				{
					string s = xmlReader.ReadElementContentAsString();
					array2 = Encoding.UTF8.GetBytes(s);
					textHandler(this, array2, array2.Length);
					endElement(this, name);
					break;
				}
				default:
				{
					IXmlLineInfo xmlLineInfo = (IXmlLineInfo)xmlReader;
					CCLog.Log("Failed to handle XML tag: " + name + " in " + xmlLineInfo.LineNumber + "@" + xmlLineInfo.LinePosition + ":" + pszFile);
					break;
				}
				}
				break;
			}
			case XmlNodeType.EndElement:
				endElement(this, xmlReader.Name);
				num++;
				break;
			}
		}
		return true;
	}

	public void setDelegator(ICCSAXDelegator pDelegator)
	{
		m_pDelegator = pDelegator;
	}

	public static void startElement(object ctx, string name, string[] atts)
	{
		((CCSAXParser)ctx).m_pDelegator.startElement(ctx, name, atts);
	}

	public static void endElement(object ctx, string name)
	{
		((CCSAXParser)ctx).m_pDelegator.endElement(ctx, name);
	}

	public static void textHandler(object ctx, byte[] ch, int len)
	{
		((CCSAXParser)ctx).m_pDelegator.textHandler(ctx, ch, len);
	}
}
