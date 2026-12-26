namespace cocos2d;

public class CCMenuItemImage : CCMenuItemSprite
{
	public static CCMenuItemImage itemFromNormalImage(string normalImage, string selectedImage)
	{
		return itemFromNormalImage(normalImage, selectedImage, null, null, null);
	}

	public static CCMenuItemImage itemFromNormalImage(string normalImage, string selectedImage, SelectorProtocol target, SEL_MenuHandler selector)
	{
		return itemFromNormalImage(normalImage, selectedImage, null, target, selector);
	}

	public static CCMenuItemImage itemFromNormalImage(string normalImage, string selectedImage, string disabledImage, SelectorProtocol target, SEL_MenuHandler selector)
	{
		CCMenuItemImage cCMenuItemImage = new CCMenuItemImage();
		if (cCMenuItemImage.initFromNormalImage(normalImage, selectedImage, disabledImage, target, selector))
		{
			return cCMenuItemImage;
		}
		return null;
	}

	public static CCMenuItemImage itemFromNormalImage(string normalImage, string selectedImage, string disabledImage)
	{
		CCMenuItemImage cCMenuItemImage = new CCMenuItemImage();
		if (cCMenuItemImage != null && cCMenuItemImage.initFromNormalImage(normalImage, selectedImage, disabledImage, null, null))
		{
			return cCMenuItemImage;
		}
		return null;
	}

	private bool initFromNormalImage(string normalImage, string selectedImage, string disabledImage, SelectorProtocol target, SEL_MenuHandler selector)
	{
		CCNode normalSprite = CCSprite.spriteWithFile(normalImage);
		CCNode selectedSprite = null;
		CCNode disabledSprite = null;
		if (selectedImage != null && !string.IsNullOrEmpty(selectedImage))
		{
			selectedSprite = CCSprite.spriteWithFile(selectedImage);
		}
		if (disabledImage != null && !string.IsNullOrEmpty(disabledImage))
		{
			disabledSprite = CCSprite.spriteWithFile(disabledImage);
		}
		return initFromNormalSprite(normalSprite, selectedSprite, disabledSprite, target, selector);
	}
}
