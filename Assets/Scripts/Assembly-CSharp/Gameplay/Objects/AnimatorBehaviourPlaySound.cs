using UnityEngine;

namespace Gameplay.Objects
{
	[SharedBetweenAnimators]
	public class AnimatorBehaviourPlaySound : StateMachineBehaviour
	{
		public BaseSoundSFX m_audioSFX;

		public bool m_canBeOverloaded;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
