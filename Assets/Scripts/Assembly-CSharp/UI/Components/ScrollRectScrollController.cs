using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Components
{
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollRectScrollController : MonoBehaviour
	{
		public float m_scrollSensitivity;

		public bool m_scrollByGamepad;

		public float m_stickScrollSensitivity;

		private ScrollRect _scrollRect;

		private readonly PointerEventData _pointerData;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
