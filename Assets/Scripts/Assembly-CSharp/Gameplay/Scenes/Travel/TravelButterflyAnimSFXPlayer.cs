using Audio;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Travel
{
	public class TravelButterflyAnimSFXPlayer : MonoBehaviour
	{
		public Animator m_animator;

		public AnimatorBehaviourHandler m_animState;

#if PINWORLD_ENABLE_FMOD
		public FMODAudioSource m_audioSource;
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
	}
}
