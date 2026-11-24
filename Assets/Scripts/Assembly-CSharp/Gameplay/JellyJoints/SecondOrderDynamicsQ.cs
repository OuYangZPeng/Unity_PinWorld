using UnityEngine;

namespace Gameplay.JellyJoints
{
	public struct SecondOrderDynamicsQ
	{
		public Quaternion m_currentVal;

		public Vector3 m_currentVelocity;

		private Quaternion _prevVal;

		private readonly float _w;

		private readonly float _z;

		private readonly float _d;

		private readonly float k1;

		private readonly float k2;

		private readonly float k3;

		public SecondOrderDynamicsQ(float f, float z, float r, Quaternion initialValue = default(Quaternion))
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

		public void SetInitVal(Quaternion value, bool resetVelocity)
		{
		}

		public Quaternion Update(float T, Quaternion currentVal, Quaternion targetVal, Vector3? deltaFromPrev = null)
		{
			return default;
		}

		public Quaternion Update(float T, Quaternion targetVal, Vector3? deltaFromPrev = null)
		{
			return default;
		}
	}
}
