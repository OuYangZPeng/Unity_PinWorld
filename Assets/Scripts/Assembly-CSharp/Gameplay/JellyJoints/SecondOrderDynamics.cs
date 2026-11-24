using UnityEngine;

namespace Gameplay.JellyJoints
{
	public struct SecondOrderDynamics
	{
		public Vector3 m_currentVal;

		public Vector3 m_currentVelocity;

		private Vector3 _prevVal;

		private float _w;

		private float _z;

		private float _d;

		private float k1;

		private float k2;

		private float k3;

		public SecondOrderDynamics(float f, float z, float r, Vector3 initialValue = default(Vector3))
		{
			m_currentVal = default;
			m_currentVelocity = default;
			_prevVal = default;
			_w = 0f;
			_z = 0f;
			_d = 0f;
			k1 = 0f;
			k2 = 0f;
			k3 = 0f;
		}

		public void ResetSettings(float f, float z, float r)
		{
		}

		public void SetInitVal(Vector3 value, bool resetVelocity)
		{
		}

		public Vector3 Update(float dt, Vector3 currentVal, Vector3 targetVal, Vector3? deltaFromPrev = null)
		{
			return default;
		}

		public Vector3 Update(float dt, Vector3 targetVal, Vector3? deltaFromPrev = null)
		{
			return default;
		}
	}
}
