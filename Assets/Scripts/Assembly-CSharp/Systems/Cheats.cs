using Systems.Feedback;
#if PINWORLD_ENABLE_FEEDBACK_SDK
using BugReport;
#endif
using Configs;
using Gameplay;
#if PINWORLD_ENABLE_DEBUG_SDK
using SRDebugger.Internal;
#endif
using UI;
using UnityCommon;
using UnityEngine;

namespace Systems
{
	public class Cheats : ITickable
	{
		private static Cheats _instance;

		private readonly SavedProperty<bool> _selectByRightClick;

		private readonly SavedProperty<bool> _keyboardCheatsEnabled;

		private readonly SavedProperty<bool> _rotateCameraByKey;

		private readonly SavedProperty<bool> _gamepadDragWhilePressed;

		private readonly SavedProperty<bool> _gamepadReturnCursor;

		private readonly SavedProperty<bool> _gamepadHideCursorWhileDragging;

		private readonly SavedProperty<bool> _showDistanceToCursor;

		private readonly SavedProperty<bool> _logSFXEvents;

		private readonly SavedProperty<int> _maxActiveSFX;

		private readonly SavedProperty<float> _sfxOverloadCooldown;

		private readonly SavedProperty<bool> _isTiktokMode;

		private readonly SavedProperty<bool> _deactivateUIForRecord;

		private readonly SavedProperty<bool> _enableDebugCanvas;

		private readonly SavedProperty<bool> _canHideSystemCursor;

		public readonly Message<bool> m_showDistanceToCursorChanged;

		public readonly Message<bool> m_logSFXEventsChanged;

		public readonly Message<bool> m_tiktokModeChanged;

		public readonly Message<bool> m_deactivateUIChanged;

		private ProgressManager _progressManager;

		private ProjectConfig _projectConfig;

		private DemoBuildSettings _demoBuildSettings;

		private FeedbackController _feedbackController;

#if PINWORLD_ENABLE_FEEDBACK_SDK

		private BugReportController _bugReportController;
#endif

		private readonly ManualCoroutineRunner _coroutineRunner;

		private LevelProgressController _levelProgressController;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private BaseObjectsPanel _objectsPanel;

		private NestingLevelManager _nestingLevelManager;

		private static SceneLoadSettings _sceneLoadSettings;

		public static Cheats instance => null;

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Select By Right Click", "Level")]
#endif
		public bool m_selectByRightClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Keyboard Cheats Enabled", "Level")]
#endif
		public bool m_keyboardCheatsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Rotate Camera By Key", "Level")]
#endif
		public bool m_rotateCameraByKey
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Drag While Pressed", "Gamepad")]
#endif
		public bool m_gamepadDragWhilePressed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Return Cursor to Panel", "Gamepad")]
#endif
		public bool m_gamepadReturnCursor
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Hide Cursor While Dragging", "Gamepad")]
#endif
		public bool m_gamepadHideCursorWhileDragging
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Max Active SFX", "Audio")]
#endif
		public int m_maxActiveSFX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("SFX Overload Cooldown", "Audio")]
#endif
		public float m_sfxOverloadCooldown
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Can Hide System Cursor", "Debug")]
#endif
		public bool m_canHideSystemCursor
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Deactivate UI", "Debug")]
#endif
		public bool m_deactivateUI
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Debug Canvas", "Debug")]
#endif
		public bool m_enableDebugCanvas
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("TikTok Mode", "Debug", validate = "TikTokMode_validate")]
#endif
		public bool m_isTiktokMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Show Distance To Cursor", "Debug")]
#endif
		public bool m_showDistanceToCursor
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Log SFX Events", "Debug")]
#endif
		public bool m_logSFXEvents
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool HasInstance()
		{
			return false;
		}

		public static void MakeSureInitialized()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Reset Game", "Game", validate = "FullResetGame_validate")]
#endif
		public void FullResetGame()
		{
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Open Feedback Form", "Game", validate = "OpenFeedbackForm_validate")]
#endif
		public void OpenFeedbackForm()
		{
		}

		private bool OpenFeedbackForm_validate()
		{
			return false;
		}

		private static void UnloadCheatMenu()
		{
		}

		private bool FullResetGame_validate()
		{
			return false;
		}

		private bool TikTokMode_validate()
		{
			return false;
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Complete Level", "Level", validate = "CompleteLevel_validate")]
#endif
		public void CompleteLevel()
		{
		}

		private bool CompleteLevel_validate()
		{
			return false;
		}

		private bool IsInLevel()
		{
			return false;
		}

		private void CompleteLevelCoroutine()
		{
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Restart Level", "Level", validate = "RestartLevel_validate")]
#endif
		public void RestartLevel()
		{
		}

		private bool RestartLevel_validate()
		{
			return false;
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Load Travel", "Level")]
#endif
		public void LoadLake()
		{
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions(true)]
#endif
		public void Tick()
		{
		}

		public void SetLevelData(LevelProgressController levelProgressController, ObjectPartPlaceHandler objectPartPlaceHandler)
		{
		}

		public void SetLevelData(BaseObjectsPanel objectsPanel)
		{
		}

		public static void SetSceneLoadSettings(SceneLoadSettings sceneLoadSettings)
		{
		}

		public void SetLevelData(NestingLevelManager nestingLevelManager)
		{
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Clear Camera Culling Mask", "Debug")]
#endif
		public void ClearCameraCullingMask()
		{
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Send Bug Report", "Debug", validate = "SendBugReport_validate")]
#endif
		public void SendBugReport()
		{
		}

		private bool SendBugReport_validate()
		{
			return false;
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Disable Mouse", "Debug", validate = "DisableSwitchToMouse_validate")]
#endif
		public void DisableSwitchToMouse()
		{
		}

		private bool DisableSwitchToMouse_validate()
		{
			return false;
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Update Localization", "Localization")]
#endif
		public void UpdateLocale()
		{
		}

#if PINWORLD_ENABLE_DEBUG_SDK
		[SROptions("Karaoke", "Localization")]
#endif
		public void OpenSetupTimingsScene()
		{
		}
	}
}
