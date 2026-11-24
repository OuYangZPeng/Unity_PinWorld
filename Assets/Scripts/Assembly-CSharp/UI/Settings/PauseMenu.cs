using Systems.Feedback;
using Configs;
using GameInput;
using Gameplay;
using Gameplay.Scenes;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI.Settings
{
	public class PauseMenu : MonoBehaviour, IScreen
	{
		[RequiredField]
		[SerializeField]
		private SettingsScreenView _settingsScreenView;

		[RequiredField]
		[SerializeField]
		private Button _restartLevelButton;

		[RequiredField]
		[SerializeField]
		private SettingItemSelectionView _restartLevelButtonContainer;

		[FormerlySerializedAs("_menuButton")]
		[RequiredField]
		[SerializeField]
		private Button _backToMapButton;

		[RequiredField]
		[SerializeField]
		private SettingItemSelectionView _backToMapButtonContainer;

		[RequiredField]
		[SerializeField]
		private SettingItemSelectionView _backToMainMenuButtonContainer;

		[RequiredField]
		[SerializeField]
		private SettingItemSelectionView _demoResetGameButtonContainer;

		[RequiredField]
		[SerializeField]
		private SettingItemSelectionView _quitGameButtonContainer;

		[RequiredField]
		[SerializeField]
		private TextMeshProUGUI _menuButtonText;

		[RequiredField]
		[SerializeField]
		private SimpleFadeImage _fadeImage;

		[RequiredField]
		[SerializeField]
		private Canvas _canvas;

		[FormerlySerializedAs("_firstSelectedItem")]
		[RequiredField]
		[SerializeField]
		private GameObject _gamepadFirstSelectedItem;

		[SerializeField]
		private SetupSelectableNavigation _setupSelectableNavigation;

		private PauseStateController _pauseStateController;

		private ProgressManager _progressManager;

		private DemoBuildSettings _demoBuildSettings;

		private ProjectConfig _projectConfig;

		private AudioMixerController _audioMixerController;

		private ActiveScreenController _activeScreenController;

		private LevelProgressController _levelProgressController;

		private FeedbackController _feedbackController;

		private SceneLoadSettings _sceneLoadSettings;

		private bool _destroying;

		private Camera _mainCamera;

		private GameObject _lastSelectedGameObject;

		private InputController _inputController;

		public bool m_autoDisableCamera => false;

		private void Awake()
		{
		}

		public void Init()
		{
		}

		private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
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

		public void OnSettingsClick()
		{
		}

		private void OnSettingsHide(bool closePause)
		{
		}

		public void OnCloseClick()
		{
		}

		public void OnRestartLevelClick()
		{
		}

		public void OnBackToMapClick()
		{
		}

		public void OnBackToMainMenuClick()
		{
		}

		public void OnDemoResetGameClick()
		{
		}

		public void OnQuitGameClick()
		{
		}

		private void OnLoadMenuFadeCompleted()
		{
		}

		private void OnLoadMapFadeCompleted()
		{
		}

		private void OnDemoResetGameFadeCompleted()
		{
		}

		public static void ResetProgress(ProgressManager progressManager, bool resetSettingsWithProgress)
		{
		}

		public static void LoadSceneOnResetGame(SceneField sceneOnResetGame, Color fadeColor, Color? enterFadeColor, GameLevelInfo levelInfo = null)
		{
		}

		public void OnFocus(bool focus, IScreen nextScreen)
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
	}
}
