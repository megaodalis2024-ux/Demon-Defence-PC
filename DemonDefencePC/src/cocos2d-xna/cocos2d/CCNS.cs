using System.Collections.Generic;

namespace cocos2d;

public static class CCNS
{
	public static CCRect CCRectFromString(string pszContent)
	{
		CCRect result = new CCRect(0f, 0f, 0f, 0f);
		if (pszContent != null)
		{
			string text = pszContent;
			int num = text.IndexOf('{');
			int num2 = text.IndexOf('}');
			for (int i = 1; i < 3; i++)
			{
				if (num2 == -1)
				{
					break;
				}
				num2 = text.IndexOf('}', num2 + 1);
			}
			if (num != -1 && num2 != -1)
			{
				text = text.Substring(num + 1, num2 - num - 1);
				int num3 = text.IndexOf('}');
				if (num3 != -1)
				{
					num3 = text.IndexOf(',', num3);
					if (num3 != -1)
					{
						string pStr = text.Substring(0, num3);
						string pStr2 = text.Substring(num3 + 1);
						List<string> list = new List<string>();
						if (splitWithForm(pStr, list))
						{
							List<string> list2 = new List<string>();
							if (splitWithForm(pStr2, list2))
							{
								float x = ccUtils.ccParseFloat(list[0]);
								float y = ccUtils.ccParseFloat(list[1]);
								float width = ccUtils.ccParseFloat(list2[0]);
								float height = ccUtils.ccParseFloat(list2[1]);
								result = new CCRect(x, y, width, height);
							}
						}
					}
				}
			}
		}
		return result;
	}

	public static CCPoint CCPointFromString(string pszContent)
	{
		CCPoint result = new CCPoint();
		List<string> list = new List<string>();
		if (splitWithForm(pszContent, list))
		{
			float x = ccUtils.ccParseFloat(list[0]);
			float y = ccUtils.ccParseFloat(list[1]);
			result = new CCPoint(x, y);
		}
		return result;
	}

	public static CCSize CCSizeFromString(string pszContent)
	{
		CCSize result = new CCSize();
		List<string> list = new List<string>();
		if (splitWithForm(pszContent, list))
		{
			float width = ccUtils.ccParseFloat(list[0]);
			float height = ccUtils.ccParseFloat(list[1]);
			result = new CCSize(width, height);
		}
		return result;
	}

	public static void split(string src, string token, List<string> vect)
	{
		int num = 0;
		int num2 = 0;
		while (num != -1)
		{
			num = src.IndexOf(token, num2);
			if (num == -1)
			{
				vect.Add(src.Substring(num2, src.Length - num2));
			}
			else
			{
				vect.Add(src.Substring(num2, num - num2));
			}
			num2 = num + token.Length;
		}
	}

	public static bool splitWithForm(string pStr, List<string> strs)
	{
		bool result = false;
		if (pStr != null)
		{
			if (pStr.Length != 0)
			{
				int num = pStr.IndexOf('{');
				int num2 = pStr.IndexOf('}');
				if (num != -1 && num2 != -1 && num <= num2)
				{
					string text = pStr.Substring(num + 1, num2 - num - 1);
					if (text.Length != 0)
					{
						int num3 = text.IndexOf('{');
						int num4 = text.IndexOf('}');
						if (num3 == -1 && num4 == -1)
						{
							split(text, ",", strs);
							if (strs.Count != 2 || strs[0].Length == 0 || strs[1].Length == 0)
							{
								strs.Clear();
							}
							else
							{
								result = true;
							}
						}
					}
				}
			}
		}
		return result;
	}
}
