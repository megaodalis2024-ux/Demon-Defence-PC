using System;
using Microsoft.Xna.Framework.Media;
using cocos2d;

namespace CocosDenshion;

public class MusicPlayer
{
	public static ulong s_mciError;

	private uint m_nSoundID;

	private Song m_music;

	private bool m_didPlayGameSong;

	private Song m_SongToPlayAfterClose;

	private float m_VolumeAfterClose = 1f;

	private TimeSpan m_PlayPositionAfterClose = TimeSpan.Zero;

	private MediaQueue m_QueueAfterClose;

	private bool m_IsRepeatingAfterClose;

	private bool m_IsShuffleAfterClose;

	public float Volume
	{
		get
		{
			return MediaPlayer.Volume;
		}
		set
		{
			if (value >= 0f && value <= 1f)
			{
				MediaPlayer.Volume = value;
			}
		}
	}

	public MusicPlayer()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		m_nSoundID = 0u;
		if ((int)MediaPlayer.State == 1)
		{
			SaveMediaState();
		}
	}

	public void SaveMediaState()
	{
		m_SongToPlayAfterClose = MediaPlayer.Queue.ActiveSong;
		m_VolumeAfterClose = MediaPlayer.Volume;
		m_PlayPositionAfterClose = MediaPlayer.PlayPosition;
		m_IsRepeatingAfterClose = MediaPlayer.IsRepeating;
		m_IsShuffleAfterClose = MediaPlayer.IsShuffled;
	}

	public void RestoreMediaState()
	{
		if (m_SongToPlayAfterClose != (Song)null && m_didPlayGameSong)
		{
			MediaPlayer.IsShuffled = m_IsShuffleAfterClose;
			MediaPlayer.IsRepeating = m_IsRepeatingAfterClose;
			MediaPlayer.Volume = m_VolumeAfterClose;
			MediaPlayer.Play(m_SongToPlayAfterClose);
		}
	}

	~MusicPlayer()
	{
		Close();
		RestoreMediaState();
	}

	public void Open(string pFileName, uint uId)
	{
		if (pFileName != null && pFileName.Length != 0)
		{
			Close();
			m_music = CCApplication.sharedApplication().content.Load<Song>(pFileName);
			m_nSoundID = uId;
		}
	}

	public void Play(bool bLoop)
	{
		if ((Song)null != m_music)
		{
			MediaPlayer.IsRepeating = bLoop;
			MediaPlayer.Play(m_music);
			m_didPlayGameSong = true;
		}
	}

	public void Play()
	{
		Play(bLoop: false);
	}

	public void Close()
	{
		if (IsPlaying() && m_didPlayGameSong)
		{
			Stop();
		}
		if (m_music != (Song)null)
		{
			m_music = null;
		}
	}

	public void Pause()
	{
		MediaPlayer.Pause();
	}

	public void Resume()
	{
		MediaPlayer.Resume();
	}

	public void Stop()
	{
		MediaPlayer.Stop();
	}

	public void Rewind()
	{
		Song activeSong = MediaPlayer.Queue.ActiveSong;
		Stop();
		if ((Song)null != m_music)
		{
			MediaPlayer.Play(m_music);
		}
		else if (activeSong != (Song)null)
		{
			MediaPlayer.Play(activeSong);
		}
	}

	public bool IsPlayingMySong()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between I4 and Unknown
		if (!m_didPlayGameSong)
		{
			return false;
		}
		if (1 == (int)MediaPlayer.State)
		{
			return true;
		}
		return false;
	}

	public bool IsPlaying()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (1 == (int)MediaPlayer.State)
		{
			return true;
		}
		return false;
	}

	public uint GetSoundID()
	{
		return m_nSoundID;
	}
}
