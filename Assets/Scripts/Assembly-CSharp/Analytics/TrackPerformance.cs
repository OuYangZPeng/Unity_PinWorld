#if PINWORLD_ENABLE_FEEDBACK_SDK
using AeLa.EasyFeedback;
#endif
#if PINWORLD_ENABLE_FEEDBACK_SDK
using BugReport;
#endif
using Gameplay;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Analytics
{
	public class TrackPerformance : MonoBehaviour
	{
		private readonly int[] _fpsStats;

		private readonly int[] _fpsLastFrames;

		private int _currentFrame;

		private int _skipFrame;

		private PauseStateController _pauseStateController;

		private ActiveScreenController _activeScreenController;

#if PINWORLD_ENABLE_FEEDBACK_SDK

		private BugReportController _bugReportController;
#endif

		private LevelSwitcher _levelSwitcher;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

#if PINWORLD_ENABLE_FEEDBACK_SDK
		private void InBugReportCollectData(FeedbackForm form, ReportGameState reportGameState)
		{
		}
#endif

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		private void Update()
		{
		}

		private void AddLastFrame()
		{
		}

		private void SkipPrevCurrentNext()
		{
		}

		public void Reset()
		{
		}

		public void CalcAvgAndMedianFps(out int avg, out int median)
		{
			avg = default;
			median = default;
		}
	}
}
