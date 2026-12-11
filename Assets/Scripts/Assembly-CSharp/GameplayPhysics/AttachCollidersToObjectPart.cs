using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace GameplayPhysics
{
	[RequireComponent(typeof(ObjectPart))]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class AttachCollidersToObjectPart : MonoBehaviour, IPrebakeHandler
#else
	public class AttachCollidersToObjectPart : MonoBehaviour
#endif
	{
		[SerializeField]
		private bool _useOnlyCustomColliders;

		[SerializeField]
		private Collider[] _customColliders;

		[Disable]
		[SerializeField]
		private Collider[] _colliders;

		private static readonly List<BoneWeight> _BoneWeights;

		private static readonly HashSet<Transform> _Bones;

		private static readonly HashSet<Collider> _Colliders;

		private static readonly HashSet<Collider> _TMPColliders;

		private static readonly List<Collider> _TMPCollidersList;

		public Collider[] m_colliders => null;

		private void Start()
		{
		}

		public void OnPrebake()
		{
		}

		private void Setup()
		{
		}

		public static void AddAllApplicableColliders(SkinnedMeshRenderer skinnedMeshRenderer, HashSet<Collider> resColliders)
		{
		}

		public static HashSet<Transform> GetAllApplicableBones(SkinnedMeshRenderer skinnedMeshRenderer)
		{
			return null;
		}

		private void AutoSetup()
		{
		}
	}
}
