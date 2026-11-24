using UnityEngine;

namespace Gameplay.Objects
{
	[RequireComponent(typeof(Animator))]
	public class ObjectAnimator : AnimatedBaseObjectAnimator
	{
		public override GameObject m_rootObject => null;
	}
}
