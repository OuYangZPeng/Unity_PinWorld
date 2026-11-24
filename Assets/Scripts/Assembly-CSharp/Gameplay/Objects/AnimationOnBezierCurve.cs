using PathCreation;
using UnityEngine;

namespace Gameplay.Objects
{
	public class AnimationOnBezierCurve : MonoBehaviour
	{
		public readonly Message m_onLoop;

		[SerializeField]
		private Transform _target;

		[SerializeField]
		private PathCreator _curve;

		[SerializeField]
		private bool _rotateAlongCurve;

		[SerializeField]
		private AnimationCurve _timeCurve;

		[SerializeField]
		private float _position;

		[SerializeField]
		private float _speed;

		public float m_position
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void Update()
		{
		}

		private float GetCurveLength()
		{
			return 0f;
		}

		private void ResetTime()
		{
		}
	}
}
