using UnityEngine;

namespace Gameplay.Objects
{
	public class LockKeyController : MonoBehaviour
	{
		public Animator m_animator;

		public GameObject m_unlockSplashFx;

		public SoundSFX m_unlockSfx;

		public string m_unlockedParamName;

		private bool _unlockPlayed;

		private bool _unlockSplashCompleted;

		private bool _unlockAnimCompleted;

		private void Awake()
		{
		}

		public void OnPlayUnlockSFX()
		{
		}

		public void OnPlaySplashFX()
		{
		}

		public void OnAllPlaced()
		{
		}

		public void OnUnlockSplashCompleted()
		{
		}

		public void OnUnlockAnimCompleted()
		{
		}

		private void DeactivateIfAnimCompleted()
		{
		}
	}
}
