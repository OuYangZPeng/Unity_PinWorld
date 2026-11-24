using Configs;
using Gameplay;
using Rewired;
using RewiredConsts;
using UI.Diary;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class TutorialButtonView : MonoBehaviour
	{
		[SerializeField]
		private Button _tutorialButton;

		[SerializeField]
		private DiaryView _diaryView;

		[ActionIdProperty(typeof(Action))]
		public int m_gamepadActionId;

		private PauseStateController _pauseStateController;

		private DemoBuildSettings _demoBuildSettings;

		private ActiveScreenController _activeScreenController;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnButtonClick()
		{
		}

		private void OnPauseButtonEnabledChanged(bool buttonEnabled)
		{
		}

		private void OnPauseButtonInteractableChanged(bool interactable)
		{
		}

		private void OnActiveScreenChanged(IScreen screen)
		{
		}

		private void Update()
		{
		}
	}
}
