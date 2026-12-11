using UnityEngine;

namespace Audio
{
	public class AudioSourceFader : MonoBehaviour
	{
		private struct AudioInfo
		{
#if PINWORLD_ENABLE_FMOD
			public FMODAudioSource m_audioSource;
#endif

			public float m_initialVolume;
		}

		[SerializeField]
		private AudioSourceFaderConfig _config;

		[SerializeField]
		private AudioSource[] _audioSources;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource[] _fmodAudioSources;
#endif

		private AudioInfo[] _audioInfos;

		private float _lerpValue;

		private float _targetValue;

		private float _speed;

		private bool _needActivate;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void ActivateFade()
		{
		}

		public void DeactivateFade()
		{
		}

		private void CacheAudioInfos()
		{
		}

		private void Update()
		{
		}
	}
}
