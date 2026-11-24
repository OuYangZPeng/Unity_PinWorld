using System;
using Data;
using Gameplay.Scenes;

namespace Gameplay
{
	public class LevelProgressController : IDisposable, ITickable
	{
		[Serializable]
		public class Settings
		{
			public LevelInfo m_levelInfo;

			public float m_delayBeforeSave;

			public float m_automaticSaveInterval;
		}

		public readonly SingleChannelValueBoolAnd m_saveEnabled;

		private BaseObjectsPanel _objectsPanel;

		private Settings _settings;

		private ProgressManager _progressManager;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private bool _isDirty;

		private LevelData _currentLevel;

		private float _timeToAutomaticSave;

		private float _delayBeforeSave;

		public LevelData m_currentLevel => null;

		private void Init()
		{
		}

		public void Dispose()
		{
		}

		private void OnSaveEnabledChanged(bool saveEnabled)
		{
		}

		private void OnAutoPlacingChanged(bool autoplacing)
		{
		}

		private void OnDebugPlacingChanged(bool autoplacing)
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void SaveProgressImmediate()
		{
		}

		public void ManualSaveProgressImmediate()
		{
		}

		public void SkipTimeToAutomaticSave()
		{
		}

		public void SetDirty()
		{
		}

		public void SubtitlesUpdate()
		{
		}

		public void Tick()
		{
		}
	}
}
