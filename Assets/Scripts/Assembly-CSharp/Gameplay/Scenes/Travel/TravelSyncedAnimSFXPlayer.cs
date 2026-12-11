using Audio;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Travel
{
	public class TravelSyncedAnimSFXPlayer : MonoBehaviour
	{
#if PINWORLD_ENABLE_FMOD
		public FMODAudioSource m_music;
#endif

		public Animator m_animator;

		public AnimatorBehaviourHandler m_animState;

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

		private void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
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
