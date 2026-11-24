using Gameplay.ObjectsLoaders;
using UnityEngine;

namespace Gameplay.Scenes.Village
{
	public class UpdateVillageSceneProgressHandler : BasePostLoadStateHandler
	{
		[SerializeField]
		private ObjectPart[] _newStep2ObjectParts;

		[SerializeField]
		private CollectableObject[] _newStep2CollectableObjects;

		[SerializeField]
		private Transform _step3ObjectsContainer;

		public override void OnPostLoadState()
		{
		}
	}
}
