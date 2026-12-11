using UnityEngine;
#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;
#endif

namespace Gameplay
{
	public class CloudsShadowsAnim : MonoBehaviour
	{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private UniversalAdditionalLightData _lightData;
#endif

		[SerializeField]
		private Vector2 _speed;

		private Vector2 _offset;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
