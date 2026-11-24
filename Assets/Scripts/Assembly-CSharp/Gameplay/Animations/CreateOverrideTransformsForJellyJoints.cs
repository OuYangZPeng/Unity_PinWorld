using UnityEngine;

namespace Gameplay.Animations
{
	public class CreateOverrideTransformsForJellyJoints : MonoBehaviour
	{
		[SerializeField]
		private Transform _visualObjectRoot;

		[SerializeField]
		private Transform _jellyRoot;

		public Transform m_visualObjectRoot
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Transform m_jellyRoot
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void AutoAssignVisualObjectRoot()
		{
		}
	}
}
