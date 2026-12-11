using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio;
#if PINWORLD_ENABLE_FEEDBACK_SDK
using BugReport;
#endif
using Configs;
using GameInput;
using Gameplay;
using Gameplay.Scenes;
using Gameplay.Scenes.Chest;
using TMPro;
using UI.Diary;
using UI.Settings;
using UI.SideNotification;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Map
{
	public class MapView : MonoBehaviour, IScreen
	{
		private enum MusicProgress
		{
			Start = 0,
			Village = 1,
			Fight = 2,
			End = 3
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass78_0
		{
			public bool canUnlockNextButton;

			public bool buttonUnlocked;

			public MapView _003C_003E4__this;

			internal bool _003CAnimateOpenNextLevel_003Eb__0(float progress)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CAnimateOpenNextLevel_003Ed__78 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MapView _003C_003E4__this;

			public int currentLevelIndex;

			private _003C_003Ec__DisplayClass78_0 _003C_003E8__1;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CAnimateOpenNextLevel_003Ed__78(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CStart_003Ed__74(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const string PREV_MAP_LEVEL_INDEX = "PrevMapLevelIndex";

		[Min(0f)]
		[SerializeField]
		private float _openNextLevelAnimationDuration;

		[SerializeField]
		private AnimationCurve _openNextLevelMaskCurve;

		[SerializeField]
		private SceneField _mainMenuScene;

		[SerializeField]
		private FadeImage _enterFade;

		[SerializeField]
		private FadeImage _startLevelFade;

		[SerializeField]
		private FadeImage _exitFade;

		[SerializeField]
		private Button _bugReportButton;

		[SerializeField]
		private SideNotificationView _sideNotificationView;

		[SerializeField]
		private MapObjectCounterView _mapObjectCounterView;

		[SerializeField]
		private MapButtonView[] _mapButtons;

		[SerializeField]
		private MaskLerpController _maskLerpController;

		[SerializeField]
		private MapAutoFocusDepthOfField _mapAutoFocusDepthOfField;

		[SerializeField]
		private Camera _camera;

		[Header("Far Objects")]
		[SerializeField]
		private int _farObjectsUnlockLevelIndex;

		[SerializeField]
		private GameObject[] _farObjects;

		[SerializeField]
		private Image _whiteImage;

		[SerializeField]
		private UnityEngine.Sprite _bluredWhite;

		[SerializeField]
		private UnityEngine.Sprite _normalWhite;

		[SerializeField]
		private bool _autoSelectLevelButtonAfterUnlock;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[Header("Snapping")]
		[Min(0.001f)]
		[SerializeField]
		private float _snapRadius;

		[Min(0.001f)]
		[SerializeField]
		private float _snapSmoothTime;

		[Min(0.001f)]
		[SerializeField]
		private float _snapMaxSpeed;

		[Range(0f, 59.99f)]
		[SerializeField]
		private float _snapVelocityResetDecay;

		[SerializeField]
		private VibrationPresetConfig _vibrationOnMaskFill;

		[SerializeField]
		private VibrationPresetConfig _vibrationOnUnlockButton;

		[SerializeField]
		private GameLevelInfo _cookingLevelInfo;

		[SerializeField]
		private GameLevelInfo _roomLevelInfo;

		[SerializeField]
		private GameLevelInfo _villageLevelInfo;

		[SerializeField]
		private GameLevelInfo _demoGameOverLevelInfo;

		[SerializeField]
		private DemoGameOverView _demoGameOverView;

		[SerializeField]
		private SettingsScreenView _settingsScreenView;

		[SerializeField]
		private DiaryView _diaryView;

		[SerializeField]
		private DemoEndButtonsView _demoEndButtonsView;

		[SerializeField]
		private Behaviour[] _enableWhenScreenActiveComponents;

		[SerializeField]
		private GameObject[] _activateWhenScreenActiveComponents;

		[Header("Night")]
		[SerializeField]
		private MapNightTransitionView _mapNightTransitionView;

		[SerializeField]
		private int[] _nightSceneIndexes;

		[SerializeField]
		private GameObject[] _beforeLastSceneObjects;

		[SerializeField]
		private GameObject[] _beforeLastSceneDeactivateObjects;

		[SerializeField]
		private TextMeshProUGUI _gamepadBackButtonLabel;

		[SerializeField]
		private Color _gamepadBackButtonLabelColorNight;

		[Header("Demo")]
		[SerializeField]
		private MapButtonView _lastDemoButton;

		[SerializeField]
		private Image _lastDemoButtonImage;

		[SerializeField]
		private UnityEngine.Sprite _demoLevelButtonIcon;

		[SerializeField]
		private float _demoLevelButtonScale;

		private SceneLoadSettings _sceneLoadSettings;

		private ProgressManager _progressManager;

		private ProjectConfig _projectConfig;

		private DemoBuildSettings _demoBuildSettings;

		private ActiveScreenController _activeScreenController;

#if PINWORLD_ENABLE_FEEDBACK_SDK

		private BugReportController _bugReportController;
#endif

		private ResolutionHandler _resolutionHandler;

		private MapButtonView _currentSelectedButton;

		private MapButtonView _currentChoosedButton;

		private GameObject _currentSelectedGO;

		private GameLevelInfo _playGameLevelInfo;

		private int _currentLevelIndex;

		private int _prevMapLevelIndex;

		private Vector2 _currentSnapVelocity;

		private bool _animatingOpenNextLevel;

		[NonSerialized]
		public bool m_enablePlayClick;

		public MapButtonView[] m_mapButtons => null;

		public bool m_autoDisableCamera => false;

		public bool m_animatingOpenNextLevel => false;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__74))]
		private IEnumerator Start()
		{
			return null;
		}

		private int GetAvailableLevelsCount()
		{
			return 0;
		}

		private int InitMapButtons()
		{
			return 0;
		}

		private void ChooseButton(MapButtonView mapButton)
		{
		}

		[IteratorStateMachine(typeof(_003CAnimateOpenNextLevel_003Ed__78))]
		private IEnumerator AnimateOpenNextLevel(int currentLevelIndex)
		{
			return null;
		}

		public bool OnMapButtonClick(GameLevelInfo gameLevelInfo)
		{
			return false;
		}

		private void OnStartLevelFadeComplete()
		{
		}

		private void OnExitClick()
		{
		}

		public void SetSelectedButton(MapButtonView mapButtonView)
		{
		}

		private void OnExitFadeComplete()
		{
		}

		private void Update()
		{
		}

		public bool ManualCompleteCurrentLevel()
		{
			return false;
		}

		private void UpdateSnapping()
		{
		}

		public bool ManualUnlockAllLevels()
		{
			return false;
		}

		private void RestartMapScene()
		{
		}

		public void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		private void OnActiveScreenChanged(IScreen screen)
		{
		}

		public void OnUpdate(InputController inputController)
		{
		}

		public void UpdateBackPressed(InputController inputController)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}

		public void OpenBugReport()
		{
		}

		private void OnDemoButtonsUpdate(InputController inputController)
		{
		}

		private void OnDemoButtonsDestroy()
		{
		}

		private void Update_Internal(InputController inputController, bool snapping)
		{
		}

		private void OnBackPressed()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void OnMusicPlay(FMODAudioSource audioSource)
		{
		}
#endif

		private MusicProgress GetMusicProgress(int currentLevelIndex)
		{
			return MusicProgress.Start;
		}
	}
}
