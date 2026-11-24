using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackFirstNestingChestController : MonoBehaviour
	{
		[SerializeField]
		private NestingObject _nestingObject;

		[SerializeField]
		private CollectableObject[] _collectableObjects;

		private readonly List<CollectableObject> _waitForObjects;

		private bool _allObjectsPlaced;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectCollect(CollectableObject collectableObject)
		{
		}

		public void OnObjectsPlaced()
		{
		}

		private void CheckCollectedAndPlaced()
		{
		}
	}
}
