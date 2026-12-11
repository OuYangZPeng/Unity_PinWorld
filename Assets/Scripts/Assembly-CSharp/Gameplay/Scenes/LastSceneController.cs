using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using Configs;
using Gameplay.Objects;
using Gameplay.Scenes.LastScene;
using Subtitles;
using UI.HUD;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Gameplay.Scenes
{
	public class LastSceneController : BaseLevelSceneController
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass58_0
		{
			public Color color;

			public LastSceneController _003C_003E4__this;

			public Material mat;

			internal void _003CShowCutsceneBack_003Eb__0(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayedEvent_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneController _003C_003E4__this;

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
			public _003CDelayedEvent_003Ed__65(int _003C_003E1__state)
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
		private sealed class _003CDelayedExec_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public Action action;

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
			public _003CDelayedExec_003Ed__60(int _003C_003E1__state)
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
		private sealed class _003CDelayedStartEndCutScene_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneController _003C_003E4__this;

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
			public _003CDelayedStartEndCutScene_003Ed__57(int _003C_003E1__state)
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
		private sealed class _003CDelayedUnlockCollectableObject_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneController _003C_003E4__this;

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
			public _003CDelayedUnlockCollectableObject_003Ed__55(int _003C_003E1__state)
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
		private sealed class _003CHideDOF_003Ed__59 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneController _003C_003E4__this;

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
			public _003CHideDOF_003Ed__59(int _003C_003E1__state)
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
		private sealed class _003CShowCutsceneBack_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneController _003C_003E4__this;

			private _003C_003Ec__DisplayClass58_0 _003C_003E8__1;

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
			public _003CShowCutsceneBack_003Ed__58(int _003C_003E1__state)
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
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneController _003C_003E4__this;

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
			public _003CWaitForLastRepliqueCompleted_003Ed__64(int _003C_003E1__state)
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

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayAfterCompleteAndLastReplique;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayBeforeTotalComplete;

		[SerializeField]
		private PlayableDirector _startCutscene;

		[SerializeField]
		private RepliqueReference _endReplique;

		[SerializeField]
		private SubtitlesController _benSubtitles;

		[SerializeField]
		private RepliqueReference _beforeBenReplique;

		[SerializeField]
		private RepliqueReference _benReplique;

		[SerializeField]
		private RepliqueReference _afterBenReplique;

		[SerializeField]
		private CinemachineVirtualCamera _endCamera;

		[SerializeField]
		private CinemachineVirtualCamera _endCameraUp;

		[SerializeField]
		private UnityEvent _onGameplayCompleted;

		[SerializeField]
		private UnityEvent _onGameplayAndLastRepliqueCompleted;

		[SerializeField]
		private UnityEvent _onTotalGameplayAndCutscenesCompleted;

		[SerializeField]
		private float _delayBeforeMoveCamera;

		[SerializeField]
		private UnityEvent _onMoveCameraEvent;

		[SerializeField]
		private float _delayBeforeBenReplique;

		[SerializeField]
		private float _delayBenReplique;

		[SerializeField]
		private float _delayAfterBenReplique;

		[Header("Cutscene Back")]
		[SerializeField]
		private MeshRenderer _cutsceneBackRenderer1;

		[SerializeField]
		private MeshRenderer _cutsceneBackRenderer2;

		[SerializeField]
		private float _delayBeforeShowCutsceneBack;

		[SerializeField]
		private float _showCutsceneBackDuration;

		[SerializeField]
		private AnimationCurve _showCutsceneBackAlphaCurve;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private Volume _dofVolume;
#endif

		[SerializeField]
		private float _delayBeforeHideDOF;

		[SerializeField]
		private float _hideDOFDuration;

		[SerializeField]
		private AnimationCurve _hideDOFCurve;

		[Header("Switch to Last Objects")]
		[SerializeField]
		private NestingObject _lastNestingObject;

		[SerializeField]
		private CollectableObject _lastCollectableObject;

		[SerializeField]
		private Transform _newLastNestingObjectContainer;

		[SerializeField]
		private bool _resetLastObjectsRootPosition;

		[SerializeField]
		private Transform _lastObjectsRoot;

		[SerializeField]
		private GameObject[] _activeMainObjects;

		[SerializeField]
		private GameObject[] _activeLastObjects;

		[SerializeField]
		private ObjectFocusCamera _endLevelFocusPoint;

		[SerializeField]
		private bool _resetCameraPositionToFocusPoint;

		[SerializeField]
		private LastSceneMusicProgressController _musicProgressController;

		[SerializeField]
		private LevelCompletionView _levelCompletionView;

		[SerializeField]
		private LevelCompletedView _levelCompletedView;

		[SerializeField]
		private LastSceneCompletedView _lastSceneCompletedView;

		private LevelProgressController _levelProgressController;

		private ProgressManager _progressManager;

		private HintSystem _hintSystem;

		private PauseStateController _pauseStateController;

		private NestingLevelManager _nestingLevelManager;

		private ObjectSelection _objectSelection;

		private LevelCompleteHandler _levelCompleteHandler;

		private ProjectConfig _projectConfig;

		private ObjectPart _lastNestingObjectPart;

		private bool _lastObjectCollected;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnLevelSwitchedUp(bool nestingObjectCompleted, NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnLastNestingObjectPlaced(ObjectPart objectPart, bool playWithSoundsAndAnim)
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedUnlockCollectableObject_003Ed__55))]
		private IEnumerator DelayedUnlockCollectableObject()
		{
			return null;
		}

		private void OnLastObjectCollect(CollectableObject collectableObject)
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedStartEndCutScene_003Ed__57))]
		private IEnumerator DelayedStartEndCutScene()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowCutsceneBack_003Ed__58))]
		private IEnumerator ShowCutsceneBack()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideDOF_003Ed__59))]
		private IEnumerator HideDOF()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedExec_003Ed__60))]
		private IEnumerator DelayedExec(float delay, Action action)
		{
			return null;
		}

		private void OnTotalLevelCompleted()
		{
		}

		public void OnGameplayComplete()
		{
		}

		public void OnEndTimelineCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__64))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__65))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}

		private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
		{
		}
	}
}
