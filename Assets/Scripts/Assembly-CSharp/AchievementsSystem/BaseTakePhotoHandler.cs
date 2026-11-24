using Gameplay.Components;
using UI;
using UI.HUD.PhotoMode;
using UnityEngine;

namespace AchievementsSystem
{
	public abstract class BaseTakePhotoHandler : MonoBehaviour
	{
		[SerializeField]
		private AchievementDefinition _achievementDefinition;

		[SerializeField]
		private PhotoModeView _photoModeView;

		[SerializeField]
		private ObjectOcclusionCheckerBehaviour _occlusionCheckerBehaviour;

		[Min(0f)]
		[SerializeField]
		private float _maxDistanceToCamera;

		[SerializeField]
		private LayerMask _occludeRaycastMask;

		[Tooltip("Прямоугольник экрана в котором будет производиться поиск объекта")]
		[SerializeField]
		private Rect _searchViewportRect;

		private GameCameraController _gameCameraController;

		private ActiveScreenController _activeScreenController;

		private Transform _cameraTransform;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnScreenshot()
		{
		}

		private bool CheckPhoto()
		{
			return false;
		}

		private bool CheckPosOnScreen()
		{
			return false;
		}

		private bool CheckDistance()
		{
			return false;
		}
	}
}
