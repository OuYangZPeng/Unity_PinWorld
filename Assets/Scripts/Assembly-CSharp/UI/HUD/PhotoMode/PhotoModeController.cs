using System;
using Configs;
using Data;
using Gameplay;
using Subtitles;

namespace UI.HUD.PhotoMode
{
	public class PhotoModeController : IInitializable, IDisposable, ITickable
	{
		public readonly Message<bool> m_onActiveChanged;

		public readonly SingleChannelValueBoolAnd m_canActivate;

		private PauseStateController _pauseStateController;

		private LevelCompleteHandler _levelCompleteHandler;

		private SubtitlesController _subtitlesController;

		private DemoBuildSettings _demoBuildSettings;

		private bool _isActive;

		private bool _waitAndActivate;

		private bool _disableActivate;

		public bool m_isActive => false;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnTotalLevelCompleted()
		{
		}

		public void Activate()
		{
		}

		public void Deactivate()
		{
		}

		private void SetCanActivateMode(bool canActivate)
		{
		}

		private void SetActiveMode(bool active)
		{
		}

		public void SetDisableActivate(bool value)
		{
		}

		public void Tick()
		{
		}
	}
}
