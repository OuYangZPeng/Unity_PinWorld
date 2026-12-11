using Systems;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gameplay
{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(Volume))]
#endif
	public class DepthOfFieldQualityHandler : MonoBehaviour
	{
		private const int DECREASE_AT_PIXEL_COUNT = 6000000;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private CustomDepthOfField _dof;
#endif

		private LocalGameSettings _gameSettings;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private Volume _volume;
#endif

		private int? _initialDownSample;

		private ApplicationCallbacks _applicationCallbacks;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDepthOfFieldChanged(bool value)
		{
		}

		private void OnResolutionChanged(int width, int height)
		{
		}
	}
}
