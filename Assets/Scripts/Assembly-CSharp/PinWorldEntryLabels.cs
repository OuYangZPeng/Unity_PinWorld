using UnityEngine;
using UnityEngine.UI;

// Explicit labels for the reconstructed entry buttons while TMP/localization are placeholders.
internal static class PinWorldEntryLabels
{
    // Unity 2020.3 only ships "Arial.ttf" as a builtin font; "LegacyRuntime.ttf" exists from 2022.2 on.
    // Asking for a missing builtin name logs "Failed to find ..." / "The resource ... could not be loaded".
    public static Font BuiltinFont()
    {
#if UNITY_2022_2_OR_NEWER
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
        var font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 32);
        return font;
    }

    public static void SetButtonLabel(GameObject button, string label)
    {
        if (button == null) return;
        var control = button.GetComponent<Button>();
        if (control == null) control = button.AddComponent<Button>();
        var rectTransform = (RectTransform)button.transform;
        var fitter = button.GetComponent<ContentSizeFitter>();
        if (fitter != null) fitter.enabled = false;
        var layout = button.GetComponent<LayoutGroup>();
        if (layout != null) layout.enabled = false;
        var element = button.GetComponent<LayoutElement>();
        if (element == null) element = button.AddComponent<LayoutElement>();
        element.minWidth = element.preferredWidth = 260f;
        element.minHeight = element.preferredHeight = 76f;
        // Existing bottom-right Continue was 129x57 with a non-raycast TMP target.
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(260f, rectTransform.rect.width));
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(76f, rectTransform.rect.height));
        var background = button.GetComponent<Image>();
        if (background == null) background = button.AddComponent<Image>();
        background.color = new Color(0.12f, 0.21f, 0.26f, 1f);
        background.raycastTarget = true;
        control.targetGraphic = background;
        control.interactable = true;
        control.transition = Selectable.Transition.ColorTint;
        var colors = control.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f, 1f);
        colors.pressedColor = new Color(0.65f, 0.8f, 0.9f, 1f);
        control.colors = colors;
        foreach (var group in button.GetComponentsInParent<CanvasGroup>(true))
        {
            group.alpha = 1f;
            group.interactable = true;
            group.blocksRaycasts = true;
        }
        var canvas = button.GetComponentInParent<Canvas>();
        if (canvas != null && canvas.GetComponent<GraphicRaycaster>() == null) canvas.gameObject.AddComponent<GraphicRaycaster>();
        var child = button.transform.Find("Reconstructed Label");
        if (child != null) return;
        var go = new GameObject("Reconstructed Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(button.transform, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var text = go.GetComponent<Text>();
        text.font = BuiltinFont();
        text.text = label;
        text.fontSize = 32;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
    }
}
