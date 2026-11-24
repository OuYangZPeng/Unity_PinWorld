using TMPro;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
public class TextGrayscaler : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private bool _colorCloned;

	private TextMeshProUGUI _text;

	public Color m_textColor;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnValidate()
	{
	}

	private void UpdateColor()
	{
	}

	private static Color GetGrayscaledColor(Color textColor)
	{
		return default;
	}
}
