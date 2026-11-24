using UnityEngine;

namespace Gameplay.Objects
{
	public class DetachedObjectAnimator : AnimatedBaseObjectAnimator
	{
		[Tooltip("Объект на котором лежит Animator")]
		[InspectorName("Root Object(Animator)")]
		[SerializeField]
		private GameObject _rootObject;

		public override GameObject m_rootObject => null;

		public void SetRootObject(GameObject rootObject)
		{
		}
	}
}
