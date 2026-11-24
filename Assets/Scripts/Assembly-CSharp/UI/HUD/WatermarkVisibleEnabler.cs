using UnityEngine;

namespace UI.HUD
{
	public class WatermarkVisibleEnabler : MonoBehaviour
	{
		public static readonly Message<bool> m_onVisibleChanged;

		private static int _counter;

		public static bool m_isVisible => false;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
