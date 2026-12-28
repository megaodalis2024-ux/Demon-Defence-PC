using Microsoft.Xna.Framework.Audio;
using cocos2d;

namespace CocosDenshion;

public class EffectPlayer
{
	public static ulong s_mciError;

	private uint m_nSoundID;

	private SoundEffect m_effect;

	public static float Volume
	{
		get
		{
			return SoundEffect.MasterVolume;
		}
		set
		{
			if (value >= 0f && value <= 1f)
			{
				SoundEffect.MasterVolume = value;
			}
		}
	}

	public EffectPlayer()
	{
		m_nSoundID = 0u;
	}

	~EffectPlayer()
	{
		Close();
	}

	public void Open(string pFileName, uint uId)
	{
		if (pFileName != null && pFileName.Length != 0)
		{
			Close();
			m_effect = CCApplication.sharedApplication().content.Load<SoundEffect>(pFileName);
			m_nSoundID = uId;
		}
	}

	/// <summary>PC: ms minimos entre dos reproducciones del mismo efecto. En una oleada grande el mismo sonido se pedia
	/// decenas de veces por fotograma: solo sumaba volumen y agotaba las voces de OpenAL.</summary>
	private const long MinGapMs = 25;

	private long m_lastPlay = -1000;

	public void Play(bool bLoop)
	{
		long now = System.Environment.TickCount64;
		if (m_effect == null || now - m_lastPlay < MinGapMs)
		{
			return;
		}
		m_lastPlay = now;
		try
		{
			m_effect.Play();
		}
		catch (System.Exception ex) when (ex is InstancePlayLimitException || ex is System.InvalidOperationException || ex is NoAudioHardwareException)
		{
			// Sin voces libres o sin dispositivo de audio (auriculares desconectados...): se pierde este sonido, no la partida.
		}
	}

	public void Play()
	{
		Play(bLoop: false);
	}

	public void Close()
	{
		Stop();
		m_effect = null;
	}

	public void Pause()
	{
		CCLog.Log("Pause is invalid for sound effect");
	}

	public void Resume()
	{
		CCLog.Log("Resume is invalid for sound effect");
	}

	public void Stop()
	{
		CCLog.Log("Stop is invalid for sound effect");
	}

	public void Rewind()
	{
		CCLog.Log("Rewind is invalid for sound effect");
	}

	public bool IsPlaying()
	{
		CCLog.Log("IsPlaying is invalid for sound effect");
		return false;
	}

	public uint GetSoundID()
	{
		return m_nSoundID;
	}
}
