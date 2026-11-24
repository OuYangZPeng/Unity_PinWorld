using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Objects
{
	public class ObjectPartAddToPanel : MonoBehaviour
	{
		private static readonly List<ObjectPart> TMP_PARTS;

		[SerializeField]
		private bool _randomize;

		[SerializeField]
		private bool _findInSelf;

		[SerializeField]
		private bool _ignoreSelf;

		[SerializeField]
		private bool _findChildren;

		[SerializeField]
		private List<GameObject> _objects;

		private readonly HashSet<ObjectPart> _parts;

		private static readonly List<ObjectPart> TMP_LIST;

		private bool _initialized;

		private bool _needAddToPanel;

		private void Start()
		{
		}

		private void Init()
		{
		}

		private bool CheckValid(ObjectPart part)
		{
			return false;
		}

		private void GetObjectPartsInChildren(Transform t, HashSet<ObjectPart> res)
		{
		}

		public void AddObjectsToPanel()
		{
		}

		private void AddObjectsToPanel_internal()
		{
		}
	}
}
