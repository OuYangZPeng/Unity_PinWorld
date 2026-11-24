using UnityEngine;

namespace UI.Map
{
	public class MapCloudsSizeFitter : MonoBehaviour
	{
		[SerializeField]
		private float _minAspectRatio;

		[SerializeField]
		private float _maxAspectRatio;

		[SerializeField]
		private float _minImageAspect;

		[SerializeField]
		private float _maxImageAspect;

		[SerializeField]
		private RectTransform _targetImage;

		private void OnEnable()
		{
		}

		private void OnRectTransformDimensionsChange()
		{
		}
	}
}
