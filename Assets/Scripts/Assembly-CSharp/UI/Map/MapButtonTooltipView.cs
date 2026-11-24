using UnityEngine;

namespace UI.Map
{
	public class MapButtonTooltipView : MonoBehaviour
	{
		[Range(0f, 59.99f)]
		[SerializeField]
		private float _lerpDecay;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		private bool _showed;

		private float _currentAlpha;

		private float _targetAlpha;

		private void Awake()
		{
		}

		public void SetShowed(bool showed)
		{
		}

		private void Update()
		{
		}
	}
}
