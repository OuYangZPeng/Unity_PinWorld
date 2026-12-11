using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio;
using Configs;
using Gameplay.Objects;
using Gameplay.Scenes.Village;
using Gameplay.Tutorial;
using Subtitles;
using UI;
using UI.Diary;
using UI.HUD;
using UI.HUD.PhotoMode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Scenes.Chest
{
	[ExecuteAfter(typeof(SubtitlesController))]
	[ExecuteAfter(typeof(CompoundObjectsEventsHandler))]
	public class LevelVillageSceneController : BaseLevelSceneController
	{
		[Serializable]
		public class GroupInfo
		{
			public CompoundObjectsEventsHandler m_setOfObjects;

			public ObjectFocusCamera m_rootFocusCamera;

			public Transform m_allowedObjectFocusCameraRoot;

			public ObjectFocusCamera[] m_allowedObjectFocusCameras;

			public ObjectFocusCamera[] m_disabledObjectFocusCameras;

			public GameObject m_wallsContainer;

			[Min(0f)]
			public float m_delayBeforeSwitchToNextGroup;

			public Transform m_fogLeft;

			public Transform m_fogRight;

			public float m_fogAlpha;

			public float m_fogMaxDistance;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass71_0
		{
			public GroupInfo currentGroup;

			public Color targetFogColor;

			public bool cachedIsFirst;

			public LevelVillageSceneController _003C_003E4__this;

			internal void _003CLevelHandleProcess_003Eb__0()
			{
			}

			internal void _003CLevelHandleProcess_003Eb__1(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass71_1
		{
			public Material houseFogMat;

			public Color houseFogColorHidden;

			public Color initialHouseFogColor;

			public Color targetFogColor2;

			public _003C_003Ec__DisplayClass71_0 CS_0024_003C_003E8__locals1;

			internal bool _003CLevelHandleProcess_003Eb__3(float progress)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayedEvent_003Ed__84 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelVillageSceneController _003C_003E4__this;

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
			public _003CDelayedEvent_003Ed__84(int _003C_003E1__state)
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
		private sealed class _003CLevelHandleProcess_003Ed__71 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelVillageSceneController _003C_003E4__this;

			private _003C_003Ec__DisplayClass71_0 _003C_003E8__1;

			private _003C_003Ec__DisplayClass71_1 _003C_003E8__2;

			private bool _003CneedPlayTutorial_003E5__2;

			private bool _003CisFirst_003E5__3;

			private bool _003CalreadyObjectsCompleted_003E5__4;

			private float _003Ct_003E5__5;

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
			public _003CLevelHandleProcess_003Ed__71(int _003C_003E1__state)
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
		private sealed class _003CScrollAnimProcess_003Ed__87 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelVillageSceneController _003C_003E4__this;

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
			public _003CScrollAnimProcess_003Ed__87(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__69 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelVillageSceneController _003C_003E4__this;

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
			public _003CStart_003Ed__69(int _003C_003E1__state)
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
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__83 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelVillageSceneController _003C_003E4__this;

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
			public _003CWaitForLastRepliqueCompleted_003Ed__83(int _003C_003E1__state)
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

		private const string LEVEL_CHANNEL = "LevelVillageSceneController";

		private const string LOCK_ALL_CHANNEL = "LevelVillageSceneController_lockAll";

		[SerializeField]
		private ObjectPart[] _foxyObjectParts;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private ObjectFocusCamera _topLevelObjectFocusCamera;

		[SerializeField]
		private GroupInfo[] _groupInfos;

		[SerializeField]
		private int _skullStepIndex;

		[SerializeField]
		private VillageSkullStep.SkullInfo _skullStepInfo;

		[SerializeField]
		private GameObject _fogContainer;

		[SerializeField]
		private Transform _fogLeft;

		[SerializeField]
		private Transform _fogRight;

		[SerializeField]
		private VillageFogPlaneVisibleController _fogControllerLeft;

		[SerializeField]
		private VillageFogPlaneVisibleController _fogControllerRight;

		[SerializeField]
		private Renderer[] _fogRenderers;

		[SerializeField]
		private Renderer _houseFogRenderer;

		[SerializeField]
		private UseOpaqueBuffer _useOpaqueBuffer;

		[SerializeField]
		private Collider[] _collidersAfterAllSteps;

		public CurveScriptableObject m_firstSwitchCameraCurve;

		public CurveScriptableObject m_betweenGroupsSwitchCameraCurve;

		public CurveScriptableObject m_transitionAfterAllSteps;

		[SerializeField]
		private CompoundObjectsEventsHandler[] _doorObjectParts;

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
		private LevelCompletedView _levelCompletedView;

		[SerializeField]
		private BaseSoundSFX _unlockFullHouseSFX;

		[Header("Demo")]
		[SerializeField]
		private DemoGameOverView _demoGameOverView;

		[SerializeField]
		private SceneField _demoNextScene;

		[SerializeField]
		private SceneField _demoOfflineNextScene;

		[SerializeField]
		private Color _demoTransitionColor;

		[SerializeField]
		private Color _demoOfflineTransitionColor;

		[Header("Tutorial")]
		[SerializeField]
		private DiaryView _diaryView;

		[SerializeField]
		private VillageStartTutorialView _startVideoTutorialView;

		[SerializeField]
		private float _delayBeforeShowStartTutorial;

		[SerializeField]
		private float _maxAutoScrollSpeed;

		[SerializeField]
		private TutorialHint _tutorialHint;

		[SerializeField]
		private int _minObjectsToUnlockTutorialHint;

		[SerializeField]
		private float _delayToAutoShowHintTutorial0;

		[SerializeField]
		private float _delayToAutoShowHintTutorialDefault;

		private LevelProgressController _levelProgressController;

		private HintSystem _hintSystem;

		private PauseStateController _pauseStateController;

		private NestingLevelManager _levelManager;

		private ObjectSelection _objectSelection;

		private DemoBuildSettings _demoBuildSettings;

		private ActiveScreenController _activeScreenController;

		private PhotoModeController _photoModeController;

		private ProjectConfig _projectConfig;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private int _currentGroupIndex;

		private int _musicProgress;

		private bool _lastRepliquePlayed;

		private readonly List<Material> _fogMaterials;

		private Color _currentFogColor;

		private float _currentFogMaxDistance;

		private float _initialFogFadeDistance;

		private VillageSkullStep _skullStep;

		private static readonly int COLOR;

		private static readonly int FADE_DISTANCE;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void OnLateObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void OnDoorObjectPlaced(CompoundObjectsEventsHandler eventsHandler, ObjectPart lastObjectPart, bool playWithSoundAndAnim)
		{
		}

		private void UpdateMusicProgress()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__69))]
		protected override IEnumerator Start()
		{
			return null;
		}

		private void SetHouseCollidersEnabled(bool value)
		{
		}

		[IteratorStateMachine(typeof(_003CLevelHandleProcess_003Ed__71))]
		private IEnumerator LevelHandleProcess()
		{
			return null;
		}

		private void CheckAutoShowEnabled()
		{
		}

		private void InitFogMaterials()
		{
		}

		private void SetFogParams(Color color, float fadeDistance)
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

		private bool CheckObjectFocusCameraAllow(ObjectFocusCamera objectFocusCamera)
		{
			return false;
		}

		public void OnGameplayComplete()
		{
		}

		public void OnLateGameplayComplete()
		{
		}

		public void OnEndTimelineCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__83))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__84))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}

		public void OnSwitchToDoor()
		{
		}

		private void OnFoxyPlaced(ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		[IteratorStateMachine(typeof(_003CScrollAnimProcess_003Ed__87))]
		private IEnumerator ScrollAnimProcess()
		{
			return null;
		}

		public void OnLastRepliquePlayed()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void OnMusicPlay(FMODAudioSource audioSource)
		{
		}
#endif
	}
}
