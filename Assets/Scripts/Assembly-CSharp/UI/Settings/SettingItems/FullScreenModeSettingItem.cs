using System.Collections.Generic;
using GameInput;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class FullScreenModeSettingItem : BaseIntArraySettingItem
	{
		[SerializeField]
		private Button _applyButton;

		[SerializeField]
		private GameObject _gamepadButtonIcon;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _fullScreenText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _fullScreenWindowedText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _windowedText;
#endif

		protected override int m_propertyValue
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void FillItems(List<SettingSwitchView.IItemData> items)
		{
		}

		protected override void OnInit()
		{
		}

		private void OnApplyClick()
		{
		}

		protected override void OnViewIndexChanged(int index)
		{
		}

		protected override void OnGamepadActionPressed(bool firstFramePressed)
		{
		}

		public override void ResetToDefault()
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
