using AchievementsSystem;
using Configs;
using Gameplay.Scenes;
using UI.HUD.PhotoMode;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class MonkHudIndicatorView : MonoBehaviour
	{
		private enum State
		{
			NotExists = 0,
			NotCollected = 1,
			Collected = 2
		}

		[RequiredField]
		[SerializeField]
		private Image _collectedImage;

		[RequiredField]
		[SerializeField]
		private Image _notCollectedImage;

		[RequiredField]
		[SerializeField]
		private CollectableMonk _collectableMonk;

		private TakeMonkScreenView _takeMonkScreenView;

		private PhotoModeController _photoModeController;

		private DemoBuildSettings _demoBuildSettings;

		private AchievementMonksGlobalHandler.MonkName _monkName;

		private State _state;

		private bool _photoModeActive;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAchievementsInitialized()
		{
		}

		private void OnPhotoModeActiveChanged(bool active)
		{
		}

		private void OnTakeMonkScreenHide(CollectableMonk collectableMonk)
		{
		}

		private void SetState(State state)
		{
		}

		private void UpdateState()
		{
		}
	}
}
