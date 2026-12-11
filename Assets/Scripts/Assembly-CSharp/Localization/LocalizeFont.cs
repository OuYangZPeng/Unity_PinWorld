using TMPro;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace Localization
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class LocalizeFont : MonoBehaviour
	{
#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedAsset<FontInfo> _fontReference;
#endif

		private TextMeshProUGUI _text;

		private FontInfo _fontInfo;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif

		private FontInfo GetLocalizedFont()
		{
			return null;
		}

		private void OnFontChanged(FontInfo font)
		{
		}

		private void UpdateFontInfo(FontInfo font)
		{
		}

		private void OnFontPresetChanged()
		{
		}

		public void ForceUpdateFont()
		{
		}
	}
}
