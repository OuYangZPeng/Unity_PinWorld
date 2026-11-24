using UnityEngine;

namespace Gameplay.Components
{
	public class RotateObject : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _eulerSpeed;

		[SerializeField]
		private float _accelerationTime;

		[SerializeField]
		private bool _disableAccelerateOnStart;

		private float _time;

		private int _awakeFrame;

		public float m_time => 0f;

		public Vector3 m_eulerSpeed => default;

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
