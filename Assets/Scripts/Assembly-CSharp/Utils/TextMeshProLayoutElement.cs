using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[ExecuteAlways, RequireComponent(typeof(TextMeshProUGUI), typeof(RectTransform))]
public class TextMeshProLayoutElement : UIBehaviour, ILayoutElement, ILayoutSelfController, ILayoutIgnorer
{
    [SerializeField] private bool _ignoreLayout;
    [SerializeField] private bool _horizontal;
    [SerializeField] private int _layoutPriority = 1;
    [SerializeField] private float _preferredRectAspect = 20f;
    [SerializeField] private float _paddingPixels;
    [SerializeField] private float _paddingPercentOfHeight;
    [SerializeField] private float _minSizePercentOfHeight;
    [SerializeField] private bool _calcMargins;
    [SerializeField] private float _heightMarginPercent;

    private TextMeshProUGUI textComponent;
    private DrivenRectTransformTracker tracker;
    private string lastText;
    private TMP_FontAsset lastFont;
    private float lastFontSize;
    private float preferredSize;
    private RectTransform Rect => (RectTransform)transform;
    private TextMeshProUGUI Text => textComponent != null ? textComponent : textComponent = GetComponent<TextMeshProUGUI>();

    public float m_heightMarginPercent { get => _heightMarginPercent; set { _heightMarginPercent = value; SetDirty(); } }
    public bool ignoreLayout => _ignoreLayout;
    public int layoutPriority => _layoutPriority;
    public float minWidth => _horizontal && !_ignoreLayout ? Rect.rect.height * _minSizePercentOfHeight : -1f;
    public float minHeight => !_horizontal && !_ignoreLayout ? Rect.rect.width * _minSizePercentOfHeight : -1f;
    public float preferredWidth => _horizontal && !_ignoreLayout ? preferredSize : -1f;
    public float preferredHeight => !_horizontal && !_ignoreLayout ? preferredSize : -1f;
    public float flexibleWidth => -1f;
    public float flexibleHeight => -1f;

    protected override void OnEnable() { base.OnEnable(); SetDirty(); }
    protected override void OnDisable() { tracker.Clear(); SetDirty(); base.OnDisable(); }
    protected override void OnRectTransformDimensionsChange() { SetDirty(); }
#if UNITY_EDITOR
    protected override void OnValidate() { base.OnValidate(); SetDirty(); }
#endif
    private void Update()
    {
        if (Text.text == lastText && Text.font == lastFont && Mathf.Approximately(Text.fontSize, lastFontSize)) return;
        lastText = Text.text;
        lastFont = Text.font;
        lastFontSize = Text.fontSize;
        SetDirty();
    }

    public void SetDirty()
    {
        if (!CanvasUpdateRegistry.IsRebuildingLayout()) LayoutRebuilder.MarkLayoutForRebuild(Rect);
    }

    private void Measure()
    {
        if (_ignoreLayout) return;
        var rect = Rect.rect;
        float height = rect.height;
        if (_calcMargins)
        {
            var margin = Text.margin;
            margin.y = margin.w = height * _heightMarginPercent;
            if (Text.margin != margin) Text.margin = margin;
        }

        var preferred = Text.GetPreferredValues(Text.text,
            _horizontal ? Mathf.Max(1, height * _preferredRectAspect) : Mathf.Max(1, rect.width),
            float.PositiveInfinity);
        float crossSize = _horizontal ? height : rect.width;
        preferredSize = Mathf.Max(crossSize * _minSizePercentOfHeight,
            (_horizontal ? preferred.x : preferred.y) + _paddingPixels + height * _paddingPercentOfHeight);
    }

    public void CalculateLayoutInputHorizontal() { if (_horizontal) Measure(); }
    public void CalculateLayoutInputVertical() { if (!_horizontal) Measure(); }

    public void SetLayoutHorizontal()
    {
        tracker.Clear();
        if (_horizontal) Fit(RectTransform.Axis.Horizontal, DrivenTransformProperties.SizeDeltaX);
    }

    public void SetLayoutVertical()
    {
        if (!_horizontal) Fit(RectTransform.Axis.Vertical, DrivenTransformProperties.SizeDeltaY);
    }

    private void Fit(RectTransform.Axis axis, DrivenTransformProperties property)
    {
        if (_ignoreLayout) return;
        Measure();
        tracker.Add(this, Rect, property);
        if (!Mathf.Approximately(Rect.rect.size[(int)axis], preferredSize))
            Rect.SetSizeWithCurrentAnchors(axis, preferredSize);
    }
}
