using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Diary
{
	public class DiaryLastRepliqueKoreanFixer : MonoBehaviour
	{
#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private Locale _locale;
#endif

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private float _alphaOnThisLocale;

		[SerializeField]
		private float _alphaOnOtherLocale;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif
	}
}
