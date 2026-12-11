using GameInput;
using UI.Settings.SettingItems;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

namespace UI.Settings
{
	public class SelectLanguageScreenView : BaseScreenView
	{
		[SerializeField]
		private Button _applyButton;

		[SerializeField]
		private TextLanguageSettingItem _textLanguageSettingItem;

		[SerializeField]
		private VoiceLanguageSettingItem _voiceLanguageSettingItem;

		public TextLanguageSettingItem m_textLanguageSettingItem => null;

		public VoiceLanguageSettingItem m_voiceLanguageSettingItem => null;

		protected override bool m_autoActivateMenuInput => false;

		public override bool m_autoDisableCamera => false;

		protected override void Awake()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnSelectedLocaleChanged(Locale locale)
		{
		}
#endif

		public void OnApplyClick()
		{
		}

		public override void Hide()
		{
		}

		public override void UpdateBackPressed(InputController inputController)
		{
		}

		public override bool CanTogglePause()
		{
			return false;
		}

		private bool CheckApplyPressed(InputController inputController)
		{
			return false;
		}
	}
}
