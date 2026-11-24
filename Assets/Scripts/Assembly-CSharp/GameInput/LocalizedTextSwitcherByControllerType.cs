using UnityEngine;
#if WOODO_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace GameInput
{
	public class LocalizedTextSwitcherByControllerType : BaseTextSwitcherByControllerType
	{
#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _textForMouseKeyboard;
#endif

#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _textForAnyGamepad;
#endif

#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _textForXboxGamepad;
#endif

#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _textForPlaystationGamepad;
#endif

#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _textForNintendoGamepad;
#endif

		public override string m_textForMouseKeyboard => null;

		public override string m_textForAnyGamepad => null;

		public override string m_textForXboxGamepad => null;

		public override string m_textForPlaystationGamepad => null;

		public override string m_textForNintendoGamepad => null;

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

#if WOODO_ENABLE_LOCALIZATION
		private void OnSelectedLocaleChanged(Locale locale)
		{
		}
#endif
	}
}
