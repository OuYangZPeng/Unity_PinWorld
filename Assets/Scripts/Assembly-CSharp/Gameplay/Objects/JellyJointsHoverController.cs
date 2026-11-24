using System;
using Gameplay.Animations;
using Gameplay.GameInput;
using Gameplay.JellyJoints;
using UnityEngine;

namespace Gameplay.Objects
{
	public class JellyJointsHoverController : IInitializable, IDisposable, ITickable
	{

		private GameInputController _gameInputController;

		private GameCameraController _gameCameraController;

		private Vector3? _prevCursorPos;

		private ObjectPartJellyRotationJointGroup _currentJointGroup;

		private HoverWheelAnimation _currentWheelAnimation;

		private Camera _camera;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnCurrentObjectAnimatorChanged(BaseObjectAnimator objectAnimator)
		{
		}

		public void Tick()
		{
		}
	}
}
