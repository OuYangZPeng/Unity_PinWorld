using Configs;
using UI;
using UI.HUD.PhotoMode;
using UnityEngine;

namespace AchievementsSystem
{
	public class TakeAnyPhotoHandler : MonoBehaviour
	{
		[SerializeField]
		private PhotoModeView _photoModeView;

		private ActiveScreenController _activeScreenController;

		private ProjectConfig _projectConfig;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnScreenshot()
		{
		}
	}
}
