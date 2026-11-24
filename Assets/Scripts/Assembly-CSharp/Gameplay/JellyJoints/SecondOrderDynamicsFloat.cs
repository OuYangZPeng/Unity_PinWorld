namespace Gameplay.JellyJoints
{
	public struct SecondOrderDynamicsFloat
	{
		public float m_currentVal;

		public float m_currentVelocity;

		private float _prevVal;

		private float _w;

		private float _z;

		private float _d;

		private float k1;

		private float k2;

		private float k3;

		public SecondOrderDynamicsFloat(float f, float z, float r, float initialValue = 0f)
		{
			m_currentVal = 0f;
			m_currentVelocity = 0f;
			_prevVal = 0f;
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

		public void SetInitVal(float value, bool resetVelocity)
		{
		}

		public float Update(float dt, float currentVal, float targetVal, float? deltaFromPrev = null)
		{
			return 0f;
		}

		public float Update(float dt, float targetVal, float? deltaFromPrev = null)
		{
			return 0f;
		}
	}
}
