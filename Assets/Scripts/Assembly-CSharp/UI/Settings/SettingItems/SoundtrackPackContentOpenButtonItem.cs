using Systems.Platform;
using GameInput;
using UI.HUD;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class SoundtrackPackContentOpenButtonItem : BaseSettingItem
	{
		[SerializeField]
		private BonusContentScreenView _bonusContentScreenView;

		[SerializeField]
		private Button _showButton;

		[SerializeField]
		private GameObject _gamepadButtonIcon;

		private BasePlatformApiAccess _platformApiAccess;

		public override bool m_isModified => false;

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

		private void OnSelectedChanged(bool selected)
		{
		}

		private void OnInputTypeChanged(InputController.InputControllerType inputControllerType)
		{
		}

		private void UpdateGamepadButtonIconVisible()
		{
		}
	}
}
