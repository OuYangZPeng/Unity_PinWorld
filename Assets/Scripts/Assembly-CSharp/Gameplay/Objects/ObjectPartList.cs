using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Objects
{
	[Serializable]
	public class ObjectPartList
	{
		private static readonly List<ObjectPart> TMP_PARTS;

		[SerializeField]
		private bool _checkOnlyObjectsOnPanel;

		[SerializeField]
		private bool _findChildren;

		[SerializeField]
		private List<GameObject> _objects;

		private readonly HashSet<ObjectPart> _parts;

		private readonly HashSet<ObjectPart> _completedParts;

		private readonly List<ObjectPart> _allParts;

		private bool _initialized;

		public List<ObjectPart> m_allParts => null;

		public IReadOnlyCollection<ObjectPart> m_parts => null;

		public IReadOnlyCollection<ObjectPart> m_completedParts => null;

		private void Init()
		{
		}

		private bool CheckValid(ObjectPart part)
		{
			return false;
		}

		private void GetObjectPartsInChildren(Transform t, HashSet<ObjectPart> res, HashSet<ObjectPart> completedParts)
		{
		}
	}
}
