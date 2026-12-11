using UnityEngine;
#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;
#endif

namespace Gameplay
{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(DecalProjector))]
#endif
	public class DecalTilingAnimator : MonoBehaviour
	{
		[SerializeField]
		private Vector2 _tilingSpeed;

		[SerializeField]
		private Vector2 _initialOffset;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private DecalProjector _decalProjector;
#endif

		private float _startTime;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
