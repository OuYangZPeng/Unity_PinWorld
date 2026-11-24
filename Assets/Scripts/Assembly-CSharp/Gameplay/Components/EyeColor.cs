using UniLabs.LogRange;
using UnityEngine;

namespace Gameplay.Components
{
	[RequireComponent(typeof(Renderer))]
	public class EyeColor : MonoBehaviour
	{
		[ColorUsage(false, true)]
		public Color m_skyColor;

		[ColorUsage(false, true)]
		public Color m_groundColor;

		[LogRange(0f, 1f, 3f)]
		public float m_cubemapIntensity;

		public Transform[] m_hideDuringCapture;

		public LayerMask m_captureLayerMask;

		public float m_captureNearClip;

		public float m_captureFarClip;

		public Vector4 m_cubemapShAr;

		public Vector4 m_cubemapShAg;

		public Vector4 m_cubemapShAb;

		public Vector4 m_cubemapShBr;

		public Vector4 m_cubemapShBg;

		public Vector4 m_cubemapShBb;

		public Vector4 m_cubemapShC;

		public Vector4 m_shAr;

		public Vector4 m_shAg;

		public Vector4 m_shAb;

		public Vector4 m_shBr;

		public Vector4 m_shBg;

		public Vector4 m_shBb;

		public Vector4 m_shC;

		private const int PROBE_CAPTURE_RESOLUTION = 16;

		private Renderer _renderer;

		private MaterialPropertyBlock _properties;

		private readonly int _shArId;

		private readonly int _shAgId;

		private readonly int _shAbId;

		private readonly int _shBrId;

		private readonly int _shBgId;

		private readonly int _shBbId;

		private readonly int _shCId;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void ApplyProperties()
		{
		}
	}
}
