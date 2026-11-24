using Common;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class TogetherShipAnimHandler : MonoBehaviour
	{
		public Animator m_animator1;

		public Animator m_animator2;

		public DetachedObjectAnimator m_objectAnimator1;

		public DetachedObjectAnimator m_objectAnimator2;

		public AnimatorBehaviourHandler m_animator1IdleHandler;

		public AnimatorBehaviourHandler m_animator2IdleHandler;

		public float m_rotationSpeed;

		public float m_acceleration;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private bool _isIdle1;

		private bool _isIdle2;

		private float _currentSpeed;

		private Transform _transform;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAnimator1IdleEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void OnAnimator1IdleExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void OnAnimator2IdleEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void OnAnimator2IdleExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public void OnAnyHover()
		{
		}

		private void Update()
		{
		}

		private void UpdateState()
		{
		}
	}
}
