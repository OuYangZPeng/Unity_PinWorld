using UnityEngine;
using Utils;

namespace Gameplay.Components
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class PrebakeAndStorePosAndRot : MonoBehaviour, IPrebakeHandler
#else
	public class PrebakeAndStorePosAndRot : MonoBehaviour
#endif
	{
		[Disable]
		public Vector3 m_worldPos;

		[Disable]
		public Quaternion m_rotation;

		private void OnEnable()
		{
		}

		public void Restore()
		{
		}

		public void OnPrebake()
		{
		}
	}
}
