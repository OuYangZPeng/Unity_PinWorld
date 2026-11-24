using UnityEngine;
using UnityEngine.Playables;

namespace Gameplay.Tutorial
{
	public class TutorialDragObject : MonoBehaviour
	{
		private const string PROGRESS_TUTORIAL_KEY = "TutorialDragObject";

		[SerializeField]
		private PlayableDirector _playableDirector;

		[SerializeField]
		private RectTransform _pointerImage;

		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private float _dragPositionTime;

		private ObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelProgressController _levelProgressController;

		private GameCameraController _gameCameraController;

		private Camera _camera;

		private bool _isAnimating;

		public bool m_isCompleted => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void PlayAnim()
		{
		}

		private void Play_internal()
		{
		}

		public void StopAnim()
		{
		}

		private void Stop_internal()
		{
		}

		private void Update()
		{
		}

		private Vector3 GetPosition(float lerp)
		{
			return default;
		}

		private void OnObjectBeforePlace(ObjectPart objectPart)
		{
		}

		private void OnPanelStateChanged(BaseObjectsPanel.State prevState, BaseObjectsPanel.State newState)
		{
		}

		public void ManualCompleteTutorial()
		{
		}
	}
}
