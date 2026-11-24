using System;
using Configs;

namespace Systems.Feedback
{
	public class FeedbackController : IInitializable, IDisposable
	{

		private FeedbackSettings _feedbackSettings;

		private ApplicationCallbacks _applicationCallbacks;

		private DemoBuildSettings _demoBuildSettings;

		private GameSettings _gameSettings;

		private bool _manualOpened;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnApplicationQuit()
		{
		}

		public void OpenIfNotOpened(bool saveSettings)
		{
		}

		public void OpenURL(bool saveSettings)
		{
		}

		private bool CheckEnabled()
		{
			return false;
		}
	}
}
