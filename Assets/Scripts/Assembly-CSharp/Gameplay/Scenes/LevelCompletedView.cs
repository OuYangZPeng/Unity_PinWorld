using Configs;
using UI;
using UI.HUD.PhotoMode;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace Gameplay.Scenes
{
	public class LevelCompletedView : MonoBehaviour
	{
		[SerializeField]
		private GameLevelsList _gameLevelsList;

		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private SimpleFadeImage _fadeImage;

		[SerializeField]
		private float _delayToShowContinueButton;

		[SerializeField]
		private float _delayToEnableContinueButton;

		[SerializeField]
		private bool _autoContinue;

		[SerializeField]
		private GameLevelInfo _nextLevelInDemo;

		[SerializeField]
		private GameObject _messageObject;

		[SerializeField]
		private SceneField _nextSceneInDemo;

		[SerializeField]
		private GameObject[] _continueButtons;

		[SerializeField]
		private GameObject[] _hideWhenPhotoModeActivated;

		[SerializeField]
		private LocalizeTextMeshPro[] _continueTexts;

		[SerializeField]
		private ObjectPart[] _allowShowInNestingObjects;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _inDemoContinueText;
#endif

		public readonly Message m_onContinueFadeCompleted;

		private DemoBuildSettings _demoBuildSettings;

		private ProgressManager _progressManager;

		private LevelProgressController _levelProgressController;

		private ActiveScreenController _activeScreenController;

		private PhotoModeController _photoModeController;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _nestingLevelManager;

		private bool _showed;

		private float _timeToShowContinueButton;

		private float _delayToEnable;

		private bool _continueButtonPressed;

		private bool _continueVisible;

		private float _awakeTime;

		public SceneField m_nextSceneInDemo
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SimpleFadeImage m_fadeImage => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show()
		{
		}

		private void OnPhotoModeChanged(bool photoModeActive)
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnActiveScreenChanged(IScreen screen)
		{
		}

		public void OnMenuClick()
		{
		}

		private void OnContinueFadeCompleted()
		{
		}

		private void Update()
		{
		}

		private void OnContinueClicked()
		{
		}

		private void UpdateContinueButtonVisible()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		public void SetContinueText(LocalizedString localizedText)
		{
		}
#endif
	}
}
