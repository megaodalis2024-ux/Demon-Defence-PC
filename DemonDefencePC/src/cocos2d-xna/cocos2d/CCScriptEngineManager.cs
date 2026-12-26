using System;

namespace cocos2d;

public class CCScriptEngineManager
{
	private CCScriptEngineProtocol m_pScriptEngine;

	public CCScriptEngineProtocol ScriptEngine { get; set; }

	public static CCScriptEngineManager sharedScriptEngineManager()
	{
		throw new NotImplementedException();
	}

	public void removeScriptEngine()
	{
		throw new NotImplementedException();
	}

	private CCScriptEngineManager()
	{
	}
}
