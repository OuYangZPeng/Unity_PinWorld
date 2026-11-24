using UnityEngine;

namespace Systems.Feedback
{
	[CreateAssetMenu(fileName = "FeedbackSettings", menuName = "Settings/FeedbackSettings", order = 0)]
	public class FeedbackSettings : ScriptableObject
	{
		public bool m_enableInEditor;

		public bool m_enableInDemo;

		public bool m_enableInDemoOffline;

		public bool m_enableInProd;

		public bool m_autoOpenOnlyIfNotManualOpened;

		public bool m_autoOpenOnlyIfNotManualInDemoOffline;

		public bool m_disableAutoOpenIfAlreadyOpenedInAnySession;

		public string GetActualFeedbackUrl()
		{
			return null;
		}

		public bool AutoOpenDisabledByRemoteConfig()
		{
			return false;
		}
	}
}
