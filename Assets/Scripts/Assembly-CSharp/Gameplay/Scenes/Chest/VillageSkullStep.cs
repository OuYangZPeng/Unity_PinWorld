using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Common;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
#if PINWORLD_ENABLE_FMOD
using EventInstance = FMOD.Studio.EventInstance;
#endif
using Gameplay.Objects;
using Gameplay.Tutorial;
using UnityEngine;

namespace Gameplay.Scenes.Chest
{
	public class VillageSkullStep : IDisposable
	{
		[Serializable]
		public class SkullInfo
		{
			[Serializable]
			public class ObjectInfo
			{
				public ObjectPart m_objectPart;

				public Transform m_objectPartContainer;
			}

			public GameObject m_skullRootObject;

			public Transform m_skullItemContainer;

			public bool m_randomizeObjects;

			public Transform m_firstObjectContainer;

			public ObjectInfo[] m_objects;

			public CollectableObject m_collectableDoor;

			public Transform m_collectableDoorContainer;

			public ObjectPart m_doorObjectPart;

			public CompoundObjectsEventsHandler m_beforeScullObjectsGroup;

			public CompoundObjectsEventsHandler m_hidedObjectsGroup;

			public Animator m_lineArrow;

			public TutorialTakeObject m_tutorialTakeObject;

			[Space]
			public Animator m_skullAnimator;

			public Animator m_doorAnimator;

			[Min(0f)]
			public float m_delayBeforeSkullAppearAtStart;

			[Min(0f)]
			public float m_delayBeforeSkullAppear;

			[Min(0f)]
			public float delayBeforeSwitchToNextObject;

			[Min(0f)]
			public float m_delayBeforeAnimateDoor;

			[Header("Animator states")]
			public string m_stateParamName;

			public string m_openBlendParamName;

			public float m_firstDelayBeforeShowPointer;

			public float m_delayBeforeShowPointer;

			public bool m_showPointerOnlyForFirstObject;

			[Space]
			public int m_appearIndex;

			public int m_openHandsIndex;

			public int m_closeHandsIndex;

			public int m_rewardIndex;

			public int m_rewardIdleIndex;

			public int m_pointingToDoorIndex;

			public int m_hideIndex;

			public int m_armsPointerIndex;

			public SkullAnimatorBehaviourHandler m_appearState;

			public SkullAnimatorBehaviourHandler m_closedHandsState;

			public SkullAnimatorBehaviourHandler m_openHandsState;

			public SkullAnimatorBehaviourHandler m_openedArmsState;

			public SkullAnimatorBehaviourHandler m_closeHandsState;

			public SkullAnimatorBehaviourHandler m_rewardState;

			public SkullAnimatorBehaviourHandler m_rewardIdleState;

			public SkullAnimatorBehaviourHandler m_pointingToDoorState;

			public SkullAnimatorBehaviourHandler m_pointingToDoorIdleState;

			public SkullAnimatorBehaviourHandler m_hideState;

			public BaseSoundSFX m_openSFX1;

			public BaseSoundSFX m_openSFX2;

			public BaseSoundSFX m_openSFX3;

			public BaseSoundSFX m_givingRewardSFX;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass44_0
		{
			public bool doorSwitched;

			internal void _003CProcess_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CProcess_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public VillageSkullStep _003C_003E4__this;

			public bool isFirstStepAtLevelStart;

			private _003C_003Ec__DisplayClass44_0 _003C_003E8__1;

			private bool _003CanyObjectPlaced_003E5__2;

			private int _003CplacedCount_003E5__3;

			private bool _003CallObjectsPlacedAtStart_003E5__4;

			private int _003Ci_003E5__5;

			private SkullInfo.ObjectInfo _003CcurrentObject_003E5__6;

			private Transform _003CprevParent_003E5__7;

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
			public _003CProcess_003Ed__44(int _003C_003E1__state)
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

		private LevelProgressController _levelProgressController;

		private ObjectsPanel _objectsPanel;

		private HintSystem _hintSystem;

		private readonly SkullInfo _settings;

		private bool _animInHandsOpen;

		private bool _animInClosedHands;

		private bool _animInReward;

		private bool _animInRewardIdle;

		private bool _animInPointingToDoor;

		private bool _animInPointingToDoorIdle;

		private bool _animInHide;

		private bool _animInOpenedArms;

		private Action _onSwitchDoor;

		private float _delayBeforeShowPointer;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _givingRewardSFXInstance;
#endif

		private bool _givingRewardSFXStopped;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private static readonly int IS_OPENED;

		private static readonly int IS_SHOWED;

		public VillageSkullStep(SkullInfo skullInfo)
		{
		}

		public void Dispose()
		{
		}

		public void AlreadyCompleted()
		{
		}

		public void NotReadyAtStart()
		{
		}

		private void SubscribeToStates()
		{
		}

		private void OnClosedHandsEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnClosedHandsExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnOpenEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnOpenExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnOpenedArmsEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnOpenedArmsExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnRewardEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnRewardExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnRewardIdleEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnRewardIdleExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnPointingToDoorEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnPointingToDoorExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnPointingToDoorIdleEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnPointingToDoorIdleExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnHideEnter(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void OnHideExit(Animator animator, AnimatorStateInfo state, int layer)
		{
		}

		private void TryPlayGivingRewardSFX()
		{
		}

		private void StopGivingRewardSFX()
		{
		}

		private void OnRewardCollect(CollectableObject collectableObject)
		{
		}

		[IteratorStateMachine(typeof(_003CProcess_003Ed__44))]
		public IEnumerator Process(bool isFirstStepAtLevelStart)
		{
			return null;
		}

		public void OnSwitchToDoor()
		{
		}
	}
}
