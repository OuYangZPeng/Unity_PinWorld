using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
#if WOODO_ENABLE_FEEDBACK_SDK
using AeLa.EasyFeedback;
#endif
#if WOODO_ENABLE_FEEDBACK_SDK
using BugReport;
#endif
using Common;
using Data;
using GameInput;
using Gameplay;
using Gameplay.AdaptiveAssistance;
using Gameplay.GameInput;
using Gameplay.Objects;
using Gameplay.Scenes;
using UI;
using UI.Components;
using UI.HUD;
using UI.HUD.SnapMagnetic;
using UI.Utils;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ObjectsPanel : BaseObjectsPanel
{
	public class DragInfo
	{
		public NestingLevelManager.ItemPair _dragItem;

		public NestingLevelManager.ItemPair.DraggableObjectInfo m_draggableObjectInfo;

		public int _dragItemIndex;

		public Vector3 m_startPos;

		public Vector3 m_startScale;

		public Quaternion m_startRotation;

		public IDraggableCloneObject GetDraggableCloneObject()
		{
			return null;
		}

		public Transform GetContainer()
		{
			return null;
		}
	}

	public class CancelDragInfo : BaseCancelDragInfo
	{
		public int _dragItemIndex;

		public Vector3 m_startPos;

		public Vector3 m_startScale;

		public float _startCancelDragTime;

		public Quaternion m_startRotation;

		public Vector3 m_prevPosition;
	}

	private struct GravitationPhysicsCommand
	{
		public GravitationObject m_gravitationObject;

		public Rigidbody m_rigidbody;

		public Vector3 m_targetPosition;

		public Quaternion m_targetRotation;

		public float m_targetMaxVelocity;

		public float m_maxAngularVelocity;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass385_0
	{
		public NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo;

		public ObjectsPanel _003C_003E4__this;

		public Vector3 startPos;

		public Vector3 targetPos;

		public Quaternion startRotation;

		public Quaternion targetRotation;

		public Vector3 startScale;

		public Vector3 targetScale;

		internal void _003CAutoPlaceObjectAnimation_003Eb__0(float progress)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass433_0
	{
		public NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo;

		public ObjectsPanel _003C_003E4__this;

		public Vector3 localScale;

		internal void _003CShowHiddenObject_003Eb__0(float progress)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass435_0
	{
		public NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo;

		public ObjectsPanel _003C_003E4__this;

		public Vector3 localScale;

		internal void _003CShowHiddenObject_003Eb__0(float progress)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CAutoPlaceObjectAnimation_003Ed__385 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo;

		public ObjectsPanel _003C_003E4__this;

		public ObjectPart targetObject;

		private _003C_003Ec__DisplayClass385_0 _003C_003E8__1;

		public NestingLevelManager.ItemPair item;

		public AutoPlaceInfo autoPlaceInfo;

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
		public _003CAutoPlaceObjectAnimation_003Ed__385(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CDelayedUpdateSize_003Ed__323 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ObjectsPanel _003C_003E4__this;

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
		public _003CDelayedUpdateSize_003Ed__323(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CRemoveDraggableObjectsProcess_003Ed__384 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NestingLevelManager.ItemPair item;

		public ObjectsPanel _003C_003E4__this;

		public AutoPlaceInfo autoPlaceInfo;

		private List<NestingLevelManager.ItemPair.DraggableObjectInfo> _003CnonPlacedObjects_003E5__2;

		private int _003Ci_003E5__3;

		private float _003CwaitT_003E5__4;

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
		public _003CRemoveDraggableObjectsProcess_003Ed__384(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CRemoveObjectsWithClonesCoroutine_003Ed__383 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ObjectsPanel _003C_003E4__this;

		private AutoPlaceInfo _003CautoPlaceInfo_003E5__2;

		private NestingLevelManager.ItemPair _003Citem_003E5__3;

		private float _003CwaitT_003E5__4;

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
		public _003CRemoveObjectsWithClonesCoroutine_003Ed__383(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CShowHiddenObject_003Ed__433 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo;

		public ObjectsPanel _003C_003E4__this;

		public LevitationObject levitationObject;

		private _003C_003Ec__DisplayClass433_0 _003C_003E8__1;

		private HintObject _003ChintObject_003E5__2;

		private float _003CdestroyTime_003E5__3;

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
		public _003CShowHiddenObject_003Ed__433(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CShowHiddenObject_003Ed__435 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo;

		public ObjectsPanel _003C_003E4__this;

		private _003C_003Ec__DisplayClass435_0 _003C_003E8__1;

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
		public _003CShowHiddenObject_003Ed__435(int _003C_003E1__state)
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

	public LayerMask m_occludeRaycastMask;

	[Header("Accelerate Cursor On Start Drag Object")]
	[SerializeField]
	private AnimationCurve _startDragAccelerateCursorCurve;

	[SerializeField]
	private float _nonDragCursorSpeedMultiplier;

	[Header("Accelerate Cursor After Drag Object")]
	[SerializeField]
	private AnimationCurve _accelerateCursorCurve;

	[Tooltip("Время в течении которого мы игнорируем движения курсора, даже если курсор двигается влево")]
	[SerializeField]
	private float _accelerateCursorSafeTime;

	[SerializeField]
	private float _accelerateCursorGravity;

	[SerializeField]
	private float _accelerateCursorAcceleration;

	[SerializeField]
	private float _accelerateCursorMultiplier;

	[Header("Jelly Joints")]
	[SerializeField]
	private AnimationCurve _jellyJointsAffectCurve;

	[Range(0f, 59f)]
	[SerializeField]
	private float _jellyJointsAffectLerp;

	[Header("Hover")]
	[SerializeField]
	private UIHoverHandler _uiHoverHandler;

	[SerializeField]
	private RectTransform _hoverScaleObject;

	[SerializeField]
	private float _scaleOnHover;

	[SerializeField]
	private Color _outlineColorNormal;

	[SerializeField]
	private Color _outlineColorHovered;

	[SerializeField]
	private Color _outlineColorHint;

	[SerializeField]
	private Color _backColorHint;

	[SerializeField]
	private float _hoverScaleSpeed;

	[SerializeField]
	private SharedColorConfig _backNormalColorDay;

	[SerializeField]
	private SharedColorConfig _backNormalColorNight;

	[Header("Liquid Panel")]
	[SerializeField]
	private LiquidImageWave _liquidImageWave;

	[SerializeField]
	private Image _backImage;

	[SerializeField]
	private GameObject _hintCorners;

	[SerializeField]
	private float _cancelingObjectLiquidForce;

	[Min(0f)]
	[SerializeField]
	private float _cancelingObjectLiquidRadius;

	[Min(0f)]
	[SerializeField]
	private float _scrollLiquidForce1;

	[Min(0f)]
	[SerializeField]
	private float _scrollLiquidForce2;

	[Min(0f)]
	[SerializeField]
	private float _scrollLiquidRadius;

	[Min(0f)]
	[SerializeField]
	private float _liquidGamepadSelectionForce;

	[Min(0f)]
	[SerializeField]
	private float _liquidGamepadSelectionRadius;

	[Header("Scroll")]
	[SerializeField]
	private RectTransform _scrollContent;

	[SerializeField]
	private RectTransformHandler _transformSizeHandler;

	[Min(1f)]
	[SerializeField]
	private int _itemsCountPerPage;

	[SerializeField]
	private bool _disableScroll;

	[SerializeField]
	private bool _canCursorOutBottom;

	[Range(0f, 59f)]
	[SerializeField]
	private float _scrollLerp;

	public float m_maxScrollSpeed;

	[SerializeField]
	private BaseSoundSFX _scrollSound;

	[Tooltip("Скорость с которой скроллится панелька левым стиком")]
	[Min(0f)]
	[SerializeField]
	private float _gamepadScrollSpeed;

	public Button m_upButton;

	public Button m_downButton;

	public BaseSoundSFX m_scrollClickSound;

	public float m_timeToScrollDownTutorial;

	[Header("Levi/Gravi Snapping")]
	[Min(0.001f)]
	[SerializeField]
	private float _snapSmoothTime;

	[Min(0.001f)]
	[SerializeField]
	private float _snapMaxSpeed;

	[Range(0f, 59.99f)]
	[SerializeField]
	private float _snapVelocityResetDecay;

	[Header("Dragging")]
	public Camera m_camera;

	public SnapConfig m_snapConfig;

	public bool m_placeWhileDrag;

	public bool m_canMultiplePlacing;

	public bool m_ignoreAutoplaceClonesSettingOnObjects;

	public bool m_disableAutoplaceClones;

	[Range(0f, 1f)]
	public float m_forceHoldToDragMinMouseDistance;

	[Layer]
	[SerializeField]
	private int _layerWhileDrag;

	[Layer]
	[SerializeField]
	private int _layerWhileDragLevitation;

	[Layer]
	[SerializeField]
	private int _layerWhileDragGravitation;

	[Layer]
	[SerializeField]
	private int _gravitationNormalLayer;

	[Range(0.0001f, 2f)]
	[SerializeField]
	private float _startDragAnimToCursorDuration;

	[FormerlySerializedAs("m_dragLerpDuration")]
	[Range(0.0001f, 2f)]
	[SerializeField]
	private float _dragCancelAnimDuration;

	[SerializeField]
	private AnimationCurve _startDragAnimToCursor;

	[SerializeField]
	private AnimationCurve _cancelDragAnimToPanelPos;

	[Range(0.0001f, 2f)]
	[SerializeField]
	private float _startDragAnimToCursorDurationLevitation;

	[Range(0.0001f, 2f)]
	[SerializeField]
	private float _dragCancelAnimDurationLevitation;

	[SerializeField]
	private AnimationCurve _startDragAnimToCursorLevitation;

	[SerializeField]
	private AnimationCurve _cancelDragAnimToPanelPosLevitation;

	[Range(0f, 59.99f)]
	[SerializeField]
	private float _dragDistanceLerpFactor;

	[Range(0.5f, 1.5f)]
	[SerializeField]
	private float _itemsSize;

	[SerializeField]
	private Animator _visibleAnimator;

	[SerializeField]
	private Canvas _objectsPanelCanvas;

	[Header("Smart angle correction")]
	[SerializeField]
	private bool _smartRotateCorrection;

	[Range(0f, 1f)]
	[SerializeField]
	private float _rotateCorrectionLerp;

	[Tooltip("Коэффициент корректировки угла в зависимости от расстояния до оригинального объекта. time = 0 - объект удален, 1 - объект поставлен")]
	[SerializeField]
	private AnimationCurve _dragProgressRotateCurve;

	[Tooltip("Коэффициент корректировки угла в зависимости от угла между камерой и оригинальным объектом. Если объект за пределами экрана, то time = 1, и значение должно быть 0")]
	[SerializeField]
	private AnimationCurve _angleCameraCurve;

	[SerializeField]
	private float _maxCurveAngle;

	[Tooltip("Коэффициент корректировки угла в зависимости от расстояния до оригинального объекта. time = 0 - объект удален, 1 - объект поставлен")]
	[SerializeField]
	private AnimationCurve _dragProgressRotateCurveLevitation;

	[Tooltip("Коэффициент корректировки угла в зависимости от угла между камерой и оригинальным объектом. Если объект за пределами экрана, то time = 1, и значение должно быть 0")]
	[SerializeField]
	private AnimationCurve _angleCameraCurveLevitation;

	[SerializeField]
	private float _maxCurveAngleLevitation;

	[SerializeField]
	private Image[] _selections;

	[Header("Levitation Settings")]
	[SerializeField]
	private bool m_changeLayerWhileDrag;

	[SerializeField]
	private LayerMask m_raycastMask;

	[Min(0.0001f)]
	public float m_showObjectDuration;

	public AnimationCurve m_showObjectCurve;

	[SerializeField]
	private HintConfig _showObjectBlinkHintConfig;

	[SerializeField]
	private float _showObjectBlinkDestroyDelay;

	[Header("Drag Force")]
	[SerializeField]
	private float _forceRadius;

	[SerializeField]
	private float _forcePower;

	[SerializeField]
	private float _forceStrength;

	[SerializeField]
	private float _forceDrag;

	[Header("Rotation")]
	[SerializeField]
	private bool _rotationDependsOnDist;

	[SerializeField]
	private AnimationCurve _distanceLerpCurve;

	[Header("Autoplacing")]
	[Tooltip("Длительность анимации полёта объекта(клона) на своё место")]
	[Min(0f)]
	[SerializeField]
	private float _autoplacingObjectDuration;

	[Tooltip("Кривая анимации полёта объекта(клона) на своё место")]
	[SerializeField]
	private AnimationCurve _autoplacingObjectCurve;

	[Header("Gravitation Settings")]
	[SerializeField]
	private GravityCollisionPenetrationConfig _collisionPenetrationConfig;

	[SerializeField]
	private SnapMagneticSettings _gravitationSnapMagneticSettings;

	[Header("Debug")]
	[SerializeField]
	private RectTransform _scrollViewPanel;

	[SerializeField]
	private RectTransform _tiktokModeRect;

	[NonSerialized]
	public bool m_enableScrollSFX;

	public float m_dragForce;

	public float m_angularDragForce;

	public float m_maxVelocity;

	public float m_maxVelocityCollided;

	public float m_maxVelocityLerpSpeed;

	public float m_maxAngularVelocity;

	public float _rotationGain;

	public float _rotationDamping;

	public readonly Message<int> m_onScroll;

	public readonly Message m_onPrepareLevelSwitch;

	public readonly Message<int, NestingLevelManager.ItemPair> m_onBeforeStartDragPanel;

	private NestingLevelManager _levelManager;

	private LevelProgressController _levelProgressController;

	private PauseStateController _pauseStateController;

	private GameCameraController _gameCameraController;

	private BaseLevelObjectsLoader _levelObjectsLoader;

	private ObjectSelection _objectSelection;

	private TakeObjectScreenView _takeObjectScreenView;

	private GameInputController _gameInputController;

	private ActiveScreenController _activeScreenController;

#if WOODO_ENABLE_FEEDBACK_SDK

	private BugReportController _bugReportController;
#endif

	private LevelSwitcher _levelSwitcher;

	private LevelCompleteHandler _levelCompleteHandler;

	private HintSystem _hintSystem;

	private object _disposableManager;

	private DayNightHandler _dayNightController;

	private RectTransform _scrollContentParent;

	private int _autoDragIndex;

	private Transform _currentPanelContainer;

	private Transform _currentStaticContainer;

	private bool _dragByTouch;

	private float _startDragTime;

	private int _startDragFrame;

	private Vector2 _startDragCursorPos;

	private Vector2 _dragCursorOffsetToCenter;

	private Vector2 _touchTargetOffset;

	private float _prevDragLerpFactor;

	private Vector3 _touchTargetInitialBoundsPosOffset;

	private Vector3 _touchTargetInitialBoundsSize;

	private float _touchObjectScreenSize;

	private NestingLevelManager.NestingInfo _currentNesting;

	private DragInfo _currentDragInfo;

	private readonly List<CancelDragInfo> _cancelDragInfos;

	private GravitationPhysicsCommand _gravitationPhysicsCommand;

	private bool _hasGravitationPhysicsCommand;

	private bool _forceHoldToDrag;

	private bool _forceDisableHoldToDrag;

	private readonly List<Collider> _colliders;

	private readonly List<CustomLightmapSetter> _customLightmapSetters;

	private readonly List<StoreLightmapData> _storeLightmapDatas;

	private readonly Dictionary<SkinnedMeshRenderer, bool> _offscreenDict;

	private static readonly int VISIBLE;

	private static readonly int PRESSED_BY_TUTOR;

	private static readonly int TUTOR_ANIMATE_DOWN;

	private const string START_DRAG_MULTIPLIER_KEY = "OP#StartDragMultiplier";

	private const string END_DRAG_MULTIPLIER_KEY = "OP#EndDragMultiplier";

	private const string CURSOR_SPEED_KEY = "OP#CursorSpeed";

	private const string NEAR_TO_LEVI_GRAVI_SPEED_KEY = "OP#CursorSpeedLG";

	public readonly SingleChannelValueBoolAnd m_visibleByPause;

	public readonly SingleChannelValueBoolAnd m_visibleByGameplay;

	private int _currentSelectionIndex;

	private int _lastSelectionIndex;

	private Quaternion _prevJoystickOrientation;

	private readonly Queue<Vector2> _orientationsBuffer;

	private readonly Queue<Vector3> _accelerationsBuffer;

	private Vector2 _orientationSum;

	private Vector3 _accelerationSum;

	private Vector3 _prevAcceleration;

	private float _currentScrollPosition;

	private int _startVisibleIndex;

	private int _endVisibleIndex;

	private int _startTargetIndex;

	private int _endTargetIndex;

	private float _autoSnapRadius;

	private float _gamepadScrollPos;

	private float _accelerateCursorStartTime;

	private float _accelerateValue;

	private float _accelerateTargetValue;

	private bool _accelerateCursorActive;

	private float _dragRayDistance;

	private bool _forceAttachItemToCursor;

	private float _currentHoverScale;

	private readonly MixedFloatMultiply _currentPanelScale;

	[NonSerialized]
	public NestingLevelManager.ItemPair m_unlockingItem;

	private bool _initialized;

	private static int _LastIndex;

	private static int _LastIndexCurrent;

	private Vector3 _targetAvgCenter;

	private int _hoverChannelId;

	private int _startDragMultiplierId;

	private int _endDragMultiplierId;

	private int _cursorSpeedId;

	private int _nearToLeviGraviId;

	private readonly AdaptiveAssistanceController _adaptiveAssistanceController;

	private int _adaptiveAssistanceMemoryWindowStart;

	private int _adaptiveAssistanceMemoryWindowEnd;

	private int _adaptiveAssistanceCurrentGroupIndex;

	private int _lockedObjectsCount;

	private bool _lockedDirtied;

	private float _currentJellyJointsFactor;

	private SimulationMode _storedSimulationMode;

	private float _storedFixedDT;

	private float _autoPlaceCheckStartTime;

	private Vector3 _autoPlaceStartPos;

	private Quaternion _autoPlaceStartRotation;

	private int _dragEndedFrame;

	private float _currentMaxVelocity;

	private float _timeToScrollTutorial;

	private bool _scrolledByUser;

	private bool _scrollDownTutorialStarted;

	private Animator _buttonDownAnimator;

	private ObjectPartDragPivot _objectPartPivot;

	private readonly Queue<ObjectPart> _placeAndRemoveObjectsList;

	private readonly List<HintObject> _showHintObjects;

	private Color? _backNormalColor;

	private readonly CompositeMessagesDynamic _compositeMessages;

	private int _addedItemPairCount;

	private Transform _cameraTransform;

	private Vector2 _currentSnapVelocity;

	private float _lastSelectedCellTime;

	private static readonly Vector3[] _Corners;

	private static readonly List<int> _LockedIndexes;

	public int m_itemsCountPerPage
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool m_disableScroll
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool m_canCursorOutBottom
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public GameObject m_hintCorners
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color m_outlineColorNormal
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color m_outlineColorHovered
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color m_outlineColorHint
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color m_backColorHint
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public override bool m_isEmpty => false;

	public bool m_isPanelEmpty => false;

	public override bool m_isVisible => false;

	public override NestingLevelManager.ItemPair m_currentDragItem => null;

	public override IReadOnlyList<BaseCancelDragInfo> m_cancelDragInfos => null;

	public override int m_currentDragCloneIndex => 0;

	public override NestingLevelManager.ItemPair.DraggableObjectInfo m_draggableObjectInfo => null;

	public int m_layerWhileDrag => 0;

	public int m_startVisibleIndex => 0;

	public int m_endVisibleIndex => 0;

	public int m_startTargetIndex => 0;

	public int m_endTargetIndex => 0;

	public MixedFloatMultiply m_currentPanelScale => null;

	public int m_currentIndex => 0;

	public float m_currentScrollPosition => 0f;

	public DragInfo m_currentDragInfo => null;

	public LiquidImageWave m_liquidImageWave => null;

	public int m_autoDragIndex => 0;

	public bool m_forceAttachItemToCursor
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void Init()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void ApplyGravitationPhysicsCommand()
	{
	}

	private Vector3 GetGravitationLinearVelocity(Rigidbody rb, Vector3 targetPosition, float maxVelocity)
	{
		return default;
	}

	private Vector3 GetGravitationAngularVelocity(Rigidbody rb, Quaternion targetRotation)
	{
		return default;
	}

	private void ClearGravitationPhysicsCommand()
	{
	}

#if WOODO_ENABLE_FEEDBACK_SDK
	private void OnBugReportCollect(FeedbackForm form, ReportGameState reportGameState)
	{
	}
#endif

	private void SetSelectionIndex(int index)
	{
	}

	private void SetButtonEnabled(Button b, bool buttonEnabled)
	{
	}

	private void OnPanelScaleChanged(float scale)
	{
	}

	private IDraggableCloneObject GetObjectUnderCursor(Vector2 cursorPos)
	{
		return null;
	}

	private void UpdateMouseInput()
	{
	}

	public void TryCancelDrag(bool disablePlace)
	{
	}

	public void ForceCancelDrag(bool disablePlace)
	{
	}

	private int GetPanelCellIndexByScreenPos(Vector2 mousePosition)
	{
		return 0;
	}

	private void GetDraggableObjectInfoByDraggableObject(IDraggableCloneObject draggableCloneObject, out int itemPairIndex, out int draggableItemIndex, out NestingLevelManager.ItemPair dragItem)
	{
		itemPairIndex = default;
		draggableItemIndex = default;
		dragItem = null;
	}

	private void UpdateGamepadInput()
	{
	}

	private void UpdateIdleCursorSpeed(InputController inputController, Vector2 cursorPos)
	{
	}

	private bool CalcDistanceCursorToNearLeviGraviObject(Vector2 cursorPos, out float distance)
	{
		distance = default;
		return false;
	}

	private void UpdateSnapping()
	{
	}

	private void MoveCursorByGyroscope(InputController inputController)
	{
	}

	private void AccelerateGamepadCursor()
	{
	}

	private void UpdateAccelerateTargetValue()
	{
	}

	private void ScrollByGamepad(InputController inputController)
	{
	}

	public override int GetPanelObjectIndexOnPanel(ObjectPart objectPart)
	{
		return 0;
	}

	public int GetHiddenLevitationObjectIndex(ObjectPart objectPart)
	{
		return 0;
	}

	public int GetHiddenGravitationObjectIndex(ObjectPart objectPart)
	{
		return 0;
	}

	public override bool SelectObjectOnPanel(ObjectPart objectPart)
	{
		return false;
	}

	private void LateUpdate()
	{
	}

	private void UpdateTargetIndex()
	{
	}

	private void UpdateVisibleIndex()
	{
	}

	private int GetStartIndex(float scrollPosition)
	{
		return 0;
	}

	private int GetEndIndex(float scrollPosition)
	{
		return 0;
	}

	private void OnRectTransformSizeChanged()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedUpdateSize_003Ed__323))]
	private IEnumerator DelayedUpdateSize()
	{
		return null;
	}

	private void OnItemsSizeChanged()
	{
	}

	private void UpdatePanelRotations()
	{
	}

	private void UpdateLevitationObjectsRotations()
	{
	}

	public void UpdateRotationPanelItemInCell(int itemPairIndex, bool updateItemPosAndScale, bool updateTargetBounds)
	{
	}

	private void DrawDebugPlaceRanges(NestingLevelManager.ItemPair item)
	{
	}

	public static float CalcSnapRadius(SnapConfig snapConfig, Vector3 camPos, Bounds bounds)
	{
		return 0f;
	}

	private int GetNearTargetIndex(NestingLevelManager.ItemPair dragItem, Vector3 mousePos)
	{
		return 0;
	}

	private void SetPanelItemRotation(NestingLevelManager.ItemPair item, int cellIndex)
	{
	}

	public override void AddObject(IDraggableCloneObject clone, ObjectPart targetObject, bool forceCreateNewIsolation, bool addToCurrentIsolationGroup, bool isLazyAdd, int insertIndex = -1)
	{
	}

	private void AddLevitationObject(LevitationObject clone, ObjectPart targetObject, bool forceCreateNewIsolation, bool addToCurrentIsolationGroup, bool isLazyAdd, int insertIndex = -1)
	{
	}

	private void AddGravitationObject(GravitationObject clone, ObjectPart targetObject, bool forceCreateNewIsolation, bool addToCurrentIsolationGroup, bool isLazyAdd, int insertIndex = -1)
	{
	}

	private void DestroyUnusedComponents(GameObject cloneObject)
	{
	}

	public override void AddNestingObject(NestingObject targetObject, bool forceCreateNewIsolation, bool addToCurrentIsolationGroup, bool isLazyAdd)
	{
	}

	private void HideDraggableObjectsForGroup(NestingLevelManager.ObjectsGroup objectsGroup)
	{
	}

	private void InitDraggableObjectsForCurrentGroup(NestingLevelManager.ObjectsGroup objectsGroup, bool isLoadLevel)
	{
	}

	public override void OnObjectsAdded()
	{
	}

	private void MakeSureInitialized()
	{
	}

	private void OnNestingObjectPlaced(NestingLevelManager.ObjectsGroup objectsGroup)
	{
	}

	private int ClampIndex(int index)
	{
		return 0;
	}

	public override void SetIndex(int index, bool forceSnapToIndex)
	{
	}

	private void FitObjectToRect(float startY, float endY, out Vector3 localPos, out float scale)
	{
		localPos = default;
		scale = default;
	}

	public void FitObjectToWorldCorners(Vector3 upWorld, Vector3 worldCenter, out Vector3 localPos, out float scale)
	{
		localPos = default;
		scale = default;
	}

	private static bool CanAddToListByGroupID(ObjectPart objectPart, List<NestingLevelManager.ItemPair> list, int index)
	{
		return false;
	}

	public override bool AddOtherInGroup(ObjectPart targetObject)
	{
		return false;
	}

	public int GetIndexToAdd(ObjectPart targetObject, List<NestingLevelManager.ItemPair> list)
	{
		return 0;
	}

	public bool AddOtherInGroup(ObjectPart targetObject, LevitationObject levitationObject)
	{
		return false;
	}

	public bool AddOtherInGroup(ObjectPart targetObject, GravitationObject gravitationObject)
	{
		return false;
	}

	public override NestingLevelManager.ItemPair AddOtherInGroupCurrent(ObjectPart objectPart)
	{
		return null;
	}

	private void RemoveObjectAt(NestingLevelManager.ItemPair itemPair, int cloneItemPairIndex, IDraggableCloneObject cloneObject, NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, int targetIndex)
	{
	}

	private bool ReplaceRemovedPanelItemToAdaptiveAssistanceItem(int cloneItemPairIndex, ObjectFocusCamera priorityFocusCamera)
	{
		return false;
	}

	private bool UpdateAdaptiveAssistanceForPanel(int dragItemIndex, bool searchForward, bool searchOnlyDisabledItem, ObjectFocusCamera priorityFocusPoint)
	{
		return false;
	}

	private bool CheckItemPairOnScreen(NestingLevelManager.ItemPair itemPair)
	{
		return false;
	}

	private void StartObjectDrag(NestingLevelManager.ItemPair dragItem, int dragItemIndex, int draggableItemIndex, Vector2 cursorPos)
	{
	}

	public static float GetFingerSizeInPixels(float averageFingerPadWidthMm = 13f)
	{
		return 0f;
	}

	public static Vector2 GetBoundsScreenSize(Camera cam, Vector3 center, Vector3 extents)
	{
		return default;
	}

	private void SetOffscreen(NestingLevelManager.ItemPair itemPair, bool restore)
	{
	}

	private void SetOffscreen(SkinnedMeshRenderer smr)
	{
	}

	private void RestoreOffscreen(SkinnedMeshRenderer smr)
	{
	}

	private Vector3 GetDragPivotOffset(Vector3 containerScreenPos)
	{
		return default;
	}

	private void DragItem(Vector3 cursorPos, bool allowPlaceWhileDrag = true)
	{
	}

	private void UpdateSnapMagneticGravitationObject(GravitationObject gravitationObject, Vector3 targetPosition, int targetIndex, Transform container, Vector3 targetBoundsCenter, Quaternion rotation)
	{
	}

	private Quaternion GetScreenRotation(NestingLevelManager.ItemPair item, NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, out float distanceLerpOut)
	{
		distanceLerpOut = default;
		return default;
	}

	private void PlaceInternal(int targetIndex)
	{
	}

	private bool EndDragItem(Vector2 cursorPos, bool disablePlace)
	{
		return false;
	}

	public bool DragEndedInThisFrame()
	{
		return false;
	}

	private void PlaceDragItem(int targetIndex)
	{
	}

	public void PlaceAndRemoveObjectPart(ObjectPart objectPart)
	{
	}

	private void ResetAllDraggedItems()
	{
	}

	public override bool ManualPlaceFirstCell(bool canPlaceCompoundObject)
	{
		return false;
	}

	private bool PlaceFirstPanelObject(bool canPlaceCompoundObject)
	{
		return false;
	}

	private void ManualPlacePanelObject(NestingLevelManager.ItemPair dragItem)
	{
	}

	public void PlaceByPanelItemPair(NestingLevelManager.ItemPair itemPair, int itemPairIndex, int targetIndex)
	{
	}

	private void AddAutoPlaceInfo(NestingLevelManager.ItemPair itemPair, float autoPlaceInterval)
	{
	}

	public void ManualPlaceLevitationObject(NestingLevelManager.ItemPair dragItem, int itemPairIndex, NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, LevitationObject levitationObject)
	{
	}

	private void ManualPlaceGravitationObject(NestingLevelManager.ItemPair dragItem, int itemPairIndex, NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, GravitationObject gravitationObject)
	{
	}

	private static bool CanPlaceDragItem(bool canPlaceCompoundObject, NestingLevelManager.ItemPair itemPair)
	{
		return false;
	}

	private void GetDraggableObjectUnderCursor(bool canPlaceCompoundObject, out int itemPairIndex, out NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, out NestingLevelManager.ItemPair dragItem)
	{
		itemPairIndex = default;
		draggableObjectInfo = null;
		dragItem = null;
	}

	public override bool ManualPlacePanelItemByIndex(int index)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CRemoveObjectsWithClonesCoroutine_003Ed__383))]
	private IEnumerator RemoveObjectsWithClonesCoroutine()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CRemoveDraggableObjectsProcess_003Ed__384))]
	private IEnumerator RemoveDraggableObjectsProcess(NestingLevelManager.ItemPair item, AutoPlaceInfo autoPlaceInfo)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CAutoPlaceObjectAnimation_003Ed__385))]
	private IEnumerator AutoPlaceObjectAnimation(AutoPlaceInfo autoPlaceInfo, NestingLevelManager.ItemPair item, NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, ObjectPart targetObject)
	{
		return null;
	}

	private int CheckDragPlaceDistance(Vector3? nonSnappedPosition)
	{
		return 0;
	}

	public override void AddLevel(NestingLevelManager.NestingInfo nestingInfo)
	{
	}

	public override void SwitchLevel(NestingLevelManager.NestingInfo nestingInfo)
	{
	}

	private void UpdateVisibleDraggableObjects()
	{
	}

	private void OnCurrentGroupChanged(NestingLevelManager.ObjectsGroup group)
	{
	}

	public void ScrollUp()
	{
	}

	public void ScrollDown()
	{
	}

	public void ScrollUp_internal(bool byUser)
	{
	}

	public void ScrollDown_internal(bool byUser)
	{
	}

	private void ScrolledByUser()
	{
	}

	private void ResetCancelDragItem(CancelDragInfo cancelDragInfo)
	{
	}

	public bool SimulatePressUp()
	{
		return false;
	}

	public bool SimulatePressDown()
	{
		return false;
	}

	public void DebugSimulatePressUp()
	{
	}

	public void DebugSimulatePressDown()
	{
	}

	public bool IsPointInPanelRect(Vector2 cursorPosition)
	{
		return false;
	}

	public override bool IsDragging()
	{
		return false;
	}

	public override bool IsPointOverPanel(Vector2 cursorPosition)
	{
		return false;
	}

	public override bool IsObjectUnderCursor(Vector2 cursorPosition)
	{
		return false;
	}

	private Vector3 GetScreenCenterOfPanelCell(int selectionIndex)
	{
		return default;
	}

	public void SetVisibleByGameplay(string channel, bool visibleByGameplay)
	{
	}

	public void SetVisibleByPause(string channel, bool visibleByPause)
	{
	}

	private void UpdateVisible()
	{
	}

	private void UpdatePanelContainerVisible()
	{
	}

	private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
	{
	}

	private void SetTargetScrollIndex(int value, bool immediateSnap)
	{
	}

	private void SetScrollPosition(float value, bool forceImmediateSnap)
	{
	}

	public override void UpdateItemsLocalPosAndScale()
	{
	}

	public void UpdateDraggableObjectsLocalScale()
	{
	}

	private void GetItemLocalPosAndScale(int itemIndex, out Vector3 localPos, out float scale)
	{
		localPos = default;
		scale = default;
	}

	public void GetItemLocalPosAndScaleForCell(int cellIndex, out Vector3 localPos, out float scale)
	{
		localPos = default;
		scale = default;
	}

	private void UpdatePanelItemLocalPosAndScale(int itemIndex)
	{
	}

	private void UpdateDraggableObjectPosAndRot(NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo)
	{
	}

	private void OnHoverChanged(bool isHovered)
	{
	}

	public override void OnAnyObjectLockedChanged(bool lockedInPanel)
	{
	}

	public void UpdateLockedObjectsCount()
	{
	}

	private int CalcLockedObjectsCount()
	{
		return 0;
	}

	private void SortLockedIndexes(out int lockedObjectsCount)
	{
		lockedObjectsCount = default;
	}

	private void ScrollToPrev()
	{
	}

	private void ScrollToNext()
	{
	}

	private void LiquidScroll(int cellsOffset)
	{
	}

	private void LiquidScrollSelection(int prevSelectionIndex, int currentSelectionIndex)
	{
	}

	private void OnBeforeObjectPlace(ObjectPart objectPart)
	{
	}

	private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
	{
	}

	public void ShowHiddenLevitationObjectByIndex(int index)
	{
	}

	public void ShowHiddenGravitationObjectByIndex(int index)
	{
	}

	[IteratorStateMachine(typeof(_003CShowHiddenObject_003Ed__433))]
	private IEnumerator ShowHiddenObject(NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, LevitationObject levitationObject)
	{
		return null;
	}

	private void ClearShowHintObjects()
	{
	}

	[IteratorStateMachine(typeof(_003CShowHiddenObject_003Ed__435))]
	private IEnumerator ShowHiddenObject(NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo, GravitationObject gravitationObject)
	{
		return null;
	}

	private int GetAdaptiveAssistanceItemIndex(List<NestingLevelManager.ItemPair> itemPairs)
	{
		return 0;
	}

	public void SetStartDragAnimToCursor(AnimationCurve curve)
	{
	}

	public void SetStartDragAnimToCursor(AnimationCurve curve, float duration)
	{
	}

	private void StartDownButtonTutorialAnim()
	{
	}

	private void OnTiktokModeChanged(bool tiktokMode)
	{
	}

	private void OnHintStateChanged(HintSystem.State prevState, HintSystem.State newState)
	{
	}

	private void OnBeforeLevelFade(NestingObject nestingObject, LevelSwitcher.BeforeFadeHandleOptions handleOptions)
	{
	}

	private void OnBeforeLevelSwitchUp(LevelSwitcher.SwitchLevelHandleOptions handleOptions)
	{
	}

	private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
	{
	}

	private void OnInputControllerChanged()
	{
	}

	private bool CanItemPlace(NestingLevelManager.ItemPair itemPair)
	{
		return false;
	}

	public void UpdatePanelColor()
	{
	}
}
