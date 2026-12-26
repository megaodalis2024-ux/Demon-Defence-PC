using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;
using System.Text;
using System.Xml;
using cocos2d;

/// <summary>
/// PC: guardado portable. UserDefault.xml vive en "SaveData/" junto al ejecutable (si la carpeta del juego
/// no admite escritura se usa %LOCALAPPDATA%\DemonDefencePC\SaveData). Se escribe de forma atomica
/// (archivo temporal + reemplazo con copia .bak) y, la primera vez, se migra la partida que hubiera en
/// IsolatedStorage (donde la guardaba la version de telefono y las primeras compilaciones de PC).
/// </summary>
public class CCUserDefault
{
	private static CCUserDefault m_spUserDefault = null;

	private static string USERDEFAULT_ROOT_NAME = "userDefaultRoot";

	private static string XML_FILE_NAME = "UserDefault.xml";

	private Dictionary<string, string> values = new Dictionary<string, string>();

	/// <summary>Carpeta donde se guarda la partida.</summary>
	public static string SaveDirectory { get; private set; }

	public static string SaveFilePath => Path.Combine(SaveDirectory, XML_FILE_NAME);

	private bool parseXMLFile(Stream xmlFile)
	{
		values.Clear();
		string key = "";
		using (XmlReader xmlReader = XmlReader.Create(xmlFile))
		{
			while (xmlReader.Read())
			{
				switch (xmlReader.NodeType)
				{
				case XmlNodeType.Element:
					key = xmlReader.Name;
					break;
				case XmlNodeType.Text:
					values[key] = xmlReader.Value;
					break;
				}
			}
		}
		return true;
	}

	private string getValueForKey(string key)
	{
		string value = null;
		if (!values.TryGetValue(key, out value))
		{
			value = null;
		}
		return value;
	}

	private void setValueForKey(string key, string value)
	{
		values[key] = value;
	}

	private CCUserDefault()
	{
		SaveDirectory = ChooseSaveDirectory();
		if (!isXMLFileExist())
		{
			if (!migrateFromIsolatedStorage())
			{
				createXMLFile();
			}
		}
		try
		{
			using FileStream xmlFile = File.OpenRead(SaveFilePath);
			parseXMLFile(xmlFile);
		}
		catch (Exception ex)
		{
			// Archivo danado: se intenta la copia de seguridad antes de empezar de cero.
			CCLog.Log("UserDefault: {0}", ex.Message);
			string bak = SaveFilePath + ".bak";
			values.Clear();
			if (File.Exists(bak))
			{
				try
				{
					using FileStream backup = File.OpenRead(bak);
					parseXMLFile(backup);
				}
				catch (Exception)
				{
					values.Clear();
				}
			}
		}
	}

	private static string ChooseSaveDirectory()
	{
		#if ANDROID
string androidDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "SaveData");
Directory.CreateDirectory(androidDir);
return androidDir;
#endif
string portable = Path.Combine(AppContext.BaseDirectory, "SaveData");
		if (CanWrite(portable))
		{
			return portable;
		}
		string fallback = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DemonDefencePC", "SaveData");
		Directory.CreateDirectory(fallback);
		return fallback;
	}

	private static bool CanWrite(string dir)
	{
		try
		{
			Directory.CreateDirectory(dir);
			string probe = Path.Combine(dir, ".write_test");
			File.WriteAllText(probe, "ok");
			File.Delete(probe);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>Copia la partida antigua de IsolatedStorage si existe. Devuelve true si se migro.</summary>
	private bool migrateFromIsolatedStorage()
	{
		try
		{
			using IsolatedStorageFile store = IsolatedStorageFile.GetUserStoreForApplication();
			if (!store.FileExists(XML_FILE_NAME))
			{
				return false;
			}
			using IsolatedStorageFileStream src = store.OpenFile(XML_FILE_NAME, FileMode.Open, FileAccess.Read);
			using FileStream dst = File.Create(SaveFilePath);
			src.CopyTo(dst);
			CCLog.Log("UserDefault: partida migrada desde IsolatedStorage a {0}", SaveFilePath);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void purgeSharedUserDefault()
	{
		m_spUserDefault = null;
	}

	public bool getBoolForKey(string pKey, bool defaultValue)
	{
		string valueForKey = getValueForKey(pKey);
		bool result = defaultValue;
		if (valueForKey != null)
		{
			result = bool.Parse(valueForKey);
		}
		return result;
	}

	public int getIntegerForKey(string pKey, int defaultValue)
	{
		string valueForKey = getValueForKey(pKey);
		int result = defaultValue;
		if (valueForKey != null)
		{
			result = ccUtils.ccParseInt(valueForKey);
		}
		return result;
	}

	public float getFloatForKey(string pKey, float defaultValue)
	{
		return (float)getDoubleForKey(pKey, defaultValue);
	}

	public double getDoubleForKey(string pKey, double defaultValue)
	{
		string valueForKey = getValueForKey(pKey);
		double result = defaultValue;
		if (valueForKey != null)
		{
			result = double.Parse(valueForKey);
		}
		return result;
	}

	public string getStringForKey(string pKey, string defaultValue)
	{
		string valueForKey = getValueForKey(pKey);
		string result = defaultValue;
		if (valueForKey != null)
		{
			result = valueForKey;
		}
		return result;
	}

	public void setBoolForKey(string pKey, bool value)
	{
		if (pKey != null)
		{
			setStringForKey(pKey, value.ToString());
		}
	}

	public void setIntegerForKey(string pKey, int value)
	{
		if (pKey != null)
		{
			setValueForKey(pKey, value.ToString());
		}
	}

	public void setFloatForKey(string pKey, float value)
	{
		setDoubleForKey(pKey, value);
	}

	public void setDoubleForKey(string pKey, double value)
	{
		if (pKey != null)
		{
			setValueForKey(pKey, value.ToString());
		}
	}

	public void setStringForKey(string pKey, string value)
	{
		if (pKey != null)
		{
			setValueForKey(pKey, value.ToString());
		}
	}

	public static CCUserDefault sharedUserDefault()
	{
		if (m_spUserDefault == null)
		{
			m_spUserDefault = new CCUserDefault();
		}
		return m_spUserDefault;
	}

	private bool isXMLFileExist()
	{
		return File.Exists(SaveFilePath);
	}

	private bool createXMLFile()
	{
		File.WriteAllText(SaveFilePath, "<?xml version=\"1.0\" encoding=\"utf-8\"?><userDefaultRoot></userDefaultRoot>");
		return true;
	}

	public void flush()
	{
		string path = SaveFilePath;
		string tmp = path + ".tmp";
		try
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			xmlWriterSettings.Indent = true;
			using (FileStream output = File.Create(tmp))
			using (XmlWriter xmlWriter = XmlWriter.Create(output, xmlWriterSettings))
			{
				xmlWriter.WriteStartDocument();
				xmlWriter.WriteStartElement(USERDEFAULT_ROOT_NAME);
				foreach (KeyValuePair<string, string> value in values)
				{
					xmlWriter.WriteStartElement(value.Key);
					xmlWriter.WriteString(value.Value);
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndDocument();
			}
			// Reemplazo atomico: si el juego se cierra a mitad de escritura, la partida anterior sigue intacta.
			if (File.Exists(path))
			{
				File.Replace(tmp, path, path + ".bak", ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(tmp, path);
			}
		}
		catch (Exception ex)
		{
			CCLog.Log("UserDefault: no se pudo guardar: {0}", ex.Message);
		}
	}
}
