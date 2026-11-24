using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
	public class MouseSpriteFollow : MonoBehaviour
	{
		[SerializeField]
		private Image _image;

		[SerializeField]
		private Color _defaultColor;

		[SerializeField]
		private Color _pressedColor;

		[SerializeField]
		private float _defaultScale;

		[SerializeField]
		private float _pressedScale;

		public void Update()
		{
		}
	}
}
