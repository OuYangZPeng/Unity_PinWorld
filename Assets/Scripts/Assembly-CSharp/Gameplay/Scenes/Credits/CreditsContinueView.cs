using Configs;
using UI;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace Gameplay.Scenes.Credits
{
	public class CreditsContinueView : MonoBehaviour
	{
		[SerializeField]
		private GameLevelsList _gameLevelsList;

		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private SimpleFadeImage _fadeImage;

		[SerializeField]
		private float _delayToEnableContinueButton;

		[SerializeField]
		private GameObject[] _continueButtons;

		[SerializeField]
		private LocalizeTextMeshPro[] _continueTexts;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _openMainMenuText;
#endif

		public readonly Message m_onContinueFadeCompleted;

		private DemoBuildSettings _demoBuildSettings;

		private ProgressManager _progressManager;

		private ActiveScreenController _activeScreenController;

		private SceneLoadSettings _sceneLoadSettings;

		private float _delayToEnable;

		private bool _continueButtonPressed;

		private bool _showed;

		private bool _needLoadMap;

		public SimpleFadeImage m_fadeImage => null;

		public bool m_showed => false;

		private void Awake()
		{
		}

		public void Show()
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
