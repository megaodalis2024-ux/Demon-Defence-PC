namespace cocos2d.menu_nodes;

public class CCMenuItemAtlasFont : CCMenuItemLabel
{
	public static CCMenuItemAtlasFont itemFromString(string value, string charMapFile, int itemWidth, int itemHeight, char startCharMap)
	{
		return itemFromString(value, charMapFile, itemWidth, itemHeight, startCharMap, null, null);
	}

	public static CCMenuItemAtlasFont itemFromString(string value, string charMapFile, int itemWidth, int itemHeight, char startCharMap, SelectorProtocol target, SEL_MenuHandler selector)
	{
		CCMenuItemAtlasFont cCMenuItemAtlasFont = new CCMenuItemAtlasFont();
		cCMenuItemAtlasFont.initFromString(value, charMapFile, itemWidth, itemHeight, startCharMap, target, selector);
		return cCMenuItemAtlasFont;
	}

	public bool initFromString(string value, string charMapFile, int itemWidth, int itemHeight, char startCharMap, SelectorProtocol target, SEL_MenuHandler selector)
	{
		CCLabelAtlas cCLabelAtlas = new CCLabelAtlas();
		cCLabelAtlas.initWithString(value, charMapFile, itemWidth, itemHeight, startCharMap);
		initWithLabel(cCLabelAtlas, target, selector);
		return true;
	}
}
