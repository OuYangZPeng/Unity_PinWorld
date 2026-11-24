using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Scenes.Lake
{
	[ExecuteAfter(typeof(GameCameraController))]
	public class FireplaceBillboardTransform : MonoBehaviour
	{
		public float m_horizontalBottomOffset;

		public float m_horizontalTopOffset;

		public AnimationCurve m_rotationCurve;

		private GameCameraController _gameCameraController;

		private Transform _transform;

		private Transform _cameraTransform;

		private Vector3 _initialPos;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private float CalcUpFactor(out Vector3 offsetToCamera)
		{
			offsetToCamera = default;
			return 0f;
		}
	}
}
