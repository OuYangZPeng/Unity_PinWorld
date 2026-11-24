using Configs;
using UnityEngine;

namespace Steam
{
	[CreateAssetMenu(fileName = "SteamManagerSettings", menuName = "Settings/SteamManagerSettings", order = 0)]
	public class SteamManagerSettings : ScriptableObject
	{
		public uint m_steamAppID;

		public bool m_useCustomAppIDForDemo;

		public uint m_steamDemoAppID;

		public uint m_supporterPackAppID;

		public uint m_soundtrackPackAppID;

		public bool m_disableInEditor;

		public bool m_disableInBuild;

		public bool m_disableInOfflineDemo;

		public bool m_createSteamAppTxt;

		public bool m_checkLicenseInEditor;

		public bool m_checkLicenseInBuild;

		public DemoBuildSettings m_demoBuildSettings;
	}
}
