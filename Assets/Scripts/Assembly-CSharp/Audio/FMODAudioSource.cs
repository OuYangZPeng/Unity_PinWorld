#if PINWORLD_ENABLE_FMOD
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.Serialization;

namespace Audio
{
	public class FMODAudioSource : MonoBehaviour
	{
		public BaseSoundSFX EventReferenceConfig;

		[FormerlySerializedAs("m_eventReference")]
		public EventReference EventReference;

		public EmitterGameEvent PlayEvent;

		public EmitterGameEvent StopEvent;

		[Range(0f, 1f)]
		public float m_volume;

		public bool AllowFadeout;

		public bool TriggerOnce;

		public bool Preload;

		public bool NonRigidbodyVelocity;

		public ParamRef[] Params;

		public bool OverrideAttenuation;

		public float OverrideMinDistance;

		public float OverrideMaxDistance;

		public readonly Message<FMODAudioSource> m_onPlayInstance;

		public readonly Message<FMODAudioSource> m_onStopInstance;

		protected EventDescription eventDescription;

		protected EventInstance instance;

		private bool hasTriggered;

		private bool isQuitting;

		private bool isOneshot;

		private readonly List<ParamRef> cachedParams;

		private float _prevVolume;

		private Transform _transform;

		private static readonly List<FMODAudioSource> activeEmitters;

		public EventDescription EventDescription => default;

		public EventInstance EventInstance => default;

		public bool IsActive { get; private set; }

		private float MaxDistance => 0f;

		public static void UpdateActiveEmitters()
		{
		}

		private static void RegisterActiveEmitter(FMODAudioSource emitter)
		{
		}

		private static void DeregisterActiveEmitter(FMODAudioSource emitter)
		{
		}

		protected void Start()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		protected void OnDestroy()
		{
		}

		protected void HandleGameEvent(EmitterGameEvent gameEvent)
		{
		}

		private void Lookup()
		{
		}

		private void UpdatePlayingStatus(bool force = false)
		{
		}

		public void Play()
		{
		}

		private void PlayInstance()
		{
		}

		public void Stop()
		{
		}

		private void StopInstance()
		{
		}

		public void SetParameter(string paramName, float value, bool ignoreseekspeed = false)
		{
		}

		public void SetParameter(PARAMETER_ID id, float value, bool ignoreseekspeed = false)
		{
		}

		public bool IsPlaying()
		{
			return false;
		}

		private void Update()
		{
		}

		public void SetVolume(float value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void UpdateVolume()
		{
		}

		public EventReference GetEventReference()
		{
			return default;
		}
	}
}
#endif
