using UnityEngine;

namespace Gameplay.Objects
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class SpriteViewAngleColor : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _localUp;

		[SerializeField]
		private AnimationCurve _angleCurve;

		[SerializeField]
		private Color _colorHorizon;

		[SerializeField]
		private Color _colorUp;

		[SerializeField]
		private Vector2 _angleLimits;

		private Transform _transform;

		private SpriteRenderer _spriteRenderer;

		private Transform _cameraTransform;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private float InvLerp(float a, float b, float value)
		{
			return 0f;
		}

		private float Remap(float inMin, float inMax, float outMin, float outMax, float value)
		{
			return 0f;
		}

		private void Update()
		{
		}
	}
}
