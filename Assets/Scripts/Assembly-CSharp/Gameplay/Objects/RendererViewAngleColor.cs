using UnityEngine;

namespace Gameplay.Objects
{
	public class RendererViewAngleColor : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _localUp;

		[Header("Visual Settings")]
		[SerializeField]
		private AnimationCurve _angleCurve;

		[SerializeField]
		private Color _colorHorizon;

		[SerializeField]
		private Color _colorUp;

		[SerializeField]
		private Vector2 _angleLimits;

		[Header("Technical Settings")]
		[SerializeField]
		private string _ColorPropName;

		[SerializeField]
		private int _materialIndex;

		[SerializeField]
		private bool _usePropertyBlock;

		[SerializeField]
		private bool _autoUpdateProperty;

		private Transform _transform;

		private Renderer _renderer;

		private Transform _cameraTransform;

		private MaterialPropertyBlock _propertyBlock;

		private int _colorProp;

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
