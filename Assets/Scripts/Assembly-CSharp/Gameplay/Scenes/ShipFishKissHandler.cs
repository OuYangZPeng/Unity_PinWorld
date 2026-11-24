using Common;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class ShipFishKissHandler : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem _syncedParticles;

		[SerializeField]
		private Animator _animator1;

		[SerializeField]
		private Animator _animator2;

		[SerializeField]
		private AnimatorBehaviourHandler _animator1Handler;

		[SerializeField]
		private AnimatorBehaviourHandler _animator2Handler;

		[SerializeField]
		private float _anim1NormalizedTimeStart;

		[SerializeField]
		private float _anim1NormalizedTimeEnd;

		[SerializeField]
		private float _anim2NormalizedTimeStart;

		[SerializeField]
		private float _anim2NormalizedTimeEnd;

		public readonly Message m_onSync;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private bool _anim1Started;

		private bool _anim2Started;

		private AnimatorStateInfo _animator1State;

		private AnimatorStateInfo _animator2State;

		private bool _enableSync;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAnimatorStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layer)
		{
		}

		private void Update()
		{
		}

		private void OnSync()
		{
		}
	}
}
