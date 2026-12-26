namespace cocos2d;

public interface ICCSAXDelegator
{
	void startElement(object ctx, string name, string[] atts);

	void endElement(object ctx, string name);

	void textHandler(object ctx, byte[] ch, int len);
}
