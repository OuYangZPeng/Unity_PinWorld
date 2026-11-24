using System;
#if WOODO_ENABLE_FMOD
using FMOD;
#endif
#if WOODO_ENABLE_FMOD
using FMOD.Studio;
#endif
#if WOODO_ENABLE_FMOD
using FMODUnity;
#endif
using UnityEngine;

public abstract class BaseSoundSFX : ScriptableObject
{
#if WOODO_ENABLE_FMOD
	public struct EventInfo
	{
		public readonly EventDescription m_description;

		public readonly EventInstance m_instance;

		public EventInfo(EventDescription description, EventInstance instance)
		{
			m_description = default;
			m_instance = default;
		}
	}
#endif

	private static Transform _CameraMain;

#if WOODO_ENABLE_FMOD
	private static VECTOR FORWARD;
#endif

#if WOODO_ENABLE_FMOD
	private static VECTOR UP;
#endif

#if WOODO_ENABLE_FMOD
	public abstract EventReference m_eventReference { get; set; }
#endif

	public abstract void PlayRandom2D();

#if WOODO_ENABLE_FMOD
	public abstract void Play3D(Vector3 position, Action<EventInfo> prepareEvent);
#endif

	public abstract bool Is3D();

	public abstract bool IsLoop();

#if WOODO_ENABLE_FMOD
	public void PlayOneShot(Vector3? position, Action<EventInfo> prepareEvent)
	{
	}
#endif

	public void PlayOneShotForceNormal()
	{
	}

#if WOODO_ENABLE_FMOD
	public void PlayOneShotForceNormal(Action<EventInfo> prepareEvent)
	{
	}
#endif

#if WOODO_ENABLE_FMOD
	public void PlayOneShotForceNormal(Vector3 position, Action<EventInfo> prepareEvent)
	{
	}
#endif

	public void Play3D(Transform transform)
	{
	}

#if WOODO_ENABLE_FMOD
	public void Play3D(Transform transform, Action<EventInfo> prepareEvent)
	{
	}
#endif

#if WOODO_ENABLE_FMOD
	public void Play3DForceNormal(Vector3 position, Action<EventInfo> prepareEvent = null)
	{
	}
#endif

	public void Play3DForceNormal(Transform transform)
	{
	}

#if WOODO_ENABLE_FMOD
	public void Play3DForceNormal(Transform transform, Action<EventInfo> prepareEvent)
	{
	}
#endif

#if WOODO_ENABLE_FMOD
	protected void PlayOneShot(EventReference eventReference, Action<EventInfo> prepareEvent)
	{
	}
#endif

#if WOODO_ENABLE_FMOD
	protected void PlayOneShot(EventReference eventReference, Vector3? worldPosition, bool forceNormal, Action<EventInfo> prepareEvent)
	{
	}
#endif

#if WOODO_ENABLE_FMOD
	public EventInfo CreateEventInstance(Vector3? worldPosition, bool autoPlay)
	{
		return default;
	}
#endif

#if WOODO_ENABLE_FMOD
	public static ATTRIBUTES_3D To3DAttributes(Vector3 position)
	{
		return default;
	}
#endif
}
