using System;
using System.Collections.Generic;
using Systems;
using Gameplay.Components;
using Gameplay.JellyJoints;
using UnityEngine;
using Utils;

namespace Gameplay
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public abstract class LevitationOrGravitationObjectBase : MonoBehaviour, IPrebakeHandler, IDraggableCloneObject
#else
	public abstract class LevitationOrGravitationObjectBase : MonoBehaviour, IDraggableCloneObject
#endif
	{
		private class SnapPointsComparer : IComparer<ObjectOcclusionChecker.PointInfo>
		{
			private readonly Vector3 _center;

			public SnapPointsComparer(Vector3 center)
			{
			}

			public int Compare(ObjectOcclusionChecker.PointInfo x, ObjectOcclusionChecker.PointInfo y)
			{
				return 0;
			}
		}

		[RequiredField]
		public ObjectPart m_targetObject;

		[Header("Cursor Snap Points Generation")]
		[SerializeField]
		private int _generatePointsRandomSeed;

		public List<ObjectOcclusionChecker.PointInfo> m_snapPoints;

		[SerializeField]
		private int _snapPointsCount;

		[HideInInspector]
		[SerializeField]
		private int _generatedSnapPointsCount;

		[SerializeField]
		private int _collidersHash;

		[Disable]
		[SerializeField]
		private OriginalObjectRef<LevitationOrGravitationObjectBase>.Type _originalObjectRef;

		private static readonly List<Collider> _ChildrenColliders;

		private static readonly HashSet<Collider> _ChildrenCollidersSet;

		private static readonly Collider[] _OverlapColliders;

		private static readonly List<ObjectOcclusionChecker.PointInfo> _PotentialPoints;

		private static readonly HashSet<Collider> _ResultCollidersSet;

		public readonly Message<LevitationOrGravitationObjectBase> m_onBeforePlaceDraggableObject;

		private Transform _transform;

		public IDraggableCloneObject m_originalCloneObject => null;

		public GameObject m_gameObject => null;

		public Transform m_transform => null;

		public bool m_alreadyAddedToPanel { get; set; }

		public abstract bool m_isDraggable { get; }

		public abstract bool m_allAssembled { get; }

		public abstract ObjectPartJellyRotationJointGroup m_jellyRotationJointGroup { get; }

		public abstract bool CloneCanPlace();

		public abstract void SetItemPair(NestingLevelManager.ItemPair itemPair);

		public void OnPrebake()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public void SetLayer(int layer)
		{
		}

		public void UpdateScaleInPanel()
		{
		}

		private static void GetCollidersForComponent(Component component, HashSet<Collider> resultCollidersSet)
		{
		}

		[ContextMenu("GeneratePoints")]
		private void GeneratePoints()
		{
		}

		private void GeneratePoints(int hash)
		{
		}

		private static float RandomRange(System.Random r, float min, float max)
		{
			return 0f;
		}
	}
}
