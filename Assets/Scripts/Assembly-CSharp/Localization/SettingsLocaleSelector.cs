#if PINWORLD_ENABLE_LOCALIZATION
using System;
using Configs;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Localization
{
	[Serializable]
	public class SettingsLocaleSelector : IStartupLocaleSelector, IInitialize
	{
		[SerializeField]
		private DemoBuildSettings _demoBuildSettings;

		public Locale GetStartupLocale(ILocalesProvider availableLocales)
		{
			return null;
		}

		public void PostInitialization(LocalizationSettings settings)
		{
		}
	}
}
#endif
