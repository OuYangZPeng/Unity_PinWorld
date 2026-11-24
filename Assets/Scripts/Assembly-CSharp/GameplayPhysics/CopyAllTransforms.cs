using System.Collections.Generic;
using UnityEngine;

namespace GameplayPhysics
{
	public class CopyAllTransforms : MonoBehaviour, ICopyTransform
	{
		public Transform m_sourceRoot;

		public Transform m_targetRoot;

		public bool m_includeRoot;

		public Transform[] m_ignoreTransforms;

		private readonly List<KeyValuePair<Transform, Transform>> _transforms;

		private readonly Dictionary<string, Transform> _sourceNames;

		private readonly HashSet<string> _ignoredNames;

		public int m_hierarchyDepth => 0;

		private void Awake()
		{
		}

		private void AddRecursive(Transform root)
		{
		}

		private void AddNamesRecursive(Transform root)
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
	}
}
