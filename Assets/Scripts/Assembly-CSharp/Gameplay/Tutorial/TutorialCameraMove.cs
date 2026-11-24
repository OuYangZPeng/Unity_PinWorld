using GameInput;
using Subtitles;
using UI;
using UnityEngine;

namespace Gameplay.Tutorial
{
	public class TutorialCameraMove : MonoBehaviour
	{
		private const string PROGRESS_TUTORIAL_KEY = "TutorialCameraMove";

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private bool _waitForCompleteRepliques;

		[Min(0.0001f)]
		[SerializeField]
		private float _delayBeforeAnimate;

		[Min(0f)]
		[SerializeField]
		private float _dragDistance;

		[SerializeField]
		private float _minimumShowTime;

		[Range(0f, 59.999f)]
		[SerializeField]
		private float _rotateLerpFactor;

		[SerializeField]
		private Vector3 _leftCameraPos;

		[SerializeField]
		private Vector3 _rightCameraPos;

		[Range(0f, 1f)]
		[SerializeField]
		private float _cameraLerpPosition;

		private GameCameraController _cameraController;

		private LevelProgressController _levelProgressController;

		private SubtitlesController _subtitlesController;

		private LevelCompleteHandler _levelCompleteHandler;

		private ActiveScreenController _activeScreenController;

		private ObjectSelection _objectSelection;

		private bool _isAnimating;

		private bool _isRotating;

		private Vector2 _startDragPos;

		private float _delay;

		private bool _animatorEnabled;

		private InputController _inputController;

		private float _minimumShowTimer;

		private bool _alreadySkipped;

		public float m_cameraLerpPosition
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool m_isCompleted => false;

		private void Awake()
		{
		}

		private void OnTotalLevelCompleted()
		{
		}

		public void TryPlayTutorial()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void PlayAnim()
		{
		}

		private void StopAnim()
		{
		}

		private void Play_internal()
		{
		}

		private void Stop_internal()
		{
		}

		private void Update()
		{
		}

		private void Rotate(Vector3 aroundPoint, Vector3 targetOffset, float lerpFactor)
		{
		}

		protected bool SubtitlesIsPlaying()
		{
			return false;
		}

		private void SetRotating(bool isRotating)
		{
		}

		public void ManualCompleteTutorial()
		{
		}
	}
}
