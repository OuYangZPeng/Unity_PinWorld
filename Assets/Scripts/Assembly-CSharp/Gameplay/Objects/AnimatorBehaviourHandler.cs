using UnityEngine;

namespace Gameplay.Objects
{
	[SharedBetweenAnimators]
	public class AnimatorBehaviourHandler : StateMachineBehaviour
	{
		public readonly Message<Animator, AnimatorStateInfo, int> m_onStateEnter;

		public readonly Message<Animator, AnimatorStateInfo, int> m_onStateExit;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
