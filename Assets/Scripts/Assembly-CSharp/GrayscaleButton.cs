using System.Collections.Generic;
using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(Button))]
public class GrayscaleButton : MonoBehaviour
{
	private readonly List<TextGrayscaler> _textGrayscalers;

	private readonly List<UIEffect> _uiEffects;

	private Button _button;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SetGrayscale(GameObject obj, bool grayscale)
	{
	}
}
