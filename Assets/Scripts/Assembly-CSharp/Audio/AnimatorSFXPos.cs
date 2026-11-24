using UnityEngine;

namespace Audio
{
	[DisallowMultipleComponent]
	public class AnimatorSFXPos : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _localOffset;

		private Transform _transform;

		private void Awake()
		{
		}

		public Vector3 GetWorldPos()
		{
			return default;
		}
	}
}
