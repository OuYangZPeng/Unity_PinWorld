using UnityEngine;
using UnityEngine.Rendering;
#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;
#endif

namespace Gameplay.Water
{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(Camera), typeof(UniversalAdditionalCameraData))]
#endif
	public class WaterReflectionCamera : MonoBehaviour
	{
		public enum MirrorCameraOverride
		{
			UseSourceCameraSettings = 0,
			Off = 1
		}

		private static readonly int REFLECTION_MAP;

		[SerializeField]
		private Camera _mainCamera;

		[SerializeField]
		private WaveSimulator _waveSimulator;

		[SerializeField]
		private float _planeYOffset;

		[SerializeField]
		private bool _applyObliquePlane;

		[Range(0.1f, 2f)]
		public float m_renderScale;

		[SerializeField]
		private MirrorCameraOverride _allowHDR;

		private GameCameraController _gameCameraController;

		private Camera _reflectionCamera;

		private Transform _reflectedCameraTransform;

		private Transform _mainCameraTransform;

		private RenderTexture _reflectionColorRenderTexture;

		private RenderTextureDescriptor _previousDescriptor;

		private Camera m_reflectionCamera => null;

		public Camera m_mainCamera
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnFovChanged(float fov)
		{
		}

		private void OnWaterSurfaceChanged(WaterSurface waterSurface)
		{
		}

		private RenderTextureDescriptor GetDescriptor(Camera cam)
		{
			return default;
		}

		private void UpdateRenderTextures()
		{
		}

		private bool IsDescriptorsEquals(RenderTextureDescriptor a, RenderTextureDescriptor b)
		{
			return false;
		}

		private void BeginCameraRendering(ScriptableRenderContext context, Camera cam)
		{
		}

		private void EndCameraRendering(ScriptableRenderContext context, Camera cam)
		{
		}

		private void RotateCamera()
		{
		}

		private Vector4 GetMirrorPlane(float waterPlaneY, bool cameraBelowWater)
		{
			return default;
		}

		private void SafeDestroyObject(Object obj)
		{
		}
	}
}
