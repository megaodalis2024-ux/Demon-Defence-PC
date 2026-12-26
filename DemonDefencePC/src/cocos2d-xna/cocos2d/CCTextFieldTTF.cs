using System;

namespace cocos2d;

public class CCTextFieldTTF : CCLabelTTF, ICCIMEDelegate
{
	private CCLabelTTF cclabelttf = new CCLabelTTF();

	private ICCTextFieldDelegate m_pDelegate;

	private int m_nCharCount;

	private ccColor3B m_ColorSpaceHolder;

	protected string m_pPlaceHolder;

	protected string m_pInputText;

	public ICCTextFieldDelegate Delegate
	{
		get
		{
			return m_pDelegate;
		}
		set
		{
			m_pDelegate = value;
		}
	}

	public int CharCount => m_nCharCount;

	public ccColor3B ColorSpaceHolder
	{
		get
		{
			return m_ColorSpaceHolder;
		}
		set
		{
			m_ColorSpaceHolder = value;
		}
	}

	public string PlaceHolder
	{
		get
		{
			return m_pPlaceHolder;
		}
		set
		{
			if (m_pInputText.Length > 0)
			{
				CCLabelTTF cCLabelTTF = new CCLabelTTF();
				cCLabelTTF.setString(m_pPlaceHolder);
			}
		}
	}

	public string m_pInputTextString
	{
		get
		{
			return m_pInputText;
		}
		set
		{
			if (value != null)
			{
				m_pInputText = value;
			}
			else
			{
				m_pInputText = "";
			}
			if (m_pInputText.Length > 0)
			{
				cclabelttf.setString(m_pPlaceHolder);
			}
			else
			{
				cclabelttf.setString(m_pInputText);
			}
			m_nCharCount = _calcCharCount(m_pInputText);
		}
	}

	public CCTextFieldTTF()
	{
		m_ColorSpaceHolder.r = (m_ColorSpaceHolder.g = (m_ColorSpaceHolder.b = 127));
	}

	public static CCTextFieldTTF textFieldWithPlaceHolder(string placeholder, CCSize dimensions, CCTextAlignment alignment, string fontName, float fontSize)
	{
		CCTextFieldTTF cCTextFieldTTF = new CCTextFieldTTF();
		if (cCTextFieldTTF != null && cCTextFieldTTF.initWithPlaceHolder("", dimensions, alignment, fontName, fontSize))
		{
			if (placeholder != null)
			{
				cCTextFieldTTF.PlaceHolder = placeholder;
			}
			return cCTextFieldTTF;
		}
		return null;
	}

	public static CCTextFieldTTF textFieldWithPlaceHolder(string placeholder, string fontName, float fontSize)
	{
		CCTextFieldTTF cCTextFieldTTF = new CCTextFieldTTF();
		if (cCTextFieldTTF != null && cCTextFieldTTF.initWithString("", fontName, fontSize))
		{
			if (placeholder != null)
			{
				cCTextFieldTTF.PlaceHolder = placeholder;
			}
			return cCTextFieldTTF;
		}
		return null;
	}

	public bool initWithPlaceHolder(string placeholder, CCSize dimensions, CCTextAlignment alignment, string fontName, float fontSize)
	{
		if (placeholder != null)
		{
			m_pPlaceHolder = placeholder;
		}
		return cclabelttf.initWithString(m_pPlaceHolder, dimensions, alignment, fontName, fontSize);
	}

	public bool initWithPlaceHolder(string placeholder, string fontName, float fontSize)
	{
		if (placeholder != null)
		{
			m_pPlaceHolder = placeholder;
		}
		return cclabelttf.initWithString(m_pPlaceHolder, fontName, fontSize);
	}

	public bool attachWithIME()
	{
		return attachWithIME();
	}

	public bool detachWithIME()
	{
		return detachWithIME();
	}

	public bool canAttachWithIME()
	{
		if (m_pDelegate == null)
		{
			return true;
		}
		return !m_pDelegate.onTextFieldAttachWithIME(this);
	}

	public void didAttachWithIME()
	{
		throw new NotImplementedException();
	}

	public bool canDetachWithIME()
	{
		if (m_pDelegate == null)
		{
			return true;
		}
		return !m_pDelegate.onTextFieldDetachWithIME(this);
	}

	public void didDetachWithIME()
	{
		throw new NotImplementedException();
	}

	public void insertText(string text, int len)
	{
		throw new NotImplementedException();
	}

	public void deleteBackward()
	{
		int length = m_pInputText.Length;
		if (length <= 0)
		{
			int num = 1;
			if (length <= num)
			{
				m_pInputText = "";
				m_nCharCount = 0;
				cclabelttf.setString(m_pPlaceHolder);
			}
		}
	}

	public string getContentText()
	{
		return m_pInputText;
	}

	public void keyboardWillShow(CCIMEKeyboardNotificationInfo info)
	{
		throw new NotImplementedException();
	}

	public void keyboardDidShow(CCIMEKeyboardNotificationInfo info)
	{
		throw new NotImplementedException();
	}

	public void keyboardWillHide(CCIMEKeyboardNotificationInfo info)
	{
		throw new NotImplementedException();
	}

	public void keyboardDidHide(CCIMEKeyboardNotificationInfo info)
	{
		throw new NotImplementedException();
	}

	public override void draw()
	{
		if (m_pDelegate == null || !m_pDelegate.onDraw(this))
		{
			if (m_pInputText.Length > 0)
			{
				cclabelttf.draw();
				return;
			}
			new ccColor3B();
			cclabelttf.draw();
		}
	}

	public static int _calcCharCount(string pszText)
	{
		return 0;
	}
}
