using UnityEngine;

namespace Systems
{
	public class ApplicationCallbacks : MonoBehaviour
	{
		public readonly Message<int, int> m_onResolutionChanged;

		public readonly Message m_onApplicationQuit;

		public readonly Message<bool> m_onApplicationFocus;

		public readonly Message<bool> m_onApplicationPause;

		private int _screenWidth;

		private int _screenHeight;

		private bool _isFocused;

		private bool _isPaused;

		private bool _isQuiting;

		public bool m_isFocused => false;

		public bool m_isPaused => false;

		public bool m_isQuiting => false;

		private void OnApplicationQuit()
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		private void OnApplicationPause(bool pauseStatus)
		{
		}

		private void Update()
		{
		}
	}
}
