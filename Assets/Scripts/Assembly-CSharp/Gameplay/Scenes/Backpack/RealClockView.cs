using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay.Scenes.Backpack
{
	public class RealClockView : MonoBehaviour
	{
		[Tooltip("Часовая стрелка (делает полный оборот за 12 часов)")]
		public Transform m_hourHand;

		[Tooltip("Минутная стрелка (делает полный оборот за 60 минут)")]
		public Transform minuteHand;

		[Range(-180f, 180f)]
		public float m_hourAngleOffset;

		[Range(-180f, 180f)]
		public float m_minuteAngleOffset;

		[FormerlySerializedAs("rotationAxis")]
		[Tooltip("Ось вращения стрелок (например, Vector3.up для вращения вокруг оси Y)")]
		public Vector3 m_rotationAxis;

		private void Update()
		{
		}

		private void SetHandRotation(Transform hand, float angle)
		{
		}
	}
}
