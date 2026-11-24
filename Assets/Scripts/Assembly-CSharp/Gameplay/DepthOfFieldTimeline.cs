using UnityEngine;
using UnityEngine.Rendering;

namespace Gameplay
{
	[ExecuteInEditMode]
#if WOODO_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(Volume))]
#endif
	public class DepthOfFieldTimeline : MonoBehaviour
	{
		[Range(1f, 300f)]
		[SerializeField]
		private float _manualFocalLength;

		[Min(0f)]
		[SerializeField]
		private float _manualFocusDistance;

		[Range(1f, 32f)]
		[SerializeField]
		private float _manualAperture;

#if WOODO_ENABLE_URP_RENDERGRAPH
		private Volume _volume;
#endif

#if WOODO_ENABLE_URP_RENDERGRAPH
		private CustomDepthOfField _dof;
#endif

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
