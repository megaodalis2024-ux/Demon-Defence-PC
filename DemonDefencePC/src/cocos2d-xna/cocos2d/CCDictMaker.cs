using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace cocos2d;

public class CCDictMaker : ICCSAXDelegator
{
	public Dictionary<string, object> m_pRootDict;

	public Dictionary<string, object> m_pCurDict;

	public Stack<Dictionary<string, object>> m_tDictStack = new Stack<Dictionary<string, object>>();

	public string m_sCurKey;

	public CCSAXState m_tState;

	public List<object> m_pArray;

	private Stack<List<object>> m_tArrayStack = new Stack<List<object>>();

	private Stack<CCSAXState> m_tStateStack = new Stack<CCSAXState>();

	public CCDictMaker()
	{
		m_tState = CCSAXState.SAX_NONE;
	}

	public Dictionary<string, object> dictionaryWithContentsOfFile(string pFileName)
	{
		CCSAXParser cCSAXParser = new CCSAXParser();
		if (!cCSAXParser.init("UTF-8"))
		{
			return null;
		}
		cCSAXParser.setDelegator(this);
		cCSAXParser.parse(pFileName);
		return m_pRootDict;
	}

	public void startElement(object ctx, string name, string[] atts)
	{
		switch (name)
		{
		case "dict":
		{
			m_pCurDict = new Dictionary<string, object>();
			if (m_pRootDict == null)
			{
				m_pRootDict = m_pCurDict;
			}
			m_tState = CCSAXState.SAX_DICT;
			CCSAXState cCSAXState = CCSAXState.SAX_NONE;
			if (m_tStateStack.Count != 0)
			{
				cCSAXState = m_tStateStack.FirstOrDefault();
			}
			if (CCSAXState.SAX_ARRAY == cCSAXState)
			{
				m_pArray.Add(m_pCurDict);
			}
			else if (CCSAXState.SAX_DICT == cCSAXState)
			{
				Dictionary<string, object> dictionary = m_tDictStack.FirstOrDefault();
				dictionary.Add(m_sCurKey, m_pCurDict);
			}
			m_tStateStack.Push(m_tState);
			m_tDictStack.Push(m_pCurDict);
			break;
		}
		case "key":
			m_tState = CCSAXState.SAX_KEY;
			break;
		case "integer":
			m_tState = CCSAXState.SAX_INT;
			break;
		case "real":
			m_tState = CCSAXState.SAX_REAL;
			break;
		case "string":
			m_tState = CCSAXState.SAX_STRING;
			break;
		case "array":
			m_tState = CCSAXState.SAX_ARRAY;
			m_pArray = new List<object>();
			switch ((m_tStateStack.Count == 0) ? CCSAXState.SAX_DICT : m_tStateStack.FirstOrDefault())
			{
			case CCSAXState.SAX_DICT:
				m_pCurDict.Add(m_sCurKey, m_pArray);
				break;
			case CCSAXState.SAX_ARRAY:
			{
				List<object> list = m_tArrayStack.FirstOrDefault();
				list.Add(m_pArray);
				break;
			}
			}
			m_tStateStack.Push(m_tState);
			m_tArrayStack.Push(m_pArray);
			break;
		default:
			m_tState = CCSAXState.SAX_NONE;
			break;
		}
	}

	public void endElement(object ctx, string name)
	{
		CCSAXState cCSAXState = ((m_tStateStack.Count > 0) ? CCSAXState.SAX_DICT : m_tStateStack.FirstOrDefault());
		switch (name)
		{
		case "dict":
			m_tStateStack.Pop();
			m_tDictStack.Pop();
			if (m_tDictStack.Count > 0)
			{
				m_pCurDict = m_tDictStack.FirstOrDefault();
			}
			break;
		case "array":
			m_tStateStack.Pop();
			m_tArrayStack.Pop();
			if (m_tArrayStack.Count > 0)
			{
				m_pArray = m_tArrayStack.FirstOrDefault();
			}
			break;
		case "true":
		{
			string text2 = "1";
			if (CCSAXState.SAX_ARRAY == cCSAXState)
			{
				m_pArray.Add(text2);
			}
			else if (CCSAXState.SAX_DICT == cCSAXState)
			{
				m_pCurDict.Add(m_sCurKey, text2);
			}
			break;
		}
		case "false":
		{
			string text = "0";
			if (CCSAXState.SAX_ARRAY == cCSAXState)
			{
				m_pArray.Add(text);
			}
			else if (CCSAXState.SAX_DICT == cCSAXState)
			{
				m_pCurDict.Add(m_sCurKey, text);
			}
			break;
		}
		}
		m_tState = CCSAXState.SAX_NONE;
	}

	public void textHandler(object ctx, byte[] s, int len)
	{
		if (m_tState == CCSAXState.SAX_NONE)
		{
			return;
		}
		CCSAXState cCSAXState = ((m_tStateStack.Count == 0) ? CCSAXState.SAX_DICT : m_tStateStack.FirstOrDefault());
		string empty = string.Empty;
		empty = Encoding.UTF8.GetString(s, 0, len);
		switch (m_tState)
		{
		case CCSAXState.SAX_KEY:
			m_sCurKey = empty;
			break;
		case CCSAXState.SAX_INT:
		case CCSAXState.SAX_REAL:
		case CCSAXState.SAX_STRING:
			if (CCSAXState.SAX_ARRAY == cCSAXState)
			{
				m_pArray.Add(empty);
			}
			else if (CCSAXState.SAX_DICT == cCSAXState)
			{
				m_pCurDict.Add(m_sCurKey, empty);
			}
			break;
		case CCSAXState.SAX_DICT:
			break;
		}
	}
}
