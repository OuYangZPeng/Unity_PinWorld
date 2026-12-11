using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;
#endif

namespace Gameplay
{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(UniversalAdditionalLightData))]
#endif
	public class ShadowsQualityHandler : MonoBehaviour
	{
		[SerializeField]
		private bool _limitShadowQuality;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private SoftShadowQuality _minQuality;
#endif

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private SoftShadowQuality _maxQuality;
#endif

		[SerializeField]
		private bool _limitShadowResolution;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private LightShadowResolution _minShadowResolution;
#endif

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private LightShadowResolution _maxShadowResolution;
#endif

		private static readonly FieldInfo _ShadowResolutionTierField;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private UniversalAdditionalLightData _urpData;
#endif

		private LocalGameSettings _gameSettings;

		private Light _light;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnShadowsQualityChanged(int quality)
		{
		}
	}
}
