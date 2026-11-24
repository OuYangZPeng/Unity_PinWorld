using UnityEngine;

namespace GameplayPhysics
{
	public class CopyTransform : MonoBehaviour, ICopyTransform
	{
		public Transform m_target;

		public bool m_copyPosition;

		public bool m_copyRotation;

		private Transform _transform;

		private int _hierarchyDepth;

		public int m_hierarchyDepth => 0;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void UpdateTransform()
		{
		}

		private static int GetHierarchyDepth(Transform t)
		{
			return 0;
		}
	}
}
