using Common;
using Steamworks;
using Utilities.Patterns;

namespace Steam
{
	public class SteamManager : AutoCreateMonoSingleton<SteamManager>
	{
		public readonly Message m_onInitialized;

		public readonly Message m_onScreenshot;

		public readonly Message<bool> m_onUserStatsReceived;

		public readonly HandledValue<bool> m_overlayActivated;

		private bool _isInitialized;

		private bool _initializationFailed;

		private bool _needSteamShootdown;

		private bool _isShootingDown;

		private Callback<GameOverlayActivated_t> _overlayActivatedCallback;

		private Callback<ScreenshotRequested_t> _onScreenshotRequested;

		private Callback<UserStatsReceived_t> _userStatsReceived;

		private SteamManagerSettings _settings;

		private bool _hookScreenshots;

		private bool _userStatsReceivedAlready;

		private bool _initCalled;

		public bool m_isInitialized => false;

		public bool m_initializationFailed => false;

		public bool m_userStatsReceivedAlready => false;

		public SteamManagerSettings m_settings => null;

		public bool SteamworksEnabled()
		{
			return false;
		}

		public static bool SteamworksEnabled(SteamManagerSettings settings)
		{
			return false;
		}

		protected override void OnAwake()
		{
		}

		public void Init()
		{
		}

		private bool NeedCheckLicense()
		{
			return false;
		}

		public bool HasLicense()
		{
			return false;
		}

		public bool IsDlcUnlocked(AppId_t appID)
		{
			return false;
		}

		public bool IsDlcInstalled(AppId_t appID)
		{
			return false;
		}

		public bool IsSupporterPackUnlocked()
		{
			return false;
		}

		public bool IsSoundtrackPackUnlocked()
		{
			return false;
		}

		public bool IsSupporterPackInstalled()
		{
			return false;
		}

		public bool IsSoundtrackPackInstalled()
		{
			return false;
		}

		public bool GetSupporterPackDownloadProgress(out float progress)
		{
			progress = default;
			return false;
		}

		public void InstallSupporterPackDLC()
		{
		}

		private void OpenStorePage(uint storeAppId)
		{
		}

		public void OpenAppWebStore()
		{
		}

		public void OpenSupporterPackStorePage()
		{
		}

		public void OpenSoundtrackPackStorePage()
		{
		}

		private void InitSteam()
		{
		}

		public void HookScreenshots(bool value)
		{
		}

		private void QuitApp()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void Update()
		{
		}

		public void TryShootdown()
		{
		}

		private void OnOverlayActivated(GameOverlayActivated_t pCallback)
		{
		}

		private void OnScreenshotRequested(ScreenshotRequested_t param)
		{
		}

		private void OnUserStatsReceived(UserStatsReceived_t param)
		{
		}

		public string GetMainAppInstallDir()
		{
			return null;
		}

		public bool IsSteamRunningOnSteamDeck()
		{
			return false;
		}
	}
}
