using Data;
using Gameplay;
using UI.HUD.PhotoMode;
using UnityEngine;

namespace UI.HUD
{
	public class BackFromNestingButtonView : MonoBehaviour
	{
		private static readonly int IS_COMPLETED;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		private NestingLevelManager _levelManager;

		private LevelSwitcher _levelSwitcher;

		private LevelCompleteHandler _levelCompleteHandler;

		private LevelProgressController _levelProgressController;

		private PhotoModeController _photoModeController;

		private readonly SingleChannelValueBoolAnd _isVisible;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPhotoModeChanged(bool photoModeActive)
		{
		}

		private void OnEnableSwitchFromNestingChanged(bool value)
		{
		}

		private void OnNestingLevelCompleted()
		{
		}

		private void OnIsVisibleChanged(bool value)
		{
		}

		public void OnBackClick()
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}
	}
}
