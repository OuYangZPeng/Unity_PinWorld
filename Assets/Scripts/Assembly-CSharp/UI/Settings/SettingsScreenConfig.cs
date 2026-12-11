using System;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings
{
	[CreateAssetMenu(fileName = "SettingsScreenConfig", menuName = "Configs/SettingsScreenConfig", order = 0)]
	public class SettingsScreenConfig : ScriptableObject
	{
		[Serializable]
		public class LanguageName
		{
#if PINWORLD_ENABLE_LOCALIZATION
			public Locale m_locale;
#endif
		}

		[Serializable]
		public class VoiceLanguageName
		{
			public string m_localeCode;

#if PINWORLD_ENABLE_LOCALIZATION
			public LocalizedString m_languageStringReference;
#endif
		}

#if PINWORLD_ENABLE_LOCALIZATION
		public LocalizedString m_languagesStringReference;
#endif

		[RequiredField]
		public BaseSoundSFX m_sliderChangeSound;

		public LanguageName[] m_languageNames;

		public VoiceLanguageName[] m_voiceLanguageNames;
	}
}
