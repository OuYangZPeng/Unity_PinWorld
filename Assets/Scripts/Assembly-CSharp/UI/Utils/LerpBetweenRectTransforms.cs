using UnityEngine;

namespace UI.Utils
{
	[ExecuteAlways]
	public class LerpBetweenRectTransforms : MonoBehaviour
	{
		[SerializeField]
		private Transform _cameraTransform;

		[SerializeField]
		private RectTransform _target;

		[SerializeField]
		private RectTransform _start;

		[SerializeField]
		private RectTransform _end;

		[SerializeField]
		private bool _differentParents;

		[Range(0f, 1f)]
		[SerializeField]
		private float _lerp;

		private float _prevLerp;

		public RectTransform m_target
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public RectTransform m_start
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public RectTransform m_end
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float m_lerp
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

		private void LerpRectTransform(RectTransform source, RectTransform start, RectTransform end, float lerpValue)
		{
		}

		private void Update()
		{
		}

		private void OnLerpChanged()
		{
		}
	}
}
