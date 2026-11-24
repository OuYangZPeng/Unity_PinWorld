using Configs;
using Gameplay;
using Rewired;
using RewiredConsts;
using UI.Diary;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class DiaryButtonView : MonoBehaviour
	{
		[SerializeField]
		private Button _diaryButton;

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

		private void OnPauseButtonEnabledChanged(bool buttonEnabled)
		{
		}

		private void OnPauseButtonInteractableChanged(bool interactable)
		{
		}

		public void OnClick()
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
