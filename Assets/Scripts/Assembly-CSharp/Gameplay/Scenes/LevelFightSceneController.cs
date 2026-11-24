using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using Gameplay.Animations;
using Gameplay.Objects;
using Gameplay.Scenes.Fight;
using Subtitles;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Scenes
{
	[ExecuteAfter(typeof(SubtitlesController))]
	[ExecuteAfter(typeof(CompoundObjectsEventsHandler))]
	public class LevelFightSceneController : BaseLevelSceneController
	{
		[Serializable]
		public class GroupInfo
		{
			public CompoundObjectsEventsHandler m_setOfObjects;

			public ObjectFocusCamera m_rootFocusCamera;

			public CameraPositionConstraint m_cameraPositionConstraint;

			[HideInInspector]
			public ObjectFocusCamera[] m_allowedObjectFocusCameras;

			[HideInInspector]
			public GameObject m_wallsContainer;

			[Min(0f)]
			public float m_delayBeforeSwitchToNextGroup;

			public Transform m_fogLeft;

			public Transform m_fogRight;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass49_0
		{
			public GroupInfo currentGroup;

			public bool cachedIsFirst;

			public LevelFightSceneController _003C_003E4__this;

			internal void _003CLevelHandleProcess_003Eb__1()
			{
			}

			internal void _003CLevelHandleProcess_003Eb__2(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayedCompleteLevel_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelFightSceneController _003C_003E4__this;

			public NestingObject nestingObject;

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
			public _003CDelayedCompleteLevel_003Ed__64(int _003C_003E1__state)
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
		private sealed class _003CDelayedEvent_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelFightSceneController _003C_003E4__this;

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
			public _003CDelayedEvent_003Ed__60(int _003C_003E1__state)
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
		private sealed class _003CLevelHandleProcess_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelFightSceneController _003C_003E4__this;

			private _003C_003Ec__DisplayClass49_0 _003C_003E8__1;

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
			public _003CLevelHandleProcess_003Ed__49(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelFightSceneController _003C_003E4__this;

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
			public _003CStart_003Ed__48(int _003C_003E1__state)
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
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__59 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelFightSceneController _003C_003E4__this;

			public UnityEvent onCompleted;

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
			public _003CWaitForLastRepliqueCompleted_003Ed__59(int _003C_003E1__state)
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

		private const string LEVEL_CHANNEL = "LevelFightSceneController";

		private const string CAMERA_ROTATE_CHANNEL = "LevelFightSceneController_camera_input";

		[SerializeField]
		private FightMusicProgressController _fightMusicProgressController;

		[SerializeField]
		private FightReflectedObjectsController _reflectedObjectsController;

		[SerializeField]
		private ObjectFocusCamera _topLevelObjectFocusCamera;

		[SerializeField]
		private GroupInfo[] _groupInfos;

		[SerializeField]
		private NestingObject _lastNestingObject;

		[SerializeField]
		private GameObject _fogContainer;

		[SerializeField]
		private Transform _fogLeft;

		[SerializeField]
		private Transform _fogRight;

		[SerializeField]
		private Renderer[] _fogRenderers;

		[SerializeField]
		private UseOpaqueBuffer _useOpaqueBuffer;

		[SerializeField]
		private GameObject[] _disableAfterCarrot10;

		[SerializeField]
		private int _disableAfterCarrotsIndex;

		[SerializeField]
		private int _unlockInputCarrotIndex;

		[Min(0f)]
		[SerializeField]
		private float _waterAlphaTransitionDuration;

		[SerializeField]
		private AnimationCurve _waterAlphaTransitionCurve;

		[SerializeField]
		private Renderer _carrotsWater;

		public CurveScriptableObject m_firstSwitchCameraCurve;

		public CurveScriptableObject m_betweenGroupsSwitchCameraCurve;

		public CurveScriptableObject m_carrotsToCupboardCameraCurve;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayAfterCompleteAndLastReplique;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayBeforeTotalComplete;

		[SerializeField]
		private PlayableDirector _startCutscene;

		[SerializeField]
		private bool _disableCameraRotation;

		[SerializeField]
		private MaterialColorAnimation _gameOverObjectAnimation;

		[SerializeField]
		private ObjectPart[] _gameOverObjectParts;

		[SerializeField]
		private BaseSoundSFX _gameOverSFX;

		[SerializeField]
		private UnityEvent _onGameplayCompleted;

		[SerializeField]
		private UnityEvent _onGameplayAndLastRepliqueCompleted;

		[SerializeField]
		private UnityEvent _onTotalGameplayAndCutscenesCompleted;

		private LevelProgressController _levelProgressController;

		private HintSystem _hintSystem;

		private PauseStateController _pauseStateController;

		private NestingLevelManager _levelManager;

		private ObjectSelection _objectSelection;

		private LevelCompleteHandler _levelCompleteHandler;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private ProjectConfig _projectConfig;

		private int _currentGroupIndex;

		private int _placedGameOverParts;

		private CameraPositionConstraint _currentCameraPositionConstraint;

		private static readonly int COLOR;

		private static readonly int FADE_DISTANCE;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__48))]
		protected override IEnumerator Start()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLevelHandleProcess_003Ed__49))]
		private IEnumerator LevelHandleProcess()
		{
			return null;
		}

		private void SetCameraPositionConstraint(CameraPositionConstraint cameraPositionConstraint)
		{
		}

		private void LerpFog(GroupInfo group1, GroupInfo group2, float factor)
		{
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

		public void OnEndTimelineCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__59))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__60))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}

		public void DisableObjectsAfterCarrots(bool immediateTransition)
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnNestingLevelCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedCompleteLevel_003Ed__64))]
		private IEnumerator DelayedCompleteLevel(NestingObject nestingObject)
		{
			return null;
		}

		private bool NeedShowGameOver()
		{
			return false;
		}

		private void GameOverPartPlaced(ObjectPart objectPart, bool withSounds)
		{
		}

		private void OnAllGameOverParts(bool immediately)
		{
		}
	}
}
