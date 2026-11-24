using UnityEngine;

namespace Gameplay
{
	public class LookAtCamera : MonoBehaviour
	{
		public enum Axis
		{
			X = 0,
			Y = 1,
			Z = 2,
			MinusX = 3,
			MinusY = 4,
			MinusZ = 5
		}

		[SerializeField]
		private Axis _axis;

		[SerializeField]
		private float _offseetToCamera;

		private Transform _cameraTransform;

		private Transform _transform;

		private Vector3 _localPosition;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
