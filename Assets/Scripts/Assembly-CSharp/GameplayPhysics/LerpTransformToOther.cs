using UnityEngine;

namespace GameplayPhysics
{
	public class LerpTransformToOther : MonoBehaviour
	{
		public Transform m_source;

		public Transform m_target;

		[Range(0f, 60f)]
		public float m_lerpCoef;

		public bool m_snapOnEnable;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
