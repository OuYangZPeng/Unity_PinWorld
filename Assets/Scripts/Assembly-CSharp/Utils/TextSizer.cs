using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[ExecuteAlways, RequireComponent(typeof(RectTransform))]
public class TextSizer : MonoBehaviour
{
    [Flags]
    public enum Mode { None = 0, Horizontal = 1, Vertical = 2, Both = 3 }

    public TMP_Text Text;
    public bool ResizeTextObject;
    [FormerlySerializedAs("UpdateParentLayout")] public bool UpdateLayout;
    public Vector2 Padding;
    public float PaddingXPercentOfHeight;
    public float MinSizeXPercentOfHeight;
    public bool m_clampSize;
    public Vector2 MaxSize = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
    public Vector2 MinSize;
    public Mode ControlAxes;

    private TMP_Text lastTextComponent;
    private string lastText;
    private TMP_FontAsset lastFont;
    private float lastFontSize;
    private Vector2 lastTextSize;
    private Vector2 lastSize;
    private Mode lastAxes;
    private bool dirty = true;
    private RectTransform Rect => (RectTransform)transform;

    public virtual void OnEnable() { dirty = true; }
    public virtual void Start() { Refresh(); }
    private void OnValidate() { dirty = true; }

    protected virtual void Update()
    {
        if (Text == null) return;
        if (dirty || Text != lastTextComponent || Text.text != lastText || Text.font != lastFont ||
            Text.fontSize != lastFontSize || Text.rectTransform.rect.size != lastTextSize ||
            Rect.rect.size != lastSize || ControlAxes != lastAxes)
            Refresh();
    }

    public void ForceRebuildLayout()
    {
        Refresh();
        if (!CanvasUpdateRegistry.IsRebuildingLayout()) LayoutRebuilder.ForceRebuildLayoutImmediate(Rect);
    }

    public virtual void Refresh()
    {
        if (Text == null) return;
        var textRect = Text.rectTransform;
        bool horizontal = (ControlAxes & Mode.Horizontal) != 0;
        bool vertical = (ControlAxes & Mode.Vertical) != 0;
        float width = horizontal ? float.PositiveInfinity : textRect.rect.width;
        Vector2 preferred = Text.GetPreferredValues(Text.text, width, float.PositiveInfinity);
        float height = vertical ? preferred.y : Rect.rect.height;
        float preferredWidth = Mathf.Max(preferred.x + Padding.x + height * PaddingXPercentOfHeight,
            height * MinSizeXPercentOfHeight);
        var size = new Vector2(preferredWidth, preferred.y + Padding.y);
        if (m_clampSize)
        {
            size.x = Mathf.Clamp(size.x, MinSize.x, Mathf.Max(MinSize.x, MaxSize.x));
            size.y = Mathf.Clamp(size.y, MinSize.y, Mathf.Max(MinSize.y, MaxSize.y));
        }

        bool changed = SetSize(Rect, size, horizontal, vertical);
        if (ResizeTextObject && textRect != Rect)
            changed |= SetSize(textRect, preferred, horizontal, vertical);
        if (changed && UpdateLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
            LayoutRebuilder.MarkLayoutForRebuild(Rect.parent as RectTransform ?? Rect);

        lastTextComponent = Text;
        lastText = Text.text;
        lastFont = Text.font;
        lastFontSize = Text.fontSize;
        lastTextSize = textRect.rect.size;
        lastSize = Rect.rect.size;
        lastAxes = ControlAxes;
        dirty = false;
    }

    private static bool SetSize(RectTransform rect, Vector2 size, bool horizontal, bool vertical)
    {
        bool changeWidth = horizontal && !Mathf.Approximately(rect.rect.width, size.x);
        bool changeHeight = vertical && !Mathf.Approximately(rect.rect.height, size.y);
        if (changeWidth) rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
        if (changeHeight) rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
        return changeWidth || changeHeight;
    }
}
