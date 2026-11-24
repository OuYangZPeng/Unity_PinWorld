using Configs;
using Rewired;
using RewiredConsts;
using UnityEngine;
using UnityEngine.UI;

namespace GameInput
{
	[RequireComponent(typeof(Image))]
	public class GamepadButtonSpriteSwitcher : MonoBehaviour
	{
		public Sprite m_mouseSprite;

		[ActionIdProperty(typeof(Action))]
		public int m_actionId;

		public bool m_skipDisabledMaps;

		private ProjectConfig _projectConfig;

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

		private Sprite GetIconForAction(int actionId)
		{
			return null;
		}
	}
}
