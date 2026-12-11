using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio;
using Configs;
using Gameplay.Objects;
using Subtitles;
using UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Gameplay.Scenes.Chest
{
	public class LakeStarsSceneController : BaseLevelSceneController
	{
		[Serializable]
		public class MaterialTransitionInfo
		{
			public RepliqueReference m_repliqueReference;

			[Min(0f)]
			public float m_transitionDuration;

			public AnimationCurve m_curve;

			[InspectorName("Background Brightness")]
			public float m_skyBrightness;

			[InspectorName("Star Brightness")]
			public float m_starBrightness;

			[InspectorName("Arc Length")]
			public float m_arcLengthScale;
		}

		[CompilerGenerated]
		private sealed class _003CDelayedEvent_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeStarsSceneController _003C_003E4__this;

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
			public _003CDelayedEvent_003Ed__64(int _003C_003E1__state)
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
		private sealed class _003CDelayedMoveCameraToUp_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public LakeStarsSceneController _003C_003E4__this;

			public float durationScale;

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
			public _003CDelayedMoveCameraToUp_003Ed__62(int _003C_003E1__state)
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
		private sealed class _003CShowThanksCoroutine_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public LakeStarsSceneController _003C_003E4__this;

			public float showDuration;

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
			public _003CShowThanksCoroutine_003Ed__63(int _003C_003E1__state)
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
		private sealed class _003CTransitionCoroutine_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MaterialTransitionInfo transition;

			public LakeStarsSceneController _003C_003E4__this;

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
			public _003CTransitionCoroutine_003Ed__57(int _003C_003E1__state)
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
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeStarsSceneController _003C_003E4__this;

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
			public _003CWaitForLastRepliqueCompleted_003Ed__60(int _003C_003E1__state)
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

		private static readonly int SKY_BRIGHTNESS;

		private static readonly int ARC_LENGTH_SCALE;

		private static readonly int STAR_BRIGHTNESS;

		[SerializeField]
		private float _musicEndTailDuration;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayAfterCompleteAndLastReplique;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayBeforeTotalComplete;

		[Min(0f)]
		[SerializeField]
		private float _delayBeforeStartRepliques;

		[SerializeField]
		private RepliqueList _repliquesList;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private UnityEvent _onGameplayCompleted;

		[SerializeField]
		private UnityEvent _onGameplayAndLastRepliqueCompleted;

		[SerializeField]
		private UnityEvent _onTotalGameplayAndCutscenesCompleted;

		[Header("Material Transition Settings")]
		[SerializeField]
		private Material _skyboxMaterial;

		[SerializeField]
		private MaterialTransitionInfo _initialTransition;

		[SerializeField]
		private bool _usePostTransition;

		[SerializeField]
		private MaterialTransitionInfo _postTransition;

		[SerializeField]
		private MaterialTransitionInfo[] _transitions;

		[Header("Camera Up View")]
		[SerializeField]
		private ObjectFocusCamera _upFocusCamera;

		[SerializeField]
		private AnimationCurve _cameraTransitionCurve;

		[FormerlySerializedAs("_delayBeforeCameraUp")]
		[SerializeField]
		private float _delayBeforeCameraUpMin;

		[SerializeField]
		private float _delayBeforeCameraUpMax;

		[SerializeField]
		private float _camYOffset;

		[SerializeField]
		private float _minCamY;

		[SerializeField]
		private float _camLookOffsetY;

		[SerializeField]
		private float _camLookOffsetXZ;

		[Header("Thanks")]
		[SerializeField]
		private Canvas _thanksCanvas;

		[SerializeField]
		private CanvasGroup _thanksCanvasGroup;

		[FormerlySerializedAs("_delayBeforeShowThanks")]
		[SerializeField]
		private float _delayBeforeShowThanksMin;

		[SerializeField]
		private float _delayBeforeShowThanksMax;

		[SerializeField]
		private float _showThanksDuration;

		[SerializeField]
		private AnimationCurve _showThanksCurve;

		[SerializeField]
		private SimpleFadeImage _endFadeImage;

		[Header("Timings")]
		[SerializeField]
		private float _etalonTimeLeft;

		[SerializeField]
		private float _minDurationsScale;

		[SerializeField]
		private float _maxDurationsScale;

		[Header("Debug")]
		[SerializeField]
		private bool _useDebugSettings;

		[SerializeField]
		private float _debugMusicPosition;

		private LevelProgressController _levelProgressController;

		private HintSystem _hintSystem;

		private ProjectConfig _projectConfig;

		private NestingLevelManager _levelManager;

		private PauseStateController _pauseStateController;

		public readonly Message m_onBeforeCameraUp;

		private bool _onGameplayCompletedCalled;

		private float? _storedSkyBrightness;

		private float? _storedArcLengthScale;

		private float? _storedStarBrightness;

		private Coroutine _transitionCoroutine;

		private bool _lastRepliquePlayed;

		protected override void Awake()
		{
		}

		protected override IEnumerator Start()
		{
			return null;
		}

		protected override void OnDestroy()
		{
		}

		private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}

		private void OnCompleteReplique(Replique replique)
		{
		}

		private void SetCurrentTransition(MaterialTransitionInfo transition)
		{
		}

		[IteratorStateMachine(typeof(_003CTransitionCoroutine_003Ed__57))]
		private IEnumerator TransitionCoroutine(MaterialTransitionInfo transition)
		{
			return null;
		}

		public void OnGameplayComplete()
		{
		}

		public void OnEndTimelineCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__60))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		private bool GetMusicTimelinePos(out float timelinePos, out float totalDuration)
		{
			timelinePos = default;
			totalDuration = default;
			return false;
		}

		[IteratorStateMachine(typeof(_003CDelayedMoveCameraToUp_003Ed__62))]
		private IEnumerator DelayedMoveCameraToUp(float delay, float durationScale)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowThanksCoroutine_003Ed__63))]
		private IEnumerator ShowThanksCoroutine(float delay, float showDuration)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__64))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}

		private void TransitionCameraToUp(float durationScale)
		{
		}
	}
}
