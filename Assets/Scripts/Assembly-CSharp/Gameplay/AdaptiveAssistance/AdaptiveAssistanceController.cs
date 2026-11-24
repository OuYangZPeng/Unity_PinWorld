using System;
using System.Runtime.CompilerServices;
using Systems;
using Subtitles;
using UnityEngine;

namespace Gameplay.AdaptiveAssistance
{
	public class AdaptiveAssistanceController : IDisposable
	{
		public enum State
		{
			Deactivated = 0,
			HelpActive = 1,
			ObstructionActive = 2
		}

		private AdaptiveAssistanceConfig _config;

		private PauseStateController _pauseStateController;

		private ApplicationCallbacks _applicationCallbacks;

		private SubtitlesController _subtitlesController;

		private NestingLevelManager _nestingLevelManager;

		private LevelSwitcher _levelSwitcher;

		private const float CHECK_HELP_INTERVAL = 3f;

		private float _time;

		private float _inactiveTime;

		private float _timeToUpdate;

		private bool _initialized;

		private State _state;

		private bool _disposed;

		public bool m_forceUseCustomState;

		public State m_customState;

		private bool _isRootNestingLevel;

		private Vector3 _prevMousePosition;

		public bool m_initialized => false;

		public State m_state => State.Deactivated;

		public int m_memoryWindowSize => 0;

		private void Init()
		{
		}

		public void Dispose()
		{
		}

		private void OnSubtitlesInitialized()
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void UpdateActivatedState()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private float GetCurrentProgress()
		{
			return 0f;
		}

		private void OnPlacedStoryObject(NestingLevelManager.ItemPair itemPair)
		{
		}

		public void Update()
		{
		}

		private float CalcTimeByProgress(float progress, float epsilon = 0.01f)
		{
			return 0f;
		}

		private void SetState(State state)
		{
		}

		public void GetCurrentTimeAndProgress(out float time, out float progress)
		{
			time = default;
			progress = default;
		}
	}
}
