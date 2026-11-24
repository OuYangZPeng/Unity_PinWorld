using Configs;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD.BonusContentScreen
{
	public class CursorColorSettingSpriteView : MonoBehaviour
	{
		public RawImage m_image;

		public BonusContentConfig m_bonusContentConfig;

		private ProjectConfig _projectConfig;

		private GameSettings _gameSettings;

		private int _currentFrame;

		private float _timeToNextFrame;

		private Texture2D[] _cursorFrames;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnCursorColorModeChanged(int value)
		{
		}

		private void Update()
		{
		}
	}
}
