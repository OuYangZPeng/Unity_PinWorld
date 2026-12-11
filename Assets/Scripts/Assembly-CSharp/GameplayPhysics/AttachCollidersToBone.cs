using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Utils;

namespace GameplayPhysics
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class AttachCollidersToBone : MonoBehaviour, IPrebakeHandler
#else
	public class AttachCollidersToBone : MonoBehaviour
#endif
	{
		[SerializeField]
		private SkinnedMeshRenderer _skinnedMeshRenderer;

		[FormerlySerializedAs("_bone")]
		[SerializeField]
		private Transform _targetBone;

		[SerializeField]
		private bool _disableObjectPart;

		[SerializeField]
		private ObjectPart _parentObjectPart;

		[SerializeField]
		private bool _useCustomColliders;

		[SerializeField]
		private bool _onlyForEnabledColliders;

		[Disable]
		[SerializeField]
		private Collider[] _colliders;

		[SerializeField]
		private Collider[] _customColliders;

		private static readonly List<BoneWeight> _BoneWeights;

		private void Start()
		{
		}

		public void OnPrebake()
		{
		}

		private void TransferColliders(Collider[] sourceColliders)
		{
		}

		private static Collider TransferCollider(Collider sourceCollider, GameObject targetGO)
		{
			return null;
		}

		private static void CopyCollider(BoxCollider sourceCollider, BoxCollider targetCollider)
		{
		}

		private static void CopyCollider(SphereCollider sourceCollider, SphereCollider targetCollider)
		{
		}

		private static void CopyCollider(CapsuleCollider sourceCollider, CapsuleCollider targetCollider)
		{
		}

		private static void CopyCollider(MeshCollider sourceCollider, MeshCollider targetCollider)
		{
		}

		public static Transform GetSingleBoneIfApplicable(SkinnedMeshRenderer skinnedMeshRenderer)
		{
			return null;
		}

		private void AutoSetup()
		{
		}

		private Transform GetSingleBone(SkinnedMeshRenderer skinnedMeshRenderer)
		{
			return null;
		}
	}
}
