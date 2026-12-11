using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
#if PINWORLD_ENABLE_FMOD
using EventInstance = FMOD.Studio.EventInstance;
#endif
using Gameplay.Objects;
using Subtitles;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Splines;
using Utilities.ExecutionOrderControl.Attributes;
using Utils;

namespace Gameplay.Scenes
{
	[ExecuteAfter(typeof(SubtitlesController))]
	[ExecuteAfter(typeof(CompoundObjectsEventsHandler))]
	public class LevelTravelSceneController : BaseLevelSceneController
	{
		[Serializable]
		public class GroupInfo
		{
			public CompoundObjectsEventsHandler m_setOfObjects;

			public ObjectFocusCamera m_rootFocusCamera;

			public ObjectFocusCamera[] m_allowedObjectFocusCameras;

			public Transform m_allowedObjectFocusCameraRoot;

			public GameObject m_wallsContainer;

			[Min(0f)]
			public float m_delayBeforeSwitchToNextGroup;

			public Transform m_blurPos;
		}

		[Serializable]
		public class ButterflyInfo
		{
			public ObjectPart m_objectPart;

			public Animator m_animator;

			public SplineTimeline m_splineTimeline;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
			public BlendToWhiteTextureAnimationGroup m_blendToWhiteGroup;
#endif

			public GameObject m_nextObject;

			public BaseSoundSFX m_animSFX;

			public TrailRenderer m_trail;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass65_0
		{
			public LevelTravelSceneController _003C_003E4__this;

			public Vector3? blurPosEnd2;

			public Vector3 blurPosStart2;

			public Quaternion blurRotationStart2;

			public Quaternion blurRotationEnd2;

			public Vector3 blurScaleStart2;

			public Vector3 blurScaleEnd2;

			internal void _003CLevelHandleProcess_003Eb__0(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass65_1
		{
			public AnimationCurve curve;

			public GroupInfo currentGroup;

			public Vector3? blurPosEnd;

			public Vector3 blurPosStart;

			public Quaternion blurRotationStart;

			public Quaternion blurRotationEnd;

			public Vector3 blurScaleStart;

			public Vector3 blurScaleEnd;

			public _003C_003Ec__DisplayClass65_0 CS_0024_003C_003E8__locals1;

			internal void _003CLevelHandleProcess_003Eb__1()
			{
			}

			internal void _003CLevelHandleProcess_003Eb__2(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayedEvent_003Ed__78 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelTravelSceneController _003C_003E4__this;

			public UnityEvent onTotalGameplayAndCutscenesCompleted;

			private float _003Ct_003E5__2;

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
			public _003CDelayedEvent_003Ed__78(int _003C_003E1__state)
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
		private sealed class _003CFogFadeOut_003Ed__66 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelTravelSceneController _003C_003E4__this;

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
			public _003CFogFadeOut_003Ed__66(int _003C_003E1__state)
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
		private sealed class _003CLevelHandleProcess_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelTravelSceneController _003C_003E4__this;

			private _003C_003Ec__DisplayClass65_0 _003C_003E8__1;

			private _003C_003Ec__DisplayClass65_1 _003C_003E8__2;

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
			public _003CLevelHandleProcess_003Ed__65(int _003C_003E1__state)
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
		private sealed class _003CPlayButterflySFXCoroutine_003Ed__82 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Transform t;

			public LevelTravelSceneController _003C_003E4__this;

			public BaseSoundSFX sfx;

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
			public _003CPlayButterflySFXCoroutine_003Ed__82(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelTravelSceneController _003C_003E4__this;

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
			public _003CStart_003Ed__63(int _003C_003E1__state)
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
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__77 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelTravelSceneController _003C_003E4__this;

			public UnityEvent onCompleted;

			private float _003Ct_003E5__2;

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
			public _003CWaitForLastRepliqueCompleted_003Ed__77(int _003C_003E1__state)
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
		private sealed class _003CWaitForReachCameraPos_003Ed__75 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelTravelSceneController _003C_003E4__this;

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
			public _003CWaitForReachCameraPos_003Ed__75(int _003C_003E1__state)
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

		private const string LEVEL_CHANNEL = "LevelTravelSceneController";

		private const string CAMERA_ROTATE_CHANNEL = "LevelTravelSceneController_camera_input";

		private static readonly int IS_ANIMATING;

		private static readonly int COLOR;

		[SerializeField]
		private CinemachineVirtualCamera _completedVirtualCamera;

		[SerializeField]
		private ObjectFocusCamera _completedFocusCamera;

		[SerializeField]
		private bool _disableInputAfterComplete;

		[SerializeField]
		private ObjectFocusCamera _topLevelObjectFocusCamera;

		[SerializeField]
		private GameObject _group2Container;

		[SerializeField]
		private GroupInfo[] _groupInfos;

		[Header("Group 3 To 4")]
		[SerializeField]
		private int _groupIndex3To4;

		[SerializeField]
		private SplineContainer _splinePos3To4;

		[SerializeField]
		private SplineContainer _splineLook3To4;

		[SerializeField]
		private AnimationCurve _group3To4CurvePos;

		[SerializeField]
		private AnimationCurve _group3To4CurveLook;

		[SerializeField]
		private SplineContainer[] _splinesPos3To4;

		[SerializeField]
		private HintCameraPosInfo _intermediateCamPos;

		[Range(0.1f, 2f)]
		[SerializeField]
		private float _splitLerp;

		[Range(0f, 1f)]
		[SerializeField]
		private float _splineSmoothTension;

		[SerializeField]
		private float _angle0;

		[SerializeField]
		private float _angle1;

		[SerializeField]
		private GravitationObject _haystackRollingGravitation;

		[Header("Group 4 To 5")]
		[SerializeField]
		private int _groupIndex4To5;

		[SerializeField]
		private SplineContainer _splinePos4To5;

		[SerializeField]
		private SplineContainer _splineLook4To5;

		[SerializeField]
		private Transform _spline4To5FixedTangent;

		public CurveScriptableObject m_firstSwitchCameraCurve;

		public CurveScriptableObject m_betweenGroupsSwitchCameraCurve;

		public CurveScriptableObject m_afterGroupsCameraCurve;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayAfterCompleteAndLastReplique;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayBeforeTotalComplete;

		[SerializeField]
		private PlayableDirector _startCutscene;

		[SerializeField]
		private UnityEvent _onGameplayCompleted;

		[SerializeField]
		private UnityEvent _onGameplayAndLastRepliqueCompleted;

		[SerializeField]
		private UnityEvent _onTotalGameplayAndCutscenesCompleted;

		[SerializeField]
		private int _lastGroupInfoIndex;

		[SerializeField]
		private TravelLastGroupController _lastGroupController;

		[SerializeField]
		private float _lastGroupCameraReachPos;

		[SerializeField]
		private BaseSoundSFX _lastGroupAmbientSFX;

		[SerializeField]
		private Renderer _fogRenderer;

		[SerializeField]
		private float _fogFadeDuration;

		[SerializeField]
		private AnimationCurve _fogAnimCurve;

		[SerializeField]
		private BackgroundBlurVolume _backgroundBlur;

		[SerializeField]
		private Transform _alreadyLevelCompletedBlurPos;

		[SerializeField]
		private Transform _lastBlurPos;

		[Header("Butterflies")]
		[SerializeField]
		private List<ButterflyInfo> _butterflies;

		private LevelProgressController _levelProgressController;

		private HintSystem _hintSystem;

		private PauseStateController _pauseStateController;

		private NestingLevelManager _levelManager;

		private ObjectSelection _objectSelection;

		private int _currentGroupIndex;

		private bool _onGameplayCompletedCalled;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _butterflySFXInstance;
#endif

		private Coroutine _playButterflySFXCoroutine;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _lastGroupAmbientSFXInstance;
#endif

		private Transform _backgroundBlurTransform;

		public GroupInfo[] m_groupInfos => null;

		protected override void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__63))]
		protected override IEnumerator Start()
		{
			return null;
		}

		protected override void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CLevelHandleProcess_003Ed__65))]
		private IEnumerator LevelHandleProcess()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CFogFadeOut_003Ed__66))]
		private IEnumerator FogFadeOut()
		{
			return null;
		}

		public void CreateTransitionSplineLook3To4(Vector3 currentLookPos, Vector3 endLookPos, out Spline splineLook)
		{
			splineLook = null;
		}

		public void CreateTransitionSplinePos3To4(Vector3 startCameraPos, Vector3 endCameraPos, out Spline spline)
		{
			spline = null;
		}

		private void SetRootFocusPoint(ObjectFocusCamera objectFocusCamera)
		{
		}

		private void OnPreCheckZoomIn(ObjectFocusCamera objectFocusCamera)
		{
		}

		private void OnPreCheckFocusTarget(ObjectFocusCamera objectFocusCamera)
		{
		}

		private void SetCameraInputEnabled(bool value)
		{
		}

		private bool CheckObjectFocusCameraAllow(ObjectFocusCamera objectFocusCamera)
		{
			return false;
		}

		public void OnGameplayComplete()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForReachCameraPos_003Ed__75))]
		private IEnumerator WaitForReachCameraPos()
		{
			return null;
		}

		public void OnEndTimelineCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__77))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__78))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}

		private void OnButterflyPlaced(ObjectPart objectPart, bool arg2)
		{
		}

		private void PlayButterflyAnimSFX(BaseSoundSFX sfx, Transform t)
		{
		}

		private void StopButterflyAnimSFX()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayButterflySFXCoroutine_003Ed__82))]
		private IEnumerator PlayButterflySFXCoroutine(BaseSoundSFX sfx, Transform t)
		{
			return null;
		}

		private void OnButterflyAnimationCompleted(SplineTimeline splineTimeline)
		{
		}

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		private void OnBlendToWhiteCompleted(BlendToWhiteTextureAnimationGroup blendToWhiteGroup)
		{
		}
#endif

		private float CalcCurrentDirAngle()
		{
			return 0f;
		}
	}
}
