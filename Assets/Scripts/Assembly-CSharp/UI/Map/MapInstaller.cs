using Gameplay.GameInput;
using UnityEngine;

namespace UI.Map
{
	public class MapInstaller : MonoBehaviour
	{
		[SerializeField]
		private MapView _mapView;

		[SerializeField]
		private GameInputController _gameInputController;

		public void InstallBindings()
		{
		}
	}
}
