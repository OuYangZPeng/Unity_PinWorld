using Gameplay.Objects;
using UnityEngine;
using Utils;

namespace Gameplay.Animations
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class EyeBlinking : MonoBehaviour, IPrebakeHandler
#else
	public class EyeBlinking : MonoBehaviour
#endif
	{
		private enum State
		{
			WaitForBlink = 0,
			BlinkForward = 1,
			BlinkBackward = 2
		}

		[Tooltip("Работает только после того как поставим Object Part")]
		public bool m_enableOnlyPlaced;

		public EyeBlinkConfig m_config;

		public Transform m_headTransform;

		public Transform m_leftEyeBone;

		public Transform m_rightEyeBone;

		[Range(0.001f, 10f)]
		public float m_eyelidSize;

		public Material m_eyelidMaterial;

		public bool m_cloneMaterial;

		public bool m_overrideColor;

		public Color m_customColor;

		public WaitForPlaceHandler m_waitForPlaceHandler;

		private GameObject _leftEyelid;

		private GameObject _rightEyelid;

		private Transform _leftEyeParent;

		private Transform _rightEyeParent;

		private static Mesh _SphereMesh;

		private static readonly int BLINK_FACTOR;

		private static readonly int COLOR;

		private Material _eyelidMat;

		private float _timeToBlink;

		private float _blinkTime;

		private State _state;

		private bool _clonedMat;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAllPlaced()
		{
		}

		private void Update()
		{
		}

		private void CreateEyelids()
		{
		}

		private GameObject CreateEyelid(Transform eyeBone, float eyelidSize, Transform parent)
		{
			return null;
		}

		private static Mesh GetSphereMesh()
		{
			return null;
		}

		public void OnPrebake()
		{
		}
	}
}
