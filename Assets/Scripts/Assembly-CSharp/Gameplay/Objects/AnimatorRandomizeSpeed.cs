using UnityEngine;

namespace Gameplay.Objects
{
	[SharedBetweenAnimators]
	public class AnimatorRandomizeSpeed : StateMachineBehaviour
	{
		public Vector2 m_randomSpeed;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
