using UnityEngine;
using UnityEngine.UI;

namespace GameInput
{
	[RequireComponent(typeof(Image))]
	public class SpriteSwitcherByControllerType : MonoBehaviour
	{
		public ControllerGlyphConfig m_config;

		private InputController _inputController;

		private Sprite _currentSprite;

		private Image _image;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnInputControllerChanged()
		{
		}

		private void UpdateSprite()
		{
		}

		private void UpdateSprite_editor()
		{
		}
	}
}
