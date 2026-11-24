using System;
using Utilities.Patterns;
using mixpanel;

namespace Analytics
{
	public class AnalyticsController : AutoCreateMonoSingleton<AnalyticsController>
	{
		public class SettingsValues
		{
			public Vector2Int m_camInverted;
		}

		private bool _initialized;

		private int _levelNumber;

		private string _levelName;

		private LevelData _currentLevelData;

		private bool _alreadyCompleted;

		private int _manualScrollCount;

		private TrackPerformance _trackPerformance;

		private readonly SettingsValues _settingsAtStartLevel;

		public SettingsValues m_settingsAtStartLevel => null;

		protected override void OnAwake()
		{
		}

		private void Initialize()
		{
		}

		private void Track(string eventName)
		{
		}

		public static void Track(string eventName, Value properties)
		{
		}

		private void TrackSystemInfo()
		{
		}

		private void OnApplicationQuit()
		{
		}

		public void SetLevel(int levelNumber, string levelName, LevelData levelData)
		{
		}

		public void SetTrackPerformance(TrackPerformance trackPerformance)
		{
		}

		private void TryAddFpsStats(Value props)
		{
		}

		public Vector2Int GetCamInverted()
		{
			return default;
		}

		public void Event_StartLevel(int levelNumber, string levelName)
		{
		}

		public void Event_FinishLevel(int levelNumber, string levelName, int completedCount, float passingTime, int scrollCount)
		{
		}

		public void Event_ChangedSettings(int levelNumber, string levelName, float passingTime, Action<Value> propsPrepare)
		{
		}

		public void Event_ManualOpenMap(int levelNumber, string levelName)
		{
		}

		public void Event_ManualOpenMainMenu(int levelNumber, string levelName)
		{
		}

		public void Event_HintPressed()
		{
		}

		public void Event_VillageStepCompleted(int step, Action<Value> prepareProps)
		{
		}

		public void Event_MapOpened(int currentLevelIndex)
		{
		}

		public void Event_MapQuited()
		{
		}

		public void Event_MapButtonDeselect()
		{
		}

		public void Event_MapButtonSelect(string levelName)
		{
		}

		public void Event_MapButtonClick(string levelName)
		{
		}

		public void Event_MapExitClick()
		{
		}

		public void Event_BugReportShow()
		{
		}

		public void Event_BugReportHide()
		{
		}

		public void Event_BugReportSubmitClick()
		{
		}

		public void Event_LevelContinueClick()
		{
		}

		public void OnOpenPause()
		{
		}

		public void OnHidePause()
		{
		}

		public void Event_RestartLevelClick()
		{
		}

		public void Event_ResetDemoClick()
		{
		}

		public void Event_SettingsShow()
		{
		}

		public void Event_SettingsHide()
		{
		}

		public void Event_MenuPlayClick(int startedLevelCount, int completedLevelCount)
		{
		}

		public void Event_MenuNewGameClick()
		{
		}

		public void Event_MenuSettingsClick()
		{
		}

		public void Event_MenuWishlistClick(bool allCompleted)
		{
		}

		public void Event_MenuBuyClick(bool allCompleted)
		{
		}

		public void Event_MenuBonusClick()
		{
		}

		public void Event_MenuDiscordClick(bool allCompleted)
		{
		}

		public void Event_MenuQuitClick(bool allCompleted)
		{
		}

		public void Event_TutorialLogoCompleted()
		{
		}

		public void Event_TutorialCameraMoveCompleted()
		{
		}

		public void Event_TutorialDragObjectCompleted()
		{
		}

		public void Event_TutorialScrollCompleted()
		{
		}

		public void Event_TutorialHintCompleted(bool skipped)
		{
		}

		public void Event_TutorialNestingBackCompleted(bool skipped)
		{
		}

		public void Event_TutorialFoxyHelpCompleted()
		{
		}

		public void Event_ChestFirstObjectPlacedAfterCameraTutorial()
		{
		}

		public void Event_LanguageSelectShow()
		{
		}

		public void Event_LanguageSelected()
		{
		}

		public void Event_BrightnessScreenShow()
		{
		}

		public void Event_BrightnessScreenApply(float brightnessValue)
		{
		}

		public void Event_DemoGameOverShow()
		{
		}

		public void Event_DemoGameOverMenuClick()
		{
		}

		public void Event_DemoGameOverSpotifyClick()
		{
		}

		public void Event_DemoGameOverResetGameClick()
		{
		}

		public void Event_DemoGameOverWishlistClick()
		{
		}

		public void Event_DemoGameOverBuyClick()
		{
		}

		public void Event_DemoGameOverFeedbackClick()
		{
		}

		public void Event_DemoGameOverJoinUsClick()
		{
		}

		public void Event_ChestLeftObjectPlaced()
		{
		}

		public void Event_ChestRightObjectPlaced()
		{
		}

		public void Event_ChestMiddleObjectPlaced()
		{
		}

		public void Event_ChestKeyObjectPlaced()
		{
		}

		public void Event_PauseQuitGameClick()
		{
		}

		public void Event_FirstPanelScroll()
		{
		}

		public void SetManualScrollCount(int manualScrollCount)
		{
		}
	}
}
