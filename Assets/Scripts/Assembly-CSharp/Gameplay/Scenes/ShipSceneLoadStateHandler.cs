using Gameplay.ObjectsLoaders;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class ShipSceneLoadStateHandler : BasePostLoadStateHandler
	{
		[SerializeField]
		private ShipSceneController _shipSceneController;

		public override void OnPostLoadState()
		{
		}
	}
}
