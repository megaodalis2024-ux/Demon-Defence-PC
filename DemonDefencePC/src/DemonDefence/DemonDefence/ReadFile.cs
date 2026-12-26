using System.Collections.Generic;
using System.IO;
using System.Text;
using cocos2d;

namespace DemonDefence;

internal class ReadFile
{
	private static ReadFile _ReadFile;

	private static List<int> stageData;

	public static ReadFile shareReadFile()
	{
		if (_ReadFile == null)
		{
			_ReadFile = new ReadFile();
			_ReadFile.init();
		}
		return _ReadFile;
	}

	private bool init()
	{
		stageData = new List<int>();
		return true;
	}

	public static void clean()
	{
		if (stageData != null)
		{
			stageData.Clear();
			stageData = null;
		}
		_ReadFile = null;
	}

	public List<int> getDataArray()
	{
		return stageData;
	}

	public void getFileByName(int stage, int di, int level)
	{
		string text = null;
		text = di switch
		{
			0 => "a", 
			1 => "b", 
			_ => "c", 
		};
		if (stage >= 2)
		{
			text = "c";
		}
		string pszRelativePath = "GameData/stage" + stage + text + level;
		string pszFileName = CCFileUtils.fullPathFromRelativePath(pszRelativePath);
		string fileData = CCFileUtils.getFileData(pszFileName, "r", 0uL);
		StringBuilder stringBuilder = new StringBuilder(fileData);
		StringBuilder stringBuilder2 = stringBuilder.Replace(" ", "", 0, stringBuilder.Length);
		StringBuilder stringBuilder3 = stringBuilder2.Replace("\r", "", 0, stringBuilder2.Length);
		StringBuilder stringBuilder4 = stringBuilder3.Replace("\n", "", 0, stringBuilder3.Length);
		string text2 = stringBuilder4.ToString();
		string[] array = text2.Split(',');
		foreach (string text3 in array)
		{
			if (!text3.Equals(""))
			{
				int num = Constants.ParmValue(text3);
				if (num == 0)
				{
					stageData.Add(int.Parse(text3));
				}
				else
				{
					stageData.Add(num);
				}
			}
		}
	}

	private bool saveFile(string pContent, string pFileName)
	{
		string path = "C:/img_decode/" + pFileName;
		StreamWriter streamWriter = File.AppendText(path);
		streamWriter.Write(pContent);
		streamWriter.Close();
		return false;
	}
}
