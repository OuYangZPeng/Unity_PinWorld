using UnityEngine;

namespace Audio
{
	public class AudioSFXPlayer : MonoBehaviour
	{
		public enum PlayMode
		{
			Manual = 0,
			Awake = 1,
			OnEnable = 2
		}

		[SerializeField]
		private BaseSoundSFX _soundSFX;

		[SerializeField]
		private PlayMode _playMode;

		[SerializeField]
		private bool _canBeOverloaded;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void Play()
		{
		}

		public void PlaySFX(BaseSoundSFX soundSFX)
		{
		}
	}
}
