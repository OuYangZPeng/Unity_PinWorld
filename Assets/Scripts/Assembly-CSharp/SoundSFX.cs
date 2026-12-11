using System;
#if PINWORLD_ENABLE_FMOD
using FMODUnity;
#endif
using UnityEngine;

[CreateAssetMenu(fileName = "SoundSFX", menuName = "Configs/Audio/SoundSFX", order = 0)]
public class SoundSFX : BaseSoundSFX
{
#if PINWORLD_ENABLE_FMOD
	[SerializeField]
	private EventReference _audioEventReference;
#endif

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

	public override void PlayRandom2D()
	{
	}

#if PINWORLD_ENABLE_FMOD
	public override void Play3D(Vector3 position, Action<EventInfo> prepareEvent)
	{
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
}
