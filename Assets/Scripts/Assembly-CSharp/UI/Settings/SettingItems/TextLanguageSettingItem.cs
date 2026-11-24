using UnityEngine;

namespace UI.Settings.SettingItems
{
	public class TextLanguageSettingItem : BaseSettingItem
	{
		[SerializeField]
		private SettingsScreenConfig _settingsConfig;

		[SerializeField]
		private SettingSwitchView _textLang;

		private int _storedIndex;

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

		private void OnTextLanguageChanged(int index)
		{
		}

		public override void OnValueManualUpdated()
		{
		}

		public override void ResetToDefault()
		{
		}
	}
}
