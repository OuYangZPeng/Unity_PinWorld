using UnityCommon.Data;
using UnityEngine;

namespace SkinnedColliders
{
	[DisallowMultipleComponent]
	public class SkinnedCollidersSetup : MonoBehaviour
	{
		[SerializeField]
		private bool _forceDisable;

		[SerializeField]
		private bool _reducePolycount;

		[SerializeField]
		private SkinnedMeshColliderInfo.ConvexMode _convexMode;

		[SerializeField]
		private SerializedHashSet<GameObject>.Type _generatedObjects;
	}
}
