using UnityEngine;

namespace Gameplay
{
	[ExecuteAlways]
	public class AdditionalSpecularLight : MonoBehaviour
	{
		[ColorUsage(true, true)]
		[SerializeField]
		private Color _color;

		[Range(0.01f, 300f)]
		[SerializeField]
		private float _smoothness;

		private AdditionalSpecularLightController _additionalSpecularLightController;

		private Transform _transform;

		private Color _prevLightColor;

		private float _prevSmoothness;

		private Quaternion _prevRotation;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}
	}
}
