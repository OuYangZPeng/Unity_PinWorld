using System;

namespace Systems.Platform
{
	public abstract class BasePlatformApiAccess : IInitializable, IDisposable
	{
		public readonly Message m_onInitialized;

		public readonly Message m_onDlcInstalled;

		public abstract bool m_initialized { get; }

		public abstract void Initialize();

		public abstract void Dispose();

		public abstract bool IsSupporterPackUnlocked();

		public abstract bool IsSoundtrackPackUnlocked();

		public abstract bool IsSupporterPackInstalled();

		public abstract bool IsSoundtrackPackInstalled();

		public abstract bool GetSupporterPackDownloadProgress(out float progress);

		public abstract void OpenSupporterPackStorePage();

		public abstract void OpenSoundtrackPackStorePage();

		public abstract void InstallSupporterPackDLC();
	}
}
