using UnityEngine;

namespace Gameplay.Water
{
	public class WiggleBottleWater : MonoBehaviour
	{
		[SerializeField]
		private Transform _boneTransform;

		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private bool _cloneMaterial;

		private static readonly int PLANE_CENTER;

		private static readonly int PLANE_NORMAL;

		private Material _material;

		private Vector3 _localPlanePos;

		private Transform _rendererTransform;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
