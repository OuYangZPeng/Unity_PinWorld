namespace Systems.Platform
{
	public class NullApiAccess : BasePlatformApiAccess
	{
		public override bool m_initialized => false;

		public override void Initialize()
		{
		}

		public override void Dispose()
		{
		}

		public override bool IsSupporterPackUnlocked()
		{
			return false;
		}

		public override bool IsSoundtrackPackUnlocked()
		{
			return false;
		}

		public override bool IsSupporterPackInstalled()
		{
			return false;
		}

		public override bool IsSoundtrackPackInstalled()
		{
			return false;
		}

		public override bool GetSupporterPackDownloadProgress(out float progress)
		{
			progress = default;
			return false;
		}

		public override void InstallSupporterPackDLC()
		{
		}

		public override void OpenSupporterPackStorePage()
		{
		}

		public override void OpenSoundtrackPackStorePage()
		{
		}
	}
}
