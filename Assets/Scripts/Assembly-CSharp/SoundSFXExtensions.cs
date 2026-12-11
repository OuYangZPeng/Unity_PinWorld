#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public static class SoundSFXExtensions
{
	public static void SafePlayRandom2d(this BaseSoundSFX self)
	{
	}

	public static bool IsEvent3D(this EventReference eventReference, Object errorLogContext)
	{
		return false;
	}

	private static EventDescription GetEventDescription(EventReference eventReference)
	{
		return default;
	}

	public static bool IsLoop(this EventReference eventReference, Object errorLogContext)
	{
		return false;
	}

	public static bool IsEvent3D(this EventDescription eventDescription)
	{
		return false;
	}

	public static bool IsLoop(this EventDescription eventDescription)
	{
		return false;
	}
}
#endif
