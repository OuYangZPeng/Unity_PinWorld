using UnityEngine;

namespace Gameplay
{
	public sealed class CameraPositionConstraint : MonoBehaviour
	{
		public enum ConstraintShape
		{
			Sphere = 0,
			Cylinder = 1
		}

		[SerializeField]
		private ConstraintShape _shape;

		[Tooltip("Центр ограничения. Если не задан, используется этот объект.")]
		[SerializeField]
		private Transform _constraintTransform;

		[Min(0.001f)]
		[SerializeField]
		private float _radius;

		[Min(0.001f)]
		[SerializeField]
		private float _radiusTop;

		[Min(0.001f)]
		[SerializeField]
		private float _cylinderHeight;

		private GameCameraController _gameCameraController;

		private Transform ConstraintTransform => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void ClampPosition(Transform cameraTransform)
		{
		}

		private static bool ClampToLocalSphere(ref Vector3 localPoint, float radius)
		{
			return false;
		}

		private static bool ClampToLocalCylinder(ref Vector3 localPoint, float radiusBottom, float radiusTop, float halfHeight)
		{
			return false;
		}
	}
}
