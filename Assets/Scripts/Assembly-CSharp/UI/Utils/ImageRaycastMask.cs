using UnityEngine;
using UnityEngine.UI;

namespace UI.Utils
{
	[RequireComponent(typeof(RectTransform), typeof(Image))]
	public class ImageRaycastMask : MonoBehaviour, ICanvasRaycastFilter
	{
		[SerializeField]
		private UnityEngine.Sprite _spriteMask;

		[SerializeField]
		private float _alphaHitTestMinimumThreshold;

		private RectTransform _rectTransform;

		private Image _image;

		private void Awake()
		{
		}

		public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			return false;
		}

		private Vector2 MapCoordinate(Vector2 local, Rect rect)
		{
			return default;
		}

		private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect)
		{
			return default;
		}

		public Rect GetPixelAdjustedRect()
		{
			return default;
		}
	}
}
