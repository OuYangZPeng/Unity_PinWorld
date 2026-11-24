using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Utils
{
	public class UIHoverHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		public readonly Message<bool> m_onHoverChanged;

		private bool _isHovered;

		public bool m_isHovered => false;

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}
	}
}
