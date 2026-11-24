using UnityEngine;

namespace UI
{
	[RequireComponent(typeof(RectTransform))]
	public class SafeAreaAnchors : MonoBehaviour
	{
		[Range(0f, 1f)]
		[SerializeField]
		private float _topValue;

		[Range(0f, 1f)]
		[SerializeField]
		private float _bottomValue;

		private RectTransform _rectTransform;

		private void Start()
		{
		}

		private void UpdateAnchors()
		{
		}
	}
}
