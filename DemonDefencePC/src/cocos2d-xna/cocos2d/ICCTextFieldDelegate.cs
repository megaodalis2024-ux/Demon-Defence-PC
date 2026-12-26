namespace cocos2d;

public interface ICCTextFieldDelegate
{
	bool onTextFieldAttachWithIME(CCTextFieldTTF sender);

	bool onTextFieldDetachWithIME(CCTextFieldTTF sender);

	bool onTextFieldInsertText(CCTextFieldTTF sender, string text, int nLen);

	bool onTextFieldDeleteBackward(CCTextFieldTTF sender, string delText, int nLen);

	bool onDraw(CCTextFieldTTF sender);
}
