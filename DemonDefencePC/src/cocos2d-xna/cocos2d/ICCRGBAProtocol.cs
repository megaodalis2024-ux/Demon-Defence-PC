namespace cocos2d;

public interface ICCRGBAProtocol
{
	ccColor3B Color { get; set; }

	byte Opacity { get; set; }

	bool IsOpacityModifyRGB { get; set; }
}
