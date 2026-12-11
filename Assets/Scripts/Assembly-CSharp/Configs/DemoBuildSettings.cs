using System;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.Serialization;

namespace Configs
{
	[CreateAssetMenu(fileName = "DemoBuildSettings", menuName = "Settings/DemoBuildSettings", order = 0)]
	public class DemoBuildSettings : ScriptableObject
	{
		[Serializable]
		public class Settings
		{
			public bool m_enableBonusButton;

			public bool m_enableWishlistButton;

			public bool m_enableWishlistQR;

			public bool m_enableBuyButton;

			public bool m_disableAndSkipRoomLevel;

			public bool m_enableDiscordButton;

			public bool m_enableBugReportButton;

			public bool m_enableDiary;

			public bool m_enablePhotoMode;

			public int m_availableLevelsCount;

			public bool m_enableDownloadMusicByQR;

			[Header("In Demo Settings")]
			public bool m_resetSettingsWithProgress;

			public bool m_showRestartGameButtonOnPause;

			public bool m_disableOpenMap;

			public int m_enableMapAfterLevel;

#if PINWORLD_ENABLE_LOCALIZATION
			public Locale m_forceUseLocaleInDemo;
#endif

			public bool m_autoShowTrailerAfterDelay;

			public float m_autoShowTrailerDelay;

			public bool m_showWatermark;

			public bool m_disableCheatsInEditor;

			public bool m_disableCheatsInBuild;

			public bool m_enableCreditsButton;

			public bool m_enableQuitButton;

			public bool m_restartAfterAfterDelay;

			public float m_restartAfterSeconds;

			public bool m_achievementsEnabled;

			public bool DisableCheats()
			{
				return false;
			}
		}

		[SerializeField]
		private bool _isDemoBuild;

		[FormerlySerializedAs("m_isDemoOnline")]
		[SerializeField]
		private bool _isDemoOnline;

		[SerializeField]
		private Settings _settingsNonDemo;

		[SerializeField]
		private Settings _settingsOnline;

		[SerializeField]
		private Settings _settingsOffline;

		[SerializeField]
		private Settings _settingsForPress;

		public bool m_isDemoBuild => _isDemoBuild;

		public bool m_isDemoOnline => _isDemoOnline;

		public Settings m_settings => !_isDemoBuild ? _settingsNonDemo : (_isDemoOnline ? _settingsOnline : _settingsOffline);
	}
}
