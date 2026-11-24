using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class DoorAutoCloseWhenOpenOther : MonoBehaviour
	{
		[SerializeField]
		private DoorObjectAnimator _doorObjectAnimator;

		[SerializeField]
		private DoorObjectAnimator[] _autoCloseDoors;

		private GameCameraController _gameCameraController;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDoorOpened(bool isOpened)
		{
		}
	}
}
