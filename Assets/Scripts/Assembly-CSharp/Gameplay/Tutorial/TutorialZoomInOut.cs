using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using Subtitles;
using UnityCommon;
using UnityEngine;
using UnityEngine.Playables;
#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;
#endif

namespace Gameplay.Tutorial
{
	public class TutorialZoomInOut : MonoBehaviour
	{
		private struct StoredLayerInfo
		{
			public GameObject m_gameObject;

			public int m_originalLayer;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass63_0
		{
			public Transform arrow;

			public Vector3 startScale;

			internal void _003CHideArrowCoroutine_003Eb__0(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CHideArrowCoroutine_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Transform arrow;

			public TutorialZoomInOut _003C_003E4__this;

			private _003C_003Ec__DisplayClass63_0 _003C_003E8__1;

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
			public _003CHideArrowCoroutine_003Ed__63(int _003C_003E1__state)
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
		private sealed class _003CScreenFadeIn_003Ed__68 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialZoomInOut _003C_003E4__this;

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
			public _003CScreenFadeIn_003Ed__68(int _003C_003E1__state)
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
		private sealed class _003CScreenFadeOut_003Ed__69 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialZoomInOut _003C_003E4__this;

			public Action onCompleted;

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
			public _003CScreenFadeOut_003Ed__69(int _003C_003E1__state)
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
		private sealed class _003CShowArrowCoroutine_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Transform arrow;

			public TutorialZoomInOut _003C_003E4__this;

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
			public _003CShowArrowCoroutine_003Ed__62(int _003C_003E1__state)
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
		private sealed class _003CWaitForCompleteRepliques_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialZoomInOut _003C_003E4__this;

			public Action onComplete;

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
			public _003CWaitForCompleteRepliques_003Ed__55(int _003C_003E1__state)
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

		public const string PROGRESS_TUTORIAL_KEY = "TutorialZoomInOut";

		private const string ZOOM_IN_CHANNEL = "TutorialZoomInOut_in";

		private const string ZOOM_IN2_CHANNEL = "TutorialZoomInOut_in2";

		private const string ZOOM_OUT_CHANNEL = "TutorialZoomInOut_out";

		[Header("Zoom In")]
		[SerializeField]
		private bool _waitForCompleteRepliques;

		[Tooltip("Target for tap position")]
		[SerializeField]
		private Transform _targetTutorialPointerPos;

		[SerializeField]
		private ObjectFocusCamera _targetObjectFocusCameraZoomIn;

		[SerializeField]
		private ObjectFocusCamera _tableFocusPoint;

		[SerializeField]
		private ObjectFocusCamera _tableNearFocusPoint;

		[SerializeField]
		private CompoundObjectsEventsHandler _setOfTable;

		[SerializeField]
		private CompoundObjectsEventsHandler _setOfTableBase;

		[SerializeField]
		private CompoundObjectsEventsHandler _setOfFloor;

		[SerializeField]
		private PlayableDirector _playableDirectorZoomIn;

		[SerializeField]
		private RectTransform _pointerImageZoomIn;

		[SerializeField]
		private Canvas _canvasZoomIn;

		[SerializeField]
		private Canvas _canvasZoomIn2;

		[SerializeField]
		private Transform[] _arrows;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[Header("Screen Fade")]
		[SerializeField]
		private UniversalRendererData _rendererData;
#endif

		[SerializeField]
		private string _renderObjectFeatureName;

		[SerializeField]
		private Renderer _screenFadeRenderer;

		[SerializeField]
		private Color _screenFadeColor;

		[SerializeField]
		private float _screenFadeInDuration;

		[SerializeField]
		private float _screenFadeOutDuration;

		[SerializeField]
		private AnimationCurve _screenFadeInCurve;

		[SerializeField]
		private AnimationCurve _screenFadeOutCurve;

		[SerializeField]
		private Transform _tableObjectsRootToIgnoreFromFade;

		[SerializeField]
		private Transform[] _secondObjectsToIgnoreFromFade;

		[Header("Zoom Out")]
		[SerializeField]
		private PlayableDirector _playableDirectorZoomOut;

		[SerializeField]
		private Canvas _canvasZoomOut;

		[SerializeField]
		private NestingObject _muffinNestingObject;

		private ObjectsPanel _objectsPanel;

		private LevelProgressController _levelProgressController;

		private ProgressManager _progressManager;

		private GameCameraController _gameCameraController;

		private HintSystem _hintSystem;

		private SubtitlesController _subtitlesController;

		private Camera _camera;

		private Vector3 _targetTapPos;

		private bool _isZoomInAnimating;

		private bool _isZoomOutAnimating;

		private bool? _panEnabled;

		private readonly List<StoredLayerInfo> _storedLayerInfos;

		private readonly HashSet<Transform> _storedTransformSet;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private Material _screenFadeMat;

		private ManualCoroutine _screenFadeCoroutine;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private ScriptableRendererFeature _renderObjectsFeature;
#endif

		protected bool m_isCompleted => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDisable()
		{
		}

		private void OnTableBaseAssembled(CompoundObjectsEventsHandler compoundObjectsEventsHandler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void OnFloorSetAssemble(CompoundObjectsEventsHandler compoundObjectsEventsHandler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForCompleteRepliques_003Ed__55))]
		private IEnumerator WaitForCompleteRepliques(Action onComplete)
		{
			return null;
		}

		protected bool SubtitlesIsPlaying()
		{
			return false;
		}

		private void OnTableAssembled(CompoundObjectsEventsHandler compoundObjectsEventsHandler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void OnPreSetFocusTarget(ObjectFocusCamera objectFocusCamera)
		{
		}

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private ScriptableRendererFeature GetRenderObjectsFeature(string featureName)
		{
			return null;
		}
#endif

		private void ShowTutorialZoomIn()
		{
		}

		private void ShowTutorialZoomIn2()
		{
		}

		[IteratorStateMachine(typeof(_003CShowArrowCoroutine_003Ed__62))]
		private IEnumerator ShowArrowCoroutine(Transform arrow)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideArrowCoroutine_003Ed__63))]
		private IEnumerator HideArrowCoroutine(Transform arrow)
		{
			return null;
		}

		private void IgnoreFromFade()
		{
		}

		private void IgnoreFromFade2()
		{
		}

		private void CollectLayerInfoRecursively(Transform t, int newLayer)
		{
		}

		private void RestoreIgnoredFromFade()
		{
		}

		[IteratorStateMachine(typeof(_003CScreenFadeIn_003Ed__68))]
		private IEnumerator ScreenFadeIn()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CScreenFadeOut_003Ed__69))]
		private IEnumerator ScreenFadeOut(Action onCompleted)
		{
			return null;
		}

		private void OnCameraZoomIn(ObjectFocusCamera objectFocusCamera)
		{
		}

		private void OnCameraZoomIn2(ObjectFocusCamera objectFocusCamera)
		{
		}

		public void PlayZoomInAnim()
		{
		}

		private void PlayZoomIn_internal()
		{
		}

		private void PlayZoomIn2_internal()
		{
		}

		public void StopZoomInAnim()
		{
		}

		private void StopZoomIn_internal()
		{
		}

		private void StopZoomIn2_internal()
		{
		}

		private void Update()
		{
		}

		private Vector3 GetPosition()
		{
			return default;
		}

		private void CompleteTutorialZoomIn(bool continueTutorial)
		{
		}

		public void PlayZoomOutAnim()
		{
		}

		private void PlayZoomOut_internal()
		{
		}

		public void StopZoomOutAnim()
		{
		}

		private void StopZoomOut_internal()
		{
		}

		private void ShowTutorialZoomOut()
		{
		}

		private void OnCameraZoomOut()
		{
		}

		private void CompleteTutorialZoomOut()
		{
		}
	}
}
