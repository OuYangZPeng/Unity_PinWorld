using Systems;
#if PINWORLD_ENABLE_FEEDBACK_SDK
using BugReport;
#endif
using Common;
using Configs;
using GameInput;
using Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class PauseButtonView : MonoBehaviour
	{
		[SerializeField]
		private Button _button;

		[SerializeField]
		private Button _bugReportButton;

		[SerializeField]
		private GameObject _bugReportButtonContainer;

		[SerializeField]
		private GameObject _diaryButtonContainer;

		[SerializeField]
		private GameObject[] _gamepadObjects;

		[SerializeField]
		private GameObject _separator0;

		[SerializeField]
		private GameObject _separator1;

		[SerializeField]
		private bool _autoHideSeparators;

		public readonly Message m_onBugReportActiveChanged;

		private PauseStateController _pauseStateController;

#if PINWORLD_ENABLE_FEEDBACK_SDK

		private BugReportController _bugReportController;
#endif

		private DemoBuildSettings _demoBuildSettings;

		private Cheats _cheats;

		private readonly CompositeMessagesDynamic _compositeMessages;

		public Button m_button => null;

		private void Awake()
		{
		}

		private void SetBugReportActive(bool active)
		{
		}

		private void OnInputTypeChanged(InputController.InputControllerType inputType)
		{
		}

		private bool IsBugReportButtonActive()
		{
			return false;
		}

		private void OnDestroy()
		{
		}

		private void OnPauseStateChange(PauseStateController.State prevState, PauseStateController.State newState)
		{
		}

		private void OnPauseButtonEnabledChanged(bool buttonEnabled)
		{
		}

		private void OnPauseButtonInteractableChanged(bool interactable)
		{
		}

		public void OnClick()
		{
		}

		public void OnBugReportClick()
		{
		}

		public void SetVisible(bool visible)
		{
		}

		public void SetInteractable(bool interactable)
		{
		}

		private void OnTiktokModeChanged(bool tiktokMode)
		{
		}

		private void OnDeactivateUIChanged(bool deactivateUI)
		{
		}
	}
}
