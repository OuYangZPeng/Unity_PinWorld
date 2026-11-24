using UnityEngine;

namespace UI.Settings.SettingItems
{
	public class VoiceLanguageSettingItem : BaseSettingItem
	{
		[SerializeField]
		private SettingsScreenConfig _settingsConfig;

		[SerializeField]
		private SettingSwitchView _voiceLang;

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

		private void OnVoiceLanguageChanged(int index)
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
