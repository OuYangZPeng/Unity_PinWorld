using System;
using Gameplay.GameInput;
using UnityEngine;

namespace Gameplay.Objects
{
	public class GravitationObjectsHoverController : IInitializable, IDisposable, ITickable
	{

		private GameInputController _gameInputController;

		private GameCameraController _gameCameraController;

		private Vector3? _prevCursorPos;

		private GravitationObject _currentGravitationObject;

		private Camera _camera;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnCurrentDraggableCloneObjectChanged(IDraggableCloneObject draggableCloneObject)
		{
		}

		public void Tick()
		{
		}
	}
}
