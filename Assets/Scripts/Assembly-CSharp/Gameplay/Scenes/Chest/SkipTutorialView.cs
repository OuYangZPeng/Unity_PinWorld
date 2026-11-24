using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Scenes.Chest
{
	public class SkipTutorialView : MonoBehaviour
	{
		[SerializeField]
		private ChestSceneController _chestSceneController;

		[SerializeField]
		private CanvasGroup _rootCanvasGroup;

		[SerializeField]
		private CanvasGroup _circleCanvasGroup;

		[SerializeField]
		private Image _fillImage;

		[SerializeField]
		private float _pressDurationToSkip;

		[SerializeField]
		private float _canvasAlphaFadeSpeed;

		private PauseStateController _pauseStateController;

		private float _currentDuration;

		private bool _skipped;

		private Coroutine _completeCoroutine;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void Skip()
		{
		}
	}
}
