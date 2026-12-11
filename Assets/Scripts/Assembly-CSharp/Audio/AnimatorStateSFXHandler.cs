using Gameplay.Objects;
using UnityEngine;

namespace Audio
{
	[RequireComponent(typeof(Animator))]
	public class AnimatorStateSFXHandler : MonoBehaviour
	{
		[SerializeField]
		private AnimatorBehaviourHandler _targetStateHandler;

		[SerializeField]
		private SoundSFX _audioSFX;

		[SerializeField]
		private bool _canBeOverloaded;

		[Tooltip("Min Delay between enable Overload")]
		[SerializeField]
		private float _minOverloadEnableInterval;

		[Range(0f, 1f)]
		[SerializeField]
		private float _overloadProbability;

		[Range(0f, 1f)]
		[SerializeField]
		private float _forceOverloadProbability;

		[SerializeField]
		private bool _playOnEnable;

		[SerializeField]
		private bool _stopOnExitState;

		private Animator _animator;

		private bool _isInState;

#if PINWORLD_ENABLE_FMOD
		private BaseSoundSFX.EventInfo _eventInfo;
#endif

		private float _lastOverloadedTime;

		public AnimatorBehaviourHandler m_targetStateHandler => null;

		public SoundSFX m_audioSFX => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layer)
		{
		}

		private void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layer)
		{
		}

		private void PlaySFX()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void PrepareEventForceOverload(BaseSoundSFX.EventInfo eventInfo)
		{
		}
#endif

#if PINWORLD_ENABLE_FMOD
		private void PrepareEvent(BaseSoundSFX.EventInfo eventInfo)
		{
		}
#endif

		private void StopSFX()
		{
		}
	}
}
