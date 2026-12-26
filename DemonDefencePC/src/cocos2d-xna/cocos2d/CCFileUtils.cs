using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using cocos2d.Framework;

namespace cocos2d;

public class CCFileUtils
{
	protected static bool s_bPopupNotify = true;

	public static bool IsPopupNotify
	{
		get
		{
			return s_bPopupNotify;
		}
		set
		{
			s_bPopupNotify = value;
		}
	}

	public static string getFileData(string pszFileName, string pszMode, ulong pSize)
	{
		ContentManager content = CCApplication.sharedApplication().content;
		CCContent cCContent = content.Load<CCContent>(pszFileName);
		return cCContent.Content;
	}

	public static char[] getFileDataFromZip(string pszZipFilePath, string pszFileName, ulong pSize)
	{
		throw new NotImplementedException("Cannot load zip files for this method has not been realized !");
	}

	public static string ccRemoveHDSuffixFromFile(string path)
	{
		throw new NotImplementedException("Remove hd picture !");
	}

	public static string fullPathFromRelativePath(string pszRelativePath)
	{
		return pszRelativePath;
	}

	public static string fullPathFromRelativeFile(string pszFilename, string pszRelativeFile)
	{
		string text = pszRelativeFile.Substring(0, pszRelativeFile.LastIndexOf("/") + 1);
		int length = pszFilename.IndexOf('.');
		pszFilename = pszFilename.Substring(0, length);
		return text + pszFilename;
	}

	public static void setResourcePath(string pszResourcePath)
	{
		throw new NotImplementedException("win32 only definition does not realize !");
	}

	public static Dictionary<string, object> dictionaryWithContentsOfFile(string pFileName)
	{
		CCDictMaker cCDictMaker = new CCDictMaker();
		return cCDictMaker.dictionaryWithContentsOfFile(pFileName);
	}

	public static string getWriteablePath()
	{
		throw new NotImplementedException("win32 only definition does not realize !");
	}

	public static void setResource(string pszZipFileName)
	{
		throw new NotImplementedException("win32 only definition does not realize !");
	}

	public static int ccLoadFileIntoMemory(string filename, out char[] file)
	{
		throw new NotImplementedException("win32 only definition does not realize !");
	}
}
