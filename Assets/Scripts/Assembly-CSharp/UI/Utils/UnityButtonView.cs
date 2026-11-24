using UnityEngine;
using UnityEngine.Events;

namespace UI.Utils
{
	public class UnityButtonView : MonoBehaviour
	{
		public string m_buttonText;

		public Rect m_rect;

		public bool m_isActive;

		public UnityEvent m_onToggle;

		public UnityEvent m_onToggleActivate;

		public UnityEvent m_onToggleDeactivate;

		private void OnGUI()
		{
		}
	}
}
