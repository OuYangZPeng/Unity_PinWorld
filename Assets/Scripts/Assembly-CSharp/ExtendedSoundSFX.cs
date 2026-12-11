using System;
#if PINWORLD_ENABLE_FMOD
using FMODUnity;
#endif
using GD.MinMaxSlider;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "ExtendedSoundSFX", menuName = "Configs/Audio/ExtendedSoundSFX", order = 0)]
public class ExtendedSoundSFX : BaseSoundSFX
{
	[Serializable]
	public class AudioInfo
	{
		public AudioClip m_clip;

		[Range(0f, 1f)]
		public float m_volume;

		[Range(-3f, 3f)]
		public float m_pitch;
	}

#if PINWORLD_ENABLE_FMOD
	[SerializeField]
	private EventReference _audioEventReference;
#endif

	[HideInInspector]
	[MinMaxSlider(0f, 1f)]
	public Vector2 m_volume;

	[HideInInspector]
	[MinMaxSlider(-3f, 3f)]
	public Vector2 m_pitch;

	[HideInInspector]
	[SerializeField]
	private AudioInfo[] _audioClips;

	[HideInInspector]
	[RequiredField]
	[SerializeField]
	private AudioMixerGroup _soundAudioMixerGroup;

#if PINWORLD_ENABLE_FMOD
	public override EventReference m_eventReference
	{
		get
		{
			return default;
		}
		set
		{
		}
	}
#endif

	public override bool Is3D()
	{
		return false;
	}

	public override bool IsLoop()
	{
		return false;
	}

	public override void PlayRandom2D()
	{
	}

#if PINWORLD_ENABLE_FMOD
	public override void Play3D(Vector3 position, Action<EventInfo> prepareEvent)
	{
	}
#endif
}
