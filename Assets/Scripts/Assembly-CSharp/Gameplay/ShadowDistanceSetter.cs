using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay
{
	public class ShadowDistanceSetter : MonoBehaviour
	{
		public enum Mode
		{
			Fixed = 0,
			DistanceFromCenter = 1
		}

		[SerializeField]
		private Mode _mode;

		[Min(0f)]
		[SerializeField]
		private float _shadowDistance;

		[SerializeField]
		private Transform _cameraTransform;

		[FormerlySerializedAs("_restoreOnDestroy")]
		[SerializeField]
		private bool _restoreOnDisable;

		private float _storedShadowDistance;

		private Transform _transform;

		private float _prevDistance;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void UpdateShadowDistance(float value)
		{
		}

		private void Update()
		{
		}
	}
}
