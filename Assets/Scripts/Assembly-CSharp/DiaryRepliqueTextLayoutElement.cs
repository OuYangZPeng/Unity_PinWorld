using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
[RequireComponent(typeof(RectTransform))]
[ExecuteInEditMode]
public class DiaryRepliqueTextLayoutElement : MonoBehaviour, ILayoutElement, ILayoutSelfController, ILayoutController
{
	[SerializeField]
	private bool _ignoreLayout;

	[SerializeField]
	private int _layoutPriority;

	[Range(0.2f, 30f)]
	[SerializeField]
	private float _preferredRectAspect;

	[SerializeField]
	private bool _fitHeightToBottom;

	[Header("Padding")]
	[SerializeField]
	private float _paddingPixels;

	[Range(0f, 5f)]
	[SerializeField]
	private float _paddingPercentOfWidth;

	[Range(0f, 5f)]
	[SerializeField]
	private float _minSizePercentOfWidth;

	[Header("Margins")]
	[SerializeField]
	private bool _calcMargins;

	[Range(0f, 0.5f)]
	[SerializeField]
	private float _widthMarginPercent;

	private TextMeshProUGUI _textComponent;

	private RectTransform _rectTransform;

	private string _cachedText;

	private TMP_FontAsset _cachedFont;

	private float _cachedFontSize;

	private float _cachedPreferredSizeY;

	private float _cachedSizeX;

	private bool _isDirty;

	private DrivenRectTransformTracker _tracker;

	private int _enabledFrame;

	private static readonly Vector3[] TMP_PARENT_CORNERS;

	private static readonly Vector3[] TMP_CHILD_CORNERS;

	public float m_paddingPixels
	{
		get => _paddingPixels;
		set
		{
			if (Mathf.Approximately(_paddingPixels, value)) return;
			_paddingPixels = value;
			SetDirty();
		}
	}

	public float minWidth => -1f;

	public float preferredWidth => -1f;

	public float flexibleWidth => -1f;

	public float preferredHeight => _ignoreLayout ? -1f : GetPreferredHeight();

	public float minHeight => -1f;

	public float flexibleHeight => -1f;

	public int layoutPriority => _layoutPriority;

	public RectTransform m_rectTransform => (RectTransform)transform;

	public bool m_fitHeightToBottom
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void Reset()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private bool HasTextChanged()
	{
		return false;
	}

	private float GetPreferredHeight()
	{
		var rect = m_rectTransform;
		var text = GetComponent<TextMeshProUGUI>();
		float width = Mathf.Max(1f, rect.rect.width);
		float padding = Mathf.Max(0f, _paddingPixels + width * _paddingPercentOfWidth);
		float textHeight = text.GetPreferredValues(text.text, width, 0f).y;
		return Mathf.Max(width * _minSizePercentOfWidth, textHeight + padding);
	}

	private void CalculatePreferredSize()
	{
	}

	public void CalculateLayoutInputHorizontal()
	{
	}

	public void CalculateLayoutInputVertical()
	{
	}

	public static bool ClampChildBottomToParent(RectTransform parent, RectTransform child, out float newHeight)
	{
		newHeight = default;
		return false;
	}

	public void SetDirty()
	{
		if (isActiveAndEnabled) LayoutRebuilder.MarkLayoutForRebuild(m_rectTransform);
	}

	protected void OnRectTransformDimensionsChange()
	{
	}

	private void HandleSelfFittingVertical()
	{
	}

	public void SetLayoutHorizontal()
	{
	}

	public void SetLayoutVertical()
	{
	}
}
