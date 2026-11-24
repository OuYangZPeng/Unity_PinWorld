using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Components
{
	[Serializable]
	public class ObjectOcclusionChecker
	{
		[Serializable]
		public class PointInfo
		{
			public Collider m_collider;

			private Transform _transform;

			public Vector3 m_localOffset;

			public Transform m_transform => null;

			public Vector3 GetWorldPosition()
			{
				return default;
			}

			public PointInfo(Collider collider, Vector3 localOffset)
			{
			}
		}

		public bool m_enabled;

		public int m_pointsCount;

		public List<PointInfo> m_pointsForRaycast;

		public int m_collidersHash;

		[HideInInspector]
		[SerializeField]
		private int _generatedPointsCount;

		private Component _component;

		private static readonly RaycastHit[] _RaycastHits;

		private static bool _BeforePrebakeCalled;

		private static readonly Dictionary<Component, HashSet<Collider>> _ComponentColliderDict;

		private static readonly List<Collider> _Colliders;

		private static readonly HashSet<Collider> _ResultCollidersSet;

		public void Init(Component component)
		{
		}

		public void OnBeforePrebake(Component component)
		{
		}

		public void OnPrebake(Component component)
		{
		}

		public static int CalcCollidersHash(IEnumerable<Collider> colliders)
		{
			return 0;
		}

		public static int CalcColliderHash(Collider c)
		{
			return 0;
		}

		private static void GetCollidersForComponent(Component component, HashSet<Collider> resultCollidersSet)
		{
		}

		public void Generate(Component component)
		{
		}

		public bool CheckRaycast(Vector3 originPosition)
		{
			return false;
		}

		public bool CheckRaycast(Vector3 originPosition, int layerMask)
		{
			return false;
		}

		private int GetRaycastedPointIndex(Vector3 cameraPos, int layerMask)
		{
			return 0;
		}

		public bool CheckRaycastedCenter(Vector3 originPosition)
		{
			return false;
		}

		public bool CheckRaycastedCenter(Vector3 cameraPos, int layerMask)
		{
			return false;
		}
	}
}
