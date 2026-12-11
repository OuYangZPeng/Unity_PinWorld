using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using Configs;
using Gameplay.Objects;
using Gameplay.Tutorial;
using UI;
using UI.HUD;
using UI.HUD.PhotoMode;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Gameplay.Scenes.Chest
{
	public class ChestSceneController : MonoBehaviour
	{
		public enum GameplayState
		{
			Tutorial = 0,
			ChestGameplay = 1,
			MainMenu = 2
		}

		[CompilerGenerated]
		private sealed class _003CAutoscrollFromBottom_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ChestSceneController _003C_003E4__this;

			public float maxAutoScrollSpeed;

			public float restoreSpeedDelay;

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
			public _003CAutoscrollFromBottom_003Ed__65(int _003C_003E1__state)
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
		private sealed class _003CShowRights_003Ed__69 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ChestSceneController _003C_003E4__this;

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
			public _003CShowRights_003Ed__69(int _003C_003E1__state)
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
		private sealed class _003CSkipTutorialProcess_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ChestSceneController _003C_003E4__this;

			private NestingLevelManager.ObjectsGroup _003Ccurrent_003E5__2;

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
			public _003CSkipTutorialProcess_003Ed__73(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ChestSceneController _003C_003E4__this;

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
			public _003CStart_003Ed__54(int _003C_003E1__state)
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
		private sealed class _003CWaitForCompleteTutorial_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ChestSceneController _003C_003E4__this;

			private float _003Ct_003E5__2;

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
			public _003CWaitForCompleteTutorial_003Ed__64(int _003C_003E1__state)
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

		public const string CURRENT_ACTIVE_CAMERA_KEY = "CurrentActiveCamera";

		[SerializeField]
		private LevelInfo _chestLevelInfo;

		[SerializeField]
		private SceneField _mapScene;

		[SerializeField]
		private Camera _gameCamera;

		[SerializeField]
		private Camera _panelCamera;

		[SerializeField]
		private CinemachineVirtualCamera _tutorialCamera;

		[SerializeField]
		private CinemachineVirtualCamera _chestGameplayCamera;

		[SerializeField]
		private CinemachineVirtualCamera _mainMenuCamera;

		[SerializeField]
		private PlayableDirector _tutorialToGame;

		[SerializeField]
		private PlayableDirector _gameToMainMenu;

		[SerializeField]
		private GameObject _logoContainer;

		[SerializeField]
		private LevelCompletionView _levelCompletionView;

		[SerializeField]
		private MainMenuView _mainMenuView;

		[SerializeField]
		private Canvas _selectLevelCanvas;

		[SerializeField]
		private Canvas _settingsCanvas;

		[SerializeField]
		private Canvas _chooseLevelCanvas;

		[SerializeField]
		private LevelSelectView _levelSelectView;

		[SerializeField]
		private SettingsMenu _settingsMenu;

		[SerializeField]
		private PauseButtonView _pauseButtonView;

		[SerializeField]
		private CanvasGroup _mainMenuGroup;

		[SerializeField]
		private CanvasGroup _rightsGroup;

		[SerializeField]
		private CanvasGroup _selectLevelGroup;

		[SerializeField]
		private CanvasGroup _settingsGroup;

		[SerializeField]
		private FadeImage _fadeImageFromMap;

		[SerializeField]
		private Color _fadeColorInChest;

		[Header("Tutorials")]
		[SerializeField]
		private TutorialDragObject _tutorialDragObject;

		[SerializeField]
		private TutorialCameraMove _tutorialCameraMove;

		[SerializeField]
		private RendererMaterialIntensityTimeline _rendererMaterialIntensityTimelineLogo;

		[SerializeField]
		private ObjectFocusCamera _mainFocusCamera;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private Volume _logoDofGO;
#endif

		[SerializeField]
		private float _waitBeforeShowPanelAfterLogo;

		[SerializeField]
		private float _maxAutoScrollSpeed;

		[SerializeField]
		private ObjectPart[] _leftObjects;

		[SerializeField]
		private ObjectPart[] _rightObjects;

		[SerializeField]
		private ObjectPart[] _middleObjects;

		[SerializeField]
		private ObjectPart _keyObject;

		[SerializeField]
		private PhotoModeView _photoModeView;

		private LevelProgressController _levelProgressController;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private HintSystem _hintSystem;

		private ProgressManager _progressManager;

		private PauseStateController _pauseStateController;

		private GameCameraController _gameCameraController;

		private ObjectsPanel _objectsPanel;

		private DemoBuildSettings _demoBuildSettings;

		private ProjectConfig _projectConfig;

		private SceneLoadSettings _sceneLoadFadeSettings;

		private GameplayState _currentState;

		private bool _anyObjectPlaced;

		private float _nextCheckObjectPlaceTime;

		public GameplayState m_currentState => GameplayState.Tutorial;

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__54))]
		private IEnumerator Start()
		{
			return null;
		}

		private void OnDestroy()
		{
		}

		private void UnscribeLeftObjects()
		{
		}

		private void UnscribeRightObjects()
		{
		}

		private void UnscribeMiddleObjects()
		{
		}

		private void OnLeftObjectPlace(ObjectPart objectPart, bool withSounds)
		{
		}

		private void OnRightObjectPlace(ObjectPart objectPart, bool withSounds)
		{
		}

		private void OnMiddleObjectPlace(ObjectPart objectPart, bool withSounds)
		{
		}

		private void OnKeyObjectPlace(ObjectPart objectPart, bool withSounds)
		{
		}

		public void OnTutorialComplete()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForCompleteTutorial_003Ed__64))]
		private IEnumerator WaitForCompleteTutorial()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAutoscrollFromBottom_003Ed__65))]
		private IEnumerator AutoscrollFromBottom(float maxAutoScrollSpeed, float restoreSpeedDelay = 5f)
		{
			return null;
		}

		public void OnTutorialToGameTimelineCompleted()
		{
		}

		public void OnGameplayComplete()
		{
		}

		public void OnGameplayToMainMenuTimelineComplete()
		{
		}

		[IteratorStateMachine(typeof(_003CShowRights_003Ed__69))]
		private IEnumerator ShowRights()
		{
			return null;
		}

		private void ManualCompleteLevelChest()
		{
		}

		public void OnStartLevelTimelineComplete()
		{
		}

		public void SkipTutorial()
		{
		}

		[IteratorStateMachine(typeof(_003CSkipTutorialProcess_003Ed__73))]
		private IEnumerator SkipTutorialProcess()
		{
			return null;
		}

		private void OnObjectBeforePlace(ObjectPart objectPart)
		{
		}

		private void Update()
		{
		}
	}
}
