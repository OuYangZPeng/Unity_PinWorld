using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class BrightnessButtonSettingItem : BaseSettingItem
	{
		[SerializeField]
		private Button _applyButton;

		[SerializeField]
		private BrightnessScreenView _brightnessScreenView;

		private ProgressManager _progressManager;

		public override bool m_isModified => false;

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

		private void OnApplyClick()
		{
		}

		protected override void OnGamepadActionPressed(bool firstFramePressed)
		{
		}
	}
}
