using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
#if PINWORLD_ENABLE_FEEDBACK_SDK
using AeLa.EasyFeedback;
#endif
#if PINWORLD_ENABLE_FEEDBACK_SDK
using BugReport;
#endif
using Cinemachine;
using Common;
using Data;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using GD.MinMaxSlider;
using GameInput;
using Gameplay;
using Gameplay.GameInput;
using Gameplay.Objects;
using Rewired.ControllerExtensions;
using UI;
using UnityEngine;
using UnityEngine.Serialization;

public class GameCameraController : MonoBehaviour
{
	[Serializable]
	public class ZoomSettings
	{
		[Range(0.01f, 0.99f)]
		public float m_switchByZoomTriggerPosition;

		[Range(0f, 10f)]
		public float m_scrollSpeed;

		[Min(0f)]
		public float m_gamepadZoomSpeed;

		public AnimationCurve m_zoomWeightAfterSwitchFocusCurve;

		public float m_zoomWeightAnimDuration;

		[Range(0.01f, 60f)]
		public float m_scrollLerp;

		public float m_scrollAccumulationLimit;

		[Min(0f)]
		public float m_scrollAccumulationGravity;

		[Range(0f, 1f)]
		public float m_actualDistanceFactorLimit;

		[Range(0f, 8f)]
		public byte m_adaptiveTriggerStrength;

		[SerializeReference]
		public IDualSenseTriggerEffect m_adaptiveTriggerEffect;
	}

	public enum ChangeDistanceMode
	{
		None = 0,
		ToDefault = 1,
		OnlyZoomOut = 2
	}

	public delegate void CustomTransition(Vector3 prevTargetLook, Vector3 prevTargetPos, Vector3 look, Vector3 pos, float duration, float lerpCoef, out Vector3 resultPos, out Quaternion resultRot);

	private class ExtendedCameraInput : ExtendedInput<ExtendedCameraInput>
	{
	}

	[CompilerGenerated]
	private sealed class _003CNoPanFovAnim_003Ed__205 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameCameraController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CNoPanFovAnim_003Ed__205(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private static readonly Collider[] COLLISIONS;

	public readonly Message<ObjectFocusCamera> m_onPreCheckFocusTarget;

	public readonly Message<ObjectFocusCamera> m_onPreCheckZoomIn;

	public readonly Message<ObjectFocusCamera> m_onZoomIn;

	public readonly Message m_onZoomOut;

	public readonly SingleChannelValueBoolAnd m_zoomInEnabled;

	public readonly SingleChannelValueBoolAnd m_zoomOutEnabled;

	public readonly SingleChannelValueBoolAnd m_rotateEnabled;

	public readonly SingleChannelValueBoolAnd m_scrollEnabled;

	public readonly Message<float> m_onFovChanged;

	public readonly Message m_onPanStart;

	public readonly Message m_onPanEnd;

	private const int MOVE_ITERATIONS = 4;

	private readonly Vector3[] _lastTwoNormals;

	private const int MAX_COLLISIONS_CNT = 8;

	private const int COLLISION_RESOLVE_ITERATIONS = 3;

	private const string DISALLOW_PAN_FOV_KEY = "NoPan";

	public Camera m_camera;

	[FormerlySerializedAs("m_eventMask")]
	public LayerMask m_collideMask;

	public LayerMask m_raycastMask;

	public CinemachineBrain m_cinemachineBrain;

	public CinemachineVirtualCamera m_virtualCamera;

	public CharacterController m_characterController;

	[Range(0.001f, 2f)]
	public float m_rayRadius;

	[Range(0f, 1000f)]
	public float m_maxSpeed;

	[Range(0f, 1f)]
	public float m_maxDeltaTime;

	[Range(0f, 100f)]
	public float m_rotateSensitivity;

	public ZoomSettings _zoomSettings;

	[Range(0.01f, 60f)]
	public float m_rotationLerp;

	[MinMaxSlider(-90f, 90f)]
	public Vector2 m_minMaxAngleX;

	[Header("Pan")]
	public bool m_canPan;

	[Range(0.01f, 10f)]
	public float m_panDistanceOffsetMainFocusPoint;

	public AnimationCurve m_panDistanceOffsetCurveMainFocusPoint;

	[Range(0f, 1f)]
	public float m_panAllowMaxDistanceOnMainFocusPoint;

	public float m_panMaxDistanceOffsetCurveMainFocusPoint;

	[Range(0.01f, 10f)]
	public float m_panDistanceOffset;

	[Range(0f, 59.99f)]
	public float m_panSpringMax;

	[Range(0.01f, 10f)]
	public float m_panSpringPower;

	public PanPointView m_panPointPrefab;

	[SerializeField]
	private Animator _disabledPanAnimator;

	[SerializeField]
	private float _disabledPanFovMultiplier;

	[SerializeField]
	private float _disabledPanFovAnimDuration;

	[SerializeField]
	private AnimationCurve _disabledPanFovAnimCurve;

	[Header("Auto Rotation")]
	[SerializeField]
	private bool _allowIdleAnim;

	[SerializeField]
	private Vector2 _autoRotateAnimAmplitude;

	[SerializeField]
	private Vector2 _autoRotateAnimSpeed;

	[SerializeField]
	private Vector2 _autoRotateTimeOffset;

	[Min(0f)]
	[SerializeField]
	private float _blendAutoRotateDelay;

	[Min(0.001f)]
	[SerializeField]
	private float _blendAutoRotateDuration;

	public SphereCollider m_collider;

	public float m_skin;

	public LayerMask m_blockLayer;

	public CurveScriptableObject m_switchTargetCurve;

	public CurveScriptableObject m_switchTargetPanCurve;

	public CurveScriptableObject m_switchDefaultCurve;

	public AnimationCurve m_surfaceTapDistanceTimeRatio;

	public bool m_moveAroundScene;

	[NonSerialized]
	public bool m_disableUpdateTransform;

	private BaseObjectsPanel _objectsPanel;

	private ObjectSelection _objectSelection;

	private NestingLevelManager _levelManager;

	private LevelSwitcher _levelSwitcher;

	private ProgressManager _progressManager;

	private GameInputController _gameInputController;

	private PauseStateController _pauseStateController;

	private ActiveScreenController _activeScreenController;

#if PINWORLD_ENABLE_FEEDBACK_SDK

	private BugReportController _bugReportController;
#endif

	private ObjectPartPlaceHandler _objectPartPlaceHandler;

	[Disable]
	[SerializeField]
	private float _distance;

	private Transform _transform;

	private SphereCollider _innerCollider;

	private Vector2 _prevMousePos;

	private Vector2 _prevPanCursorPos;

	private Vector2 _angularSpeed;

	private Vector2 _gamepadPanSpeed;

	private bool _startRotatingByMouse;

	private bool _rotatingByMouse;

	private bool _rotatingByGamepad;

	private bool _autoRotating;

	private float _cancelingAutoRotateTime;

	private float _pointerUpTime;

	private Vector2 _pointerDownPosition;

	private bool _leftClickProcessing;

	private bool _rightClickProcessing;

	private bool _prevZoomByTouch;

	private bool _zoomByTouch;

	private float? _switchTargetTime;

	private float _prevTargetDistance;

	private Vector3 _prevTargetLook;

	private Vector3 _prevTargetPos;

	private bool _panning;

	private bool _panningByTouch;

	private AnimationCurve _currentSwitchDefaultCurve;

	private CustomTransition _customTransitionMethod;

	private float? _movingToDefaultTime;

	private bool _inputEnabled;

	private Action _onCompleteHandler;

	private Action<float> _onProgressHandler;

	private Vector3 _targetDefaultPos;

	private float _joystickCameraSpeedMultiplier;

	private float _joystickCameraPanSpeedMultiplier;

	private IDualShock4Extension _prevDualShock;

	private Quaternion? _prevJoystickOrientation;

	private readonly Queue<Vector2> _orientationsBuffer;

	private Vector2 _orientationSum;

	[SerializeField]
	[Disable]
	private float _scrollMaxAccumulation;

	private int _enableClickFrame;

	[NonSerialized]
	public bool m_mouseDownEnabled;

	private Quaternion _targetRotationAuto;

	private Quaternion _startRotationAuto;

	private float _deltaTime;

	private float _lastCameraRotatedTime;

	private bool _panPointsDirtied;

	private readonly FocusPointsHull _focusPointsHull;

	private readonly List<Vector3> _centerViewportPoints;

	private readonly List<PanPointView> _panPoints;

	private PanPointView _centerPanPoint;

	private ObjectFocusCamera _nearPanFocusToPoint;

	private ObjectFocusCamera _panSurfaceFocusToPoint;

	private Vector3 _panSurfacePoint;

	private int _currentNearPanPointIndex;

	private AnimationCurve _switchTargetCurve;

	private readonly CompositeMessagesDynamic _compositeMessages;

	private readonly MixedFloatMultiply _fovMultiplier;

	private float _initialFov;

	private Coroutine _noPanFovAnimCoroutine;

	private float _debugAutorotateSpeed;

	private CameraPositionConstraint _positionConstraint;

#if PINWORLD_ENABLE_FMOD
	private static PARAMETER_ID? _CameraPosYParamId;
#endif

	public float m_distance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool m_allowIdleAnim
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool m_isRotatingByMouse => false;

	public bool m_rotatingByGamepad => false;

	public bool m_panning => false;

	public float m_currentFov => 0f;

	public bool m_isInTransition => false;

	public bool m_inputEnabled => false;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnFovMultiplierChanged(float fovMultiplier)
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void ResetInput(bool resetMoving)
	{
	}

	private void OnInputTypeChanged(InputController.InputControllerType inputType)
	{
	}

	private void OnLateObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
	{
	}

#if PINWORLD_ENABLE_FEEDBACK_SDK
	private void OnBugReportCollect(FeedbackForm form, ReportGameState reportGameState)
	{
	}
#endif

	private void UpdateTarget()
	{
	}

	private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
	{
	}

	private void OnLevelSwitch(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingLevel)
	{
	}

	private void OnCurrentFocusPointChanged(ObjectFocusCamera focusPoint)
	{
	}

	public void SetInputEnabled(bool value)
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdatePanPointViews()
	{
	}

	private int ShowPanPoint(Vector3 pos)
	{
		return 0;
	}

	private bool RotateByGyroscope(InputController inputController)
	{
		return false;
	}

	private void UpdateSwitchFocusPointByGamepad()
	{
	}

	private Vector2 CalcAutomaticRotation(Vector2 angularSpeed)
	{
		return default;
	}

	private void UpdateScrollAccumulation()
	{
	}

	public void SetDebugAutoRotate(float autoRotateSpeed)
	{
	}

	private void MoveToDefaultPos(bool forceComplete)
	{
	}

	private void AroundSceneTransition(Vector3 look, Vector3 pos, float lerpCoef, out Vector3 resultPos, out Quaternion resultRot)
	{
		resultPos = default;
		resultRot = default;
	}

	private void SimpleMoveTo(Vector3 targetPos, float distance)
	{
	}

	private Vector3 MoveTo(Vector3 targetPos)
	{
		return default;
	}

	private void GetOutOfCollisions(ref Vector3 position, Collider collider, int collisionMask)
	{
	}

	private void UpdateLeftClick()
	{
	}

	private void UpdateRightClick()
	{
	}

	public bool CanEnterFocusPoint(ObjectFocusCamera focusObject, bool allowCurrentFocus)
	{
		return false;
	}

	public bool ZoomIn(ObjectFocusCamera focusObject, bool forceSet, Vector3? worldPoint, bool byPan)
	{
		return false;
	}

	public ObjectFocusCamera GetFocusPoint()
	{
		return null;
	}

	public bool SetFocusTarget(bool forceSet, ObjectFocusCamera focusObject, ChangeDistanceMode changeDistanceMode, Vector3? worldPoint, bool byPan)
	{
		return false;
	}

	public void RotateToAngle(HintCameraPosInfo hintInfo, bool resetTransitionTime, AnimationCurve autorotateTargetCurve = null, float coneAngle = 0f)
	{
	}

	public bool RotateToAngle(Vector3 defaultDir, float conusAngle, float? customDistance, bool resetTransitionTime, AnimationCurve autorotateTargetCurve = null)
	{
		return false;
	}

	public bool ZoomOut(bool forceMoveToDefaultPos, Action completeAction = null, CurveScriptableObject overrideSwitchCurve = null)
	{
		return false;
	}

	public void ForceMoveToFocusAsRoot(ObjectFocusCamera objectFocusCamera, Vector3 position, Vector3 lookTarget, AnimationCurve movingCurve = null, Action completeAction = null, Action<float> onProgress = null, bool disablePanel = true, bool disableOtherInput = true, CustomTransition transition = null)
	{
	}

	public void MoveToTarget(Vector3 pos, Vector3 look, AnimationCurve movingCurve = null, CustomTransition transition = null, Action onComplete = null, Action<float> onProgress = null)
	{
	}

	private void RotateAround(bool useTouch)
	{
	}

	private bool DisabledInputByScreen()
	{
		return false;
	}

	private void RotateAroundJoystick()
	{
	}

	private bool IsPanDown(bool byMouse)
	{
		return false;
	}

	private bool IsPanningByGamepad()
	{
		return false;
	}

	private void Pan(bool byMouse)
	{
	}

	private void OnStartPan()
	{
	}

	private void OnEndPan()
	{
	}

	private void UpdateGamepadPanSpeed()
	{
	}

	private bool CalcFocusPointInCenter()
	{
		return false;
	}

	private Vector3? GetRaycastCenterPoint(List<Vector3> viewportPoints)
	{
		return null;
	}

	private ObjectFocusCamera GetNearFocusToPoint(Vector3 pos, bool allowOnlyAvailableFocusPoints, bool tryToExcludeLevelFocusPoint)
	{
		return null;
	}

	public static float TriangleArea(Vector3 a, Vector3 b, Vector3 c)
	{
		return 0f;
	}

	private void ShowDisabledPanIcon()
	{
	}

	[IteratorStateMachine(typeof(_003CNoPanFovAnim_003Ed__205))]
	private IEnumerator NoPanFovAnim()
	{
		return null;
	}

	private void UpdateFov()
	{
	}

	public Vector3 CalcCurrentLook()
	{
		return default;
	}

	public Vector3 GetTargetPos()
	{
		return default;
	}

	private bool IsRootFocusObject(bool logsEnabled, out ObjectFocusCamera focusObject)
	{
		focusObject = null;
		return false;
	}

	private void Zoom()
	{
	}

	private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
	{
	}

	private void UpdateAdaptiveTriggerLeftLimits()
	{
	}

	private bool TranslateWithCollisions(ref Vector3 pos, float radius, ref Vector3 velocity, Vector3 delta, float skin, int collisionMask, bool changeSpeed = false)
	{
		return false;
	}

	public void SetPositionConstraint(CameraPositionConstraint constraint)
	{
	}

	public void RemovePositionConstraint(CameraPositionConstraint constraint)
	{
	}

	public void SetPosition(Vector3 cameraPos)
	{
	}

	public void LookAt(Vector3 cameraLookPosition)
	{
	}

	public void DisableClickForOneFrame()
	{
	}
}
