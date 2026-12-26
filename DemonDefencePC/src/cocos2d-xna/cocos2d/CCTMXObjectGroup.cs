using System.Collections.Generic;

namespace cocos2d;

public class CCTMXObjectGroup : CCObject
{
	protected CCPoint m_tPositionOffset;

	protected Dictionary<string, string> m_pProperties;

	protected List<Dictionary<string, string>> m_pObjects;

	protected string m_sGroupName;

	public CCPoint PositionOffset
	{
		get
		{
			return m_tPositionOffset;
		}
		set
		{
			m_tPositionOffset = value;
		}
	}

	public Dictionary<string, string> Properties
	{
		get
		{
			return m_pProperties;
		}
		set
		{
			m_pProperties = value;
		}
	}

	public List<Dictionary<string, string>> Objects
	{
		get
		{
			return m_pObjects;
		}
		set
		{
			m_pObjects = value;
		}
	}

	public string GroupName
	{
		get
		{
			return m_sGroupName;
		}
		set
		{
			m_sGroupName = value;
		}
	}

	public CCTMXObjectGroup()
	{
		m_pObjects = new List<Dictionary<string, string>>();
		m_pProperties = new Dictionary<string, string>();
	}

	private string propertyNamed(string propertyName)
	{
		return m_pProperties[propertyName];
	}

	public Dictionary<string, string> objectNamed(string objectName)
	{
		if (m_pObjects != null && m_pObjects.Count > 0)
		{
			for (int i = 0; i < m_pObjects.Count; i++)
			{
				string text = m_pObjects[i]["name"];
				if (text != null && text == objectName)
				{
					return m_pObjects[i];
				}
			}
		}
		return null;
	}
}
