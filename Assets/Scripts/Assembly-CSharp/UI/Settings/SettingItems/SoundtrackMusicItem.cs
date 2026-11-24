using GameInput;
using TMPro;
using UI.HUD;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class SoundtrackMusicItem : BaseSettingItem
	{
		public enum MusicPlayState
		{
			Stopped = 0,
			Playing = 1
		}

		public BonusContentPanelView m_soundtrackListView;

		[SerializeField]
		private Button _playButton;

		[SerializeField]
		private GameObject _gamepadButtonIcon;

		[SerializeField]
		private GameObject _stoppedObject;

		[SerializeField]
		private GameObject _playingObject;

		[SerializeField]
		private TextMeshProUGUI _label;

		[SerializeField]
		private TextMeshProUGUI _durationLabel;

		private MusicPlayState _currentState;

		public override bool m_isModified => false;

		public int m_index { get; set; }

		private void Awake()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnInit()
		{
		}

		public override void OnLoad()
		{
		}

		public override void Store()
		{
		}

		public override void Apply()
		{
		}

		public override void Revert()
		{
		}

		public override void OnValueManualUpdated()
		{
		}

		public override void ResetToDefault()
		{
		}

		private void OnButtonClick()
		{
		}

		protected override void OnGamepadActionPressed(bool firstFramePressed)
		{
		}

		protected override void OnGamepadLeftPressed()
		{
		}

		protected override void OnGamepadRightPressed()
		{
		}

		private void OnSelectedChanged(bool selected)
		{
		}

		private void OnInputTypeChanged(InputController.InputControllerType inputControllerType)
		{
		}

		private void UpdateGamepadButtonIconVisible()
		{
		}

		public void SetText(string text)
		{
		}

		public void SetDurationText(string text)
		{
		}

		public void SetState(MusicPlayState state)
		{
		}

		private void UpdateState()
		{
		}
	}
}
