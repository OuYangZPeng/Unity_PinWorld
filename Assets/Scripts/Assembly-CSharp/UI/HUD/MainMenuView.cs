using Systems.Feedback;
using Cinemachine;
using Configs;
using GameInput;
using Gameplay;
using Gameplay.Scenes;
using Steam;
using UI.Settings;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace UI.HUD
{
	public class MainMenuView : MonoBehaviour, IScreen
	{
		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private GameObject _playButton;

		[SerializeField]
		private GameObject _continueButton;

		[SerializeField]
		private GameObject _newGameButton;

		[SerializeField]
		private GameObject _gamepadFirstSelectedItem;

		[SerializeField]
		private GameObject _gamepadSecondSelectedItem;

		[SerializeField]
		private GameObject _quitButton;

		[SerializeField]
		private GameObject _creditsButton;

		[SerializeField]
		private GameObject _buyButton;

		[SerializeField]
		private GameObject _wishlistButton;

		[SerializeField]
		private GameObject _bonusButton;

		[SerializeField]
		private GameObject _wishlistQR;

		[SerializeField]
		private GameObject _discordButton;

		[SerializeField]
		private string _discordURL;

		[SerializeField]
		private NewGameAcceptPopupView _newGameAcceptPopupView;

		[SerializeField]
		private BonusContentScreenView _bonusContentScreenView;

		[SerializeField]
		private PlayableDirector _playDirector;

		[SerializeField]
		private PlayableDirector _playFromSelectLevelDirector;

		[FormerlySerializedAs("_selectLevelDirector")]
		[SerializeField]
		private PlayableDirector _mainMenuToSelectLevelDirector;

		[SerializeField]
		private PlayableDirector _mainMenuToSettingsDirector;

		[SerializeField]
		private PlayableDirector _settingsToMainMenuDirector;

		[SerializeField]
		private PlayableDirector _selectLevelToMainMenuDirector;

		[SerializeField]
		private CinemachineVirtualCamera _selectLevelCamera;

		[SerializeField]
		private CinemachineVirtualCamera _settingsVirtualCamera;

		[SerializeField]
		private GameLevelInfo _lastLevelInDemo;

		[RequiredField]
		[SerializeField]
		private GameObject _fadeCanvas;

		[RequiredField]
		[SerializeField]
		private SimpleFadeImage _fadeImage;

		[SerializeField]
		private float _demoOfflinePositionY;

		private ProgressManager _progressManager;

		private ActiveScreenController _activeScreenController;

		private DemoBuildSettings _demoBuildSettings;

		private LevelProgressController _levelProgressController;

		private FeedbackController _feedbackController;

		private ProjectConfig _projectConfig;

		private SettingsScreenView _settingsScreenView;

		private GameObject _lastSelectedGameObject;

		private InputController _inputController;

		private bool _screenActivated;

		private SteamManager _steamManager;

		public Canvas m_canvas => null;

		public bool m_autoDisableCamera => false;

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

		public void OnPlayClick()
		{
			AcceptNewGame();
		}

		public void OnNewGameClick()
		{
			Debug.Log("[PinWorld Entry] OnNewGameClick view=" + GetInstanceID() + " scene=" + gameObject.scene.path);
			AcceptNewGame();
		}

		public void AcceptNewGame()
		{
			Debug.Log("[PinWorld Entry] AcceptNewGame view=" + GetInstanceID());
			PinWorldEntryFlow.NewGame();
		}

		public void OnSelectLevelClick()
		{
		}

		public void OnSettingsClick()
		{
		}

		public void OnCreditsClick()
		{
		}

		private void OnCreditsFadeCompleted()
		{
		}

		public void OnBuyClick()
		{
		}

		public void OnWishlistClick()
		{
		}

		public void OnBonusClick()
		{
		}

		public void OnDiscordClick()
		{
		}

		public void OnQuitClick()
		{
		}

		public static void QuitGame(ProgressManager progressManager, FeedbackController feedbackController)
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

		public void ActivateScreen()
		{
			gameObject.SetActive(true);
			if (_canvas == null) throw new System.InvalidOperationException("MainMenuView canvas missing.");
			for (var t = _canvas.transform; t != null; t = t.parent) t.gameObject.SetActive(true);
			_canvas.enabled = true;
			_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			// Reconstructed screen controllers do not hide Chest's inactive popup/tutorial/fade canvases.
			// Menu owns input until scene replacement; do not let those overlays cover its buttons.
			foreach (var canvas in FindObjectsOfType<Canvas>(true))
			{
				if (canvas.gameObject.scene != gameObject.scene || canvas == _canvas || canvas.transform.IsChildOf(_canvas.transform)) continue;
				canvas.enabled = false;
				var raycaster = canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>();
				if (raycaster != null) raycaster.enabled = false;
			}
			foreach (var group in _canvas.GetComponentsInChildren<CanvasGroup>(true))
			{
				group.alpha = 1f;
				group.interactable = true;
				group.blocksRaycasts = true;
			}
			if (_fadeCanvas != null) _fadeCanvas.SetActive(false);
			if (_continueButton != null) _continueButton.SetActive(false); // Save restoration is not reconstructed.
			if (_newGameButton != null) _newGameButton.SetActive(true);
			if (_playButton != null) _playButton.SetActive(false);
			// Serialized reference is the outer custom Selectable; the real Button is nested.
			var newGame = _newGameButton.GetComponentInChildren<UnityEngine.UI.Button>(true);
			if (newGame == null) throw new System.InvalidOperationException("Main menu New Game has no nested Button.");
			PinWorldEntryLabels.SetButtonLabel(newGame.gameObject, "New Game");
			// Re-register only our runtime listener; retain serialized sound/other callbacks.
			bool serializedNewGame = false;
			for (int i = 0; i < newGame.onClick.GetPersistentEventCount(); i++)
				if (newGame.onClick.GetPersistentTarget(i) == this && newGame.onClick.GetPersistentMethodName(i) == nameof(OnNewGameClick)) serializedNewGame = true;
			newGame.onClick.RemoveListener(OnNewGameClick);
			if (!serializedNewGame) newGame.onClick.AddListener(OnNewGameClick);
			_screenActivated = true;
		}
	}
}
