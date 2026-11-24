using UnityEngine;

namespace Gameplay.Objects
{
	public class WaterBubbleFlyAnimation : MonoBehaviour
	{
		[SerializeField]
		private float _amplitude;

		[SerializeField]
		private float _speed;

		[SerializeField]
		private bool _randomOffset;

		[SerializeField]
		private bool _animateRotation;

		[SerializeField]
		private Vector3 _rotationSpeed;

		private float _offset;

		private float _initialPosition;

		private Transform _transform;

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
