using UnityEngine;

namespace Gameplay.Scenes.Village
{
	public class VillageFogPlaneVisibleController : MonoBehaviour
	{
		public Renderer m_renderer;

		[Range(0f, 1f)]
		public float m_alphaOnMaxDistance;

		public float m_minDistance;

		public float m_maxDistance;

		private static readonly int COLOR_ALPHA_MULTIPLIER;

		private Transform _transform;

		private Transform _cameraTransform;

		private MaterialPropertyBlock _propertyBlock;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void InitPropertyBlock()
		{
		}

		private void UpdatePropertyBlock()
		{
		}
	}
}
