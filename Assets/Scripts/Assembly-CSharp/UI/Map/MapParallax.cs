using UnityEngine;

namespace UI.Map
{
	public class MapParallax : MonoBehaviour
	{
		public class CursorInfo
		{
			public float m_time;

			public Vector2 m_pos;

			public CursorInfo(float time, Vector2 pos)
			{
			}
		}

		[SerializeField]
		private RectTransform _target;

		[SerializeField]
		private RectTransform _minRectTransform;

		[SerializeField]
		private RectTransform _maxRectTransform;

		[SerializeField]
		private bool _inverse;

		[Range(0f, 59.99f)]
		[SerializeField]
		private float _lerpFactor;

		[Range(0f, 59.99f)]
		[SerializeField]
		private float _cusorLerpFactor;

		private Vector2? _cursorNormalizedPos;

		private void Update()
		{
		}
	}
}
