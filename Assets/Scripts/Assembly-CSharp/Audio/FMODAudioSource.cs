using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Audio
{
	public class FMODAudioSource : MonoBehaviour
	{
		[Serializable]
		public struct EventGuid
		{
			public int Data1, Data2, Data3, Data4;
		}

		[Serializable]
		public struct LegacyEventReference
		{
			public EventGuid Guid;
		}

		[Serializable]
		public struct LegacyParameter
		{
			public string Name;
			public float Value;
		}

		public BaseSoundSFX EventReferenceConfig;
		[FormerlySerializedAs("m_eventReference")]
		public LegacyEventReference EventReference;
		public EmitterGameEvent PlayEvent;
		public EmitterGameEvent StopEvent;
		[Range(0f, 1f)] public float m_volume = 1f;
		public bool AllowFadeout;
		public bool TriggerOnce;
		public bool Preload;
		public bool NonRigidbodyVelocity;
		public LegacyParameter[] Params;
		public bool OverrideAttenuation;
		public float OverrideMinDistance = 1f;
		public float OverrideMaxDistance = 20f;

		// Event IDs stay serialized for migration. Playback uses an assigned native source and clip.
		[SerializeField] private AudioSource _nativeSource;
		[SerializeField, Min(0f)] private float _fadeSeconds = 0.15f;
		private bool _hasTriggered;
		private bool _fading;
		private float _fadeRemaining;

		public bool IsActive => IsPlaying();

		private void Awake()
		{
			if (!_nativeSource) _nativeSource = GetComponent<AudioSource>();
			ApplySettings();
		}

		private void Start() => HandleGameEvent(EmitterGameEvent.ObjectStart);
		private void OnEnable() => HandleGameEvent(EmitterGameEvent.ObjectEnable);
		private void OnDestroy() => HandleGameEvent(EmitterGameEvent.ObjectDestroy);

		private void OnDisable()
		{
			HandleGameEvent(EmitterGameEvent.ObjectDisable);
			// A disabled emitter cannot tick its fade.
			if (_fading) StopImmediately();
		}

		private void HandleGameEvent(EmitterGameEvent gameEvent)
		{
			if (PlayEvent == gameEvent) Play();
			if (StopEvent == gameEvent) Stop();
		}

		public void Play()
		{
			if (!_nativeSource || !_nativeSource.clip || !_nativeSource.isActiveAndEnabled || (TriggerOnce && _hasTriggered)) return;
			_fading = false;
			ApplySettings();
			_nativeSource.Play();
			_hasTriggered = true;
		}

		public void Stop()
		{
			if (!IsPlaying()) return;
			if (AllowFadeout && _fadeSeconds > 0f && isActiveAndEnabled)
			{
				if (!_fading) _fadeRemaining = _fadeSeconds;
				_fading = true;
			}
			else StopImmediately();
		}

		public bool IsPlaying() => _nativeSource && _nativeSource.isPlaying;

		public void SetVolume(float value)
		{
			m_volume = Mathf.Clamp01(value);
			ApplySettings();
		}

		public LegacyEventReference GetEventReference() => EventReference;

		private void Update()
		{
			if (!_nativeSource) return;
			if (_fading)
			{
				_fadeRemaining -= Time.unscaledDeltaTime;
				if (_fadeRemaining <= 0f || !_nativeSource.isPlaying) StopImmediately();
			}
			ApplySettings();
		}

		private void ApplySettings()
		{
			if (!_nativeSource) return;
			_nativeSource.volume = Mathf.Clamp01(m_volume) * (_fading ? Mathf.Clamp01(_fadeRemaining / _fadeSeconds) : 1f);
			if (!OverrideAttenuation) return;
			_nativeSource.spatialBlend = 1f;
			_nativeSource.minDistance = Mathf.Max(0f, OverrideMinDistance);
			_nativeSource.maxDistance = Mathf.Max(_nativeSource.minDistance, OverrideMaxDistance);
		}

		private void StopImmediately()
		{
			_fading = false;
			if (_nativeSource) _nativeSource.Stop();
		}
	}
}
