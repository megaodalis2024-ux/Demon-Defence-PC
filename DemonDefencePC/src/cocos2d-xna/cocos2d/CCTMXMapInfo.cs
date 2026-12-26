using System.Collections.Generic;
using System.IO;
using System.Linq;
using ComponentAce.Compression.Libs.zlib;
using ICSharpCode.SharpZipLib.GZip;

namespace cocos2d;

public class CCTMXMapInfo : CCObject, ICCSAXDelegator
{
	protected int m_nOrientation;

	protected CCSize m_tMapSize;

	protected CCSize m_tTileSize;

	protected List<CCTMXLayerInfo> m_pLayers;

	protected List<CCTMXTilesetInfo> m_pTilesets;

	protected List<CCTMXObjectGroup> m_pObjectGroups;

	protected int m_nParentElement;

	protected int m_uParentGID;

	protected int m_nLayerAttribs;

	protected bool m_bStoringCharacters;

	protected Dictionary<string, string> m_pProperties;

	protected string m_sTMXFileName;

	protected byte[] m_sCurrentString;

	protected Dictionary<int, Dictionary<string, string>> m_pTileProperties;

	public int Orientation
	{
		get
		{
			return m_nOrientation;
		}
		set
		{
			m_nOrientation = value;
		}
	}

	public CCSize MapSize
	{
		get
		{
			return m_tMapSize;
		}
		set
		{
			m_tMapSize = value;
		}
	}

	public CCSize TileSize
	{
		get
		{
			return m_tTileSize;
		}
		set
		{
			m_tTileSize = value;
		}
	}

	public virtual List<CCTMXLayerInfo> Layers
	{
		get
		{
			return m_pLayers;
		}
		set
		{
			m_pLayers = value;
		}
	}

	public virtual List<CCTMXTilesetInfo> Tilesets
	{
		get
		{
			return m_pTilesets;
		}
		set
		{
			m_pTilesets = value;
		}
	}

	public virtual List<CCTMXObjectGroup> ObjectGroups
	{
		get
		{
			return m_pObjectGroups;
		}
		set
		{
			m_pObjectGroups = value;
		}
	}

	public int ParentElement
	{
		get
		{
			return m_nParentElement;
		}
		set
		{
			m_nParentElement = value;
		}
	}

	public int ParentGID
	{
		get
		{
			return m_uParentGID;
		}
		set
		{
			m_uParentGID = value;
		}
	}

	public int LayerAttribs
	{
		get
		{
			return m_nLayerAttribs;
		}
		set
		{
			m_nLayerAttribs = value;
		}
	}

	public bool StoringCharacters
	{
		get
		{
			return m_bStoringCharacters;
		}
		set
		{
			m_bStoringCharacters = value;
		}
	}

	public Dictionary<string, string> Properties
	{
		get
		{
			return m_pProperties;
		}
		set
		{
			m_pProperties = value;
		}
	}

	public string TMXFileName
	{
		get
		{
			return m_sTMXFileName;
		}
		set
		{
			m_sTMXFileName = value;
		}
	}

	public byte[] CurrentString
	{
		get
		{
			return m_sCurrentString;
		}
		set
		{
			m_sCurrentString = value;
		}
	}

	public Dictionary<int, Dictionary<string, string>> TileProperties
	{
		get
		{
			return m_pTileProperties;
		}
		set
		{
			m_pTileProperties = value;
		}
	}

	public static CCTMXMapInfo formatWithTMXFile(string tmxFile)
	{
		CCTMXMapInfo cCTMXMapInfo = new CCTMXMapInfo();
		if (cCTMXMapInfo.initWithTMXFile(tmxFile))
		{
			return cCTMXMapInfo;
		}
		return null;
	}

	public bool initWithTMXFile(string tmxFile)
	{
		m_pTilesets = new List<CCTMXTilesetInfo>();
		m_pLayers = new List<CCTMXLayerInfo>();
		m_sTMXFileName = CCFileUtils.fullPathFromRelativePath(tmxFile);
		m_pObjectGroups = new List<CCTMXObjectGroup>();
		m_pProperties = new Dictionary<string, string>();
		m_pTileProperties = new Dictionary<int, Dictionary<string, string>>();
		m_sCurrentString = null;
		m_bStoringCharacters = false;
		m_nLayerAttribs = 1;
		m_nParentElement = 0;
		return parseXMLFile(m_sTMXFileName);
	}

	public bool parseXMLFile(string xmlFilename)
	{
		CCSAXParser cCSAXParser = new CCSAXParser();
		if (!cCSAXParser.init("UTF-8"))
		{
			return false;
		}
		cCSAXParser.setDelegator(this);
		return cCSAXParser.parse(xmlFilename);
	}

	public void startElement(object ctx, string name, string[] atts)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (atts != null && atts[0] != null)
		{
			for (int i = 0; i + 1 < atts.Length; i += 2)
			{
				string key = atts[i];
				string value = atts[i + 1];
				dictionary.Add(key, value);
			}
		}
		switch (name)
		{
		case "map":
		{
			string text = dictionary["version"];
			if (text != "1.0")
			{
				CCLog.Log("cocos2d: TMXFormat: Unsupported TMX version: {0}", text);
			}
			switch (dictionary["orientation"])
			{
			case "orthogonal":
				Orientation = 0;
				break;
			case "isometric":
				Orientation = 2;
				break;
			case "hexagonal":
				Orientation = 1;
				break;
			default:
				CCLog.Log("cocos2d: TMXFomat: Unsupported orientation: {0}", Orientation);
				break;
			}
			CCSize cCSize2 = new CCSize();
			cCSize2.width = ccUtils.ccParseFloat(dictionary["width"]);
			cCSize2.height = ccUtils.ccParseFloat(dictionary["height"]);
			MapSize = cCSize2;
			CCSize cCSize3 = new CCSize();
			cCSize3.width = ccUtils.ccParseFloat(dictionary["tilewidth"]);
			cCSize3.height = ccUtils.ccParseFloat(dictionary["tileheight"]);
			TileSize = cCSize3;
			ParentElement = 1;
			break;
		}
		case "tileset":
		{
			if (dictionary.Keys.Contains("source"))
			{
				string pszFilename = dictionary["source"];
				pszFilename = CCFileUtils.fullPathFromRelativeFile(pszFilename, TMXFileName);
				parseXMLFile(pszFilename);
				break;
			}
			CCTMXTilesetInfo cCTMXTilesetInfo = new CCTMXTilesetInfo();
			cCTMXTilesetInfo.m_sName = dictionary["name"];
			cCTMXTilesetInfo.m_uFirstGid = ccUtils.ccParseInt(dictionary["firstgid"]);
			if (dictionary.Keys.Contains("spacing"))
			{
				cCTMXTilesetInfo.m_uSpacing = ccUtils.ccParseInt(dictionary["spacing"]);
			}
			if (dictionary.Keys.Contains("margin"))
			{
				cCTMXTilesetInfo.m_uMargin = ccUtils.ccParseInt(dictionary["margin"]);
			}
			CCSize cCSize = new CCSize();
			cCSize.width = ccUtils.ccParseFloat(dictionary["tilewidth"]);
			cCSize.height = ccUtils.ccParseFloat(dictionary["tileheight"]);
			cCTMXTilesetInfo.m_tTileSize = cCSize;
			Tilesets.Add(cCTMXTilesetInfo);
			break;
		}
		case "tile":
		{
			CCTMXTilesetInfo cCTMXTilesetInfo3 = Tilesets.LastOrDefault();
			Dictionary<string, string> value8 = new Dictionary<string, string>();
			ParentGID = cCTMXTilesetInfo3.m_uFirstGid + ccUtils.ccParseInt(dictionary["id"]);
			TileProperties.Add(ParentGID, value8);
			ParentElement = 5;
			break;
		}
		case "layer":
		{
			CCTMXLayerInfo cCTMXLayerInfo2 = new CCTMXLayerInfo();
			cCTMXLayerInfo2.m_sName = dictionary["name"];
			CCSize cCSize4 = new CCSize();
			cCSize4.width = ccUtils.ccParseFloat(dictionary["width"]);
			cCSize4.height = ccUtils.ccParseFloat(dictionary["height"]);
			cCTMXLayerInfo2.m_tLayerSize = cCSize4;
			cCTMXLayerInfo2.m_pTiles = new int[(int)cCSize4.width * (int)cCSize4.height];
			if (dictionary.Keys.Contains("visible"))
			{
				string text4 = dictionary["visible"];
				cCTMXLayerInfo2.m_bVisible = !(text4 == "0");
			}
			else
			{
				cCTMXLayerInfo2.m_bVisible = true;
			}
			if (dictionary.Keys.Contains("opacity"))
			{
				string toParse = dictionary["opacity"];
				cCTMXLayerInfo2.m_cOpacity = (byte)(255f * ccUtils.ccParseFloat(toParse));
			}
			else
			{
				cCTMXLayerInfo2.m_cOpacity = byte.MaxValue;
			}
			float x = (dictionary.Keys.Contains("x") ? ccUtils.ccParseFloat(dictionary["x"]) : 0f);
			float y = (dictionary.Keys.Contains("y") ? ccUtils.ccParseFloat(dictionary["y"]) : 0f);
			cCTMXLayerInfo2.m_tOffset = new CCPoint(x, y);
			Layers.Add(cCTMXLayerInfo2);
			ParentElement = 2;
			break;
		}
		case "objectgroup":
		{
			CCTMXObjectGroup cCTMXObjectGroup3 = new CCTMXObjectGroup();
			cCTMXObjectGroup3.GroupName = dictionary["name"];
			CCPoint cCPoint = new CCPoint();
			if (dictionary.ContainsKey("x"))
			{
				cCPoint.x = ccUtils.ccParseFloat(dictionary["x"]) * TileSize.width;
			}
			if (dictionary.ContainsKey("y"))
			{
				cCPoint.y = ccUtils.ccParseFloat(dictionary["y"]) * TileSize.height;
			}
			cCTMXObjectGroup3.PositionOffset = cCPoint;
			ObjectGroups.Add(cCTMXObjectGroup3);
			ParentElement = 3;
			break;
		}
		case "image":
		{
			CCTMXTilesetInfo cCTMXTilesetInfo2 = Tilesets.LastOrDefault();
			string pszFilename2 = dictionary["source"];
			cCTMXTilesetInfo2.m_sSourceImage = CCFileUtils.fullPathFromRelativeFile(pszFilename2, TMXFileName);
			break;
		}
		case "data":
		{
			string text2 = (dictionary.ContainsKey("encoding") ? dictionary["encoding"] : "");
			string text3 = (dictionary.ContainsKey("compression") ? dictionary["compression"] : "");
			if (text2 == "base64")
			{
				int layerAttribs = LayerAttribs;
				LayerAttribs = layerAttribs | 2;
				StoringCharacters = true;
				if (text3 == "gzip")
				{
					layerAttribs = LayerAttribs;
					LayerAttribs = layerAttribs | 4;
				}
				else if (text3 == "zlib")
				{
					layerAttribs = LayerAttribs;
					LayerAttribs = layerAttribs | 8;
				}
			}
			break;
		}
		case "object":
		{
			CCTMXObjectGroup cCTMXObjectGroup4 = ObjectGroups.LastOrDefault();
			Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
			string key7 = "name";
			string value7 = (dictionary.ContainsKey("name") ? dictionary["name"] : "");
			dictionary4.Add(key7, value7);
			key7 = "type";
			value7 = (dictionary.ContainsKey("type") ? dictionary["type"] : "");
			dictionary4.Add(key7, value7);
			int num = ccUtils.ccParseInt(dictionary["x"]) + (int)cCTMXObjectGroup4.PositionOffset.x;
			key7 = "x";
			value7 = num.ToString();
			dictionary4.Add(key7, value7);
			int num2 = ccUtils.ccParseInt(dictionary["y"]) + (int)cCTMXObjectGroup4.PositionOffset.y;
			num2 = (int)(MapSize.height * TileSize.height) - num2 - (dictionary.ContainsKey("height") ? ccUtils.ccParseInt(dictionary["height"]) : 0);
			key7 = "y";
			value7 = num2.ToString();
			dictionary4.Add(key7, value7);
			key7 = "width";
			value7 = (dictionary.ContainsKey("width") ? dictionary["width"] : "");
			dictionary4.Add(key7, value7);
			key7 = "height";
			value7 = (dictionary.ContainsKey("height") ? dictionary["height"] : "");
			dictionary4.Add(key7, value7);
			cCTMXObjectGroup4.Objects.Add(dictionary4);
			ParentElement = 4;
			break;
		}
		case "property":
			if (ParentElement == 0)
			{
				CCLog.Log("TMX tile map: Parent element is unsupported. Cannot add property named '{0}' with value '{1}'", dictionary["name"], dictionary["value"]);
			}
			else if (ParentElement == 1)
			{
				string value2 = dictionary["value"];
				string key2 = dictionary["name"];
				Properties.Add(key2, value2);
			}
			else if (ParentElement == 2)
			{
				CCTMXLayerInfo cCTMXLayerInfo = Layers.LastOrDefault();
				string value3 = dictionary["value"];
				string key3 = dictionary["name"];
				cCTMXLayerInfo.Properties.Add(key3, value3);
			}
			else if (ParentElement == 3)
			{
				CCTMXObjectGroup cCTMXObjectGroup = ObjectGroups.LastOrDefault();
				string value4 = dictionary["value"];
				string key4 = dictionary["name"];
				cCTMXObjectGroup.Properties.Add(key4, value4);
			}
			else if (ParentElement == 4)
			{
				CCTMXObjectGroup cCTMXObjectGroup2 = ObjectGroups.LastOrDefault();
				Dictionary<string, string> dictionary2 = cCTMXObjectGroup2.Objects.LastOrDefault();
				string key5 = dictionary["name"];
				string value5 = dictionary["value"];
				dictionary2.Add(key5, value5);
			}
			else if (ParentElement == 5)
			{
				Dictionary<string, string> dictionary3 = TileProperties[ParentGID];
				string key6 = dictionary["name"];
				string value6 = dictionary["value"];
				dictionary3.Add(key6, value6);
			}
			break;
		}
		if (dictionary != null)
		{
			dictionary = null;
		}
	}

	public void endElement(object ctx, string elementName)
	{
		byte[] currentString = CurrentString;
		if (elementName == "data" && (LayerAttribs & 2) != 0)
		{
			StoringCharacters = false;
			CCTMXLayerInfo cCTMXLayerInfo = Layers.LastOrDefault();
			if ((LayerAttribs & 0xC) != 0)
			{
				using MemoryStream memoryStream = new MemoryStream(currentString, writable: false);
				if ((LayerAttribs & 4) != 0)
				{
					using GZipInputStream input = new GZipInputStream(memoryStream);
					using BinaryReader binaryReader = new BinaryReader(input);
					for (int i = 0; i < cCTMXLayerInfo.m_pTiles.Length; i++)
					{
						cCTMXLayerInfo.m_pTiles[i] = binaryReader.ReadInt32();
					}
				}
				if ((LayerAttribs & 8) != 0)
				{
					using ZInputStream zInputStream = new ZInputStream(memoryStream);
					for (int j = 0; j < cCTMXLayerInfo.m_pTiles.Length; j++)
					{
						cCTMXLayerInfo.m_pTiles[j] = zInputStream.Read();
						zInputStream.Read();
						zInputStream.Read();
						zInputStream.Read();
					}
				}
			}
			else
			{
				for (int k = 0; k < cCTMXLayerInfo.m_pTiles.Length; k++)
				{
					cCTMXLayerInfo.m_pTiles[k] = currentString[k * 4];
				}
			}
			CurrentString = null;
		}
		else
		{
			switch (elementName)
			{
			case "map":
				ParentElement = 0;
				break;
			case "layer":
				ParentElement = 0;
				break;
			case "objectgroup":
				ParentElement = 0;
				break;
			case "object":
				ParentElement = 0;
				break;
			}
		}
	}

	public void textHandler(object ctx, byte[] ch, int len)
	{
		if (StoringCharacters)
		{
			CurrentString = ch;
		}
	}
}
