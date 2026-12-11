using Configs;
using GameInput;
using Localization;
using TMPro;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.ResourceManagement.AsyncOperations;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizeTextMeshPro : MonoBehaviour
{
#if PINWORLD_ENABLE_LOCALIZATION
	[SerializeField]
	private LocalizedAsset<FontInfo> _fontReference;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
	[SerializeField]
	private LocalizedString _stringReference;
#endif

	[SerializeField]
	private bool _decodeGamepadActions;

	private ProjectConfig _projectConfig;

	private TextMeshProUGUI _text;

	private FontInfo _fontInfo;

	private AsyncOperationHandle<string> _stringAsyncOperation;

	private LocalizationHandler _localizationHandler;

	private bool _isThaiLocale;

	private InputController _inputController;

	private string _nonDecodedText;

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

	private void OnFontChanged(FontInfo font)
	{
	}

	private void UpdateFontInfo(FontInfo font)
	{
	}

	private void OnFontPresetChanged()
	{
	}

	private string GetLocalizedString()
	{
		return null;
	}

	public static string FixThaiWords(string text, bool richText)
	{
		return null;
	}

	private static string Tokenize(string outputString, bool richText, string separator = "")
	{
		return null;
	}

	protected virtual string LocalizedTextProcess(string text)
	{
		return null;
	}

	private FontInfo GetLocalizedFont()
	{
		return null;
	}

#if PINWORLD_ENABLE_LOCALIZATION
	public void SetLocalizedText(LocalizedString localizedString)
	{
	}
#endif

	private void OnControllerChanged()
	{
	}
}
