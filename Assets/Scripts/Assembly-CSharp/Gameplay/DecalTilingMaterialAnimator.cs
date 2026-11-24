using UnityEngine;

namespace Gameplay
{
	[RequireComponent(typeof(Renderer))]
	public class DecalTilingMaterialAnimator : MonoBehaviour
	{
		[SerializeField]
		private Vector2 _tilingSpeed;

		[SerializeField]
		private Vector2 _initialOffset;

		private Material _material;

		private float _startTime;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
