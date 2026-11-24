using System;
using UnityEngine;

namespace Gameplay
{
	public class PanPointView : MonoBehaviour
	{
		[NonSerialized]
		public bool m_visible;

		[Range(0.01f, 59.99f)]
		public float m_lerpFactor;

		public float m_scale;

		[NonSerialized]
		public Transform m_cameraTransform;

		[NonSerialized]
		public bool m_isCenterPoint;

		private Transform _transform;

		private float _showFactor;

		private bool _active;

		private float _dist;

		public Transform m_transform => null;

		public float m_showFactor => 0f;

		public bool m_active => false;

		private void Awake()
		{
		}

		public void Show(Vector3 pos)
		{
		}

		public void Hide()
		{
		}

		public void UpdateState(Vector3 camPos)
		{
		}
	}
}
