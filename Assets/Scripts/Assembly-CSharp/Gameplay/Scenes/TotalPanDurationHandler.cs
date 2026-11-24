using System;

namespace Gameplay.Scenes
{
	public class TotalPanDurationHandler : IInitializable, IDisposable
	{

		private ProgressManager _progressManager;

		private GameCameraController _gameCameraController;

		private PauseStateController _pauseStateController;

		private float _totalPanDuration;

		private float _panStartTime;

		private bool _dirtied;

		public float m_totalPanDuration => 0f;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnBeforeSave()
		{
		}

		private void OnPanStart()
		{
		}

		private void OnPanEnd()
		{
		}
	}
}
