using UI.Map;
using UnityEngine;

namespace Gameplay.Components
{
	public class MapTrailerController : MonoBehaviour
	{
		[SerializeField]
		private MapView _mapView;

		[SerializeField]
		private int _initialButtonIndex;

		[SerializeField]
		private float _buttonProgress;

		public void UnlockNextButton()
		{
		}

		public void UnlockButton(int index)
		{
		}
	}
}
