using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Water
{
	public class WaterFloater : MonoBehaviour
	{
		[RequiredField]
		public WaterSurface m_waterSurface;

		public float m_timeOffset;

		public bool m_lockLocalPosXZ;

		public List<Transform> m_points;

		[Header("Buoyancy")]
		[Tooltip("Сила выталкивания на единицу погружения")]
		public float m_buoyancyForce;

		[Tooltip("Демпфирование вертикального движения")]
		public float m_verticalDamping;

		[Header("Rotation")]
		[Tooltip("Скорость выравнивания по нормали воды")]
		public float m_rotationSpeed;

		[Tooltip("Демпфирование угловой скорости")]
		public float m_angularDamping;

		[Header("Mass / Gravity")]
		public float m_mass;

		public float m_gravity;

		private static readonly List<Vector3> TMP_POINTS;

		private Vector3 _velocity;

		private Vector3 _angularVelocity;

		private Transform _transform;

		private Quaternion _initialRotation;

		private Vector3 _initialUp;

		private Vector3 _initialLocalPos;

		private void Awake()
		{
		}

		protected virtual float GetWaterHeight(Vector3 pos)
		{
			return 0f;
		}

		private void Update()
		{
		}

		private Quaternion ComputeTargetRotation()
		{
			return default;
		}

		private static Vector3 FitPlaneNormal(List<Vector3> pts)
		{
			return default;
		}
	}
}
