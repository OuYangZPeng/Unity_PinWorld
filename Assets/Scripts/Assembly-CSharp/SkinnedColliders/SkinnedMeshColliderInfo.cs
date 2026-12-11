using UnityEngine;
using Utils;

namespace SkinnedColliders
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class SkinnedMeshColliderInfo : MonoBehaviour, IPrebakeHandler
#else
	public class SkinnedMeshColliderInfo : MonoBehaviour
#endif
	{
		public enum ConvexMode
		{
			DontChange = 0,
			ForceConvex = 1,
			ForceNonConvex = 2
		}

		public GameObject m_colliderGO;

		public MeshCollider m_meshCollider;

		public bool m_autoAddRefToTransform;

		public Transform m_targetVisualTransform;

		public ConvexMode m_convexMode;

		private void Start()
		{
		}

		public void OnPrebake()
		{
		}
	}
}
