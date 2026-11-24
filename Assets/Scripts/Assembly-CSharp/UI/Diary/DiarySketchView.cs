using UnityEngine;
using UnityEngine.UI;

namespace UI.Diary
{
	[RequireComponent(typeof(RectTransform))]
	public class DiarySketchView : MonoBehaviour
	{
		[SerializeField]
		private float _minHeight;

		private RectTransform _rectTransform;

		private Image _image;

		private Color? _imageColor;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		protected void OnRectTransformDimensionsChange()
		{
		}

		private void CheckSize()
		{
		}
	}
}
