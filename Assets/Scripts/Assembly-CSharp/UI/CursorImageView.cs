using Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class CursorImageView : MonoBehaviour
	{
		public enum VisibleMode
		{
			VisibleAlways = 0,
			OnlyForGamepad = 1
		}

		[SerializeField]
		private RawImage _image;

		[SerializeField]
		private Color _defaultColor;

		[SerializeField]
		private Color _pressedColor;

		[SerializeField]
		private float _defaultScale;

		[SerializeField]
		private float _pressedScale;

		[SerializeField]
		private VisibleMode _visibleMode;

		private CursorHoverController _cursorHoverController;

		private RectTransform _rectTransform;

		private RectTransform _rectTransformParent;

		private RectTransform _imageRectTransform;

		public VisibleMode m_visibleMode
		{
			get
			{
				return VisibleMode.VisibleAlways;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnCursorTextureChanged(Texture2D texture, Vector2 hotspot)
		{
		}

		private void Update()
		{
		}
	}
}
