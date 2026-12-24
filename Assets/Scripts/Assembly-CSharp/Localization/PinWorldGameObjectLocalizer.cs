using System;
using System.Globalization;
using UI.Diary;
using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class PinWorldGameObjectLocalizer : MonoBehaviour
{
    [Serializable]
    private struct Variant
    {
        public string locale;
        public float value;
    }

    [Serializable]
    private sealed class Property
    {
        public UnityEngine.Object target;
        public string path;
        public Variant[] variants;

        public void Apply(string locale)
        {
            if (target == null || variants == null) return;
            string language = locale.Split('-')[0];
            int best = 0;
            float value = 0f;
            foreach (var variant in variants)
            {
                int score = string.Equals(variant.locale, locale, StringComparison.OrdinalIgnoreCase) ? 3 :
                    string.Equals(variant.locale, language, StringComparison.OrdinalIgnoreCase) ? 2 :
                    variant.locale == "en" ? 1 : 0;
                if (score <= best) continue;
                best = score;
                value = variant.value;
            }
            if (best == 0) return;

            if (target is SetChildrenTextSize text)
            {
                if (path == "_fontSize") text.m_fontSize = value;
                if (path == "_characterSpacing") text.m_characterSpacing = value;
            }
            else if (target is SetChildrenTextPaddingPixels padding && path == "_paddingPixels")
                padding.m_paddingPixels = value;
            else if (target is RectTransform rect)
            {
                if (path == "m_AnchorMin.y") rect.anchorMin = new Vector2(rect.anchorMin.x, value);
                if (path == "m_SizeDelta.y") rect.sizeDelta = new Vector2(rect.sizeDelta.x, value);
            }
        }
    }

    [SerializeField] private Property[] properties;
    private const string LocaleKey = "PinWorld.TextLocale";
    private static event Action<string> LocaleChanged;

    public static string TextLocale
    {
        get
        {
            string configured = PlayerPrefs.GetString(LocaleKey, string.Empty);
            if (!string.IsNullOrWhiteSpace(configured)) return configured;
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified: return "zh";
                case SystemLanguage.ChineseTraditional: return "zh-Hant";
                case SystemLanguage.Portuguese: return "pt-BR";
                case SystemLanguage.Spanish:
                    return CultureInfo.CurrentCulture.Name == "es-MX" ? "es-MX" : "es";
                default: return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            }
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) PlayerPrefs.DeleteKey(LocaleKey);
            else PlayerPrefs.SetString(LocaleKey, value.Trim());
            LocaleChanged?.Invoke(TextLocale);
        }
    }

    private void OnEnable()
    {
        LocaleChanged += Apply;
        Apply(TextLocale);
    }

    private void OnDisable() => LocaleChanged -= Apply;

    private void Apply(string locale)
    {
        if (properties == null) return;
        foreach (var property in properties) property.Apply(locale);
    }
}
