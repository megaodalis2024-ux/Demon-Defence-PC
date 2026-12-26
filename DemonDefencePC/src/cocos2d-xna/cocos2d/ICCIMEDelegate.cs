namespace cocos2d;

public interface ICCIMEDelegate
{
	bool attachWithIME();

	bool detachWithIME();

	bool canAttachWithIME();

	void didAttachWithIME();

	bool canDetachWithIME();

	void didDetachWithIME();

	void insertText(string text, int len);

	void deleteBackward();

	string getContentText();

	void keyboardWillShow(CCIMEKeyboardNotificationInfo info);

	void keyboardDidShow(CCIMEKeyboardNotificationInfo info);

	void keyboardWillHide(CCIMEKeyboardNotificationInfo info);

	void keyboardDidHide(CCIMEKeyboardNotificationInfo info);
}
