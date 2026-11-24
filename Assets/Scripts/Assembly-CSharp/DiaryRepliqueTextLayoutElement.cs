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
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float minWidth => 0f;

	public float preferredWidth => 0f;

	public float flexibleWidth => 0f;

	public float preferredHeight => 0f;

	public float minHeight => 0f;

	public float flexibleHeight => 0f;

	public int layoutPriority => 0;

	public RectTransform m_rectTransform => null;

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
		return 0f;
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
