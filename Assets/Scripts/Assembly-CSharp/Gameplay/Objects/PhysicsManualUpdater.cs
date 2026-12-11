using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace Gameplay.Objects
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class PhysicsManualUpdater : MonoBehaviour, IPrebakeHandler
#else
	public class PhysicsManualUpdater : MonoBehaviour
#endif
	{
		[Disable]
		[SerializeField]
		private List<Collider> _childColliders;

		private void FixedUpdate()
		{
		}

		public void OnPrebake()
		{
		}
	}
}
