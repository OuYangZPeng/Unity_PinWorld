using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class QuadScalerRelativeToAnchors : MonoBehaviour
{
	private RectTransform _myRectTransform;

	private SpriteRenderer _mySpriteRenderer;

	private void Reset()
	{
	}

	private void Start()
	{
	}

	public void KeepScaleRelativeToParent()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}
}
