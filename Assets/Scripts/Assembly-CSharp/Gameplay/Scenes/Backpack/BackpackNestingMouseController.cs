using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackNestingMouseController : MonoBehaviour
	{
		[SerializeField]
		private CompoundObjectsEventsHandler _anyObjectPlacedHandler;

		[SerializeField]
		private ObjectFocusCamera _mainFocusPoint;

		[SerializeField]
		private ObjectFocusCamera[] _disabledFocuses;

		[Min(0f)]
		[SerializeField]
		private float _distanceToActivate;

		private GameCameraController _gameCameraController;

		private bool _enableActivate;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void UpdateDisabledFocusPoints(bool enableActivate)
		{
		}
	}
}
