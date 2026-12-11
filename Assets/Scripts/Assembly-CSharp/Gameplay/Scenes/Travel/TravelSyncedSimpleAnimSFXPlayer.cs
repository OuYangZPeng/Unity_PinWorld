using Audio;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using Gameplay.Animations;
using UnityEngine;

namespace Gameplay.Scenes.Travel
{
	public class TravelSyncedSimpleAnimSFXPlayer : MonoBehaviour
	{
#if PINWORLD_ENABLE_FMOD
		public FMODAudioSource m_music;
#endif

		public SimpleAnimation m_simpleAnimation;

		public BaseSoundSFX m_animSfx;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _eventInstance;
#endif

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnAnimationStarted()
		{
		}

		private void OnAnimationCompleted()
		{
		}

		private void PlaySFX()
		{
		}

		private void StopInstance()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void PrepareEvent(BaseSoundSFX.EventInfo eventInfo)
		{
		}
#endif
	}
}
