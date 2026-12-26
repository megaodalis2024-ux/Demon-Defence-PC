using System.Collections.Generic;

namespace CocosDenshion;

public class SimpleAudioEngine
{
	private static string s_szRootPath;

	private static ulong s_dwRootLen;

	private static string s_szFullPath;

	private static SimpleAudioEngine s_SharedEngine;

	private static Dictionary<uint, EffectPlayer> s_List;

	private static MusicPlayer s_Music;

	public static string _FullPath(string szPath)
	{
		return szPath;
	}

	public static uint _Hash(string key)
	{
		uint num = 0u;
		char[] array = key.ToUpper().ToCharArray();
		for (int i = 0; i < key.Length; i++)
		{
			num *= 16777619;
			num ^= array[i];
		}
		return num;
	}

	public static Dictionary<uint, EffectPlayer> sharedList()
	{
		if (s_List == null)
		{
			s_List = new Dictionary<uint, EffectPlayer>();
		}
		return s_List;
	}

	private static MusicPlayer sharedMusic()
	{
		if (s_Music == null)
		{
			s_Music = new MusicPlayer();
		}
		return s_Music;
	}

	~SimpleAudioEngine()
	{
	}

	public static SimpleAudioEngine sharedEngine()
	{
		if (s_SharedEngine == null)
		{
			s_SharedEngine = new SimpleAudioEngine();
		}
		return s_SharedEngine;
	}

	public void end()
	{
		sharedMusic().Close();
		foreach (KeyValuePair<uint, EffectPlayer> item in sharedList())
		{
			item.Value.Close();
		}
		sharedList().Clear();
	}

	public void RestoreMediaState()
	{
		sharedMusic().RestoreMediaState();
	}

	public void SaveMediaState()
	{
		sharedMusic().SaveMediaState();
	}

	public static void setResource(string pszZipFileName)
	{
	}

	public void preloadBackgroundMusic(string pszFilePath)
	{
		sharedMusic().Open(_FullPath(pszFilePath), _Hash(pszFilePath));
	}

	public void playBackgroundMusic(string pszFilePath, bool bLoop)
	{
		if (pszFilePath != null)
		{
			sharedMusic().Open(_FullPath(pszFilePath), _Hash(pszFilePath));
			sharedMusic().Play(bLoop);
		}
	}

	public void playBackgroundMusic(string pszFilePath)
	{
		playBackgroundMusic(pszFilePath, bLoop: false);
	}

	public void stopBackgroundMusic(bool bReleaseData)
	{
		if (bReleaseData)
		{
			sharedMusic().Close();
		}
		else
		{
			sharedMusic().Stop();
		}
	}

	public void stopBackgroundMusic()
	{
		stopBackgroundMusic(bReleaseData: false);
	}

	public void pauseBackgroundMusic()
	{
		sharedMusic().Pause();
	}

	public void resumeBackgroundMusic()
	{
		sharedMusic().Resume();
	}

	public void rewindBackgroundMusic()
	{
		sharedMusic().Rewind();
	}

	public bool willPlayBackgroundMusic()
	{
		return false;
	}

	public bool isBackgroundMusicPlaying()
	{
		return sharedMusic().IsPlaying();
	}

	public float getBackgroundMusicVolume()
	{
		return sharedMusic().Volume;
	}

	public void setBackgroundMusicVolume(float volume)
	{
		sharedMusic().Volume = volume;
	}

	public float getEffectsVolume()
	{
		return EffectPlayer.Volume;
	}

	public void setEffectsVolume(float volume)
	{
		EffectPlayer.Volume = volume;
	}

	public uint playEffect(string pszFilePath, bool bLoop)
	{
		uint num = _Hash(pszFilePath);
		preloadEffect(pszFilePath);
		foreach (KeyValuePair<uint, EffectPlayer> item in sharedList())
		{
			if (num == item.Key)
			{
				item.Value.Play(bLoop);
			}
		}
		return num;
	}

	public uint playEffect(string pszFilePath)
	{
		return playEffect(pszFilePath, bLoop: false);
	}

	public void stopEffect(uint nSoundId)
	{
		foreach (KeyValuePair<uint, EffectPlayer> item in sharedList())
		{
			if (nSoundId == item.Key)
			{
				item.Value.Stop();
			}
		}
	}

	public void preloadEffect(string pszFilePath)
	{
		if (pszFilePath.Length > 0)
		{
			uint num = _Hash(pszFilePath);
			if (!sharedList().ContainsKey(num))
			{
				EffectPlayer effectPlayer = new EffectPlayer();
				effectPlayer.Open(_FullPath(pszFilePath), num);
				sharedList().Add(num, effectPlayer);
			}
		}
	}

	public void unloadEffect(string pszFilePath)
	{
		uint key = _Hash(pszFilePath);
		if (sharedList().ContainsKey(key))
		{
			sharedList().Remove(key);
		}
	}
}
