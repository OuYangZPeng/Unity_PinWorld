using UI.HUD.PhotoMode;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class NestingLevelCompletedView : MonoBehaviour
	{
		public enum ShowMode
		{
			Always = 0,
			ShowOnlyIfLevelNotTotalCompleted = 1
		}

		[SerializeField]
		private GameObject _content;

		[SerializeField]
		private ShowMode _showMode;

		private NestingLevelManager _levelManager;

		private LevelSwitcher _levelSwitcher;

		private LevelCompleteHandler _levelCompleteHandler;

		private LevelProgressController _levelProgressController;

		private PhotoModeController _photoModeController;

		private bool _showed;

		private bool _isTotalCompleted;

		private bool _photoModeActive;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnTotalLevelCompleted()
		{
		}

		private void OnPhotoModeChanged(bool photoModeActive)
		{
		}

		private void OnCurrentNestingLevelCompleted()
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		public void SetShowed(bool showed)
		{
		}

		private void UpdateVisible()
		{
		}
	}
}
