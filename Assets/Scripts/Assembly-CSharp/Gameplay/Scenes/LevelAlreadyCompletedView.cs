using UI;
using UnityEngine;

namespace Gameplay.Scenes
{
	[RequireComponent(typeof(Canvas))]
	public class LevelAlreadyCompletedView : MonoBehaviour
	{
		[RequiredField]
		[SerializeField]
		private SimpleFadeImage _fadeImage;

		private LevelProgressController _levelProgressController;

		private PauseStateController _pauseStateController;

		private SceneLoadSettings _sceneLoadSettings;

		private bool _showed;

		private bool _restarting;

		private void Awake()
		{
		}

		public void Show()
		{
		}

		public void OnYesClick()
		{
		}

		private void OnRestartFadeCompleted()
		{
		}

		public void OnNoClick()
		{
		}
	}
}
