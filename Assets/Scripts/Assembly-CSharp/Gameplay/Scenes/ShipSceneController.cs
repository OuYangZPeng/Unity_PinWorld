using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using UI.HUD;
using UI.HUD.PhotoMode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace Gameplay.Scenes
{
	public class ShipSceneController : BaseLevelSceneController
	{
		[Serializable]
		public class TransitionObjectSetting
		{
			public LevitationObject m_levitationObject;

			public ObjectPart m_hiddenPanelObjectPart;

			public float m_delay;

			public float m_flyDuration;

			public AnimationCurve m_curve;

			public AnimationCurve m_moveToUpCurve;
		}

		private class TransitionObjectInfo
		{
			public LevitationObject m_levitationObject;

			public AnimationCurve m_moveToUpCurve;

			public Transform m_levitationObjectContainer;

			public NestingLevelManager.ItemPair m_itemPair;

			public Vector3 m_initialLevitationScale;

			public float m_lerpFactor;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass37_0
		{
			public TransitionObjectInfo info;

			public AnimationCurve curve;

			public bool layerChanged;

			internal void _003CFlyToLevitation_003Eb__0(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayedEvent_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ShipSceneController _003C_003E4__this;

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
			public _003CDelayedEvent_003Ed__33(int _003C_003E1__state)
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
		private sealed class _003CFlyToLevitation_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TransitionObjectInfo info;

			public AnimationCurve curve;

			public float delay;

			private _003C_003Ec__DisplayClass37_0 _003C_003E8__1;

			public float animDuration;

			public ShipSceneController _003C_003E4__this;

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
			public _003CFlyToLevitation_003Ed__37(int _003C_003E1__state)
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
		private sealed class _003CPanelBounceAnimCoroutine_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ShipSceneController _003C_003E4__this;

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
			public _003CPanelBounceAnimCoroutine_003Ed__36(int _003C_003E1__state)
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
		private sealed class _003CPanelToLevitationProcess_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ShipSceneController _003C_003E4__this;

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
			public _003CPanelToLevitationProcess_003Ed__35(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ShipSceneController _003C_003E4__this;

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
			public _003CStart_003Ed__28(int _003C_003E1__state)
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
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ShipSceneController _003C_003E4__this;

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
			public _003CWaitForLastRepliqueCompleted_003Ed__32(int _003C_003E1__state)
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
		private UnityEvent _onGameplayCompleted;

		[SerializeField]
		private UnityEvent _onGameplayAndLastRepliqueCompleted;

		[SerializeField]
		private UnityEvent _onTotalGameplayAndCutscenesCompleted;

		[SerializeField]
		private MaximumVisibleObjects _maximumVisibleObjects;

		[SerializeField]
		private GameObject _fullscreenPanelMask;

		[SerializeField]
		private TransitionObjectSetting[] _firstObjects;

		[SerializeField]
		private float _delayBeforeStartTransition;

		[SerializeField]
		private float _waitForCameraTransition;

		[SerializeField]
		private float _panelBounceDuration;

		[SerializeField]
		private AnimationCurve _panelBounceCurve;

		[SerializeField]
		private HintCameraPosInfo _transitionCameraPosInfo;

		private LevelProgressController _levelProgressController;

		private HintSystem _hintSystem;

		private PauseStateController _pauseStateController;

		private PhotoModeController _photoModeController;

		private const string OBJECT_TO_LEVITATION_KEY = "ObjectToLevitation";

		private readonly List<TransitionObjectInfo> _transitionObjects;

		private int _storedMaxVisibleObjects;

		private bool _transitionActive;

		private int _flyCompletedCount;

		private DebugInputCheats _debugInputCheats;

		public void OnPostLoadState()
		{
		}

		protected override void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__28))]
		protected override IEnumerator Start()
		{
			return null;
		}

		protected override void OnDestroy()
		{
		}

		public void OnGameplayComplete()
		{
		}

		public void OnEndTimelineCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__32))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__33))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}

		private void OnBeforeStartDragPanel(int index, NestingLevelManager.ItemPair itemPair)
		{
		}

		[IteratorStateMachine(typeof(_003CPanelToLevitationProcess_003Ed__35))]
		private IEnumerator PanelToLevitationProcess()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPanelBounceAnimCoroutine_003Ed__36))]
		private IEnumerator PanelBounceAnimCoroutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CFlyToLevitation_003Ed__37))]
		private IEnumerator FlyToLevitation(TransitionObjectInfo info, float delay, float animDuration, AnimationCurve curve)
		{
			return null;
		}

		private void LerpObjects()
		{
		}

		private void LerpObject(TransitionObjectInfo info, Vector3 firstCellPos)
		{
		}

		private void SetInputEnabledByTransition(bool value)
		{
		}

		private void ForcePlaceTransitionPanelObjects()
		{
		}

		public void UpdateTransforms()
		{
		}
	}
}
