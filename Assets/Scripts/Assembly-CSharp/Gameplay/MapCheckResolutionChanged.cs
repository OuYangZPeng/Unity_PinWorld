using UnityEngine;

namespace Gameplay
{
	public class MapCheckResolutionChanged : MonoBehaviour
	{
		[SerializeField]
		private MapDepthPreCache _mapDepthPreCache;

		private Vector2Int _previousResolution;

		private bool _needUpdateResolution;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
