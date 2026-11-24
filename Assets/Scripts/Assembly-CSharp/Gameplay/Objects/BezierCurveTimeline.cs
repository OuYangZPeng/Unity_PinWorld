using PathCreation;
using UnityEngine;

namespace Gameplay.Objects
{
	[ExecuteAlways]
	public class BezierCurveTimeline : MonoBehaviour
	{
		[SerializeField]
		private bool _updateInEditMode;

		[SerializeField]
		private Transform _target;

		[SerializeField]
		private PathCreator _curve;

		[SerializeField]
		private bool _rotateAlongCurve;

		[SerializeField]
		private AnimationCurve _timeCurve;

		[Range(0f, 1f)]
		[SerializeField]
		private float _position;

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

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
