using System.Collections.Generic;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using Utilities.Patterns;

namespace Audio
{
	public class AudioOverloadController : AutoCreateMonoSingleton<AudioOverloadController>
	{
		public const string OVERLOAD_MODE_PARAMETER_NAME = "Overload";

		private const int DEFAULT_MAX_ACTIVE_SOUNDS = 3;

		private const float DEFAULT_OVERLOAD_COOLDOWN_TIME = 2f;

#if PINWORLD_ENABLE_FMOD
		private readonly List<EventInstance> _activeSounds;
#endif

		private float _overloadEndTime;

#if PINWORLD_ENABLE_FMOD
		public void OnPlayEvent(EventInstance eventInstance, EventDescription eventDescription, bool forcePlayNormal)
		{
		}
#endif

		private int GetMaxSounds()
		{
			return 0;
		}

		private float GetOverloadCooldown()
		{
			return 0f;
		}

		public int GetActiveSoundCount()
		{
			return 0;
		}

		public bool IsOverloadModeActive()
		{
			return false;
		}

		private bool CalculateOverloadMode()
		{
			return false;
		}

		private bool IsOverloadTimerActive()
		{
			return false;
		}

		private void StartOverloadTimer()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private bool HasParameter(EventDescription eventDescription, string parameterName)
		{
			return false;
		}
#endif

#if PINWORLD_ENABLE_FMOD
		private bool IsEventLooped(EventDescription eventDescription)
		{
			return false;
		}
#endif

		private void CleanupFinishedSounds()
		{
		}

		private void OnInspectorGUI()
		{
		}
	}
}
