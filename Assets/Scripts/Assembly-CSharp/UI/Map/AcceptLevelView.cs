using Gameplay.Scenes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Map
{
	public class AcceptLevelView : MonoBehaviour
	{
		[SerializeField]
		private FadeImage _startLevelFade;

		[SerializeField]
		private Button _playButton;

		[SerializeField]
		private Button _cancelButton;

		[SerializeField]
		private Image _icon;

		[SerializeField]
		private TextMeshProUGUI _title;

		[SerializeField]
		private GameObject _starObject;

		[SerializeField]
		private TextMeshProUGUI _currentObjectsCountText;

		[SerializeField]
		private TextMeshProUGUI _maxObjectsCountText;

		private GameLevelInfo _gameLevelInfo;

		private bool _isShowed;

		private ProgressManager _progressManager;

		private void Awake()
		{
		}

		private void OnPlayClick()
		{
		}

		private void OnStartLevelFadeComplete()
		{
		}

		private void OnCancelClick()
		{
		}

		public void Show(GameLevelInfo gameLevelInfo)
		{
		}

		public void Hide()
		{
		}
	}
}
